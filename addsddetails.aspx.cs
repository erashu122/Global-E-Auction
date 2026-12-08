using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class addsddetails : System.Web.UI.Page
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
            HiddenField1.Value = DscImplementation.GetdscToken();
            if (!IsPostBack)
            {
                ViewState["CSRFToken"] = Session["CSRFToken"].ToString();
                long user = Convert.ToInt64(AppDetails.GetActiveUser());
                string id = Request.QueryString["ID"];
                if (id != null)
                    id = clsCrypto.Decrypt(id);
                List<clsEvent> Auctions = clsEvent.GetList.FindAll(c => c.EventType == "Tenders");
                if (AppDetails.GetActiveUser() != "")
                {
                    Auctions = GetUserEvents(Auctions);
                    //AuctionComing = GetUserEvents(AuctionComing);
                }
                Bindevent();
                if (id != null)
                {
                    ddlEvent.SelectedIndex = ddlEvent.Items.IndexOf(ddlEvent.Items.FindByValue(id));
                    ddlEvent.Enabled = false;
                    //btnnShow_Click(sender, e);
                }
                fill_Grid();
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
    public void Bindevent()
    {
        try
        {
            List<clsEvent> events = clsEvent.GetList;
            string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
            if (string.IsNullOrEmpty(type))
            {
                var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
                type = rg.UserType;
            }
            if (type.ToLower() != "administrator" && type.ToLower() != "client")
                events = GetUserEvents(clsEvent.GetList);

            events.Remove(events.Find(a => a.ID == 0));
            ddlEvent.DataSource = events.OrderByDescending(c => c.ID);
            ddlEvent.DataTextField = "EventName";
            ddlEvent.DataValueField = "ID";
            ddlEvent.DataBind();
            ddlEvent.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading events. Please try again later.");
        }
    }
    public void Bindusers()
    {
        try
        {
            List<clsRegister> users = clsRegister.GetList.FindAll(x=>x.Delete!=1);
            List<decimal> userids = clsEventPermission.GetList.FindAll(a => a.EventID == Convert.ToInt32(ddlEvent.SelectedValue)).Select(a => a.UserID.Value).ToList();
            users = users.FindAll(c => userids.Contains(c.UserID.Value));
            dpduser.DataSource = users.OrderByDescending(c => c.ID);
            dpduser.DataTextField = "Emailid";
            dpduser.DataValueField = "userid";
            dpduser.DataBind();
            dpduser.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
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
            List<clsEvent> clsEvents = clsEvent.GetList;
            List<clsRegister> res = clsRegister.GetList;
            List<clsSDDetail> emds = clsSDDetail.GetList.FindAll(c => c.EventID == Convert.ToInt32(ddlEvent.SelectedValue));
            foreach (var emd in emds)
            {
                emd.EventID = clsEvents
                    .Where(x => x.ID == emd.EventID)
                    .Select(x => Convert.ToInt64(x.EventNo))
                    .FirstOrDefault();
            }
            var data= emds.Select(c => new
            {
                c.ID,
                c.AccountHolderName,
                c.AmountDeposit,
                c.BankName,
                c.DepositMethod,
                c.EventID,
                c.Remarks,
                c.Screenshot,
                c.TransactionDate,
                c.TransactionID,
                c.status,
                c.SubEventName,
                
                username = res.FirstOrDefault(y => y.UserID == c.UserID).OrganisationName,
            }).ToList();
            gvDetails.DataSource = emds;
            gvDetails.DataBind();
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("");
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
            if (lblcheque.Text != "" && dpduser.SelectedValue!="0")
            {
                System.IO.File.Delete(Server.MapPath(lblcheque.Text));
                string user = dpduser.SelectedValue;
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

    protected void gvDetails_PageIndexChanged(object sender, EventArgs e)
    {
        fill_Grid();
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            ddlEvent.SelectedIndex = 0;
            txtAccountName.Value = "";
            txtBankName.Value = "";
            txtDepositedAmt.Value = "";
            txtRemarks.Value = "";
            txtSearch.Text = "";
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

            try
            {

                if (ddlEvent.SelectedIndex == 0)
                {
                    ClientScripts.Alert("Please Select Auction to fill SD Details.");
                    return;
                }
                SanitizeInput.SanitizeText_HtmlInputText(txtAccountName, txtBankName, txtRemarks, txtTransactionID);
                SanitizeInput.SanitizeDropdown(ddlPayMethod);
                Page.Validate();
                if (!Page.IsValid) { return; }
                if (btnSubmit.Text == "Submit SD")
                {
                    clsSubEvent data = clsSubEvent.GetList.Find(x => x.ID == Convert.ToInt32(dpdsubevent.SelectedItem.Value));
                    clsSDDetail emd = new clsSDDetail();
                    emd.AccountHolderName = txtAccountName.Value;
                    emd.AmountDeposit = txtDepositedAmt.Value;
                    emd.BankName = txtBankName.Value;
                    emd.DepositMethod = ddlPayMethod.SelectedItem.Text;
                    emd.EventID = Convert.ToInt64(ddlEvent.SelectedItem.Value);
                    emd.Remarks = txtRemarks.Value;
                    emd.Screenshot = imgCheque.ImageUrl;
                    emd.TransactionDate = txtTxtDate.Value;
                    emd.TransactionID = txtTransactionID.Value;
                    emd.status = 0;
                    emd.SubEventID = Convert.ToInt32(dpdsubevent.SelectedItem.Value);
                    emd.UserID = Convert.ToInt64(dpduser.SelectedValue);
                    emd.insert_Data();
                    ClientScripts.Alert("SD Successfully Submitted");
                    var body = GenerateSecurityDepositEmail(emd, data);
                    List<clsLogin> loginusers = clsLogin.GetList;
                    List<clsEventPermission> eventPermissions = clsEventPermission.GetList;
                    var permissions = eventPermissions.FindAll(x => x.EventID == data.EventID).Select(c => c.UserID).Distinct().ToList();
                    var emails = loginusers.FindAll(x => permissions.Contains(x.UserId) && x.UserType == "invigilator");
                    if (emails.Count > 0)
                    {
                        string to = emails[0].EmailID.ToString();
                        logger.Info("send mail for h1 report to: " + to);
                        string cc = (emails.Count > 1) ? string.Join(";", emails.Skip(1).Select(x => x.EmailID.ToString())) : null;
                        if (!string.IsNullOrEmpty(cc))
                            cc += ";" + "operation@global-eauction.com";
                        else
                            cc = "operation@global-eauction.com";
                        clsMail.SendMail(to, "Security Deposit Confirmation for_" + ddlEvent.SelectedItem.Text + "_ " + data.SubEventName, body, "care@global-eauction.com", null, cc);
                    }

                }
                else
                {
                    clsSDDetail emd = clsSDDetail.GetList.Find(c => c.ID == Convert.ToInt64(lblid.Text));
                    emd.AccountHolderName = txtAccountName.Value;
                    emd.SubEventID = Convert.ToInt32(dpdsubevent.SelectedItem.Value);
                    emd.AmountDeposit = txtDepositedAmt.Value;
                    emd.BankName = txtBankName.Value;
                    emd.DepositMethod = ddlPayMethod.SelectedItem.Text;
                    emd.EventID = Convert.ToInt64(ddlEvent.SelectedItem.Value);
                    emd.Remarks = txtRemarks.Value;
                    emd.Screenshot = imgCheque.ImageUrl;
                    emd.TransactionDate = txtTxtDate.Value;
                    emd.TransactionID = txtTransactionID.Value;
                    emd.status = 0;
                    emd.Remarks = "";
                    emd.UserID = Convert.ToInt64(dpduser.SelectedValue);

                    emd.update_Data();
                }
                ddlEvent.SelectedIndex = 0;
                txtAccountName.Value = "";
                txtBankName.Value = "";
                txtDepositedAmt.Value = "";
                txtRemarks.Value = "";
                txtSearch.Text = "";
                txtTransactionID.Value = "";
                txtTxtDate.Value = "";
                lblcheque.Text = "";
                lblEventID.Text = "";
                lblid.Text = "0";


            }
            catch (Exception ex)
            {
                logger.Error(ex);
                ClientScripts.Alert("Unable to save");
            }

        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("Unable to save");
        }
    }
    protected void gvDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            int rowindex = Convert.ToInt32(e.CommandArgument);
            long id = Convert.ToInt64(gvDetails.Rows[rowindex].Cells[1].Text);
            clsSDDetail emd = clsSDDetail.GetList.Find(c => c.ID == id);
            if (emd != null)
            {

                if (e.CommandName == "Modify")
                {
                    if (emd.status == 1)
                    {
                        ClientScripts.Alert("Approved SD can not modify");
                        return;
                    }
                    ddlEvent.SelectedIndex = ddlEvent.Items.IndexOf(ddlEvent.Items.FindByValue(emd.EventID.Value.ToString()));
                    txtAccountName.Value = emd.AccountHolderName;
                    txtBankName.Value = emd.BankName;
                    txtDepositedAmt.Value = emd.AmountDeposit;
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
    protected void gvDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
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

    }

    protected void ddlEvent_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            List<clsSubEvent> evt = clsSubEvent.GetList.FindAll(c => c.EventID == Convert.ToInt64(ddlEvent.SelectedItem.Value));
            dpdsubevent.DataSource = evt.FindAll(c => c.End < DateTime.Now).OrderByDescending(c => c.ID);
            dpdsubevent.DataTextField = "SubEventName";
            dpdsubevent.DataValueField = "ID";
            dpdsubevent.DataBind();
            dpdsubevent.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
            Bindusers();

        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("An error occurred while processing your request. Please try again later.");
        }
    }

    protected void dpdsubevent_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("An error occurred while processing your request. Please try again later.");
        }
    }
    private string GenerateSecurityDepositEmail(clsSDDetail emd, clsSubEvent data)
    {
        StringBuilder sb = new StringBuilder();
        var rg = clsRegister.GetList.FirstOrDefault(x => x.UserID.ToString() == dpduser.SelectedValue);

        sb.Append(@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {
            font-family: Arial, Helvetica, sans-serif;
            background-color: #f4f6f8;
            margin: 0;
            padding: 20px;
        }

        .container {
            max-width: 700px;
            margin: auto;
            background: #ffffff;
            border: 1px solid #ddd;
        }

        .header {
            background-color: #1f4e78;
            color: #ffffff;
            padding: 18px;
            text-align: center;
            font-size: 20px;
            font-weight: bold;
        }

        .content {
            padding: 25px;
            color: #333333;
            font-size: 14px;
            line-height: 1.6;
        }

        .success {
            background-color: #e8f5e9;
            border: 1px solid #81c784;
            color: #2e7d32;
            padding: 12px;
            margin: 15px 0;
            font-weight: bold;
        }

        table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 15px;
        }

        th {
            background-color: #f1f3f5;
            text-align: left;
            width: 40%;
        }

        th, td {
            border: 1px solid #ddd;
            padding: 10px;
        }

        .amount {
            font-size: 18px;
            font-weight: bold;
            color: #2e7d32;
        }

        .footer {
            background-color: #f8f9fa;
            padding: 15px;
            text-align: center;
            font-size: 12px;
            color: #777;
        }
    </style>
</head>

<body>

<div class='container'>

    <div class='header'>
        Security Deposit Submitted
    </div>

    <div class='content'>

        <p>Dear <strong>Sir</strong>,</p>

        <div class='success'>
            Security Deposit has been successfully submitted by the bidder.
        </div>

        <p>
            This is to inform you that the security deposit for the below
            auction/event has been submitted successfully. Please find the
            details below for your reference.
        </p>

        <table>
            <tr>
                <th>Event Name</th>
                <td>" + HttpUtility.HtmlEncode(data.EventName) + @"</td>
            </tr>

            <tr>
                <th>Sub Event</th>
                <td>" + HttpUtility.HtmlEncode(data.SubEventName) + @"</td>
            </tr>

            <tr>
                <th>Bidder Name</th>
                <td>" + HttpUtility.HtmlEncode(rg.FirstName + " " + rg.LastName) + @"</td>
            </tr>

            <tr>
                <th>Company Name</th>
                <td>" + HttpUtility.HtmlEncode(rg.OrganisationName) + @"</td>
            </tr>

            <tr>
                <th>Security Deposit Amount</th>
                <td class='amount'>₹ " + HttpUtility.HtmlEncode(emd.AmountDeposit) + @"</td>
            </tr>

            <tr>
                <th>Transaction ID</th>
                <td>" + HttpUtility.HtmlEncode(emd.TransactionID) + @"</td>
            </tr>

            <tr>
                <th>Transaction Date</th>
                <td>" + HttpUtility.HtmlEncode(emd.TransactionDate) + @"</td>
            </tr>

            <tr>
                <th>Payment Mode</th>
                <td>" + HttpUtility.HtmlEncode(emd.DepositMethod) + @"</td>
            </tr>
        </table>

        <p style='margin-top:20px;'>
            Kindly verify the above details and take the necessary action
            as per the applicable auction terms and conditions.
        </p>

        <p>
            Regards,<br/>
            <strong>e-Auction Team</strong>
        </p>

    </div>

    <div class='footer'>
        This is an automatically generated email. Please do not reply to this email.
    </div>

</div>

</body>
</html>");

        return sb.ToString();
    }
}