<%@ WebHandler Language="C#" Class="RazorpayWebhook" %>

using System;
using System.IO;
using System.Web;
using System.Text;
using System.Security.Cryptography;
using Newtonsoft.Json.Linq;
using System.Configuration;
using NLog;
    using System.Data;
using System.Data.SqlClient;

public class RazorpayWebhook : IHttpHandler
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    public void ProcessRequest(HttpContext context)
    {
        try
        {
            Updatetransaction("order_TwqSYAQWGZS8bZ","captured");
            logger.Info("webhook start:");
            string body = "";

            using (StreamReader reader =
                new StreamReader(context.Request.InputStream))
            {
                body = reader.ReadToEnd();
            }
            logger.Info("  26............webhook:");
            string signature =
                context.Request.Headers["X-Razorpay-Signature"];
            logger.Info("  26............signature:" + signature);
            string webhookSecret =
ConfigurationManager.AppSettings["RazorpayWebhookSecret"];
            logger.Info("  26............webhookSecret:" + webhookSecret);
            // Verify Razorpay signature
            string generatedSignature;

            using (var hmac = new HMACSHA256(
                Encoding.UTF8.GetBytes(webhookSecret)))
            {
                byte[] hash = hmac.ComputeHash(
                    Encoding.UTF8.GetBytes(body));

                generatedSignature =
                    BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
            logger.Info("  26............generatedSignature:" + generatedSignature);
            if (string.IsNullOrEmpty(signature) ||
                !string.Equals(signature, generatedSignature,
                    StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = 401;
                context.Response.Write("Invalid Signature");
                return;
            }
            logger.Info("webhook json body start:");
            JObject json = JObject.Parse(body);
            string eventName = (string)json["event"];
            logger.Info("webhook eventname:" + eventName);


            switch (eventName)
            {


                case "virtual_account.credited":
                    {
                        JObject va = (JObject)json.SelectToken(
                            "payload.virtual_account.entity");

                        JObject payment = (JObject)json.SelectToken(
                            "payload.payment.entity");

                        JObject transfer = (JObject)json.SelectToken(
                            "payload.bank_transfer.entity");
                        string paymentId = (string)payment["id"];
                        string paymentStatus = (string)payment["status"];
                        string OrderId = (string)payment["order_id"];

                        Updatetransaction(OrderId, paymentStatus, paymentId);

                        break;
                    }


                case "refund.processed":
                case "refund.failed":
                    {
                        JObject refund = (JObject)json["payload"]["refund"]["entity"];
                        JObject payment = (JObject)json.SelectToken("payload.payment.entity");

                        long amountRefunded = (long?)payment["amount_refunded"] ?? 0;

                        string refundStatus = (string)payment["refund_status"];
                        string refundId = (string)refund["id"];
                        var payment_Id = (string)refund["payment_id"];
                        string status = (string)refund["status"];
                        Updatetransaction(payment_Id, status, null, refundId, refundStatus, amountRefunded);
                        break;
                    }

            }


            context.Response.StatusCode = 200;
            context.Response.Write("Webhook Received");
        }
        catch (Exception ex)
        {
            // Log exception
            logger.Error(
        "Razorpay Webhook Exception | " +
        "Message: " + ex.Message +
        " | Type: " + ex.GetType().FullName +
        " | StackTrace: " + ex.StackTrace +
        " | TargetSite: " + (ex.TargetSite != null ? ex.TargetSite.ToString() : "NULL") +
        " | Source: " + ex.Source +
        " | InnerException: " + (ex.InnerException != null ? ex.InnerException.ToString() : "NULL")
    );
            context.Response.StatusCode = 500;
            context.Response.Write("Webhook Processing Failed");
        }
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
   
    private void Updatetransaction(
    string orderid,
    string status,
    string Paymentid = null,
    string refundid = null,
    string refund_status = null,
    decimal Refund_Amount = 0)
{
    var emd = clsGatewayPayment.GetList
        .Find(x => x.OrderId == orderid ||
                   x.GatewayTransactionId == orderid);

    if (emd == null)
        return;

    emd.PaymentStatus = status;
    emd.GatewayTransactionId = Paymentid;
    emd.UpdatedOn = DateTime.Now;

    if (!string.IsNullOrEmpty(refundid))
    {
        emd.RefundTransactionId = refundid;
        emd.RefundAmount = Refund_Amount;
        emd.RefundedOn = DateTime.Now;
        emd.RefundStatus = refund_status;
    }

    using (SqlConnection con = new SqlConnection(
        SystemDetails.GetConnectionString))
    {
        using (SqlCommand cmd = new SqlCommand(@"
            UPDATE dbo.GatewayPayments
            SET PaymentStatus = @PaymentStatus,
                GatewayTransactionId = @GatewayTransactionId,
                RefundAmount = @RefundAmount,
                RefundStatus = @RefundStatus,
                RefundTransactionId = @RefundTransactionId,
                RefundedOn = @RefundedOn,
                UpdatedOn = GETDATE()
            WHERE ID = @ID", con))
        {
            cmd.Parameters.Add("@PaymentStatus", SqlDbType.NVarChar, 100)
                .Value = (object)Convert.ToString(emd.PaymentStatus) ?? DBNull.Value;

            cmd.Parameters.Add("@GatewayTransactionId", SqlDbType.NVarChar, 200)
                .Value = (object)Convert.ToString(emd.GatewayTransactionId) ?? DBNull.Value;

            cmd.Parameters.Add("@RefundAmount", SqlDbType.Decimal)
                .Value = emd.RefundAmount == null
                    ? (object)DBNull.Value
                    : Convert.ToDecimal(emd.RefundAmount);

            cmd.Parameters["@RefundAmount"].Precision = 18;
            cmd.Parameters["@RefundAmount"].Scale = 2;

            cmd.Parameters.Add("@RefundStatus", SqlDbType.NVarChar, 100)
                .Value = (object)Convert.ToString(emd.RefundStatus) ?? DBNull.Value;

            cmd.Parameters.Add("@RefundTransactionId", SqlDbType.NVarChar, 200)
                .Value = (object)Convert.ToString(emd.RefundTransactionId) ?? DBNull.Value;

            cmd.Parameters.Add("@RefundedOn", SqlDbType.DateTime)
                .Value = emd.RefundedOn == null
                    ? (object)DBNull.Value
                    : Convert.ToDateTime(emd.RefundedOn);

            cmd.Parameters.Add("@ID", SqlDbType.Int)
                .Value = Convert.ToInt32(emd.Id);

            con.Open();

            int rows = cmd.ExecuteNonQuery();
        }
    }
}


}