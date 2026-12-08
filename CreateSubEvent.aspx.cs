using NLog;
using Spire.Doc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TechUtilities;


public partial class CreateSubEvent : System.Web.UI.Page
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
            if (Session["CSRFToken"] == null)
            {
                Session["CSRFToken"] = Guid.NewGuid().ToString();
            }
            if (!IsPostBack)
            {
                ViewState["CSRFToken"] = Session["CSRFToken"].ToString();
                txtDateEnd.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                txtDatestart.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                txtTimeEnd.Value = SystemDetails.IndiaNow.TimeOfDay.ToString();
                txtTimeStart.Value = SystemDetails.IndiaNow.TimeOfDay.ToString();
                ddlEvent.DataSource = clsEvent.GetList.FindAll(c => c.End.Date >= DateTime.Now.Date).OrderByDescending(c => c.ID).ToList();
                ddlEvent.DataTextField = "EventName";
                ddlEvent.DataValueField = "ID";
                ddlEvent.DataBind();
                ddlEvent.Items.Insert(0, (new ListItem("Select", "0")));
                if (Session["EventId"] != null)
                {
                    ddlEvent.SelectedIndex = ddlEvent.Items.IndexOf(ddlEvent.Items.FindByValue(Session["EventId"].ToString()));
                    Session["EventId"] = null;
                    ddlEvent_SelectedIndexChanged(sender, e);
                }
                lblid.Text = "0";

            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading page. Please try again later.");
        }
    }
    protected void gvDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName != "Page")
            {
                lblid.Text = gvDetails.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text;

                clsSubEvent seven = clsSubEvent.GetList.Find(c => c.ID == Convert.ToInt64(lblid.Text));

                if (e.CommandName == "Select")
                {
                    clsEvent evnt = clsEvent.GetList.Find(c => c.ID == seven.EventID);
                    if (evnt.End.CompareTo(DateTime.Now) < 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not edit Expired event');", true);

                    }
                    else if (evnt.Start.CompareTo(DateTime.Now) < 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not edit Live event');", true);


                    }
                    else
                    {
                        txtIncrement.Value = seven.Increment.ToString();
                        if (seven.SubEventType == "Reverse Auction" || seven.SubEventType == "Dutch Auction")
                            txtIncrement.Value = (seven.Increment * -1).ToString();
                        txtDetails.Value = seven.Details;
                        txtDateEnd.Value = seven.EndDate.Value.ToString("dd-MMM-yyyy");
                        txtTimeEnd.Value = seven.EndTime.ToString();
                        txtDatestart.Value = seven.StartDate.Value.ToString("dd-MMM-yyyy");
                        txtTimeStart.Value = seven.StartTime.ToString();
                        ddlEvent.SelectedIndex = ddlEvent.Items.IndexOf(ddlEvent.Items.FindByValue(seven.EventID.ToString()));
                        img.ImageUrl = seven.ImagePath;
                        txtSubRule.Value = seven.Rule;
                        txtlocation.Value = seven.Location;
                        txtSerial.Value = seven.SerialNo.ToString();
                        txtDescription.Value = seven.Specifications;
                        txtStartVal.Value = seven.StartValue.ToString();
                        txtSubEvent.Value = seven.SubLotName;
                        txtSubType.Value = seven.SubEventType;
                        txtQty.Text = seven.Quantity;
                        txtUnit.Value = seven.Unit;
                        btnSubmit.Visible = false;
                        Button3.Visible = true;
                        txteventnn.Value = seven.SubEventNo;

                    }
                }
                else
                {
                    seven.delete_Data();
                    ClientScripts.Alert("Data Deleted Successfully");
                    ddlEvent_SelectedIndexChanged(sender, (new EventArgs()));
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void gvDetails_RowEditing(object sender, GridViewEditEventArgs e)
    {

    }
    protected void gvDetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

    }
    protected void ddlEvent_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            clsEvent even = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlEvent.SelectedItem.Value));
            if (even == null)
                return;
            if (even.End.CompareTo(DateTime.Now) < 0)
            {
                ddlEvent.SelectedIndex = 0;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not add subevent in  Expired event');", true);

            }
            else if (even.Start.CompareTo(DateTime.Now) < 0)
            {
                ddlEvent.SelectedIndex = 0;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not add subevent in Live event');", true);


            }

            else
            {
                lblLotNo.Text = even.LotCount.ToString();
                lblEndTime.Text = even.End.ToString();
                lblEventType.Text = even.EventType;
                lblSubEventName.Text = "Item: ";
                lblIncreDecre.Text = "Increment: ";
                selectdecrement.Visible = false;
                selectdecrementtime.Visible = false;
                selectfixedval.Visible = false;
                lblQty.Text = "Quantity: ";
                if (even.EventType == "Reverse Auction")
                {
                    if (even.AuctionSubType == "Transportation Auction")
                    {
                        lblSubEventName.Text = "Destination: ";
                        lblQty.Text = "Types of Truck: ";
                    }
                    lblIncreDecre.Text = "Decrement: ";
                }
                else if (even.EventType == "Dutch Auction")
                {
                    selectdecrement.Visible = true;
                    selectdecrementtime.Visible = true;
                    selectfixedval.Visible = true;
                    lblIncreDecre.Text = "Decrement: ";
                    Label1.Text = "Decrement Time :";
                }
                else if (even.EventType == "Japanese Auction")
                {
                    Label1.Text = "Increment Time :";
                    selectdecrementtime.Visible = true;

                }
                List<clsSubEvent> sevens = clsSubEvent.GetList.FindAll(c => c.EventID == Convert.ToInt64(ddlEvent.SelectedItem.Value)).OrderBy(c => c.SerialNo).ToList();
                txtDatestart.Value = even.StartDate.Value.ToString("dd-MMM-yyyy");
                txtTimeStart.Value = even.StartTime.ToString();
                txtDateEnd.Value = even.EndDate.Value.ToString("dd-MMM-yyyy");
                txtTimeEnd.Value = even.EndTime.ToString();
                if (sevens.Count() == 0)
                {
                    txtSubType.Value = even.EventType;
                    txtSerial.Value = "1";
                    txtDatestart.Disabled = false;
                    txtTimeStart.Disabled = false;


                }
                else
                {
                    txtSerial.Value = (sevens[sevens.Count() - 1].SerialNo + 1).ToString();


                    txtSubType.Value = sevens[sevens.Count() - 1].SubEventType;
                }
                fill_Grid();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    private void fill_Grid()
    {
        List<clsSubEvent> sevens = clsSubEvent.GetList.OrderBy(c => c.SerialNo).ToList().FindAll(c => c.EventID == Convert.ToInt64(ddlEvent.SelectedItem.Value));
        gvDetails.DataSource = sevens;
        gvDetails.DataBind();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            Button clickedButton = sender as Button;


            string path = "";
            if (flImage.HasFile)
            {
                path = "upload/";
                path += Guid.NewGuid().GetHashCode().ToString().Replace("-", "");
                string ext = System.IO.Path.GetExtension(flImage.FileName);
                int fileSize = flImage.PostedFile.ContentLength;
                int maxFileSize = 2 * 1024 * 1024;
                if (ext.ToLower() != ".png" && ext.ToLower() != ".jpg" && ext.ToLower() != ".jpeg")
                {
                    ClientScripts.Alert("Only png or jpg files are supported.");
                    return;
                }
                if (fileSize > maxFileSize)
                {
                    ClientScripts.Alert("Only 2 MB or smaller files are supported.");
                    return;
                }
                path += ext;
                flImage.SaveAs(Server.MapPath(path));
                img.ImageUrl = path;
            }

            if (txtSubType.Value == "Reverse Auction" || txtSubType.Value == "Dutch Auction")
            {
                double startval = 0, minIncre = 0;
                if (double.TryParse(txtStartVal.Value, out startval) && double.TryParse(txtIncrement.Value, out minIncre))
                {
                    if (startval < minIncre && startval != 0)
                    {
                        ClientScripts.Alert("Start Value can not be Smaller than Minimum Increment/ Decrement In case of Reverse Auction");
                        return;
                    }
                }
                else
                {
                    ClientScripts.Alert("Please Enter Valid Numeric Value in Start Value and Minimum Increment");
                    return;
                }

            }
            List<clsEvent> events = clsEvent.GetList.FindAll(c => c.ID == Convert.ToInt64(ddlEvent.SelectedItem.Value));
            var ddactive = events[0].Is_Active;
            events[0].Is_Active = false;
            events[0].Approved_By = "";
            events[0].Approval_Message = "";

            SanitizeInput.SanitizeText_HtmlInputText(txtlocation, txtUnit, txtSubRule, txtSubEvent, txtSubType, txtDetails);
            SanitizeInput.SanitizeText_HtmlTextArea(txtDescription);
            //SanitizeInput.SanitizeNumber_TextBox(txtQty);
            double qtyval = 0;
            if (!double.TryParse(txtQty.Text, out qtyval) || qtyval <= 0)
            {
                ClientScripts.Alert("Please Enter Valid Numeric Value in Quantity");
                return;
            }
           
            Page.Validate();
            if (!Page.IsValid) { return; }

            clsSubEvent sevent = new clsSubEvent();
            sevent.Location = txtlocation.Value;
            sevent.ActiveUser = AppDetails.GetActiveUser();
            sevent.EndDate = Convert.ToDateTime(txtDateEnd.Value);
            sevent.EndTime = Convert.ToDateTime(txtTimeEnd.Value).TimeOfDay;
            sevent.StartDate = Convert.ToDateTime(txtDatestart.Value);
            sevent.StartTime = Convert.ToDateTime(txtTimeStart.Value).TimeOfDay;
            sevent.Unit = txtUnit.Value;
            sevent.Quantity = txtQty.Text;
            sevent.EventID = Convert.ToInt64(ddlEvent.SelectedItem.Value);
            sevent.ImagePath = img.ImageUrl;
            sevent.Increment = Convert.ToDouble(txtIncrement.Value);
            sevent.Rule = txtSubRule.Value;
            sevent.SerialNo = Convert.ToInt32(txtSerial.Value);
            sevent.Specifications = txtDescription.Value;
            sevent.StartValue = Convert.ToDouble(txtStartVal.Value);
            sevent.SubLotName = txtSubEvent.Value;
            sevent.SubEventType = txtSubType.Value;
            sevent.UserSystem = SystemDetails.GetUser_IP();
            sevent.ID = Convert.ToInt64(lblid.Text);
            sevent.Details = txtDetails.Value;
            sevent.SubEventNo = txteventnn.Value;
            if (txtSubType.Value == "Dutch Auction")
            {
                sevent.is_continue = (selecttype.SelectedItem.Value == "0") ? false : true;
                if (selecttype.SelectedItem.Value == "0")
                {
                    sevent.expected_amount = Convert.ToInt64(txtfixed.Text);
                }

                sevent.decrement_time = Convert.ToInt64(txtdecrtime.Text);
            }
            if (txtSubType.Value == "Japanese Auction")
            {
                sevent.decrement_time = Convert.ToInt64(txtdecrtime.Text);

            }

            if ((sevent.Start.CompareTo(events[0].Start) < 0) || (sevent.End.CompareTo(events[0].End) > 0))
            {
                ClientScripts.Alert("Time for subEvent cannot be exceed from the Event Time Ranges.");
                return;
            }
            if (sevent.Start.CompareTo(sevent.End) > 0)
            {
                ClientScripts.Alert("Start Time cann not be greater than end time");
                return;
            }
            if (sevent.End.CompareTo(sevent.Start) < 0)
            {
                ClientScripts.Alert("Start Date is Greater Than End Date");
                return;
            }
            if (!string.IsNullOrEmpty(txtusermail.Value))
            {
                var data = clsRegister.GetList.Find(x => x.EmailId == txtusermail.Value);
                if (data == null)
                {
                    ClientScripts.Alert("L1 user not found");
                    return;
                }
            }
            List<clsSubEvent> subEvents = clsSubEvent.GetList;
            List<clsSubEvent> sevens = subEvents.FindAll(c => c.EventID == Convert.ToInt64(ddlEvent.SelectedItem.Value)).OrderBy(c => c.SerialNo).ToList();

            if (!subEvents.Exists(c => c.EventID == sevent.EventID && c.SubLotName == sevent.SubLotName && c.SubEventNo == sevent.SubEventNo && c.SubEventType == sevent.SubEventType && c.ID != sevent.ID))
            {
                if (!subEvents.Exists(c => c.EventID == sevent.EventID && c.SerialNo == sevent.SerialNo && c.SubEventType == sevent.SubEventType && c.ID != sevent.ID))
                {
                    if (clickedButton.ID != "Button2" && clickedButton.ID != "Button3")
                    {
                        if (sevens.Count() >= Convert.ToInt32(lblLotNo.Text))
                        {
                            ClientScripts.Alert("Number of Lots are exceeding limits. Please Increase the Lot Count in Event.");
                            return;
                        }
                        logger.Info("SubEvent created. name:" + txtSubEvent.Value);
                        logger.Info("SubEvent start date :" + txtDatestart.Value + "  and start time:" + txtTimeStart.Value);
                        sevent.insert_Data();
                        events[0].Approve_Data();
                        if (!string.IsNullOrEmpty(txtusermail.Value))
                        {
                            var data = clsRegister.GetList.Find(x => x.EmailId == txtusermail.Value);
                            insertbid(Convert.ToInt32(sevent.EventID), Convert.ToInt32(sevent.ID), Convert.ToDouble(sevent.StartValue), Convert.ToInt32(data.UserID));
                        }

                    }
                    else
                    {
                        // StringAndInt valid = DscImplementation.VerifyDSC(HiddenField2.Value);
                        // if (valid.MyInt > 2)
                        // {
                        //clsCertificate cc = clsCertificate.GetList.Where(x => x.UserId == Convert.ToInt32(AppDetails.GetActiveUser())).FirstOrDefault();
                        //if (cc != null && valid.MyString == cc.Alias && valid.certificate == cc.CertificatePath)
                        //{
                        logger.Info("SubEvent modified. name:" + txtSubEvent.Value);
                        logger.Info("SubEvent start date :" + txtDatestart.Value + "  and start time:" + txtTimeStart.Value);
                        if (!string.IsNullOrEmpty(txtusermail.Value))
                        {
                            var data = clsRegister.GetList.Find(x => x.EmailId == txtusermail.Value);
                            var biddata = clsBid.GetList.Find(x => x.EventID == sevent.EventID && x.SubEventID == sevent.ID);
                            if (biddata == null)
                            {
                                insertbid(Convert.ToInt32(sevent.EventID), Convert.ToInt32(sevent.ID), Convert.ToDouble(sevent.StartValue), Convert.ToInt32(data.UserID));
                            }
                            else
                            {
                                biddata.Amount = clsCrypto.Encrypt(sevent.StartValue.ToString());
                                biddata.UserId = data.UserID;
                                biddata.update_Data();
                            }
                        }
                        sevent.update_Data();
                        //}

                        //else
                        //{
                        //    ClientScripts.Alert("DSC not matched");
                        //    return;
                        //}
                        //}

                        //else
                        //{
                        //    string message = (valid.MyInt > 1) ? "DSC Invalid" : (valid.MyInt > 0 ? "Please try Again" : "No certificate Found");
                        //    ClientScripts.Alert(message);
                        //    return;
                        //}
                    }

                    events[0].Approve_Data();
                    ClientScripts.Alert("Data Saved Successfully");

                }
                else
                {
                    ClientScripts.Alert("This Serial is Already Allot to a Sub Event.");
                    return;
                }
            }
            else
            {
                ClientScripts.Alert("Data Already Exists!");
                return;
            }

            fill_Grid();
            Button1_Click(sender, e);
            ddlEvent_SelectedIndexChanged(sender, e);
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while submitting data. Please try again later.");
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            img.ImageUrl = "";
            txtIncrement.Value = "";
            txtSubRule.Value = "";
            txtSerial.Value = "";
            txtDescription.Value = "";
            txtStartVal.Value = "";
            txtSubEvent.Value = "";
            txtSubType.Value = "";
            txtDetails.Value = "";
            txtDatestart.Value = txtDateEnd.Value;
            txtTimeStart.Value = txtTimeEnd.Value;
            txtTimeEnd.Value = SystemDetails.IndiaNow.TimeOfDay.ToString();
            txtDateEnd.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
            btnSubmit.Visible = true;
            Button3.Visible = false;
            lblid.Text = "0";
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while reset data. Please try again later.");
        }
    }
    protected void gvDetails_PageIndexChanged(object sender, EventArgs e)
    {
        try
        {
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding data. Please try again later.");
        }
    }
    protected void gvDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvDetails.PageIndex = e.NewPageIndex;
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding data. Please try again later.");
        }
    }

    protected void selecttype_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (selecttype.SelectedItem.Value == "1")
        {
            selectfixedval.Visible = false;
        }
        else
        {
            selectfixedval.Visible = true;
        }
    }

    protected void insertbid(int eventid, int subeventid, double amt, int userid)
    {

        new BidInsert(eventid, subeventid, amt, userid, "B", SystemDetails.GetUser_IP(), 0).Insert();
    }
}