using Newtonsoft.Json;
using NLog;
using Org.BouncyCastle.Asn1.X9;
using System;
using System.Activities;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.Remoting.Contexts;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TechUtilities;

public class clsCrypto
{
    public static string ComputeSHA256(string input)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(input);
            byte[] hashBytes = sha256.ComputeHash(inputBytes);
            return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
        }
    }
    
    public static string Encrypt(string i)
    {
        return Crypto.Encrypt(i.Trim());
    }
    public static string Decrypt(string i)
    {
        return i!=null?Crypto.Decrypt(i):null;
    }

    public static string Encrypt(string plainText, string key1, string key2)
    {
        // Truncate to valid AES key and IV sizes
        string truncatedKey = key1.Substring(0, 32); // 32 bytes = AES-256
        string truncatedIV = key2.Substring(0, 16);  // 16 bytes = AES IV

        byte[] keyBytes = Encoding.UTF8.GetBytes(truncatedKey);
        byte[] ivBytes = Encoding.UTF8.GetBytes(truncatedIV);
        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);

        using (Aes aes = Aes.Create())
        {
            aes.Key = keyBytes;
            aes.IV = ivBytes;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using (ICryptoTransform encryptor = aes.CreateEncryptor())
            {
                byte[] encryptedBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
                return Convert.ToBase64String(encryptedBytes); // Matches CryptoJS output
            }
        }
    }
    public static string Decrypt(string cipherText, string key1, string key2)
    {
        // Truncate to valid AES key and IV sizes
        string truncatedKey = key1.Substring(0, 32); // 32 bytes = AES-256
        string truncatedIV = key2.Substring(0, 16);  // 16 bytes = AES IV

        byte[] keyBytes = Encoding.UTF8.GetBytes(truncatedKey);
        byte[] ivBytes = Encoding.UTF8.GetBytes(truncatedIV);
        byte[] cipherBytes = Convert.FromBase64String(cipherText);

        using (Aes aes = Aes.Create())
        {
            aes.Key = keyBytes;
            aes.IV = ivBytes;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using (ICryptoTransform decryptor = aes.CreateDecryptor())
            {
                byte[] decryptedBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                return Encoding.UTF8.GetString(decryptedBytes);
            }
        }
    }

}
public static class Pagging
{
    public static int pageSize = 5;
    public static string CreatePaging(int curr, int total, string pagename)
    {
        string pageurl = "";
        /*
						<li class="page-item"><a class="page-link" href="#"><i class="fas fa-angle-left"></i></a></li>
						<li class="page-item active"><a class="page-link" href="#">1</a></li>
						<li class="page-item"><a class="page-link" href="#">2</a></li>
						<li class="page-item"><a class="page-link" href="#">3</a></li>
						<a class="page-link" href="#"><i class="fas fa-angle-right"></i></a>
					</ul>*/
        int totalpage = total / pageSize;
        if (total % pageSize > 0) totalpage++;
        string str = "<ul class='pagination float-right'>";
        if (curr == 1)
            str += "<li class='page-item'><a class='page-link' disabled href='#'><i class='fas fa-angle-left'></i></a></li>";
        else
        {
            pageurl = pagename + "?indx=" + (curr - 1).ToString();
            str += "<li class='page-item'><a class='page-link' href='" + pageurl + "'><i class='fas fa-angle-left'></i></a></li>";
        }
        if (curr <= totalpage)
        {
            pageurl = pagename + "?indx=" + curr.ToString();
            str += "<li class='page-item active'><a class='page-link' href='" + pageurl + "'>" + curr + "</a></li>";
        }
        if ((curr + 1) <= totalpage)
        {
            pageurl = pagename + "?indx=" + (curr + 1).ToString();
            str += "<li class='page-item'><a class='page-link' href='" + pageurl + "'>" + (curr + 1) + "</a></li>";
        }
        if ((curr + 2) <= totalpage)
        {
            pageurl = pagename + "?indx=" + (curr + 2).ToString();
            str += "<li class='page-item'><a class='page-link' href='" + pageurl + "'>" + (curr + 2) + "</a></li>";
        }
        if (curr == totalpage || totalpage == 0)
            str += "<li class='page-item'><a class='page-link' disabled href='#'><i class='fas fa-angle-right'></i></a></li></ul>";
        else
        {
            pageurl = pagename + "?indx=" + (curr + 1).ToString();
            str += "<li class='page-item'><a class='page-link' href='" + pageurl + "'><i class='fas fa-angle-right'></i></a></li></ul>";
        }
        if (totalpage == 0)
            str = "";
        return str;
    }


}

public class AppDetails
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    public static void ClearTextBoxes(Control p1)
    {
        foreach (Control ctrl in p1.Controls)
        {
            if (ctrl is TextBox)
            {
                TextBox t = ctrl as TextBox;

                if (t != null)
                {
                    t.Text = String.Empty;
                }
            }
            else
            {
                if (ctrl.Controls.Count > 0)
                {
                    ClearTextBoxes(ctrl);
                }
            }

        }
    }
    public static string GetResponse(string apiurl)
    {
        try
        {
            using (var webClient = new WebClient())
            {
                webClient.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/51.0.2704.103 Safari/537.36");
                var response = webClient.DownloadString(apiurl);
                return response;
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            return apiurl;
        }
       
    }



    public static string GetActiveUser()
    {
        try
        {
            if (HttpContext.Current.Request.Cookies["AA_User"] == null)
                return "";
            if (HttpContext.Current.Request.Cookies["AA_User"].Value == null)
                return "";
            return clsCrypto.Decrypt(HttpContext.Current.Request.Cookies["AA_User"].Value);
        }
        catch(Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            return "";
        }

    }

    public static string GetUserType()
    {
        try
        {

            if (HttpContext.Current.Request.Cookies["AA_Type"] == null)
                return "";
            if (HttpContext.Current.Request.Cookies["AA_Type"].Value == null)
                return "";
            return clsCrypto.Decrypt(HttpContext.Current.Request.Cookies["AA_Type"].Value);
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            return "";
        }

    }
    public static string GetUserName()
    {
        try
        {
            if (HttpContext.Current.Request.Cookies["AA_Name"] == null)
                return "";
            if (HttpContext.Current.Request.Cookies["AA_Name"].Value == null)
                return "";
            return clsCrypto.Decrypt(HttpContext.Current.Request.Cookies["AA_Name"].Value);
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            return "";
        }

    }
    public static string Getcurrency()
    {
        try
        {
            if (HttpContext.Current.Request.Cookies["currency"] != null)
            {
                return clsCrypto.Decrypt(HttpContext.Current.Request.Cookies["currency"].Value);
            }
            else
            {
                return "";
            }


        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            return "";
        }

    }

    public static string getMasterPage(string type)
    {
        string UserType = type;
        string s = "";
        switch (UserType.ToLower())
        {
            case "invigilator":
                s = "InvigilatorPage.master";
                break;
            case "customer":
            case "premiumuser":
                s = "CustomerPage.master";
                break;
            case "administrator":
                s = "AdminPage.master";
                break;
            case "client":
                s = "ClientPage.Master";
                break;
            case "subadmin":
                s = "subadmin.Master";
                break;
        }
        return s;
    }
    public static string getIndexPage(string type)
    {
        string UserType = type;
        string url = "index.aspx";
        switch (UserType.ToLower())
        {
            case "premiumuser":
            case "customer":
                url = "index-cust.aspx";
                break;
            case "invigilator":
                url = "index-invi.aspx";
                break;
            case "administrator":
                url = "index.aspx";
                break;
            case "client":
                url = "Index-Client.aspx";
                break;
            case "subadmin":
                url = "Index-subadmin.aspx";
                break;
        }
        return url;
    }
}

public class SystemDetails
{

    static string Decrypt1(string a)
    {
        if (a == "")
            return "";

        char[] ch = a.ToCharArray();
        string str = "";
        for (int i = 0; i < ch.Length; i += 2)
        {
            int num = 0, tnum = 0;
            switch (ch[i])
            {

                case 'q': num = 15; break;
                case 'j': num = 14; break;
                case 'd': num = 13; break;
                case 'g': num = 12; break;
                case 'h': num = 11; break;
                case 't': num = 10; break;
                default: num = Convert.ToInt32(ch[i].ToString()); break;
            }
            tnum += num * 16;
            switch (ch[i + 1])
            {
                case 'q': num = 15; break;
                case 'j': num = 14; break;
                case 'd': num = 13; break;
                case 'g': num = 12; break;
                case 'h': num = 11; break;
                case 't': num = 10; break;
                default: num = Convert.ToInt32(ch[i + 1].ToString()); break;

            }
            tnum += num;

            str += (char)tnum;
        }
        return str;
    }
    public static string GetConnectionString
    {
        get
        {
            string txt = System.Configuration.ConfigurationManager.ConnectionStrings["geanew1ConnectionString"].ConnectionString;
            return txt;
        }
    }
    public static DateTime IndiaNow
    {
        get
        {
            return DateTime.UtcNow.AddHours(5).AddMinutes(30);
        }
    }
    public static string GetUser_IP()
    {
        bool GetLan = false;
        string VisitorsIPAddr = string.Empty;
        if (HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null)
        {
            VisitorsIPAddr = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"].ToString();
        }
        else if (HttpContext.Current.Request.UserHostAddress.Length != 0)
        {
            VisitorsIPAddr = HttpContext.Current.Request.UserHostAddress;
        }
        if (string.IsNullOrEmpty(VisitorsIPAddr) || VisitorsIPAddr.Trim() == "::1")
        {
            GetLan = true;
            VisitorsIPAddr = string.Empty;
        }

        if (GetLan && string.IsNullOrEmpty(VisitorsIPAddr))
        {
            //This is for Local(LAN) Connected ID Address
            string stringHostName = Dns.GetHostName();
            //Get Ip Host Entry
            IPHostEntry ipHostEntries = Dns.GetHostEntry(stringHostName);
            //Get Ip Address From The Ip Host Entry Address List
            IPAddress[] arrIpAddress = ipHostEntries.AddressList;

            try
            {
                VisitorsIPAddr = arrIpAddress[arrIpAddress.Length - 2].ToString();
            }
            catch
            {
                try
                {
                    VisitorsIPAddr = arrIpAddress[0].ToString();
                }
                catch
                {
                    try
                    {
                        arrIpAddress = Dns.GetHostAddresses(stringHostName);
                        VisitorsIPAddr = arrIpAddress[0].ToString();
                    }
                    catch
                    {
                        VisitorsIPAddr = "127.0.0.1";
                    }
                }
            }

        }



        return VisitorsIPAddr;
    }
    public static string readCookie(string cookieName)
    {
        if (HttpContext.Current.Request.Cookies[cookieName] != null)
            if (HttpContext.Current.Request.Cookies[cookieName].Value != null)
                return HttpContext.Current.Request.Cookies[cookieName].Value;


        return "";
    }
}
public class ClientScripts
{
    public static clsWindow Window = new clsWindow();
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    public static void Alert(string message)
    {
        Page page = HttpContext.Current.CurrentHandler as Page;
        string myScript = "alert('" + message + "');";
        ScriptManager.RegisterStartupScript(page, page.GetType(), "MyScript", myScript, true);
    }
    public static void AlertandReload(string message)
    {
        Page page = HttpContext.Current.CurrentHandler as Page;
        string safeMessage = message.Replace("'", "\\'").Replace("\n", "\\n").Replace("\r", "");
        string myScript = "<script type=\"text/javascript\">alert('" + safeMessage + "'); window.location.href = window.location.href;</scr" + "ipt>";
        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.Write(myScript);
        HttpContext.Current.ApplicationInstance.CompleteRequest();
    }
    public static void TimeAlert(string message)
    {
        Page page = HttpContext.Current.CurrentHandler as Page;
        string myScript = "setTimeout(function() { alert('" + message + "');}, 2000);";
        ScriptManager.RegisterStartupScript(page, page.GetType(), "MyScript", myScript, true);
    }
    public static void Call(string func_name)
    {
        Page page = HttpContext.Current.CurrentHandler as Page;
        //string myScript = "window.open('" + url + "','_blank','toolbar=no, scrollbars=yes, resizable=yes, top=500, left=500, width=400, height=400');";
        ScriptManager.RegisterStartupScript(page, page.GetType(), "MyScript", func_name, true);
    }
    public static string getHeader()
    {
        string header = @"<div style='width: 100%; font-family:serif'>
                <div style='background-color:#336699;width: 100%; height:30px;'>&nbsp;</div>
                <table style='width:100%;'>
                    <tr>
                        <td style='width:90px;vertical-align: top;'>
                            <img src='_imagepath' style='height:100px; padding-top:10px;' alt='Global E-Auction' />
                        </td>
                        <td>
                            <div style='width:100%; padding:10px 20px;'>

                                <p style='text-align:center;font-family:serif;color:black;line-height: 150%;'>
                                    <b style='font-size:14px'>Confidential</b>
                                    <br/>
                                    <b style='font-size:16px'>“This is a proprietary document of Global E-Auctions and E-Procurement”</b>
                                    <br/>
                                    <b style='font-size:14px'>Write to us at : <span style='color:blue'>operation@global-eauction.com</span></b>
        <br /><b>“In our E-Auctions SUCCESS Speaks Louder ...........”</b>
                                </p>
                                                 </div>
                        </td>
                    </tr>
                </table>

        </div>";
        return header;
    }

    public static string getHeaderExcel()
    {
        //string header = "<img src='_imagepath' style='height: 60px; ' /><br/>&nbsp;<br/><br/><br/><div style='margin-top:10px; width:750px; background-color:#336699; padding:5px; '> <h3 style='color: white; margin:0px; padding:0px; text-align: center;'>CONFIDENTIAL</h3></div>";
        string header = @"<div style='width: 100%; font-family:serif'>
            <img src='_imagepath' style='height:50px; float:left; padding-top:10px; padding-left:10px;' alt='Global E-Auction' />
            <div style='width:100%; position: absolute; padding:10px 20px; '>

                <p style='text-align:center;font-family:times new roman;font-size: 20px;color:black;line-height: 150%;'>
                    <b>Confidential</b>
                    <br/>
                    “This is a proprietary document of Global E-Auctions and E-Procurement”
                    <br/>
                    Write to us at : <span style='color:blue'>operation@global-eauction.com</span>
                </p>
                <p style='text-align:center;color:green;font-family:times new roman;font-size: 20px;'><b>“In our E-Auctions SUCCESS Speaks Louder ...........”</b></p>
            </div>";
        return header;
    }

    public static string getFooter()
    {
        //string header = "<img src='_imagepath' style='height: 60px; ' /><br/>&nbsp;<br/><br/><br/><div style='margin-top:10px; width:750px; background-color:#336699; padding:5px; '> <h3 style='color: white; margin:0px; padding:0px; text-align: center;'>CONFIDENTIAL</h3></div>";
        string header = @"<br/><br/><br/><br/><p style='text-align:left; font-family:serif;font-size: 20px;color:black'>
                            <b style='color:black;font-size: 16px;'>Our Reference Websites :</b><br/>
                            <b style='color:blue;font-size: 16px;'>www.globaleauction.com</b><b style='color:black;font-size: 12px;'> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; :&nbsp;&nbsp;For all types of E-Auctions</b><br/>
                            <b style='color:blue;font-size: 16px;'>www.global-eauction.com </b><b style='color:black;font-size: 12px;'> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp; For all types of E-Auctions</b><br/>
                            <b style='color:blue;font-size: 16px;'>www.globaleauctions.in</b><b style='color:black;font-size: 12px;'> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:&nbsp; For Logistics and Bank E-Auctions</b><br/>
                            <b style='color:blue;font-size: 16px;'>www.instituteforecommerce.com</b><b style='color:black;font-size: 12px;'>&nbsp;:&nbsp; For imparting training on E-Commerce</b>
                        </p>
                        <p style='text-align:center;font-family:serif;font-size: 15px;color:black'><b>AUTHORISED SIGNATORY</b></p>
                        <p style='text-align:center;font-family:serif;font-size: 20px;color:black'><b>*Note:</b> This is a computer generated report and doesn't require signature</p> 
                        <p style='text-align:right'>" + DateTime.Now.ToString("ddd, dd-MMM-yyyy hh:mm tt") + "</p>";
        return header;
    }
    public static string SetCaptchaText()
    {
        Random oRandom = new Random();
        int iNumber = oRandom.Next(100000, 999999);
        var chars = iNumber.ToString();//"ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var random = new Random();
        var result = new string(Enumerable.Repeat(chars, 6).Select(s => s[random.Next(s.Length)]).ToArray());
        return result.ToString();
    }
    public static string getCurrency()
    {
        return "Rs. ";
    }

    public static void sendregistermailbody(string name, string number, string email)
    {
        string sub = "Global E-Auction : Id Registered";
        var request = ConfigurationManager.AppSettings["BaseURL"];
        string body = "Dear " + name + ",<br>We are pleased to inform you that your registration with Global E Auction Pvt Ltd has been successfully completed.<br><br>Once your account is activated, you can log in using the following link: <a href='" + request + "'>" + request + "</a>.<br />Thank you for choosing Global E Auction Pvt Ltd. <br><br>Thanks & Regards,<br>Team, Global E Auction.";

        clsMail.SendbusinessMail(email, sub, body, "care@global-eauction.com");
    }
    //public static void sendactivemailbody(string name, string number, string email)
    //{
    //    string sub = "Global E-Auction : Id Registered";
    //    string body = "Dear " + name + ",<br>Congratulations! Your registration with Global E Auction Pvt Ltd has been successfully completed.<br>You can login at our website https://globaleauction.com”<br>If you have any questions, feel free to contact us at " + number + " or " + email + ".<br>Thank you for choosing Global E Auction Pvt Ltd<br>Thanks & Regards,<br>Team, Global E Auction.";

    //    clsMail.SendMail(email, sub, body, "support@global-eauction.com");
    //}
    public void writelogs(string log)
    {
        try
        {
            string txt3 = System.IO.File.ReadAllText(System.AppDomain.CurrentDomain.BaseDirectory + "/conn.txt");
            System.IO.File.WriteAllText(System.AppDomain.CurrentDomain.BaseDirectory + "/conn.txt", txt3 + "\n" + log);
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
        }
    }
}
public class clsWindow
{
    public void Open(string url)
    {
        Page page = HttpContext.Current.CurrentHandler as Page;
        string myScript = "var myPopup = window.open('" + url + "','_blank','toolbar=no, scrollbars=yes, resizable=yes, top=0, left=0, width=' + screen.availWidth + ', height=' + screen.availHeight-50 + '');if(!myPopup)alert('a popup was blocked. please make an exception for this site in your popup blocker and try again');";
        ScriptManager.RegisterStartupScript(page, page.GetType(), "MyScript", myScript, true);
    }
}
public class DscImplementation
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    private static readonly HttpClient client = new HttpClient();

    public static Responsed CallApiAsync(string token = null)
    {
        Responsed data1 = null;
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "http://127.0.0.1:1620");
            var content = new StringContent("{\r\n\"request\": {\r\n\"command\": \"pkiNetworkCertAuth\",\r\n\"ts\": \"\",\r\n        \"txn\": \"\",\r\n        \"token\":\"" + token + "\",\r\n        \"certificate\": {\r\n            \"attribute\": [\r\n                \"AP=1\",\r\n                \"CN=\",\r\n                \"SN=\",\r\n                \"TC=SG\"\r\n            ]\r\n        }\r\n    }\r\n}\r\n", null, "application/json");
            request.Content = content;
            HttpResponseMessage response = client.SendAsync(request).Result;  // Synchronous call
            response.EnsureSuccessStatusCode();
            string data2 = response.Content.ReadAsStringAsync().Result;
            data1 = JsonConvert.DeserializeObject<Responsed>(data2);

            return data1;
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            return data1;
        }
    }
    public static string GetdscToken()
    {
        try
        {
            HttpClientHandler handler = new HttpClientHandler
            {
                SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13,
                UseProxy = false,
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true  // ⚠️ For testing only
            };

            using (HttpClient client = new HttpClient(handler))
            {
                var request = new HttpRequestMessage(HttpMethod.Post, "https://www.pki.network/api/v1.0/generatekey");
                request.Headers.Add("authtoken", "68F490F29998CA595CFED34CBC1C411CB324CA7A");

                HttpResponseMessage response = client.SendAsync(request).Result;  // Synchronous call
                response.EnsureSuccessStatusCode();

                return response.Content.ReadAsStringAsync().Result;
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            return "An error occurred while generating the DSC token. Please try again later.";

        }
    }
    public static string GetsignedPDF(string base64file)
    {
        try
        {
            HttpClientHandler handler = new HttpClientHandler
            {
                SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13,
                UseProxy = false,
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true  // ⚠️ For testing only
            };

            var payload = new
            {
                request = new
                {
                    command = "pkiNetworkSign",
                    ts = DateTime.UtcNow.ToString("o"),
                    txn = "",
                    token = GetdscToken(), // Backend will insert token
                    certificate = new
                    {
                        attribute = new string[] { "AP=1", "CN=", "SN=", "TC=SG" }
                    },
                    file = new
                    {
                        attribute = new string[] { "type=pdf" }
                    },
                    pdf = new
                    {
                        page = "last",
                        cood = "10,10",
                        size = "180,100",
                        invisiablesign = "no",
                        greentick = "yes",
                        enableltv = "yes",
                        enabletimestamp = "yes",
                        Lock = "yes"
                    },
                    data = base64file
                }
            };

            string jsonPayload = JsonConvert.SerializeObject(payload);
            string apiUrl = "http://127.0.0.1:5000/sign-pdf";

            using (HttpClient client = new HttpClient(handler))
            {
                HttpContent content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                if (response.IsSuccessStatusCode)
                {
                    string responseBody = response.Content.ReadAsStringAsync().Result;
                    return responseBody;
                }
                else
                {
                    Console.WriteLine("API request failed with status code: " + response.StatusCode);
                    return null;
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            return "An error occurred while signing the PDF. Please try again later.";
        }
    }

  
    public static StringAndInt VerifyDSC(string base64String)
    {
        logger.Info("VerifyDSC Page Start.");
        string commonName = "", publickey = "", certificate = "", expire = "", serialNumber = "";
        int i = 0;
        try
        {
            if (!string.IsNullOrEmpty(base64String))
            {
                byte[] data = Convert.FromBase64String(base64String);
                X509Certificate2 cert = new X509Certificate2(data);


                if (cert != null)
                {
                    logger.Info("547------------");
                    commonName = cert.GetNameInfo(X509NameType.SimpleName, false);
                    publickey = Convert.ToBase64String(cert.GetPublicKey());
                    certificate = Convert.ToBase64String(cert.RawData, Base64FormattingOptions.InsertLineBreaks);
                    expire = cert.NotAfter.ToString("yyyy-MM-dd HH:mm:ss");
                    serialNumber = cert.SerialNumber;
                    // Verify certificate validity
                    try
                    {
                        if (cert.Verify() || cert.NotAfter >= DateTime.Now)
                        {
                            i = 3;
                        }
                        else
                        {
                            i = 2;
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.Info("552------------" + ex.Message);
                        i = 1;
                    }


                }
            }

        }
        catch (Exception ex)
        {
            logger.Info("559------------" + ex.Message);
        }

        return new StringAndInt { MyString = commonName, MyInt = i, publickey = publickey, certificate = certificate, expiredate = expire, serialNumber = serialNumber };

    }

}
public class Attribute
{
    public string Name { get; set; }
}

public class File
{
    public Attribute Attribute { get; set; }
}

public class ResponseData
{
    public string Command { get; set; }
    public string Ts { get; set; }
    public string Mac { get; set; }
    public string Txn { get; set; }
    public string Status { get; set; }
    public File File { get; set; }
    public string Data { get; set; }
}

public class Responsed
{
    public ResponseData Response { get; set; }
}

public struct StringAndInt
{
    public string MyString { get; set; }
    public int MyInt { get; set; }
    public string publickey { get; set; }
    public string certificate { get; set; }
    public string expiredate { get; set; }
    public string serialNumber { get; set; }
}


