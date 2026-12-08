using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NLog;

public partial class Seesubevent : System.Web.UI.Page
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
        if (type.ToLower() == "subadmin")
            MasterPageFile = AppDetails.getMasterPage(type);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                ddlEvent.DataSource = clsEvent.GetList.Where(x => x.Is_Active != true).OrderByDescending(c => c.ID).ToList();
                ddlEvent.DataTextField = "EventName";
                ddlEvent.DataValueField = "ID";
                ddlEvent.DataBind();
                ddlEvent.Items.Insert(0, (new ListItem("Select", "0")));

                if (Session["EventId"] != null)
                {
                    ddlEvent.SelectedIndex = ddlEvent.Items.IndexOf(ddlEvent.Items.FindByValue(Session["EventId"].ToString()));
                    Session["EventId"] = null;

                }
                fill_Grid();

            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
    protected void lnkDetails_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton btn = sender as LinkButton;
            GridViewRow gvr = btn.Parent.Parent as GridViewRow;
            clsSubEvent se = clsSubEvent.GetList.Find(c => c.ID == Convert.ToInt64(gvr.Cells[0].Text));
            if (se == null)
            {
                ClientScripts.Alert("Invalid Access to event");
                return;
            }

            lblsubauction.Text = se.SubLotName;
            Div1.InnerHtml = se.Specifications;
            Label4.Text = se.End.ToString("dd-MMM-yyyy hh:mm:ss");
            Label5.Text = se.StartValuestr;
            Label6.Text = se.Incrementstr;
            lblRule.Text = se.Rule;
            lblDetails.Text = se.Details;
            Label2.Text = se.SerialNo.Value.ToString();
            Label7.Text = se.Location;
            Label3.Text = se.Start.ToString("dd-MMM-yyyy hh:mm:ss");
            List<clsSubEventImage> documents = clsSubEventImage.GetList.FindAll(c => c.SubEventID == se.ID);
            string str = "";
            foreach (clsSubEventImage s in documents)
            {
                str += "<div><img onclick='showthis(this);' src='" + s.ImagePath + "' style='cursor: zoom-in;max-height:450px; width:auto; margin:auto;'></div>";
            }
            imgCar.InnerHtml = str;
            if (lblsubauction.Text == "")
                lblsubauction.Text = "Nil";

            if (Div1.InnerText == "")
                Div1.InnerText = "Nil";

            if (Label3.Text == "")
                Label3.Text = "Not Available";

            if (Label4.Text == "")
                Label4.Text = "Not Available";

            if (Label5.Text == "")
                Label5.Text = "Nil";

            if (Label2.Text == "")
                Label2.Text = "Not Available";

            if (Label7.Text == "")
                Label7.Text = "Nil";
            ScriptManager.RegisterStartupScript(this, GetType(), "CallMyFunction", "Sys.Application.add_load(function () { showmodal(); });", true);
        }
        catch(Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An unexpected error occurred while loading event details.");
        }
    }
    protected void gvSubEvent_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Header || e.Row.RowType == DataControlRowType.Footer)
                return;
            e.Row.Cells[1].Text = (e.Row.RowIndex + 1).ToString();
            string str = "";
            var img = clsSubEvent.GetList.FindAll(c => c.ID == Convert.ToInt64(e.Row.Cells[0].Text)).Select(y => y.ImagePath).FirstOrDefault();
            if (img != null)
            {
                str += "<div style='width:230px;'> <img onclick='showthis(this);' src='" + img + "' style='cursor: zoom-in;max-height:100px;max-width:100px' /></div>";
            }
            List<clsSubEventImage> lst = clsSubEventImage.GetList.FindAll(c => c.SubEventID == Convert.ToInt64(e.Row.Cells[0].Text));
            foreach (clsSubEventImage l in lst)
            {
                str += "<div style='width:230px;'> <img onclick='showthis(this);' src='" + l.ImagePath + "' style='cursor: zoom-in;max-height:100px;max-width:100px' /></div>";
            }

       ((HtmlContainerControl)e.Row.Cells[8].FindControl("imgCar")).InnerHtml = str;
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    private void fill_Grid()
    {
       
        if(ddlEvent.SelectedItem.Value!="0")
        {
            clsEvent evn = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlEvent.SelectedItem.Value));
            if (evn.EventType == "Tenders")
                lblinspection.Text = "Opening Date";
            lblauction.Text = evn.EventNo + "-" + evn.AuctionName;
            lbldescription.InnerHtml = evn.Details;
            lbldate.Text = evn.StartDate.Value.ToString("dd/MMM/yyyy");
            lblEndDate.Text = evn.EndDate.Value.ToString("dd/MMM/yyyy");

            lblbehalf.Text = evn.Onbehalf;
            lblType.Text = evn.EventType + "(" + evn.AuctionSubType + ")";
            lblinspectiondate.Text = evn.InspectionDate;
            lbladdress.Text = evn.Address;
            lblstrttime.Text = evn.StartTime.ToString();
            lblEndTime.Text = evn.EndTime.ToString();
            List<clsSubEvent> subEvents = clsSubEvent.GetList;
            gvSubEvent.DataSource = subEvents.FindAll(c => c.EventID == Convert.ToInt64(ddlEvent.SelectedItem.Value));
            gvSubEvent.DataBind();
            List<clsDocument> documents = clsDocument.GetList;
            rptdocument.DataSource = documents.FindAll(c => c.EventId == evn.ID);
            rptdocument.DataBind();
            showdt.Visible = true;
            if (lblauction.Text == "")
                lblauction.Text = "Nil";

            if (lbldescription.InnerText == "")
                lbldescription.InnerText = "Nil";

            if (lbldate.Text == "")
                lbldate.Text = "Not Available";

            if (lblstrttime.Text == "")
                lblstrttime.Text = "Not Available";

            if (lblbehalf.Text == "")
                lblbehalf.Text = "Nil";

            if (lblinspectiondate.Text == "")
                lblinspectiondate.Text = "Not Available";

            if (lbladdress.Text == "")
                lbladdress.Text = "Nil";
        }
        else
        {
            showdt.Visible = false;
        }
    }
   
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
}