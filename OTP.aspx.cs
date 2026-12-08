using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;

public partial class OTP : System.Web.UI.Page
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                string key = "";
                key = Request.QueryString["key"];
                if (key != null)
                {
                    string id = clsCrypto.Decrypt(key);
                    clsLogin log = clsLogin.GetList.Find(c => c.UserId == Convert.ToInt64(id));
                    if (log != null)
                    {
                        txtUser.Value = log.EmailID;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        try
        {
            clsLogin login = clsLogin.GetList.Find(c => c.UserName == txtUser.Value||c.EmailID== txtUser.Value);
            if (login.UserId == 0)
            {
                logger.Info("This Email is not Registered With Us:" + txtUser.Value);
                ClientScripts.Alert("This Email is not Registered With Us. Please Check Again");
                return;
            }

            if (txtpwd.Value != login.DefaultPassword)
            {
                logger.Info("Invalid OTP! Please Check the OTP:" + txtUser.Value);
                ClientScripts.Alert("Invalid OTP! Please Check the OTP.");
                txtpwd.Value = "";
                return;
            }
            string key = clsCrypto.Encrypt(login.UserId + "@" + login.DefaultPassword);
            Session["key"] = key;
            logger.Info("OTP Validated and redirect to change password:" + txtUser.Value);
            ClientScripts.Call("alert('Please wait while we redirect you to change password!');location.href='Reset.aspx';");
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while login. Please try again later.");
        }
    }
}