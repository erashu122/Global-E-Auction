using DocumentFormat.OpenXml.Drawing;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class approvecatelog : System.Web.UI.Page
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
                Bindevent();
                string queryEventId = Request.QueryString["eventid"];
                if (!string.IsNullOrEmpty(queryEventId))
                {
                    var id = clsCrypto.Decrypt(queryEventId);

                    ddlevent.SelectedValue = id;
                    ddlevent.Enabled = false;
                    btnfind.Enabled = false;
                    bindgrid(Convert.ToInt64(id));

                }


            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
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
           
            List<clsEvent> Events = clsEvent.GetList;
            string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
            if (string.IsNullOrEmpty(type))
            {
                var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
                type = rg.UserType;
            }
            if (type.ToLower() != "administrator" && type.ToLower() != "client")
                Events = GetUserEvents(clsEvent.GetList);
            List<clsDocument> doc = clsDocument.GetList;
            var docEventIds = doc.Select(d => Convert.ToDecimal(d.EventId)).Distinct().ToList();

            
            ddlevent.DataSource = Events.Where(e => docEventIds.Contains(e.ID)).ToList();
            ddlevent.DataTextField = "EventName";
            ddlevent.DataValueField = "ID";
            ddlevent.DataBind();
            ddlevent.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading events. Please try again later.");
        }
    }
    
    protected void btnLogin_Click(object sender, EventArgs e)
    {
        try
        {
            string Messagedata = string.Empty;

            List<clsDocument> events = clsDocument.GetList.FindAll(c => c.EventId == Convert.ToInt32(ddlevent.SelectedValue));
            if (events != null&&events.Count>0)
            { foreach (var evnt in events)
                {

                    if (!string.IsNullOrEmpty(message.Value))
                    {
                        //Messagedata = "Dear " + rg.UserName + ",<br><br> your auction(" + evnt.AuctionName + ") has been rejected by the approval team due to " + message.Value + ". Please modify your auction and submit again for approval.<br><br> Regards,<br>Global E-Auction Team";
                        evnt.status = 1;
                        evnt.feedback = message.Value;
                    }
                    else
                    {
                        //Messagedata = "Dear " + rg.UserName + ",<br><br> your auction(" + evnt.AuctionName + ") has been approved by the approval team. <br><br> Regards,<br>Global E-Auction Team";
                        evnt.status = 2;
                        evnt.feedback = "";
                    }
                    evnt.update_Data();
                }

                
                var body = GenerateSecurityDepositEmail(events[0]);
                clsMail.SendMail("operation@global-eauction.com", "Event Catelog Confirmation "+ddlevent.SelectedItem.Text, body, "care@global-eauction.com");

                ClientScripts.AlertandReload("Event Catelog has been successfully " + (string.IsNullOrEmpty(message.Value) ? "Approved" : "Rejected") + " and email has been sent to the client.");




            }

        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while login the page. Please try again later.");
        }
    }
    
  
    private string GenerateSecurityDepositEmail(clsDocument emd)
    {
        StringBuilder sb = new StringBuilder();
        var data = clsEvent.GetList.Find(c => c.ID == emd.EventId);
        var sts = emd.status == 2 ? "Approved" : "Rejected";
        var reason= emd.status == 2 ? "" : "Reason:- "+emd.feedback;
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
        Catelog Status Confirmation " + HttpUtility.HtmlEncode(data.EventName) + @"
    </div>

    <div class='content'>

        <p>Dear <strong>Sir</strong>,</p>

        <div class='approved'>
            ✓ Event Catelog for " + HttpUtility.HtmlEncode(data.EventName) + @"  " + HttpUtility.HtmlEncode(sts) + @"  BY CLIENT
        </div>

        <p>
            This is to inform you that the event catelog submitted by the
            Global E Auction has been <strong>" + HttpUtility.HtmlEncode(sts) + @" by the client</strong>.
            
        </p>

 <p>
            " + HttpUtility.HtmlEncode(reason) + @"
            
        </p>
       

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


    protected void btnfind_Click(object sender, EventArgs e)
    {
        bindgrid(Convert.ToInt64(ddlevent.SelectedValue));
    }

    public void bindgrid(decimal id)
    {
        List<clsEvent> evt = clsEvent.GetList;
        List<clsSubEvent> subevents = clsSubEvent.GetList;
        clsEvent eventdata = evt.FirstOrDefault(x => x.ID == id);
       
        lblend.Text = eventdata.End.ToString();
        lblstart.Text = eventdata.Start.ToString();
        lbleventid.Text = eventdata.EventNo.ToString();
        lblname.Text = eventdata.EventName.ToString();
        lbltype.Text = eventdata.EventType.ToString();
        lblonbehalf.Text = eventdata.Onbehalf.ToString()+", "+eventdata.Address.ToString();
        subevents = subevents.FindAll(x => x.EventID == eventdata.ID);
        lblcount.Text = subevents.Count().ToString();
       
        rptdata.DataSource = subevents.ToList();
        rptdata.DataBind();
        List<clsDocument> clsDocuments = clsDocument.GetList.FindAll(x => x.EventId == eventdata.ID);
        rptdocument.DataSource = clsDocuments.ToList();
        rptdocument.DataBind();
        eventStatus.InnerText = clsDocuments == null || clsDocuments.Any(x => x.status == 0) ? "Pending" : clsDocuments[0].status == 2 ? "Approved" : "Rejected";
        eventdetail.Visible = true;
        if(clsDocuments != null && clsDocuments.Count > 0 && clsDocuments.Any(x=>x.status == 0))
        {
            btnapprove.Visible = true;
        }
    }
}