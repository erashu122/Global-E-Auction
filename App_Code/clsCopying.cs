using NLog;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using TechUtilities;

/// <summary>
/// Summary description for clsCopying
/// </summary>
/// <param name="GetLan"> set to true if want to get local(LAN) Connected ip address</param>
/// <summary>
/// This class hold the certificate and extract private key needed for e-signature 
/// </summary>
public class Cert
{

    #region Attributes

    private string path = "";
    private string password = "";
    /*private Org.BouncyCastle.Crypto.AsymmetricKeyParameter akp;
    private Org.BouncyCastle.X509.X509Certificate[] chain;*/
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    #endregion

    #region Accessors
    //public Org.BouncyCastle.X509.X509Certificate[] Chain
    public string Chain
    {
        get
        {
            return "";
            //chain; }
        }
    }
    // public Org.BouncyCastle.Crypto.AsymmetricKeyParameter Akp
    public string Akp
    {
        get
        {
            return "";
            //akp; }
        }
    }

    public string Path
    {
        get { return path; }
    }

    public string Password
    {
        get { return password; }
        set { password = value; }
    }
    #endregion

    #region Helpers
    public bool checkFile(string cpath, string cpassword)
    {
        try
        {/*
            Org.BouncyCastle.Pkcs.Pkcs12Store pk12;
            this.path = cpath;
            this.Password = cpassword;
            //First we'll read the certificate file
            pk12 = new Org.BouncyCastle.Pkcs.Pkcs12Store(new FileStream(this.Path, FileMode.Open, FileAccess.Read), this.password.ToCharArray());*/
            return true;
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            return false;
        }

    }
    private void processCert()
    {
        try
        {
            /* string alias = null;
             Org.BouncyCastle.Pkcs.Pkcs12Store pk12;

             //First we'll read the certificate file
             pk12 = new Org.BouncyCastle.Pkcs.Pkcs12Store(new FileStream(this.Path, FileMode.Open, FileAccess.Read), this.password.ToCharArray());

             //then Iterate throught certificate entries to find the private key entry
             IEnumerator i = pk12.aliases();
             while (i.MoveNext())
             {
                 alias = ((string)i.Current);
                 if (pk12.isKeyEntry(alias))
                     break;
             }

             this.akp = pk12.getKey(alias).getKey();
             X509CertificateEntry[] ce = pk12.getCertificateChain(alias);
             this.chain = new X509Certificate[ce.Length];
             for (int k = 0; k < ce.Length; ++k)
                 chain[k] = ce[k].getCertificate();*/

        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
        }
    }
    #endregion

    #region Constructors
    public Cert()
    { }
    public Cert(string cpath)
    {
        this.path = cpath;
        this.processCert();
    }
    public Cert(string cpath, string cpassword)
    {
        this.path = cpath;
        this.Password = cpassword;
        this.processCert();
    }
    #endregion

}

/// <summary>
/// This is a holder class for PDF metadata
/// </summary>
public class MetaData
{
    private Hashtable info = new Hashtable();

    public Hashtable Info
    {
        get { return info; }
        set { info = value; }
    }

    public string Author
    {
        get { return (string)info["Author"]; }
        set { info.Add("Author", value); }
    }
    public string Title
    {
        get { return (string)info["Title"]; }
        set { info.Add("Title", value); }
    }
    public string Subject
    {
        get { return (string)info["Subject"]; }
        set { info.Add("Subject", value); }
    }
    public string Keywords
    {
        get { return (string)info["Keywords"]; }
        set { info.Add("Keywords", value); }
    }
    public string Producer
    {
        get { return (string)info["Producer"]; }
        set { info.Add("Producer", value); }
    }

    public string Creator
    {
        get { return (string)info["Creator"]; }
        set { info.Add("Creator", value); }
    }

    public Hashtable getMetaData()
    {
        return this.info;
    }
    public byte[] getStreamedMetaData()
    {
        MemoryStream os = new System.IO.MemoryStream();
        iTextSharp.text.xml.xmp.XmpWriter xmp = new iTextSharp.text.xml.xmp.XmpWriter(os);
        xmp.Close();
        return os.ToArray();
    }
}


/// <summary>
/// this is the most important class
/// it uses iTextSharp library to sign a PDF document
/// </summary>
public class PDFSigner
{
    private string inputPDF = "";
    private string outputPDF = "";
    private Cert myCert;
    private MetaData metadata;

    public PDFSigner(string input, string output)
    {
        this.inputPDF = input;
        this.outputPDF = output;
    }

    public PDFSigner(string input, string output, Cert cert)
    {
        this.inputPDF = input;
        this.outputPDF = output;
        this.myCert = cert;
    }
    public PDFSigner(string input, string output, MetaData md)
    {
        this.inputPDF = input;
        this.outputPDF = output;
        this.metadata = md;
    }
    public PDFSigner(string input, string output, Cert cert, MetaData md)
    {
        this.inputPDF = input;
        this.outputPDF = output;
        this.myCert = cert;
        this.metadata = md;
    }

    public void Verify()
    {
    }


    public void Sign(string SigReason, string SigContact, string SigLocation, bool visible)
    {
        iTextSharp.text.pdf.PdfReader reader = new iTextSharp.text.pdf.PdfReader(this.inputPDF);
        //Activate MultiSignatures
        iTextSharp.text.pdf.PdfStamper st = iTextSharp.text.pdf.PdfStamper.CreateSignature(reader, new FileStream(this.outputPDF, FileMode.Create, FileAccess.Write), '\0', null, true);
        //To disable Multi signatures uncomment this line : every new signature will invalidate older ones !
        //PdfStamper st = PdfStamper.CreateSignature(reader, new FileStream(this.outputPDF, FileMode.Create, FileAccess.Write), '\0'); 

        //st.MoreInfo = this.metadata.getMetaData();
        st.XmpMetadata = this.metadata.getStreamedMetaData();
        iTextSharp.text.pdf.PdfSignatureAppearance sap = st.SignatureAppearance;

        //sap.SetCrypto(this.myCert.Akp, this.myCert.Chain, null, PdfSignatureAppearance.WINCER_SIGNED);
        sap.Reason = SigReason;
        sap.Contact = SigContact;
        sap.Location = SigLocation;
        if (visible)
            sap.SetVisibleSignature(new iTextSharp.text.Rectangle(100, 100, 250, 150), 1, null);

        st.Close();
    }

}
public class clsMail
{
    private static readonly NLog.Logger notificationLogger = NLog.LogManager.GetCurrentClassLogger();

    public static void QueueNotification(string to, string subject, string body, string sender)
    {
        try
        {
            System.Web.Hosting.HostingEnvironment.QueueBackgroundWorkItem(cancellationToken =>
            {
                if (!cancellationToken.IsCancellationRequested)
                    SendNotification(to, subject, body, sender);
            });
        }
        catch (InvalidOperationException ex)
        {
            notificationLogger.Error(ex, "Could not queue auction notification email.");
        }
    }

    public static void SendNotification(string to, string subject, string body, string sender)
    {
        try
        {
            SendMail(to, subject, body, sender);
        }
        catch (Exception ex)
        {
            notificationLogger.Error(ex, "Auction notification email failed.");
        }
    }

    public static void SendMail(
    string To,
    string Subject,
    string Body,
    string sender,
    string attachmentPath = null,
    string cc = null)
    {
        if (string.IsNullOrWhiteSpace(To))
            return;

        try
        {
            System.Net.ServicePointManager.SecurityProtocol =
                System.Net.SecurityProtocolType.Tls12;

            using (MailMessage message = new MailMessage())
            {
                message.From = new MailAddress(sender);
                message.To.Add(To);
                message.Subject = Subject;
                message.Body = Body;
                message.IsBodyHtml = true;

                // CC
                if (!string.IsNullOrWhiteSpace(cc))
                {
                    string[] ccEmails = cc.Split(
                        new[] { ',', ';' },
                        StringSplitOptions.RemoveEmptyEntries);

                    foreach (string email in ccEmails)
                    {
                        string emailAddress = email.Trim();

                        if (!string.IsNullOrEmpty(emailAddress))
                        {
                            message.CC.Add(emailAddress);
                        }
                    }
                }

                // Attachment
                if (!string.IsNullOrWhiteSpace(attachmentPath) &&
                    System.IO.File.Exists(attachmentPath))
                {
                    using (Attachment attachment =
                        new Attachment(attachmentPath))
                    {
                        attachment.Name =
                            Path.GetFileName(attachmentPath);

                        message.Attachments.Add(attachment);

                        using (SmtpClient emailClient =
                            new SmtpClient("mail.global-eauction.com"))
                        {
                            NetworkCredential SMTPUserInfo =
                                new NetworkCredential(
                                    sender,
                                    "vuayt$856@");

                            emailClient.UseDefaultCredentials = false;
                            emailClient.EnableSsl = false;
                            emailClient.Port = 25;
                            emailClient.Credentials = SMTPUserInfo;

                            emailClient.Send(message);
                        }
                    }
                }
                else
                {
                    // No attachment
                    using (SmtpClient emailClient =
                        new SmtpClient("mail.global-eauction.com"))
                    {
                        NetworkCredential SMTPUserInfo =
                            new NetworkCredential(
                                sender,
                                "vuayt$856@");

                        emailClient.UseDefaultCredentials = false;
                        emailClient.EnableSsl = false;
                        emailClient.Port = 25;
                        emailClient.Credentials = SMTPUserInfo;

                        emailClient.Send(message);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // IMPORTANT:
            // Don't silently swallow the exception.
            // Log it here.
            //
            // Example:
            // Log.Error(ex);

            throw;
        }
    }
    public static void SendbusinessMail(string To, string Subject, string Body, string sender)
    {
        if (!string.IsNullOrEmpty(To))
        {
            try

            {
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3;
                MailMessage message = new MailMessage(sender, To, Subject, Body);
                message.IsBodyHtml = true;
                SmtpClient emailClient = new SmtpClient("mail.global-eauction.com");
                System.Net.NetworkCredential SMTPUserInfo = new System.Net.NetworkCredential(sender, "vuayt$856@");
                emailClient.UseDefaultCredentials = false;
                emailClient.EnableSsl = false;
                emailClient.Port = 25;
                emailClient.Credentials = SMTPUserInfo;
                emailClient.Send(message);
            }
            catch
            {

            }
        }
    }
}

public class GenralFunction
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    public static string reverseString(string value)
    {
        char[] ar = value.ToCharArray();
        Array.Reverse(ar);
        return new string(ar);
    }
    public static void SendActiveMail(short inactive, string to, string userid)
    {
        string sub = "Global E-Auction : Id Activation/Deactivation Completed";
        var request = ConfigurationManager.AppSettings["BaseURL"];
        string body = "";
        if (inactive == 1)
            body = "Dear Sir, <br />Your ID has been activated at <a href='" + request + "'>Global E-Auction</a>.<br />You can login to your account at <a href='https://globaleauction.com/login.aspx'>Login Page at Global E-Auction</a> <br />using user id: " + userid + " and password used at the time of registration. <br><br> You can reset your password from : <a href='https://globaleauction.com/forgot.aspx'>Forgot Password</a> <br/><br>. Regards,<br />Administration Team,<br />Global E-Auction";
        else
            body = "Dear Sir, <br />Your user id: " + userid + " has been deactivated. Please contact us for further assistance. <br><br> Regards,<br />Administration Team,<br />Global E-Auction";
        clsMail.SendMail(to, sub, body, "care@global-eauction.com");

    }
    public static void writelogs(string log, string filename)
    {
        try
        {
            string txt3 = System.IO.File.ReadAllText(System.AppDomain.CurrentDomain.BaseDirectory + "/" + filename);
            System.IO.File.WriteAllText(System.AppDomain.CurrentDomain.BaseDirectory + "/" + filename, txt3 + "\n" + log);
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
        }
    }
    public static string GetMinifiedContent(string txt)
    {
        Regex regex = new Regex("(<.*?>\\s*)+", RegexOptions.Singleline);
        string resultText = regex.Replace(txt, " ").Trim();
        return resultText;
    }

    public static string EncryptString(string inputString, int dwKeySize, string xmlString)
    {
        // TODO: Add Proper Exception Handlers
        RSACryptoServiceProvider rsaCryptoServiceProvider =
                                      new RSACryptoServiceProvider(dwKeySize);
        rsaCryptoServiceProvider.FromXmlString(xmlString);
        int keySize = dwKeySize / 8;
        byte[] bytes = Encoding.UTF32.GetBytes(inputString);
        // The hash function in use by the .NET RSACryptoServiceProvider here 
        // is SHA1
        // int maxLength = ( keySize ) - 2 - 
        //              ( 2 * SHA1.Create().ComputeHash( rawBytes ).Length );
        int maxLength = keySize - 42;
        int dataLength = bytes.Length;
        int iterations = dataLength / maxLength;
        StringBuilder stringBuilder = new StringBuilder();
        for (int i = 0; i <= iterations; i++)
        {
            byte[] tempBytes = new byte[
                    (dataLength - maxLength * i > maxLength) ? maxLength :
                                                  dataLength - maxLength * i];
            Buffer.BlockCopy(bytes, maxLength * i, tempBytes, 0,
                              tempBytes.Length);
            byte[] encryptedBytes = rsaCryptoServiceProvider.Encrypt(tempBytes,
                                                                      true);
            // Be aware the RSACryptoServiceProvider reverses the order of 
            // encrypted bytes. It does this after encryption and before 
            // decryption. If you do not require compatibility with Microsoft 
            // Cryptographic API (CAPI) and/or other vendors. Comment out the 
            // next line and the corresponding one in the DecryptString function.
            Array.Reverse(encryptedBytes);
            // Why convert to base 64?
            // Because it is the largest power-of-two base printable using only 
            // ASCII characters
            stringBuilder.Append(Convert.ToBase64String(encryptedBytes));
        }
        return stringBuilder.ToString();
    }
    public static string NumToWords(double inputNumber)
    {
        string num = inputNumber.ToString("f2");
        int inputNo = int.Parse(num.Split('.')[0]);
        int inputNo1 = int.Parse(num.Split('.')[1]);
        string result = "";
        result = NumbersToWords(inputNo);
        if (inputNo1 != 0)
        {
            result = result.Replace(" and", "");
            result += " " + NumbersToWords(inputNo1) + " Paise";
        }
        return result + " Only";
    }
    private static string NumbersToWords(int inputNumber)
    {

        int inputNo = inputNumber;

        if (inputNo == 0) return "Zero";

        int[] numbers = new int[4];
        int first = 0;
        int u, h, t;

        System.Text.StringBuilder sb = new System.Text.StringBuilder();

        if (inputNo < 0)
        {
            sb.Append("Minus ");
            inputNo = -inputNo;
        }

        string[] words0 = {"" ,"One ", "Two ", "Three ", "Four ",
            "Five " ,"Six ", "Seven ", "Eight ", "Nine "};
        string[] words1 = {"Ten ", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ",
            "Fifteen ","Sixteen ","Seventeen ","Eighteen ", "Nineteen "};
        string[] words2 = {"Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ",
            "Seventy ","Eighty ", "Ninety "};
        string[] words3 = { "Thousand ", "Lakh ", "Crore " };

        numbers[0] = inputNo % 1000; // units
        numbers[1] = inputNo / 1000;
        numbers[2] = inputNo / 100000;
        numbers[1] = numbers[1] - 100 * numbers[2]; // thousands
        numbers[3] = inputNo / 10000000; // crores
        numbers[2] = numbers[2] - 100 * numbers[3]; // lakhs

        for (int i = 3; i > 0; i--)
        {
            if (numbers[i] != 0)
            {
                first = i;
                break;
            }
        }
        for (int i = first; i >= 0; i--)
        {
            if (numbers[i] == 0) continue;
            u = numbers[i] % 10; // ones
            t = numbers[i] / 10;
            h = numbers[i] / 100; // hundreds
            t = t - 10 * h; // tens
            if (h > 0) sb.Append(words0[h] + "Hundred ");
            if (u > 0 || t > 0)
            {
                if (h > 0 || i == 0) sb.Append("and ");
                if (t == 0)
                    sb.Append(words0[u]);
                else if (t == 1)
                    sb.Append(words1[u]);
                else
                    sb.Append(words2[t - 2] + words0[u]);
            }
            if (i != 0) sb.Append(words3[i - 1]);
        }
        return sb.ToString().TrimEnd();
    }
    public static string DecryptString(string inputString, int dwKeySize, string xmlString)
    {
        // TODO: Add Proper Exception Handlers
        RSACryptoServiceProvider rsaCryptoServiceProvider
                                 = new RSACryptoServiceProvider(dwKeySize);
        rsaCryptoServiceProvider.FromXmlString(xmlString);
        int base64BlockSize = ((dwKeySize / 8) % 3 != 0) ?
          (((dwKeySize / 8) / 3) * 4) + 4 : ((dwKeySize / 8) / 3) * 4;
        int iterations = inputString.Length / base64BlockSize;
        ArrayList arrayList = new ArrayList();
        for (int i = 0; i < iterations; i++)
        {
            byte[] encryptedBytes = Convert.FromBase64String(
                 inputString.Substring(base64BlockSize * i, base64BlockSize));
            // Be aware the RSACryptoServiceProvider reverses the order of 
            // encrypted bytes after encryption and before decryption.
            // If you do not require compatibility with Microsoft Cryptographic 
            // API (CAPI) and/or other vendors.
            // Comment out the next line and the corresponding one in the 
            // EncryptString function.
            Array.Reverse(encryptedBytes);
            arrayList.AddRange(rsaCryptoServiceProvider.Decrypt(
                                encryptedBytes, true));
        }
        return Encoding.UTF32.GetString(arrayList.ToArray(
                                  Type.GetType("System.Byte")) as byte[]);
    }
}
