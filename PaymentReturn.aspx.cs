using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;

public partial class PaymentReturn : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            VerifyPayment();
        }
    }
       private void VerifyPayment()
    {
        try
        {
            string paymentId =
                Request.Form["razorpay_payment_id"];

            string razorpayOrderId =
                Request.Form["razorpay_order_id"];

            string razorpaySignature =
                Request.Form["razorpay_signature"];

            if (string.IsNullOrEmpty(paymentId) ||
                string.IsNullOrEmpty(razorpayOrderId) ||
                string.IsNullOrEmpty(razorpaySignature))
            {
                lblStatus.Text = "Invalid Payment Response";
                return;
            }

            // Get original order ID from database
            // Do not trust browser's order ID directly.

            string orderId = GetOrderIdFromDatabase(razorpayOrderId);

            if (string.IsNullOrEmpty(orderId))
            {
                lblStatus.Text = "Order Not Found";
                return;
            }

            string secret = ConfigurationManager
                .AppSettings["RazorpayKeySecret"];

            bool isValid = ValidateHmacSha256(
                orderId + "|" + paymentId,
                secret,
                razorpaySignature
            );

            if (isValid)
            {
                // Razorpay se actual payment details fetch karein
                Dictionary<string, object> payment =
                    FetchRazorpayPayment(paymentId);

                string apiPaymentId =
                    Convert.ToString(payment["id"]);

                string apiOrderId =
                    Convert.ToString(payment["order_id"]);

                string paymentStatus =
                    Convert.ToString(payment["status"]);

                bool captured =
                    Convert.ToBoolean(payment["captured"]);

                int paidAmount =
                    Convert.ToInt32(payment["amount"]);

                string currency =
                    Convert.ToString(payment["currency"]);

                // Check payment details
                if (apiPaymentId == paymentId &&
                    apiOrderId == orderId &&
                    currency == "INR")
                {
                    // IMPORTANT:
                    // DB se original expected amount bhi fetch karein.
                    // paidAmount ko us amount (paise) se compare karein.

                    int expectedAmount = 0;

                    if (paidAmount == expectedAmount)
                    {
                        Updatetransaction(orderId, paymentStatus);

                        lblStatus.Text =
                            "Payment Successfully Completed!";
                    }
                    else
                    {
                        lblStatus.Text = "Payment Amount Mismatch!";
                    }
                }
                else if (paymentStatus == "authorized")
                {
                    lblStatus.Text =
                        "Payment Authorized. Capture Pending.";
                }
                else
                {
                    lblStatus.Text =
                        "Payment Not Captured. Status: " + paymentStatus;
                }
            }
            else
            {
                lblStatus.Text = "Invalid Payment Signature!";
            }
            
        }
        catch (Exception ex)
        {
            // Log exception in your server-side error log.
            lblStatus.Text = "Unable to verify payment.";
        }
    }

    public static bool ValidateHmacSha256(
        string message,
        string secret,
        string receivedSignature)
    {
        if (string.IsNullOrEmpty(message) ||
            string.IsNullOrEmpty(secret) ||
            string.IsNullOrEmpty(receivedSignature))
        {
            return false;
        }

        using (HMACSHA256 hmac = new HMACSHA256(
            Encoding.UTF8.GetBytes(secret)))
        {
            byte[] hash = hmac.ComputeHash(
                Encoding.UTF8.GetBytes(message));

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < hash.Length; i++)
            {
                sb.Append(hash[i].ToString("x2"));
            }

            string generatedSignature = sb.ToString();

            return SafeCompare(
                generatedSignature,
                receivedSignature.ToLowerInvariant()
            );
        }
    }

    private static bool SafeCompare(string a, string b)
    {
        if (a.Length != b.Length)
            return false;

        int result = 0;

        for (int i = 0; i < a.Length; i++)
        {
            result |= a[i] ^ b[i];
        }

        return result == 0;
    }

    private string GetOrderIdFromDatabase(string razorpayOrderId)
    {
        clsGatewayPayment emd = clsGatewayPayment.GetList
            .FirstOrDefault(x => x.OrderId == razorpayOrderId);

        return emd.OrderId;
    }
    private Dictionary<string, object> FetchRazorpayPayment(
    string paymentId)
    {
        string keyId = ConfigurationManager.AppSettings["RazorpayKeyId"];
        string secret = ConfigurationManager.AppSettings["RazorpayKeySecret"];

        string auth = Convert.ToBase64String(
            Encoding.ASCII.GetBytes(keyId + ":" + secret));

        string url = "https://api.razorpay.com/v1/payments/"
                     + Uri.EscapeDataString(paymentId);

        HttpWebRequest request =
            (HttpWebRequest)WebRequest.Create(url);

        request.Method = "GET";
        request.Headers.Add("Authorization", "Basic " + auth);
        request.ContentType = "application/json";
        request.Timeout = 30000;

        using (HttpWebResponse response =
            (HttpWebResponse)request.GetResponse())
        using (StreamReader reader =
            new StreamReader(response.GetResponseStream()))
        {
            string json = reader.ReadToEnd();

            JavaScriptSerializer serializer =
                new JavaScriptSerializer();

            return serializer.Deserialize<Dictionary<string, object>>(
                json);
        }
    }

    private void Updatetransaction(
        string orderid, string status)
    {
        var emd = clsGatewayPayment.GetList
            .FirstOrDefault(x => x.OrderId == orderid);

        if (emd == null)
            throw new Exception("Transaction not found.");

        // Do not downgrade an already-paid transaction.
        if (string.Equals(emd.PaymentStatus, "Paid",
            StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(status, "Paid",
                StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        emd.PaymentStatus = status;
        emd.UpdatedOn = DateTime.Now;
        emd.update_Data();

        lblAmount.Text = emd.Amount.ToString("0.00");
    }

    
}
