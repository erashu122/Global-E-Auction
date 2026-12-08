using NLog;
using NLog.Fluent;
using System;
using System.Activities.Expressions;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CreateEvent : System.Web.UI.Page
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
            if (Session["CSRFToken"]==null)
            {
                Session["CSRFToken"] = Guid.NewGuid().ToString();
            }
            if (!IsPostBack)
            {
                ViewState["CSRFToken"] = Session["CSRFToken"].ToString();
                //ddlExtension.Visible = false;
                ddlDSStatus.Visible = false;
                lblid.Text = "0";
                txtDateEnd.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                txtDatestart.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                txtTimeEnd.Value = SystemDetails.IndiaNow.TimeOfDay.ToString();
                txtTimeStart.Value = SystemDetails.IndiaNow.TimeOfDay.ToString();
                txtResultEndDate.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                txtResultStartDate.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                txtResultEndTime.Value = SystemDetails.IndiaNow.TimeOfDay.ToString();
                txtResultStartTime.Value = SystemDetails.IndiaNow.TimeOfDay.ToString();
                txtMatInspEnd.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                txtMatInspStart.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                tab2.Style[HtmlTextWriterStyle.Display] = "none";
                fill_Companies();
                getcurrency();
                fill_Grid();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while initializing the page. Please try again later.");
        }
    }

    private void fill_Companies()
    {
        List<clsEvent> evts = clsEvent.GetList;
        if (chkDate.Checked)
            evts = evts.FindAll(c => (c.Start >= Convert.ToDateTime(txtFromDate.Text) && c.Start < Convert.ToDateTime(txtToDate.Text)) && ((c.End >= Convert.ToDateTime(txtFromDate.Text) && c.End < Convert.ToDateTime(txtToDate.Text))));
        List<string> strs = evts.Select(c => c.Onbehalf).Distinct().ToList();
        ddlCompany.DataSource = strs;
        ddlCompany.DataBind();
        ddlCompany.Items.Insert(0, new ListItem("Select"));
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtDescription.Text.Length > 500)
            {
                ClientScripts.Alert("Max Description Length is 500 character maximum.");
                return;
            }
            if (txtTnc.Text.Length > 500)
            {
                ClientScripts.Alert("Max Terms and conditions Length is 500 character maximum.");
                return;
            }

            DateTime now = DateTime.Now;

            // Combine date and time for comparison
            DateTime startDateTime = Convert.ToDateTime(txtDatestart.Value).Date
                                     + Convert.ToDateTime(txtTimeStart.Value).TimeOfDay;
            DateTime endDateTime = Convert.ToDateTime(txtDateEnd.Value).Date
                                   + Convert.ToDateTime(txtTimeEnd.Value).TimeOfDay;
            DateTime resultStartDateTime = Convert.ToDateTime(txtResultStartDate.Value).Date
                                           + Convert.ToDateTime(txtResultStartTime.Value).TimeOfDay;
            DateTime resultEndDateTime = Convert.ToDateTime(txtResultEndDate.Value).Date
                                           + Convert.ToDateTime(txtResultEndTime.Value).TimeOfDay;
            // Validate future datetime
            if (startDateTime <= now)
            {
                ClientScripts.Alert("Start date and time must be in the future.");
                return;
            }

            if (endDateTime <= now)
            {
                ClientScripts.Alert("End date and time must be in the future.");
                return;
            }

            if (resultStartDateTime <= now)
            {
                ClientScripts.Alert("Result start date and time must be in the future.");
                return;
            }

            if (resultEndDateTime <= now)
            {
                ClientScripts.Alert("Result end date and time must be in the future.");
                return;
            }

            //InspectionDate
            DateTime inspectionDate = Convert.ToDateTime(txtinpection.Value).Date;
            if (inspectionDate.Date < DateTime.Now.Date)
            {
                logger.Info(inspectionDate.Date);
                logger.Info(DateTime.Now.Date);
                ClientScripts.Alert("Inspection date must be a future date.");
                return;
            }

            // MaterialInspectionStartDate and MaterialInspectionEndDate
            DateTime matInspStartDate = DateTime.Now.Date;
            DateTime matInspEndDate = DateTime.Now.Date;

            

            
                SanitizeInput.SanitizeText_TextBox(txtDescription, txtTnc);
                SanitizeInput.SanitizeText_HtmlInputText(txtEventName, txtbehalf, txtaddress, txtTitle, txtFlag);
                Page.Validate();
                if (!Page.IsValid) { return; }
            if ((ddlEventType.SelectedItem.Value != "4") && (Convert.ToInt32(ddlExtension.SelectedItem.Value) == 0))
            {
                ClientScripts.Alert("Please Select Atleast One item from the dropdown");
                ddlExtension.Focus();
                
                return;
            }
            clsCertificate cc = clsCertificate.GetList.Where(x => x.UserId == Convert.ToInt32(AppDetails.GetActiveUser())).FirstOrDefault();
                clsEvent evnt = new clsEvent();
                evnt.ActiveUser = AppDetails.GetActiveUser();
                evnt.Details = SanitizeInput.SanitizeText(txtDescription.Text);
                evnt.AutoExtension = Convert.ToInt32(ddlAutoExtension.SelectedItem.Value);
                evnt.EndDate = Convert.ToDateTime(txtDateEnd.Value);
                evnt.EndTime = Convert.ToDateTime(txtTimeEnd.Value).TimeOfDay;
                evnt.AuctionName = SanitizeInput.SanitizeText(txtEventName.Value);
                evnt.EventType = (ddlEventType.SelectedItem.Value == "4") ? "Tenders" : ddlEventType.SelectedItem.Text;
                evnt.LotCount = Convert.ToInt32(txtLotNo.Text);
                evnt.Onbehalf = SanitizeInput.SanitizeText(txtbehalf.Value);
                evnt.InspectionDate = txtinpection.Value;
                evnt.Encrypted = Convert.ToInt16(chkEncrypt.Checked ? 1 : 0);
                evnt.Address = SanitizeInput.SanitizeText(txtaddress.Value);
                evnt.ShowStatus = chkStatus.Checked;
                evnt.Currency = dpdcurrency.SelectedItem.Text;
                evnt.StartDate = Convert.ToDateTime(txtDatestart.Value);
                evnt.StartTime = Convert.ToDateTime(txtTimeStart.Value).TimeOfDay;
                evnt.ResultDateStart = Convert.ToDateTime(txtResultStartDate.Value);
                evnt.ResultTimeStart = Convert.ToDateTime(txtResultStartTime.Value).TimeOfDay;
                evnt.ResultDateEnd = Convert.ToDateTime(txtResultEndDate.Value);
                evnt.ResultTimeEnd = Convert.ToDateTime(txtResultEndTime.Value).TimeOfDay;
                evnt.EventTitle = SanitizeInput.SanitizeText(txtTitle.Value);
                evnt.AuctionSubType = ddlSubType.SelectedItem.Text;
                evnt.MaterialInspectionEndDate = Convert.ToDateTime(txtMatInspEnd.Value);
                evnt.MaterialInspectionStartDate = Convert.ToDateTime(txtMatInspStart.Value);
                evnt.UserSystem = SystemDetails.GetUser_IP();
                evnt.ID = Convert.ToInt32(lblid.Text);
                evnt.FlagMsg = SanitizeInput.SanitizeText(txtFlag.Value);
                evnt.TnC = SanitizeInput.SanitizeText(txtTnc.Text);
                evnt.Unit = "";
                evnt.Quantity = "";
                evnt.Approval_Message = "";
                evnt.Is_Active = false;
                evnt.DocDownload = (short)(chkDownload.Checked ? 1 : 0);
                evnt.TimeExtension = Convert.ToInt32(ddlExtension.SelectedItem.Value);
                if (ddlEventType.SelectedItem.Value == "4")
                    evnt.TimeExtension = Convert.ToInt32(ddlDSStatus.SelectedItem.Value);
                if ((ddlEventType.SelectedItem.Value == "4") && (evnt.TimeExtension == 0))
                {
                    ClientScripts.Alert("Please Select Atleast One item from the dropdown");
                    ddlExtension.Focus();
                    if (ddlEventType.SelectedItem.Value == "4")
                        ddlDSStatus.Focus();

                    return;
                }
                List<clsSubEvent> Subevents = clsSubEvent.GetList.FindAll(c => c.EventID == evnt.ID);
                if (Subevents.Exists(x => (evnt.Start.CompareTo(x.Start) > 0) || (evnt.End.CompareTo(x.End) < 0)))
                {
                    ClientScripts.Alert("Time for subEvent cannot be exceed from the Event Time Ranges.Please Update subevent first.");
                    return;
                }

                if (!clsEvent.GetList.Exists(c => c.EventNo == evnt.EventNo && c.ID != evnt.ID))
                {
                    
                        if (btnSubmit.Text != "Modify")
                        {
                            logger.Info("Event created. name:"+ txtEventName.Value);
                            evnt.insert_Data();
                        }

                        else
                        {
                            logger.Info("Event modified. name:" + txtEventName.Value);
                    evnt.Is_Active = false;
                            evnt.update_Data();

                        }


                        ClientScripts.AlertandReload("Data Saved Successfully");
                   
                }
                else
                {
                    ClientScripts.Alert("This Event Name is Already Exists! Please Specify with Some other Name");
                    return;
                }
                chkEncrypt.Checked = false;
                txtDescription.Text = "";
                txtDateEnd.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                txtTimeEnd.Value = SystemDetails.IndiaNow.TimeOfDay.ToString();
                txtResultEndDate.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                txtResultStartDate.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                txtResultEndTime.Value = SystemDetails.IndiaNow.TimeOfDay.ToString();
                txtResultStartTime.Value = SystemDetails.IndiaNow.TimeOfDay.ToString();
                txtEventName.Value = "";
                ddlEventType.SelectedIndex = 0;
                ddlSubType.Enabled = true;
                ddlSubType.SelectedIndex = 0;
                txtLotNo.Text = "";
                txtbehalf.Value = "";
                txtFlag.Value = "";
                txtMatInspEnd.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                txtMatInspStart.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                txtTitle.Value = "";
                txtTnc.Text = "";
                chkDownload.Checked = false;
                txtinpection.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                txtaddress.Value = "";
                txtDatestart.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMMM-yyyy");
                txtTimeStart.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                lblid.Text = "0";
                ddlExtension.SelectedIndex = 0;
                ddlDSStatus.SelectedIndex = 0;
                fill_Grid();
            
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("Unable to submit");
        }
    }

    protected void gvDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Page")
                return;
            string selectedind = gvDetails.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text;

            clsEvent evnt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt32(selectedind));



            if (e.CommandName == "Remove")
            {
                lblid.Text = selectedind;
                evnt.delete_Data();

                List<clsDocument> doc = clsDocument.GetList.FindAll(c => c.EventId == evnt.ID);
                foreach (clsDocument dc in doc)
                {
                    System.IO.File.Delete(Server.MapPath(dc.Link));
                    dc.delete_Data();
                }
                tab2.Style[HtmlTextWriterStyle.Display] = "block";
                tab1.Style[HtmlTextWriterStyle.Display] = "none";
                ClientScripts.Alert("Data Deleted Successfully");
                fill_Grid();
            }
            else if (e.CommandName == "Select")
            {
                if (evnt.End.CompareTo(DateTime.Now) < 0)
                {

                    tab2.Style[HtmlTextWriterStyle.Display] = "block";
                    tab1.Style[HtmlTextWriterStyle.Display] = "none";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not edit Expired event');", true);

                }
                else if (evnt.Start.CompareTo(DateTime.Now) < 0)
                {
                    tab2.Style[HtmlTextWriterStyle.Display] = "block";
                    tab1.Style[HtmlTextWriterStyle.Display] = "none";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not edit Live event');", true);


                }
                else
                {
                    lblid.Text = selectedind;
                    Session["EventID"] = lblid.Text;
                    Response.Redirect("CreateSubEvent.aspx", false);
                }
            }
            else if (e.CommandName == "Modify")
            {
                if (evnt.End.CompareTo(DateTime.Now) < 0)
                {

                    tab2.Style[HtmlTextWriterStyle.Display] = "block";
                    tab1.Style[HtmlTextWriterStyle.Display] = "none";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not edit Expired event');", true);

                }
                else if (evnt.Start.CompareTo(DateTime.Now) < 0)
                {
                    tab2.Style[HtmlTextWriterStyle.Display] = "block";
                    tab1.Style[HtmlTextWriterStyle.Display] = "none";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not edit Live event');", true);


                }
                else
                {
                    lblid.Text = selectedind;
                    chkEncrypt.Checked = (evnt.Encrypted == 1);
                    txtDescription.Text = evnt.Details;
                    txtDateEnd.Value = evnt.EndDate.Value.ToString("dd-MMM-yyyy");
                    txtTimeEnd.Value = evnt.EndTime.ToString();
                    txtEventName.Value = evnt.AuctionName;
                    ddlEventType.SelectedIndex = ddlEventType.Items.IndexOf(ddlEventType.Items.FindByText(evnt.EventType));
                    ddlEventType_SelectedIndexChanged(sender, e);
                    chkDownload.Checked = (evnt.DocDownload == 1);
                    ddlExtension.SelectedValue = evnt.TimeExtension.ToString();
                    ddlDSStatus.Style[HtmlTextWriterStyle.Display] = "none";
                    if (ddlEventType.SelectedItem.Value == "4")
                    {
                        ddlDSStatus.SelectedIndex = ddlDSStatus.Items.IndexOf(ddlDSStatus.Items.FindByValue(evnt.TimeExtension.ToString()));
                        ddlDSStatus.Style[HtmlTextWriterStyle.Display] = "block";
                    }
                    ddlSubType.SelectedIndex = ddlSubType.Items.IndexOf(ddlSubType.Items.FindByText(evnt.AuctionSubType));
                    txtTitle.Value = evnt.EventTitle;
                    txtMatInspEnd.Value = evnt.MaterialInspectionEndDate.Value.ToString("dd-MMM-yyyy");
                    txtMatInspStart.Value = evnt.MaterialInspectionStartDate.Value.ToString("dd-MMM-yyyy");
                    ddlAutoExtension.SelectedIndex = ddlAutoExtension.Items.IndexOf(ddlAutoExtension.Items.FindByValue(evnt.AutoExtension.ToString()));
                    txtLotNo.Text = evnt.LotCount.ToString();
                    txtbehalf.Value = evnt.Onbehalf;
                    txtinpection.Value = evnt.InspectionDate;
                    txtaddress.Value = evnt.Address;
                    txtTnc.Text = evnt.TnC;
                    txtDatestart.Value = evnt.StartDate.Value.ToString("dd-MMM-yyyy");
                    txtTimeStart.Value = evnt.StartTime.ToString();
                    txtResultEndDate.Value = evnt.ResultDateEnd.Value.Date.ToString("dd-MMM-yyyy");
                    txtResultStartDate.Value = evnt.ResultDateStart.Value.Date.ToString("dd-MMM-yyyy");
                    txtResultEndTime.Value = evnt.ResultTimeEnd.ToString();
                    txtResultStartTime.Value = evnt.ResultTimeStart.ToString();
                    txtFlag.Value = evnt.FlagMsg;

                    btnSubmit.Text = "Modify";
                    tab2.Style[HtmlTextWriterStyle.Display] = "none";
                    tab1.Style[HtmlTextWriterStyle.Display] = "block";
                }
            }

            if (e.CommandName == "Document")
            {
                if (evnt.End.CompareTo(DateTime.Now) < 0)
                {

                    tab2.Style[HtmlTextWriterStyle.Display] = "block";
                    tab1.Style[HtmlTextWriterStyle.Display] = "none";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not edit Expired event');", true);

                }
                else if (evnt.Start.CompareTo(DateTime.Now) < 0)
                {
                    tab2.Style[HtmlTextWriterStyle.Display] = "block";
                    tab1.Style[HtmlTextWriterStyle.Display] = "none";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not edit Live event');", true);


                }
                else
                {
                    Response.Redirect("Document.aspx?id=" + clsCrypto.Encrypt(selectedind));
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("An unexpected error occurred while processing your request.");
        }
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        txtDescription.Text = "";
        txtDateEnd.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
        txtDatestart.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
        txtTimeEnd.Value = SystemDetails.IndiaNow.TimeOfDay.ToString();
        txtTimeStart.Value = SystemDetails.IndiaNow.TimeOfDay.ToString();
        txtEventName.Value = "";
        ddlEventType.SelectedIndex = 0;
        txtLotNo.Text = "";
        txtbehalf.Value = "";
        txtinpection.Value = "";
        txtaddress.Value = "";
        btnSubmit.Text = "Submit";
        lblid.Text = "0";
    }

    protected void gvDetails_PageIndexChanged(object sender, EventArgs e)
    {
        try
        {
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("An unexpected error occurred while processing your request.");
        }
    }

    private void fill_Grid()
    {
        List<clsEvent> evnt = clsEvent.GetList;
        string txt = txtSearch.Text.Trim();
        if (chkDate.Checked)
            evnt = evnt.FindAll(c => (c.Start >= Convert.ToDateTime(txtFromDate.Text) && c.Start < Convert.ToDateTime(txtToDate.Text)) && ((c.End >= Convert.ToDateTime(txtFromDate.Text) && c.End < Convert.ToDateTime(txtToDate.Text))));
        if (ddlCompany.SelectedIndex != 0)
            evnt = evnt.FindAll(c => c.Onbehalf == ddlCompany.SelectedItem.Text);
        if (txt != "")
            evnt = evnt.FindAll(c => c.AuctionName.ToLower().Contains(txt.ToLower()) || c.EventType.ToLower().Contains(txt.ToLower()) || c.Onbehalf.ToLower().Contains(txt.ToLower()) || c.Details.ToLower().Contains(txt.ToLower()));
        
        gvDetails.DataSource = evnt.OrderByDescending(c => c.ID).ToList();
        gvDetails.DataBind();
    }
    protected void gvDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvDetails.PageIndex = e.NewPageIndex;
            fill_Grid();
            tab2.Style[HtmlTextWriterStyle.Display] = "block";
            tab1.Style[HtmlTextWriterStyle.Display] = "none";
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("An unexpected error occurred while processing your request.");
        }
    }
    protected void ddlEventType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //ddlExtension.Visible = false;

            if (ddlSubType.Items.Count == 4)
                ddlSubType.Items.RemoveAt(3);
            ddlSubType.Enabled = true;
            ddlDSStatus.Visible = false;
            if (ddlEventType.SelectedItem.Value == "4")
            {
                ddlDSStatus.Visible = true;
                ddlSubType.Enabled = false;
            }
            else if (ddlEventType.SelectedItem.Text == "Reverse Auction")
            {
                ddlSubType.Items.Add("Transportation Auction");
            }
            else if (ddlEventType.SelectedItem.Text != "Multicurrency Auction")
            {
                dpdcurrency.Items.FindByText("Rs").Selected = true;
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("An unexpected error occurred while processing your request.");
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            if (chkDate.Checked)
            {
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    if (Convert.ToDateTime(txtFromDate.Text) <= Convert.ToDateTime(txtToDate.Text))
                    {
                        fill_Grid();
                    }

                    else
                    {
                        txtToDate.Text = string.Empty;
                        ClientScripts.Alert("Start date should be greater thn or equal to end date");

                    }
                }
                else
                {
                    txtToDate.Text = string.Empty;
                    ClientScripts.Alert("From and to date should be mandatory");

                }
            }
            else
            {
                fill_Grid();
            }


            tab1.Style[HtmlTextWriterStyle.Display] = "none";
            tab2.Style[HtmlTextWriterStyle.Display] = "block";
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("An unexpected error occurred while processing your request.");
        }
    }

    protected void txtFromDate_TextChanged(object sender, EventArgs e)
    {
        fill_Companies();


    }
    protected void getcurrency()
    {
        List<Currency_amount> mem = Currency_amount.GetList;
        dpdcurrency.DataSource = mem;
        dpdcurrency.DataTextField = "CURRENCY_NAME";
        dpdcurrency.DataValueField = "ID";

        dpdcurrency.DataBind();
        dpdcurrency.Items.FindByText("Rs").Selected = true;

    }
}