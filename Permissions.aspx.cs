using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;


public partial class Permissions : System.Web.UI.Page
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
        string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
        if (string.IsNullOrEmpty(type))
        {
            var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
            type = rg.UserType;
        }
        if (type.ToLower() == "client")
            MasterPageFile = AppDetails.getMasterPage(type);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                ddlEvent.DataSource = clsEvent.GetList.OrderByDescending(c => c.ID);
                ddlEvent.DataTextField = "EventName";
                ddlEvent.DataValueField = "ID";
                ddlEvent.DataBind();
                ddlEvent.Items.Insert(0, (new ListItem("Select", "0")));
                if (Session["EventId"] != null)
                {
                    ddlEvent.SelectedIndex = ddlEvent.Items.IndexOf(ddlEvent.Items.FindByValue(Session["Eventid"].ToString()));
                    Session["EventID"] = null;
                    ddlEvent_SelectedIndexChanged(sender, e);
                }


                ddlUser.DataSource = clsLogin.GetList.FindAll(c => c.UserType != "Administrator" && c.Inactive == 1).OrderBy(c => c.UserName).OrderBy(c => c.UserType).ToList();
                ddlUser.DataTextField = "Userwithtype";
                ddlUser.DataValueField = "userid";
                ddlUser.DataBind();
                ddlUser.Items.Insert(0, (new ListItem("Select", "0")));

                if (Session["userId"] != null)
                {
                    ddlUser.SelectedIndex = ddlUser.Items.IndexOf(ddlUser.Items.FindByValue(Session["userid"].ToString()));
                    Session["userid"] = null;
                    ddlUser_SelectedIndexChanged(sender, e);
                }

                lblid.Text = "0";
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }


    protected void ddlEvent_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            clsEvent evt = clsEvent.GeteventsbyId(Convert.ToInt64(ddlEvent.SelectedItem.Value));
            if (evt != null && evt.Is_Active != true)
            {
                ddlEvent.SelectedIndex = 0;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not give permission because this event approval is pending ');", true);

            }
            //else if (evt != null && evt.End.CompareTo(DateTime.Now) < 0)
            //{
            //    ddlEvent.SelectedIndex = 0;
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not give permission in  Expired event');", true);

            //}
            //else if (evt != null && evt.Start.CompareTo(DateTime.Now) < 0)
            //{
            //    ddlEvent.SelectedIndex = 0;
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not give permission in Live event');", true);


            //}
            else
            {
                gvAddUser.DataSource = clsSubEvent.GetsubeventById(Convert.ToInt64(ddlEvent.SelectedItem.Value));
                gvAddUser.DataBind();

                gvRemUser.DataSource = clsEventPermission.GetPermissionbyId(Convert.ToInt64(ddlEvent.SelectedItem.Value)).OrderBy(c => c.SubEventID);
                gvRemUser.DataBind();


                for (int i = gvRemUser.Rows.Count - 1; i > 0; i--)
                {
                    GridViewRow row = gvRemUser.Rows[i];
                    GridViewRow previousRow = gvRemUser.Rows[i - 1];
                    int j = 1;
                    if (row.Cells[5].Text.ToLower() == "true")
                        row.Cells[3].Text += "(*)";
                    if (row.Cells[j].Text == previousRow.Cells[1].Text)
                    {
                        if (previousRow.Cells[2].RowSpan == 0)
                        {
                            if (row.Cells[2].RowSpan == 0)
                                previousRow.Cells[2].RowSpan += 2;
                            else
                                previousRow.Cells[2].RowSpan = row.Cells[2].RowSpan + 1;

                            row.Cells[2].Visible = false;
                        }
                    }

                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlUser.SelectedItem.Value == "0")
            {
                ClientScripts.Alert("please select user");
                ddlUser.SelectedIndex = 0; return;
            }
            long eventId = Convert.ToInt64(ddlEvent.SelectedItem.Value);
            long userId = Convert.ToInt64(ddlUser.SelectedItem.Value);
            List<clsEventPermission> ePermits = new List<clsEventPermission>();
            var lotNames = new List<string>();
            foreach (GridViewRow gvr in gvAddUser.Rows)
            {
                CheckBox chk = gvr.Cells[0].FindControl("chkPermit") as CheckBox;
                if (!chk.Checked)
                    continue;

                lotNames.Add(gvr.Cells[2].Text);
                ePermits.Add(new clsEventPermission
                {
                    EventID = eventId,
                    UserID = userId,
                    SubEventID = Convert.ToInt64(gvr.Cells[1].Text),
                    ReservePrice = (short)((gvr.Cells[3].FindControl("chkPrice") as CheckBox).Checked ? 1 : 0),
                    DocDownload = (gvr.Cells[3].FindControl("chkDownload") as CheckBox).Checked
                });
            }
            if (ePermits.Count == 0)
            {
                ClientScripts.Alert("Please Select Subevents.");
                return;
            }
            else
            {
                clsEvent ev = clsEvent.GeteventsbyId(eventId);
                clsLogin lg = clsLogin.GetbyId(userId);
                if (ev == null || lg == null ||
                    (string.Equals(AppDetails.GetUserType(), "client", StringComparison.OrdinalIgnoreCase) &&
                     ev.CreatedBy != Convert.ToInt64(AppDetails.GetActiveUser())))
                {
                    ClientScripts.Alert("The selected event or user is no longer available.");
                    return;
                }

                clsEventPermission.ReplaceForUser(eventId, userId, ePermits);
                string lots = string.Join(", ", lotNames);
                var request = ConfigurationManager.AppSettings["BaseURL"];
                string mail = "Dear User,<br/>You have been permitted for the <b>Event: " + ddlEvent.SelectedItem.Text + "</b> which will be live on <b>Date: " + ev.Start.ToString("dd-MMM-yyyy hh:mm:ss") + "</b>. You are permitted to participate in following <b>Sublots: " + lots + "</b>. Please see the <a href='" + request + "upcoming_Auct.aspx'>Details Here</a> or <a href='" + request + "login.aspx'>Login Here</a>. <br><br>Regards,<br>Team Global E-Auction";
                if (ev.End >= DateTime.Now)
                    clsMail.QueueNotification(lg.EmailID, "Permission granted to participate in Auction: " + ev.AuctionName, mail, "care@global-eauction.com");

                ddlUser.SelectedIndex = 0;
                ClientScripts.Alert("Data Saved Successfully");
                ddlEvent_SelectedIndexChanged(sender, e);
                chkALL.Checked = false;
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while submitting data. Please try again later.");
        }
    }

    protected void ddlUser_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlEvent.SelectedItem.Value == "0")
            {
                ClientScripts.Alert("please select event");
                ddlUser.SelectedIndex = 0; return;
            }
            else
            {
                clsEvent evt = clsEvent.GeteventsbyId(Convert.ToInt64(ddlEvent.SelectedItem.Value));
                clsLogin log = clsLogin.GetbyId(Convert.ToInt64(ddlUser.SelectedItem.Value));
                clsRegister reg = clsRegister.GetbyId(Convert.ToInt64(ddlUser.SelectedItem.Value));
                if (reg != null)
                {
                    if (reg.Type.ToLower() == "seller" && (evt.EventType == "Forward Auction" || evt.EventType == "Dutch Auction"))
                    {
                        ClientScripts.Alert("Seller is not eligible for Forward Auctions.");
                        ddlUser.SelectedIndex = 0;
                        return;
                    }
                    else if (reg.Type.ToLower() == "buyer" && evt.EventType == "Reverse Auction")
                    {
                        ClientScripts.Alert("Buyer is not eligible for Reverse Auctions.");
                        ddlUser.SelectedIndex = 0;
                        return;
                    }
                }
                gvAddUser.Columns[3].Visible = false;
                gvAddUser.Columns[4].Visible = false;
                chkReserve.Visible = false;
                chkDocument.Visible = false;
                if (log.UserType.ToLower() == "invigilator")
                {
                    gvAddUser.Columns[3].Visible = true;
                    gvAddUser.Columns[4].Visible = true;
                    chkReserve.Visible = true;
                    chkDocument.Visible = true;
                }
                List<clsEventPermission> permit = clsEventPermission.GetPermissionbyId(Convert.ToInt64(ddlEvent.SelectedItem.Value)).FindAll(c=> c.UserID == Convert.ToInt64(ddlUser.SelectedItem.Value)).OrderBy(c => c.SubEventID).ToList();
                for (int i = 0; i < gvAddUser.Rows.Count; i++)
                {
                    ((CheckBox)gvAddUser.Rows[i].Cells[0].FindControl("chkPermit")).Checked = false;
                    foreach (clsEventPermission per in permit)
                    {
                        if (gvAddUser.Rows[i].Cells[1].Text == per.SubEventID.ToString())
                        {
                            ((CheckBox)gvAddUser.Rows[i].Cells[0].FindControl("chkPermit")).Checked = true;
                            ((CheckBox)gvAddUser.Rows[i].Cells[3].FindControl("chkPrice")).Checked = (per.ReservePrice.Value != 0);
                            ((CheckBox)gvAddUser.Rows[i].Cells[3].FindControl("chkDownload")).Checked = (per.DocDownload);
                        }
                    }
                }

                if (gvAddUser.Columns[3].Visible)
                {
                    permit = clsEventPermission.GetPermissionbyId(Convert.ToInt64(ddlEvent.SelectedItem.Value)).OrderBy(c => c.SubEventID).ToList();
                    for (int i = 0; i < gvAddUser.Rows.Count; i++)
                    {
                        clsEventPermission evpermit = permit.Find(a => a.SubEventID == Convert.ToInt64(gvAddUser.Rows[i].Cells[1].Text) && (a.ReservePrice == 1));

                        ((CheckBox)gvAddUser.Rows[i].Cells[3].FindControl("chkPrice")).Enabled = true;
                        ((CheckBox)gvAddUser.Rows[i].Cells[3].FindControl("chkPrice")).Checked = false;
                        ((CheckBox)gvAddUser.Rows[i].Cells[3].FindControl("chkDownload")).Enabled = true;
                        ((CheckBox)gvAddUser.Rows[i].Cells[3].FindControl("chkDownload")).Checked = false;
                        if (evpermit != null)
                        {
                            if (evpermit.UserID == Convert.ToInt64(ddlUser.SelectedItem.Value))
                            {
                                ((CheckBox)gvAddUser.Rows[i].Cells[3].FindControl("chkPrice")).Checked = true;
                                ((CheckBox)gvAddUser.Rows[i].Cells[3].FindControl("chkPrice")).Enabled = true;
                            }
                            else
                            {
                                ((CheckBox)gvAddUser.Rows[i].Cells[3].FindControl("chkPrice")).Checked = false;
                                ((CheckBox)gvAddUser.Rows[i].Cells[3].FindControl("chkPrice")).Enabled = false;
                            }
                        }
                        evpermit = permit.Find(a => a.SubEventID == Convert.ToInt64(gvAddUser.Rows[i].Cells[1].Text) && (a.DocDownload));
                        if (evpermit != null)
                        {
                            if (evpermit.UserID == Convert.ToInt64(ddlUser.SelectedItem.Value))
                            {
                                ((CheckBox)gvAddUser.Rows[i].Cells[3].FindControl("chkDownload")).Checked = true;
                                ((CheckBox)gvAddUser.Rows[i].Cells[3].FindControl("chkDownload")).Enabled = true;
                            }
                            else
                            {
                                ((CheckBox)gvAddUser.Rows[i].Cells[3].FindControl("chkDownload")).Checked = false;
                                ((CheckBox)gvAddUser.Rows[i].Cells[3].FindControl("chkDownload")).Enabled = false;
                            }
                        }
                    }

                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void chkALL_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < gvAddUser.Rows.Count; i++)
            ((CheckBox)gvAddUser.Rows[i].Cells[0].FindControl("chkPermit")).Checked = chkALL.Checked;
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        ddlEvent.SelectedIndex = 0;
        ddlUser.SelectedIndex = 0;
    }
    protected void gvRemUser_RowDataBound(object sender, GridViewRowEventArgs e)
    {
       
        
    }
    protected void gvRemUser_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string subeventid = gvRemUser.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text;
            string userid = gvRemUser.Rows[Convert.ToInt32(e.CommandArgument)].Cells[4].Text;
            clsEventPermission permit = clsEventPermission.GetList.Find(c => c.EventID == Convert.ToInt64(ddlEvent.SelectedItem.Value) && c.SubEventID == Convert.ToInt64(subeventid) && c.UserID == Convert.ToInt64(userid));
            permit.delete_Data();
            ddlEvent_SelectedIndexChanged(sender, e);
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void btnWithdrawSelected_Click(object sender, EventArgs e)
    {
        try
        {
            long eventId;
            long activeUserId;
            if (!long.TryParse(ddlEvent.SelectedValue, out eventId) || eventId <= 0)
            {
                ClientScripts.Alert("Please select an event.");
                return;
            }

            var auction = clsEvent.GeteventsbyId(eventId);
            var actor = long.TryParse(AppDetails.GetActiveUser(), out activeUserId)
                ? clsLogin.GetbyId(activeUserId)
                : null;
            if (auction == null || actor == null ||
                !(string.Equals(actor.UserType, "administrator", StringComparison.OrdinalIgnoreCase) ||
                  (string.Equals(actor.UserType, "client", StringComparison.OrdinalIgnoreCase) &&
                   auction.CreatedBy == activeUserId)))
            {
                ClientScripts.Alert("You do not have permission to withdraw lots for this event.");
                return;
            }

            var permissionIds = new List<decimal>();
            foreach (GridViewRow row in gvRemUser.Rows)
            {
                if (((CheckBox)row.FindControl("chkWithdraw")).Checked)
                    permissionIds.Add(Convert.ToDecimal(gvRemUser.DataKeys[row.RowIndex].Value));
            }

            if (permissionIds.Count == 0)
            {
                ClientScripts.Alert("Select at least one lot permission to withdraw.");
                return;
            }

            int withdrawn = clsEventPermission.WithdrawSelected(eventId, permissionIds);
            ddlEvent_SelectedIndexChanged(sender, e);
            if (ddlEvent.SelectedValue != "0" && ddlUser.SelectedValue != "0")
                ddlUser_SelectedIndexChanged(sender, e);

            ClientScripts.Alert(withdrawn == 0
                ? "The selected lot permissions are no longer available."
                : withdrawn + (withdrawn == 1 ? " lot permission withdrawn." : " lot permissions withdrawn."));
        }
        catch (Exception ex)
        {
            logger.Error(ex, "Error withdrawing selected lot permissions.");
            ClientScripts.Alert("Could not withdraw the selected lot permissions. Please reload the page and try again.");
        }
    }

    protected void lnkWithdraw_Click(object sender, EventArgs e)
    {
        try
        {
            clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlEvent.SelectedItem.Value));
            if (evt != null)
            {
                if (DateTime.Now <= evt.End.AddHours(48))
                {
                    ClientScripts.Alert("Permissions cannot be withdraw prior to two days after event closing.");
                    return;
                }
            }
            clsEventPermission.delete_EventData(Convert.ToInt64(ddlEvent.SelectedItem.Value));
            ddlEvent_SelectedIndexChanged(sender, e);
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An unexpected error occurred. Please try again later.");
        }
    }
    protected void chkReserve_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < gvAddUser.Rows.Count; i++)
            {
                ((CheckBox)gvAddUser.Rows[i].Cells[3].FindControl("chkPrice")).Checked = false;
                if (((CheckBox)gvAddUser.Rows[i].Cells[3].FindControl("chkPrice")).Enabled)
                    ((CheckBox)gvAddUser.Rows[i].Cells[3].FindControl("chkPrice")).Checked = chkReserve.Checked;
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An unexpected error occurred. Please try again later.");
        }
    }
    protected void chkDocument_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < gvAddUser.Rows.Count; i++)
            {
                ((CheckBox)gvAddUser.Rows[i].Cells[4].FindControl("chkDownload")).Checked = false;
                if (((CheckBox)gvAddUser.Rows[i].Cells[4].FindControl("chkDownload")).Enabled)
                    ((CheckBox)gvAddUser.Rows[i].Cells[4].FindControl("chkDownload")).Checked = chkDocument.Checked;
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An unexpected error occurred. Please try again later.");
        }
    }
}
