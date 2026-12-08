using NLog;
using NLog.Fluent;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TechUtilities;

public partial class Forgot : System.Web.UI.Page
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    { }
        
    
    protected void btnLogin_Click(object sender, EventArgs e)
    {
        try
        {
            clsLogin login = clsLogin.GetList.Find(c => c.UserName == txtUser.Value);
            if (login.UserId == 0)
            {
                logger.Info("Invalid Id! Please Mention Email Id Registered with Global E-Auction:"+ txtUser.Value);
                ClientScripts.Alert("Invalid Id! Please Mention Email Id Registered with Global E-Auction");
                return;
            }
            List<clsLoginFail> faillog = clsLoginFail.GetList.FindAll(c => c.UserSystem == SystemDetails.GetUser_IP());
            if (faillog.Count() == 0)
            {
                logger.Info("This IP is Not Blocked Yet. You can continue to Login and Enjoy Our Services:" + txtUser.Value);
                ClientScripts.Alert("This IP is Not Blocked Yet. You can continue to Login and Enjoy Our Services.");
                return;
            }
            else if (faillog[0].Attempt < 3)
            {
                ClientScripts.Alert("This IP is Not Blocked Yet. You can continue to Login and Enjoy Our Services. You have " + (3 - faillog[0].Attempt) + " Chances left for Login.");
                return;
            }
            clsRequestUnblock req = new clsRequestUnblock();
            req.ReadStatus = 0;
            req.UserID = login.UserId;
            req.UserSystem = SystemDetails.GetUser_IP();
            if (!clsRequestUnblock.GetList.Exists(c => c.UserSystem == req.UserSystem))
            {
                req.insert_Data();
                ClientScripts.Alert("Data Saved Successfully");
                txtUser.Value = "";
            }
            else
                ClientScripts.Alert("Request is already Sent. Please Wait For Administrator to Respond.");
        }
        catch(Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while login. Please try again later.");
        }
    }
    protected void btnanother_Click(object sender, EventArgs e)
    {
        MV1.ActiveViewIndex = 1;
    }
    protected void btnNewPwd_Click(object sender, EventArgs e)
    {
        try
        {
            clsLogin login = clsLogin.GetList.Find(c => c.UserName == txtemail.Value);
            if (login == null || login.UserId == 0)
            {
                logger.Info("This Email is not Registered With Us. Please Check Again:" + txtUser.Value);
                ClientScripts.Alert("This Email is not Registered With Us. Please Check Again");
                return;
            }
            clsPwdReset reset = clsPwdReset.GetList.Find(c => c.UserId == login.UserId);

            if (reset != null)
            {
                ClientScripts.Alert("Request Has been already sent to Site Administrator.");
                return;
            }

            clsPwdReset pwd = new clsPwdReset();
            pwd.UserId = login.UserId;
            pwd.Messgae = SanitizeInput.SanitizeText(txtmsg.Value);

            pwd.insert_Data();
            logger.Info("Reset Request sent to Site Administrator:" + txtUser.Value);
            ClientScripts.Call("alert('Reset Request sent to Site Administrator.');location.href='login.aspx';");
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while creating new password. Please try again later.");
        }
    }
    protected void btnSend_Click(object sender, EventArgs e)
    {
        try
        {
            string userKey = txtUser.Value;
            string ip = SystemDetails.GetUser_IP();
            string cacheKey = string.Format("OTP_{0}_{1}", userKey, ip);

            if (RateLimiter.IsRateLimited(cacheKey))
            {
                logger.Info("Too many OTP requests:" + txtUser.Value);
                ClientScripts.AlertandReload("Too many OTP requests.");
                return;
            }

            clsLogin login = clsLogin.GetList.Find(c => c.UserName == txtUser.Value||c.EmailID== txtUser.Value);
            if (login == null)
            {
                logger.Info("not found:" + txtUser.Value);
                ClientScripts.Alert("If the provided details are associated with an account, a password reset link and OTP will be sent to your registered contact information.");
                return;
            }
            if (login.UserId == 0)
            {
                logger.Info("not found:" + txtUser.Value);
                ClientScripts.Alert("If the provided details are associated with an account, a password reset link and OTP will be sent to your registered contact information.");
                return;
            }

            
            string newpwd = Guid.NewGuid().GetHashCode().ToString().Replace('-', ' ').Trim();
            login.DefaultPassword = newpwd;
            login.update_Data();
            string to = "", msg = "", sub = "";
            to = login.EmailID;
            clsRegister reg = clsRegister.GetList.Find(c => c.EmailId == txtUser.Value);
            if (reg != null)
            {
                string message = "http://alerts.digimiles.in/sendsms/bulksms?username=di80-global&password=digimile&type=0&dlr=1&destination=" + reg.CellNumber + "&source=GEALTD&message=Dear User, OTP to Reset Password to GEA is " + newpwd + ". Do not share with anyone. Regards, Team Global E Auction.&entityid=1201161727227515641&tempid=1207161918441169768&tmid=1201161727227515641,1602100000000009244";
                string response = AppDetails.GetResponse(message);
            }
           
            string key = clsCrypto.Encrypt(login.UserId + "@" + login.DefaultPassword);
            var request = ConfigurationManager.AppSettings["BaseURL"];
            sub = "Global eAuctions : Reset Password Request Recieved";
            logger.Info("reset password link has been sent on :" + txtUser.Value);
            msg = "Dear User,<br>We have received your request to reset the password for Global e-Auction. <br>Please Use One time Password: " + newpwd + " to reset your password.<br> <a href='" + request + "OTP.aspx?key=" + clsCrypto.Encrypt(login.UserId.ToString()) + "' target='_blank'>Click Here To Enter Your One Time Password</a><br> <b>Thanks</b><br>Team Global eAuctions.";
            clsMail.SendMail(to, sub, msg, "care@global-eauction.com");
            ClientScripts.Call("alert('If the provided details are associated with an account, a password reset link and OTP will be sent to your registered contact information.');location.href='OTP.aspx?key=" + clsCrypto.Encrypt(login.UserId.ToString()) + "';");
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while sending email. Please try again later.");
        }
    }
}