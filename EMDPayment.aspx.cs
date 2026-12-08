using Irony;
using Juspay;
using NLog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class EMDPayment : System.Web.UI.Page
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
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
                
                
                Bindevent();
                
                
            }
            
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while initializing the page. Please try again later.");
        }
    }
    protected List<clsEvent> GetUserEvents(List<clsEvent> Events)
    {
        long user = Convert.ToInt64(AppDetails.GetActiveUser());
        List<clsEvent> even = new List<clsEvent>();
        var evtIDs = clsEventPermission.GetEventIdsForUser(user);
        Events = Events.FindAll(c => evtIDs.Contains(c.ID));
        return Events;
    }
    protected List<clsSubEvent> GetUsersubEvents(List<clsSubEvent> SubEvents)
    {
        long user = Convert.ToInt64(AppDetails.GetActiveUser());
        List<clsSubEvent> even = new List<clsSubEvent>();
        List<decimal> evtIDs = clsEventPermission.GetList.FindAll(a => a.UserID == user).Select(a => a.SubEventID.Value).ToList();
        SubEvents = SubEvents.FindAll(c => evtIDs.Contains(c.ID));
        return SubEvents;
    }
    public void Bindevent()
    {
        try
        {
            List<clsEvent> events = clsEvent.GetList;
            
            events.Remove(events.Find(a => a.ID == 0));
            ddlEvent.DataSource = events.FindAll(c => c.Start > DateTime.Now).OrderByDescending(c => c.ID);
            ddlEvent.DataTextField = "EventName";
            ddlEvent.DataValueField = "ID";
            ddlEvent.DataBind();
            ddlEvent.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
            dpdevent.DataSource = events.FindAll(c => c.Start > DateTime.Now).OrderByDescending(c => c.ID);
            dpdevent.DataTextField = "EventName";
            dpdevent.DataValueField = "ID";
            dpdevent.DataBind();
            dpdevent.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading events. Please try again later.");
        }
    }

    public void BindSubevent()
    {
        try
        {
            List<clsSubEvent> subevents = clsSubEvent.GetList.FindAll(x=>x.EventID==Convert.ToInt64(ddlEvent.SelectedValue));
            //subevents = GetUsersubEvents(subevents);
            ddlsubevent.DataSource = subevents.OrderByDescending(c => c.ID);
            ddlsubevent.DataTextField = "SubEventName";
            ddlsubevent.DataValueField = "ID";
            ddlsubevent.DataBind();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading events. Please try again later.");
        }
    }

    private void fill_Grid()
    {
        try
        {
            string user = AppDetails.GetActiveUser();
            List<clsGatewayPayment> emds = clsGatewayPayment.GetList.FindAll(c => c.UserId == Convert.ToInt32(user));
            if (ddlEvent.SelectedItem!=null&&ddlEvent.SelectedItem.Value != "0")
                emds = emds.FindAll(x=>x.EventId==Convert.ToInt32(ddlEvent.SelectedItem.Value));
            if (ddlsubevent.SelectedItem!=null&&ddlsubevent.SelectedItem.Value != "0")
            {
                List<string> selectedIds = ddlsubevent.Items
        .Cast<ListItem>()
        .Where(x => x.Selected)
        .Select(x => x.Value)
        .ToList();
                emds = emds.FindAll(x => !string.IsNullOrEmpty(x.SubEventId) &&
    x.SubEventId.Split(',')
        .Select(id => id.Trim())
        .Any(id => selectedIds.Contains(id)));
            }
            var subevents = clsSubEvent.GetsubeventById(Convert.ToInt32(ddlEvent.SelectedItem.Value));
            var data = emds.Select(x => new
            {
                x.Id,x.EventName,x.OrderId,x.GatewayTransactionId,x.Amount,x.CreatedOn,x.PaymentStatus,
                SubEventName= string.Join(", ",subevents.Where(y => x.SubEventId.Contains(y.ID.ToString())).Select(y => y.SubEventName))
        });
                
            gvDetails.DataSource = data.ToList();
            gvDetails.DataBind();
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("");
        }
    }
  

    protected void gvDetails_PageIndexChanged(object sender, EventArgs e)
    {
        hfActiveTab.Value = "#singleTab";
        fill_Grid();
    }

    

    protected void gvDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        hfActiveTab.Value = "#singleTab";
        try
        {
            fill_Grid();
            gvDetails.PageIndex = e.NewPageIndex;
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("An error occurred while processing your request. Please try again later.");
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        hfActiveTab.Value = "#singleTab";
        try
        {  if (string.IsNullOrWhiteSpace(txtDepositedAmt.Value))
            {
                ClientScripts.Alert("Please input amount");
                return;
            }
            decimal amount = Convert.ToDecimal(txtDepositedAmt.Value);
            clsEvent evt=clsEvent.GeteventsbyId(Convert.ToInt64(ddlEvent.SelectedValue));
            clsRegister clsregister = clsRegister.GetList.Find(x => x.UserID == Convert.ToInt32(AppDetails.GetActiveUser()));
            ServicePointManager.SecurityProtocol =
                        SecurityProtocolType.Tls12;          

            
           
            string keyId = ConfigurationManager.AppSettings["RazorpayKeyId"];
            string secret = ConfigurationManager.AppSettings["RazorpayKeySecret"];
            if (string.IsNullOrWhiteSpace(keyId) ||
                string.IsNullOrWhiteSpace(secret))
            {
                ClientScripts.Alert("Gateway settings missing.");
                return;
            }
            string RecieptId = "GEAP_" + Guid.NewGuid().ToString("N").Substring(0, 12);            
             string auth = Convert.ToBase64String(Encoding.ASCII.GetBytes(keyId + ":" + secret));
            List<string> selectedIds = ddlsubevent.Items
        .Cast<ListItem>()
        .Where(x => x.Selected)
        .Select(x => x.Text)
        .ToList();
            List<int> Ids = ddlsubevent.Items
        .Cast<ListItem>()
        .Where(x => x.Selected)
        .Select(x => Convert.ToInt32(x.Value))
        .ToList();
            
            List<clsEventTaxesAndEmd> emd = clsEventTaxesAndEmd.GetList.FindAll(x => x.EventId == Convert.ToInt64(ddlEvent.SelectedValue) && Ids.Contains(x.SubEventId) && x.Status);
            if (emd != null)
            {
                amount = 0;
                foreach (var d in emd)
                {
                    amount += d.EmdAmount;
                }
                
            }
            string ids = string.Join(",", selectedIds);
            string customerEmail = clsregister != null ? clsregister.EmailId : "";
            string customerMobile = clsregister != null ? clsregister.CellNumber : "";
            string customerName = clsregister != null ? clsregister.OrganisationName : "";
            var orderData = new
                {
                    amount = amount*100,
                    currency = "INR",
                    receipt = RecieptId,
                   notes = new
                   {
                       emd_for_company=evt!=null?evt.Onbehalf:"",
                       firm_name= customerName,
                       registered_email = customerEmail,
                       registered_mobile = customerMobile,
                       EventDetail = ddlEvent.SelectedItem.Text,
                       SubEventDetails = ids
                   }
               };

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(
        "https://api.razorpay.com/v1/orders");

                request.Method = "POST";
                request.ContentType = "application/json";
                request.Headers.Add("Authorization", "Basic " + auth);

                byte[] data = Encoding.UTF8.GetBytes(new JavaScriptSerializer().Serialize(orderData));

                using (Stream stream = request.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                string responseText = "";

                using (HttpWebResponse response =
                    (HttpWebResponse)request.GetResponse())
                using (StreamReader reader =
                    new StreamReader(response.GetResponseStream()))
                {
                    responseText = reader.ReadToEnd();
                }

                var result = new JavaScriptSerializer()
                    .Deserialize<System.Collections.Generic.Dictionary<string, object>>(
                        responseText);

                string orderId = Convert.ToString(result["id"]);

                // Save orderId and amount in database first.

                hfOrderId.Value = orderId;
                hfAmount.Value = (amount*100).ToString();
            storetransaction(orderId, amount.ToString("0.00", CultureInfo.InvariantCulture), "Pending");
            string email = System.Web.HttpUtility.JavaScriptStringEncode(customerEmail);
            string mobile = System.Web.HttpUtility.JavaScriptStringEncode(customerMobile);
            string name = System.Web.HttpUtility.JavaScriptStringEncode(customerName);
            string script = string.Format(@"
    var customerEmail = '{0}';
    var customerMobile = '{1}';
    var customerName = '{2}';
", email, mobile, name);
            ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "razorpay",
                    script+"openRazorpay();",
                    true
                );

               
        }
        catch (WebException ex)
        {
            string errorBody = "";

            if (ex.Response != null)
            {
                using (var reader = new StreamReader(
                    ex.Response.GetResponseStream()))
                {
                    errorBody = reader.ReadToEnd();
                }
            }

            // Server-side log karein; API key kabhi log na karein.
            logger.Error(
                "HDFC gateway error: " + errorBody);
            ClientScripts.Alert(
                            "Payment session not generated");
        }
        catch (Exception ex)
        {
            logger.Error(
                "Payment error: " + ex);

            ClientScripts.Alert(
                "Payment failure pls try again");
        }
    }

    protected void ddlEvent_SelectedIndexChanged(object sender, EventArgs e)
    {
        hfActiveTab.Value = "#singleTab";
        try
        {
            BindSubevent();
            var data = clsEvent.GeteventsbyId(Convert.ToInt64(ddlEvent.SelectedValue));
            if (data != null)
            {
                company.InnerText = data.Onbehalf;
            }
            else
            {
                company.InnerText = "";
            }
            //fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("An error occurred while processing your request. Please try again later.");
        }
    }

    protected void ddlsubevent_SelectedIndexChanged(object sender, EventArgs e)
    {
        hfActiveTab.Value = "#singleTab";
        List<int> selectedIds = ddlsubevent.Items
        .Cast<ListItem>()
        .Where(x => x.Selected)
        .Select(x => Convert.ToInt32(x.Value))
        .ToList();

        fill_Grid();
        List<clsEventTaxesAndEmd> emd = clsEventTaxesAndEmd.GetList.FindAll(x => x.EventId == Convert.ToInt64(ddlEvent.SelectedValue) && selectedIds.Contains(x.SubEventId)&&x.Status);
        if(emd!=null)
        {
            decimal amount = 0;
            foreach(var d in emd)
            {
                amount += d.EmdAmount;
            }
            txtDepositedAmt.Value = amount.ToString();
            txtDepositedAmt.Disabled = true;
        }
        else
        {
            ClientScripts.Alert("EMD Amount is not set by Admin pls contact to admin.");
            return;
        }
        
    }


    public void storetransaction(string orderid, string amount, string status)
    {
        try
        {
            List<int> selectedIds = ddlsubevent.Items
        .Cast<ListItem>()
        .Where(x => x.Selected)
        .Select(x => Convert.ToInt32(x.Value))
        .ToList();
            

            string ids = string.Join(",", selectedIds);
            clsGatewayPayment emd = new clsGatewayPayment();
            emd.UserId = Convert.ToInt32(AppDetails.GetActiveUser());
            emd.EventId = Convert.ToInt32(ddlEvent.SelectedValue);
            emd.SubEventId = ids;
            emd.Amount = Convert.ToDecimal(amount);
            emd.OrderId = orderid;
            emd.CreatedOn = DateTime.Now;
            emd.RefundAmount = 0;
            emd.PaymentStatus = "Pending";
            emd.insert_Data();
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("An error occurred while storing the transaction. Please try again later.");
        }
    }

    protected void LinkButton2_Click(object sender, EventArgs e)
    {
        try
        {
            string ext2 = System.IO.Path.GetExtension(flCheque.FileName);
            int fileSize = flCheque.PostedFile.ContentLength;
            int maxFileSize = 2 * 1024 * 1024;
            if (ext2.ToLower() != ".jpg" && ext2.ToLower() != ".jpeg" && ext2.ToLower() != ".png" && ext2.ToLower() != ".bmp")
            {
                ClientScripts.Alert("Only image files are supported.");
                HiddenField1.Value = DscImplementation.GetdscToken();
                return;
            }
            if (fileSize > maxFileSize)
            {
                ClientScripts.Alert("Only 2 MB or smaller files are supported.");
                HiddenField1.Value = DscImplementation.GetdscToken();
                return;
            }
            string pan = "upload/" + Math.Abs(SystemDetails.IndiaNow.Ticks).ToString() + ext2;
            flCheque.SaveAs(Server.MapPath(pan));
            lblcheque.Text = pan;
            imgCheque.ImageUrl = pan;
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("An unexpected error occurred while uploading the file. Please try again.");
            HiddenField1.Value = DscImplementation.GetdscToken(); // maintain DSC flow
        }
    }
    protected void lnkCheque_Click(object sender, EventArgs e)
    {
        
        try
        {
            if (lblcheque.Text != "")
            {
                System.IO.File.Delete(Server.MapPath(lblcheque.Text));
                string user = AppDetails.GetActiveUser();
                clsRegister r = clsRegister.GetList.Find(c => c.UserID == Convert.ToInt64(user));
                r.ChequePic = "";
                r.update_Data();
                imgCheque.ImageUrl = "";
                lblcheque.Text = "";
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("Unable to link Cheque");
        }
    }

    
    protected void Button1_Click(object sender, EventArgs e)
    {
        hfActiveTab.Value = "#bulkTab";
        try
        {
            ddlEvent.SelectedIndex = 0;
            txtAccountName.Value = "";
            txtBankName.Value = "";
            Text1.Value = "";
            txtRemarks.Value = "";
            txtTransactionID.Value = "";
            txtTxtDate.Value = "";
            lblcheque.Text = "";
            lblEventID.Text = "";
            lblid.Text = "0";
        }
        catch (Exception ex) { logger.Error(ex); }

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {


        try
                {
                   
                        if (dpdevent.SelectedIndex == 0)
                        {
                            ClientScripts.Alert("Please Select Auction to fill EMD Details.");
                            return;
                        }
                        SanitizeInput.SanitizeText_HtmlInputText(txtAccountName, txtBankName, txtRemarks, txtTransactionID);
                        SanitizeInput.SanitizeDropdown(ddlPayMethod);
                        Page.Validate();
                        if (!Page.IsValid) { return; }
                        if (btnSubmit.Text == "Submit EMD")
                        {
                            clsEMDDetail emd = new clsEMDDetail();
                            emd.AccountHolderName = txtAccountName.Value;
                            emd.AmountDeposit = Text1.Value;
                            emd.BankName = txtBankName.Value;
                            emd.DepositMethod = ddlPayMethod.SelectedItem.Text;
                            emd.EventID = Convert.ToInt64(dpdevent.SelectedItem.Value);
                            emd.Remarks = txtRemarks.Value;
                            emd.Screenshot = imgCheque.ImageUrl;
                            emd.TransactionDate = txtTxtDate.Value;
                            emd.TransactionID = txtTransactionID.Value;
                            emd.UserID = Convert.ToInt64(AppDetails.GetActiveUser());
                            emd.insert_Data();
                            ClientScripts.Alert("EMD Successfully Submitted");
                        }
                        else
                        {
                            clsEMDDetail emd = clsEMDDetail.GetList.Find(c => c.ID == Convert.ToInt64(lblid.Text));
                            emd.AccountHolderName = txtAccountName.Value;
                            emd.AmountDeposit = Text1.Value;
                            emd.BankName = txtBankName.Value;
                            emd.DepositMethod = ddlPayMethod.SelectedItem.Text;
                            emd.EventID = Convert.ToInt64(dpdevent.SelectedItem.Value);
                            emd.Remarks = txtRemarks.Value;
                            emd.Screenshot = imgCheque.ImageUrl;
                            emd.TransactionDate = txtTxtDate.Value;
                            emd.TransactionID = txtTransactionID.Value;
                            emd.UserID = Convert.ToInt64(AppDetails.GetActiveUser());

                            emd.update_Data();
                        }
                        ddlEvent.SelectedIndex = 0;
                        txtAccountName.Value = "";
                        txtBankName.Value = "";
                        Text1.Value = "";
                        txtRemarks.Value = "";
                        txtTransactionID.Value = "";
                        txtTxtDate.Value = "";
                        lblcheque.Text = "";
                        lblEventID.Text = "";
                        lblid.Text = "0";
                        string id = Request.QueryString["ID"];
                        if (id != null)
                        {
                            id = clsCrypto.Decrypt(id);

                            clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(id));
                            if (evt != null)
                            {
                                if (evt.TimeExtension == 3)
                                    Response.Redirect("TenderDetails.aspx? id = " + clsCrypto.Encrypt(evt.ID.ToString()), false);
                                else
                                    Response.Redirect("TenderList.aspx", false);
                            }
                        }
                        fill_EMDGrid();
                    
                
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("Unable to save");
        }
    }
    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
           
            int rowindex = Convert.ToInt32(e.CommandArgument);
            long id = Convert.ToInt64(gvDetails.Rows[rowindex].Cells[1].Text);
            clsEMDDetail emd = clsEMDDetail.GetList.Find(c => c.ID == id);
            if (emd != null)
            {
                if (emd.CreationDate.Value.AddHours(24) < DateTime.Now)
                {
                    ClientScripts.Alert("This Action is forbidden as EMD can be updated or Delete within 24 hours of submission.");
                    return;
                }
                if (e.CommandName == "Modify")
                {
                    ddlEvent.SelectedIndex = ddlEvent.Items.IndexOf(ddlEvent.Items.FindByValue(emd.EventID.Value.ToString()));
                    txtAccountName.Value = emd.AccountHolderName;
                    txtBankName.Value = emd.BankName;
                    Text1.Value = emd.AmountDeposit;
                    txtRemarks.Value = emd.Remarks;
                    txtTransactionID.Value = emd.TransactionID;
                    txtTxtDate.Value = emd.TransactionDate;
                    imgCheque.ImageUrl = emd.Screenshot;
                    lblcheque.Text = emd.Screenshot;
                    lblid.Text = emd.ID.ToString();
                }
                else if (e.CommandName == "Remove")
                {
                    emd.delete_Data();
                    fill_Grid();
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("An error occurred while processing your request. Please try again later.");
        }

    }
    

   

    protected void dpdevent_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            
            clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlEvent.SelectedItem.Value));
            if (evt != null)
            {
                long user = Convert.ToInt64(AppDetails.GetActiveUser());
                clsEMDDetail emd = clsEMDDetail.GetList.Find(c => c.EventID == evt.ID && c.UserID == user);
                if (emd != null)
                {
                    ClientScripts.Alert("You have already submitted EMD for this Event.");
                    return;
                }
                else if (evt.End.CompareTo(DateTime.Now) < 0)
                {
                    ddlEvent.SelectedIndex = 0;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not submit EMD in  Expired event');", true);

                }
                else if (evt.Start.CompareTo(DateTime.Now) < 0)
                {
                    ddlEvent.SelectedIndex = 0;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not submit EMD  in Live event');", true);


                }
            }
            fill_EMDGrid();
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("An error occurred while processing your request. Please try again later.");
        }
    }



    

    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            
            fill_EMDGrid();
            gvDetails.PageIndex = e.NewPageIndex;
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("An error occurred while processing your request. Please try again later.");
        }
    }
    private void fill_EMDGrid()
    {
        try
        {
            string user = AppDetails.GetActiveUser();
            List<clsEMDDetail> emds = clsEMDDetail.GetList.FindAll(c => c.ActiveUser == user && c.EventID==Convert.ToInt32(dpdevent.SelectedValue));
            GridView1.DataSource = emds;
            GridView1.DataBind();
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("");
        }
    }
}