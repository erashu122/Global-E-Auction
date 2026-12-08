using NLog;
using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Diagnostics;
using System.Activities;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Remoting.Contexts;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;


public partial class login : System.Web.UI.Page
{
    public string key1 = "", key2 = "";
    private static readonly string key3 = "607490BE-18CA-43D7-B11A-57E2621B";
    private static readonly string key4 = "2D59831C-78AC-42";
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();

    private string _requestIp;
    private bool _failureLoaded;
    private clsLoginFail _requestFailure;

    private string RequestIp
    {
        get { return _requestIp ?? (_requestIp = SystemDetails.GetUser_IP()); }
    }

    private clsLoginFail GetRequestFailure()
    {
        if (!_failureLoaded)
        {
            Stopwatch sw = Stopwatch.StartNew();
            _requestFailure = clsLoginFail.GetList.Find(c => c.UserSystem == RequestIp);
            _failureLoaded = true;
            logger.Info("PERF - LoginFail lookup: " + sw.ElapsedMilliseconds + " ms");
        }
        return _requestFailure;
    }

    protected void Page_PreInit(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        Stopwatch total = Stopwatch.StartNew();
        try
        {

            if (Session["CSRFToken"] == null)
            {
                Session["CSRFToken"] = Guid.NewGuid().ToString();
            }
            if (!IsPostBack)
            {
                
                txtUser.Value = "";
                txtPwd.Value = "";

                if (Request.Cookies["AA_User"] != null && Request.Cookies["AA_Type"] != null)
                {
                    if ((AppDetails.GetActiveUser() != "") && (AppDetails.GetUserType() != ""))
                    {
                        string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
                        if (string.IsNullOrEmpty(type))
                        {
                            var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
                            type = rg.UserType;
                        }
                        var userLog = clsUserLog.GetLatestLogForUser(Convert.ToInt64(AppDetails.GetActiveUser()));
                        if (userLog.Logintoken != null)
                        {
                            Response.Redirect(AppDetails.getIndexPage(type),false);
                            return;
                        }
                        else
                        {
                            ClearCookies();
                        }
                    }

                }
            }
            key1 = "607490BE-18CA-43D7-B11A-57E2621B";
            key2 = "2D59831C-78AC-42";
            
            clsLoginFail fail = GetRequestFailure();
            if (fail != null)
            {
                if (fail.Attempt > 2)
                    ClientScripts.Call("window.parent.location.href='Blocked.aspx';");
                if (fail.Attempt != 0)
                    lblLoginFail.Text = "You have Attempt for " + fail.Attempt.ToString() + " times out 3. After 3 failed logins, Your Accounts will be blocked.";
            }
            if (!IsPostBack)
            {
                Response.Cookies["Captcha"].Value = ClientScripts.SetCaptchaText();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.ToString());
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
            return;
        }
        finally
        {
            logger.Info("PERF - Login Page_Load: " + total.ElapsedMilliseconds + " ms");
        }
    }

    protected void btnrefresh_Click(object sender, EventArgs e)
    {
        Response.Cookies["Captcha"].Value = ClientScripts.SetCaptchaText();
    }
    // Retained for compatibility with existing page markup.
    protected void fill_Grid() { }

    private void ClearCookies()
    {

        HttpCookie cookies = new HttpCookie("AA_User");
        if (cookies != null)
        {
            cookies.Expires = DateTime.Now.AddDays(-1);
                Response.Cookies.Add(cookies);
            Request.Cookies.Remove("AA_User");
        }
    }
    protected void btnLogin_Click(object sender, EventArgs e)
    {
        Stopwatch total = Stopwatch.StartNew();
        try
        {
            logger.Info("Login Page Start.");
            if (Request.Cookies["Captcha"] == null ||
                string.IsNullOrEmpty(Request.Cookies["Captcha"].Value) ||
                Request.Cookies["Captcha"].Value != txtCaptcha.Value)
            {
                ClientScripts.Alert("Invalid Captcha! Please Try Again");
                btnrefresh_Click(sender, e);
                return;
            }

            //StringAndInt valid = DscImplementation.VerifyDSC(HiddenField2.Value);
            //logger.Info("validate DSC" + valid.MyInt);
            //if (valid.MyInt > 2)
            //{

                List<LoginUser> lst;
                if (Application["Login"] == null)
                {
                    lst = new List<LoginUser>();
                }
                else
                    lst = (List<LoginUser>)Application["Login"];
                LoginUser l = new LoginUser();

                clsUserLog log = new clsUserLog();
                Stopwatch lookup = Stopwatch.StartNew();
                clsLogin login = clsLogin.GetList.Find(c => c.UserName == txtUser.Value.Trim());
                logger.Info("PERF - Login user lookup: " + lookup.ElapsedMilliseconds + " ms");
                string userip = RequestIp;
                clsLoginFail fail = GetRequestFailure();

                //clsCertificate cc = (login != null) ? clsCertificate.GetList.Where(x => x.UserId == login.UserId).FirstOrDefault() : null;
            //    if (login != null && (login.LoginOnce == null || login.LoginOnce == 0) && (login.UserType == "administrator" ||
            //login.UserType == "client" || login.UserType == "invigilator" || login.UserType == "SubAdmin"))
            //    {
            //        if (clsCertificate.GetList.Exists(x => x.CertificatePath == valid.certificate && x.UserId != login.UserId))
            //        {
            //            ClientScripts.Alert("This certificate is used with other account.");
            //            btnrefresh_Click(sender, e);
            //            return;
            //        }
            //        if (cc != null)
            //        {
            //            cc.delete_Data();
            //        }
            //        cc = new clsCertificate();
            //        cc.ActiveUser = login.ActiveUser;
            //        cc.UserSystem = SystemDetails.GetUser_IP();
            //        cc.Alias = valid.MyString;
            //        cc.CertificatePath = valid.certificate;
            //        cc.Expiry = Convert.ToDateTime(valid.expiredate);
            //        cc.Type = "Token";
            //        cc.UserId = login.UserId;
            //        cc.insert_Data();
            //    }
                if (fail == null)
                {
                    fail = new clsLoginFail();
                    fail.Attempt = 0;
                    if (login != null)
                        fail.UserID = Convert.ToDecimal(login.UserId);
                }
                if (login == null)
                {
                    
                    fail.Attempt++;

                    lblLoginFail.Text = "You have Attempt for " + fail.Attempt.ToString() + " times out 3. After 3 failed logins, Your Accounts will be blocked.";

                    if (fail.Attempt == 1)
                        fail.insert_Data();
                    else
                        fail.update_Data();

                    if (fail.Attempt >= 3)
                        ClientScripts.Call("window.parent.location.href='Blocked.aspx';");
                    btnrefresh_Click(sender, e);
                    ClientScripts.Alert("Invalid User Details" + txtUser.Value);
                    logger.Info("Invalid User Details");
                    return;
                }

                log.LogStatus = "Login Failed Due to Invalid ID : " + txtUser.Value;
                log.UserID = login.UserId;
                log.UserSystem = userip;
                lookup.Restart();
                clsRegister reg = clsRegister.GetList.Find(c => c.EmailId == log.UserName);
                logger.Info("PERF - Register lookup: " + lookup.ElapsedMilliseconds + " ms");
                logger.Info(log.LogStatus);
                if (reg != null && reg.ExpiryDate.Date < DateTime.Now.Date)
                {

                    ClientScripts.Alert("Your Subscription has expired. Please renew you membership.");
                    btnrefresh_Click(sender, e);
                    return;

                }
            if (txtPwd.Value.Trim().Length < 64)
            {
                txtPwd.Value = clsCrypto.ComputeSHA256(txtPwd.Value.Trim());
            }
            if (login.Password == txtPwd.Value.Trim() || login.DefaultPassword == txtPwd.Value.Trim())
                {

                    //if (cc != null && valid.MyString == cc.Alias && valid.certificate == cc.CertificatePath)
                    //{

                        if (login.UserType == "PremiumUser")
                        {
                            clsPremiumUser u = clsPremiumUser.GetList.Find(c => c.UserID == login.UserId);
                            if (u == null || u.EndDate.Value.Date < DateTime.Now.Date)
                            {
                                if (u != null)
                                {
                                    u.Expired = true;
                                    u.update_Data();
                                }
                                login.UserType = "Customer";
                                login.update_Data();
                            }
                        }
                        log.LogStatus = "Login";
                        //log.DSC_Name = valid.MyString;
                        //log.DSC_Snumber = valid.serialNumber;
                        log.Logintoken = Guid.NewGuid();
                        log.insert_Data();
                        l.loginTime = DateTime.Now;
                        l.PersonName = login.PersonName;
                        l.userid = login.UserId.Value.ToString();
                        l.username = login.UserName;
                        l.IPAddress = userip;
                        lst.Add(l);
                        LoginUser.checkActiveUsers(lst);
                        Application["Login"] = lst;
                        logger.Info("Login successfully------------" + txtUser.Value);
                        Response.Cookies["AA_Name"].Value = clsCrypto.Encrypt(login.UserName);
                        Response.Cookies["AA_User"].Value = clsCrypto.Encrypt(login.UserId.ToString());
                        Response.Cookies["AA_Type"].Value = clsCrypto.Encrypt(login.UserType);
                        if (reg != null)
                        {
                            Response.Cookies["currency"].Value = clsCrypto.Encrypt(reg.currency_type);
                            Response.Cookies["currency"].Expires = SystemDetails.IndiaNow.AddHours(6);
                        }

                        Response.Cookies["AA_Name"].Expires = SystemDetails.IndiaNow.AddHours(6);
                        Response.Cookies["AA_User"].Expires = SystemDetails.IndiaNow.AddHours(6);
                        Response.Cookies["AA_Type"].Expires = SystemDetails.IndiaNow.AddHours(6);

                        login.LoginOnce = 1;
                        fail.delete_Data();
                        login.update_Data();
                        string redir = Request.QueryString["aspxerrorpath"];
                        if (redir != null)
                        {
                            redir = redir.Replace("/", "");
                            Response.Redirect(redir);
                        }

                        redir = Request.QueryString["requestURL"];
                        if (redir != null)
                        {
                            redir = redir.Replace("/", "");
                            Response.Redirect(redir);
                        }
                        Response.Redirect(AppDetails.getIndexPage(AppDetails.GetUserType()), false);
                        HttpContext.Current.ApplicationInstance.CompleteRequest();
                    //}
                    //else
                    //{
                    //    ClientScripts.Alert("DSC not matched");
                    //    Response.Cookies["Captcha"].Value = ClientScripts.SetCaptchaText();
                    //    return;
                    //}
                }
                else
                {
                    fail.UserID = log.UserID.Value;
                    log.LogStatus = "Login Failed Due to Incorrect Password. Id=" + txtUser.Value;
                    logger.Info("Login Failed Due to Incorrect Username/Password.Id = " + txtUser.Value);
                    fail.Attempt++;
                    log.insert_Data();
                    lblLoginFail.Text = "You have Attempt for " + fail.Attempt.ToString() + " times out 3. After 3 failed logins, Your Accounts will be blocked.";

                    if (fail.Attempt == 1)
                        fail.insert_Data();
                    else
                        fail.update_Data();

                    if (fail.Attempt >= 3)
                        ClientScripts.Call("window.parent.location.href='Blocked.aspx';");
                    btnrefresh_Click(sender, e);
                    ClientScripts.Alert("Invalid Login Details");
                }
            //}
            //else
            //{
            //    logger.Info("Login Failed Due to invalid DSC.Id = " + txtUser.Value);
            //    string message = (valid.MyInt > 1) ? "DSC Invalid" : (valid.MyInt > 0 ? "Please try Again" : "No certificate Found");
            //    ClientScripts.Alert(message);
            //    Response.Cookies["Captcha"].Value = ClientScripts.SetCaptchaText();
            //    return;

            //}
        }
        catch (Exception ex)
        {
            logger.Error(ex.ToString());
            ClientScripts.Alert("An error occurred while processing the button click.");
        }
        finally
        {
            logger.Info("PERF - Login button: " + total.ElapsedMilliseconds + " ms");
        }
    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        txtPwd.Value = "";
        txtUser.Value = "";
        txtCaptcha.Value = "";
        Response.Cookies["Captcha"].Value = ClientScripts.SetCaptchaText();
    }




}