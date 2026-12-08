
using DocumentFormat.OpenXml.Drawing;
using Irony;
using Juspay;
using Newtonsoft.Json;
using NLog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IdentityModel.Protocols.WSTrust;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class RefundPayment : System.Web.UI.Page
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            Bindevent();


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
            List<clsEvent> events = clsEvent.GetList.FindAll(x => x.EventType == "Forward Auction");
            string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";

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

    public void BindSubevent()
    {
        try
        {
            List<clsSubEvent> subevents = clsSubEvent.GetList.FindAll(x => x.EventID == Convert.ToInt64(ddlEvent.SelectedValue));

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
            if (ddlEvent.SelectedItem != null&&ddlEvent.SelectedItem.Value != "0")
            {
                List<clsGatewayPayment> emds = clsGatewayPayment.GetList.FindAll(x => x.EventId == Convert.ToInt32(ddlEvent.SelectedItem.Value));

                
                if (ddluser.SelectedItem != null && ddluser.SelectedItem.Value != "0")
                    emds = emds.FindAll(x => x.UserId == Convert.ToInt32(ddluser.SelectedItem.Value));
                gvDetails.DataSource = emds;
                gvDetails.DataBind();
            }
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
        fill_Grid();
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
        try
        {
            if (ddlamount.SelectedItem.Value != "0")
            {
                if (string.IsNullOrWhiteSpace(txtDepositedAmt.Value))
                {
                    ClientScripts.Alert("Please input amount");
                    return;
                }
                int amount = Convert.ToInt32(txtDepositedAmt.Value);
                if (amount < 1)
                {
                    ClientScripts.Alert("Please input valid amount");
                    return;
                }
                string orderId = ddlamount.SelectedItem.Value;
                clsGatewayPayment emd = clsGatewayPayment.GetList.Find(x => x.OrderId == orderId);
                if (amount > emd.Amount)
                {
                    ClientScripts.Alert("Please input valid amount");
                    return;
                }
                string result = RefundPaymentProcess(emd.GatewayTransactionId, amount);
                var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                var response = serializer.Deserialize<Dictionary<string, object>>(result);
                if (response.ContainsKey("id") && response.ContainsKey("status"))
                {
                    string refundId = Convert.ToString(response["id"]);
                    string status = Convert.ToString(response["status"]);
                    emd.PaymentStatus = status;
                    emd.update_Data();
                    ClientScripts.Alert("Refund request response received.Verify the gateway refund status.Refund ID:" + refundId + " | Status: " + status);

                }
                else
                {
                    ClientScripts.Alert("Refund request failed.Verify the gateway refund status.Reason:" + result);

                }

            }
            else
            {
                ClientScripts.Alert("Please input all parameter");
                return;
            }
        }
        catch (Exception ex)
        {
            // Log full details securely on the server.
            // Do not expose credentials or sensitive gateway responses.
            Response.Write("<script>alert('Refund status could not be confirmed. Please reconcile.')</script>");
        }
    }

    protected void ddlEvent_SelectedIndexChanged(object sender, EventArgs e)
    {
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

        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("An error occurred while processing your request. Please try again later.");
        }
    }

    protected void ddlsubevent_SelectedIndexChanged(object sender, EventArgs e)
    {

        List<clsEventPermission> permissions = clsEventPermission.GetPermissionbyId(Convert.ToInt64(ddlEvent.SelectedValue));
        var userids = permissions.FindAll(x => x.SubEventID == Convert.ToInt32(ddlsubevent.SelectedValue)).Select(x => x.UserID).Distinct().ToList();
        List<clsRegister> userdata = clsRegister.GetList;
        userdata = userdata.FindAll(c => userids.Contains(c.UserID) && c.Delete != 1);
        List<int> selectedIds = ddlsubevent.Items
        .Cast<ListItem>()
        .Where(x => x.Selected)
        .Select(x => Convert.ToInt32(x.Value))
        .ToList();

        decimal amount = 0;
        List<clsEventTaxesAndEmd> emd = clsEventTaxesAndEmd.GetList.FindAll(x => x.EventId == Convert.ToInt64(ddlEvent.SelectedValue) && selectedIds.Contains(x.SubEventId) && x.Status);
        if (emd != null)
        {

            foreach (var d in emd)
            {
                amount += d.EmdAmount;
            }

        }
        emdamount.InnerText = amount.ToString();
        if (userdata != null)
        {

            ddluser.DataSource = userdata;
            ddluser.DataTextField = "Emailid";
            ddluser.DataValueField = "Userid";
            ddluser.DataBind();
            ddluser.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));

        }
        else
        {
            ClientScripts.Alert("No user found");
            return;
        }

    }



    protected void ddluser_SelectedIndexChanged(object sender, EventArgs e)
    {


        List<clsGatewayPayment> emd = clsGatewayPayment.GetList.FindAll(x => x.EventId == Convert.ToInt64(ddlEvent.SelectedValue) && x.UserId == Convert.ToInt64(ddluser.SelectedValue) && x.PaymentStatus.ToLower() == "captured");
        if (emd != null)
        {

            ddlamount.DataSource = emd;
            ddlamount.DataTextField = "orderid";
            ddlamount.DataValueField = "orderid";
            ddlamount.DataBind();
            ddlamount.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
            fill_Grid();
        }
        else
        {
            ClientScripts.Alert("No record found");
            return;
        }
    }
    public string RefundPaymentProcess(string payId, int refundAmount)
    {
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            string keyId = ConfigurationManager.AppSettings["RazorpayKeyId"];
            string keySecret = ConfigurationManager.AppSettings["RazorpayKeySecret"];

            string auth = Convert.ToBase64String(
                Encoding.ASCII.GetBytes(keyId + ":" + keySecret)
            );

            string url = "https://api.razorpay.com/v1/payments/"
                         + Uri.EscapeDataString(payId)
                         + "/refund";

            var request = (HttpWebRequest)WebRequest.Create(url);

            request.Method = "POST";
            request.ContentType = "application/json";
            request.Headers.Add("Authorization", "Basic " + auth);

            var data = new
            {
                amount = refundAmount*100
            };

            JavaScriptSerializer serializer = new JavaScriptSerializer();

            string json = serializer.Serialize(data);

            byte[] bytes = Encoding.UTF8.GetBytes(json);

            request.ContentLength = bytes.Length;

            using (Stream stream = request.GetRequestStream())
            {
                stream.Write(bytes, 0, bytes.Length);
            }

            using (HttpWebResponse response =
                   (HttpWebResponse)request.GetResponse())
            using (StreamReader reader =
                   new StreamReader(response.GetResponseStream()))
            {
                return reader.ReadToEnd();
            }
        }
        catch (WebException ex)
        {
            if (ex.Response != null)
            {
                using (StreamReader reader =
                       new StreamReader(ex.Response.GetResponseStream()))
                {
                    return reader.ReadToEnd();
                }
            }
            logger.Error(ex.Message);
            return ex.Message;
        }
    }


    protected void ddlamount_SelectedIndexChanged(object sender, EventArgs e)
    {
        clsGatewayPayment emd = clsGatewayPayment.GetList.Find(x => x.OrderId == ddlamount.SelectedValue);
        if (emd != null)
        {
            txtDepositedAmt.Value = emd.Amount.ToString();
        }
    }
}