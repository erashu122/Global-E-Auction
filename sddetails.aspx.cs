using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class sddetails : System.Web.UI.Page
{
    public static string id;
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        try
        {
            ViewStateUserKey = Session.SessionID;
            string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
            if (string.IsNullOrEmpty(type))
            {
                var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
                type = rg.UserType;
            }
            if (type.ToLower() == "invigilator")
                MasterPageFile = AppDetails.getMasterPage(type);
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while initializing the page. Please try again later.");
        }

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
                fill_Grid();

            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
    protected void gvDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Page")
                return;
            id = gvDetails.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text;
            if (e.CommandName == "Approve/Reject")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Sys.Application.add_load(function () { openpopup(); });", true);


            }


        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding the grid. Please try again later.");
        }
    }
    protected void btnLogin_Click(object sender, EventArgs e)
    {
        try
        {
            string Messagedata = string.Empty;
           
            clsSDDetail evnt = clsSDDetail.GetList.Find(c => c.ID == Convert.ToInt32(id));
             if (evnt != null)
            {
                clsSubEvent data = clsSubEvent.GetList.Find(x => x.ID == evnt.SubEventID);

                if (!string.IsNullOrEmpty(message.Value))
                {
                    //Messagedata = "Dear " + rg.UserName + ",<br><br> your auction(" + evnt.AuctionName + ") has been rejected by the approval team due to " + message.Value + ". Please modify your auction and submit again for approval.<br><br> Regards,<br>Global E-Auction Team";
                    evnt.status = 2;
                    evnt.Remarks = message.Value;
                }
                else
                {
                    //Messagedata = "Dear " + rg.UserName + ",<br><br> your auction(" + evnt.AuctionName + ") has been approved by the approval team. <br><br> Regards,<br>Global E-Auction Team";
                    evnt.status = 1;
                    evnt.Remarks = "";
                }

                evnt.update_Data();
                ClientScripts.Alert("status updated Successfully.");
                var body = GenerateSecurityDepositEmail(evnt, data);
                clsMail.SendMail("operation@global-eauction.com", "Security Deposit Confirmation for " + data.SubEventName, body, "care@global-eauction.com");


                fill_Grid();

            }

        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while login the page. Please try again later.");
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
            ClientScripts.Alert("An error occurred while binding the grid. Please try again later.");
        }
    }

    private void fill_Grid()
    {
        List<clsRegister> res = clsRegister.GetList;
        List<clsEvent> evt = clsEvent.GetList;
        var data = clsSDDetail.GetList.Where(x => x.status!=1).Select(x => new
        { ID=x.ID,
            EventNo = evt.Where(y => y.ID == x.EventID).Select(y => y.EventNo).FirstOrDefault(),
            EventName = x.EventName,
            subeventname= x.SubEventName,
            amount=x.AmountDeposit,
            name=x.AccountHolderName,
            date=x.TransactionDate,
            image=x.Screenshot,
            transactionid=x.TransactionID,
            bankname=x.BankName,
            type=x.DepositMethod,
            username=res.FirstOrDefault(y => y.UserID == x.UserID).OrganisationName,
            status=x.status == 0 ? "Pending" : x.status == 1 ? "Approved" : "Rejected"

        }).ToList();
         
        gvDetails.DataSource = data;
        gvDetails.DataBind();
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
            ClientScripts.Alert("An error occurred while binding the grid. Please try again later.");
        }
    }
    private string GenerateSecurityDepositEmail(clsSDDetail emd, clsSubEvent data)
    {
        StringBuilder sb = new StringBuilder();
        var rg = clsRegister.GetList.FirstOrDefault(x => x.UserID == emd.UserID);
        var sts = emd.status == 1 ? "Approved" : "Rejected";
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
 .approved {
            background-color: #e8f5e9;
            border: 1px solid #66bb6a;
            color: #2e7d32;
            padding: 14px;
            text-align: center;
            font-weight: bold;
            font-size: 16px;
            margin-bottom: 20px;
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
        Security Deposit Status Confirmation
    </div>

    <div class='content'>

        <p>Dear <strong>Sir</strong>,</p>

        <div class='approved'>
            ✓ SECURITY DEPOSIT"+ HttpUtility.HtmlEncode(sts)+@" BY CLIENT
        </div>

        <p>
            This is to inform you that the security deposit submitted by the
            bidder has been <strong>approved by the client</strong>.
            Please find the complete details below.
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