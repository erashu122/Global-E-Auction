using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Changepwd : System.Web.UI.Page
{
    public string key1 = "", key2 = "";
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
        string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
        if (string.IsNullOrEmpty(type))
        {
            var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
            type = rg.UserType;
        }
        if (type.ToLower() != "subadmin")
            MasterPageFile = AppDetails.getMasterPage(type);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["CSRFToken"] == null)
        {
            Session["CSRFToken"] = Guid.NewGuid().ToString();
        }
        if (!IsPostBack)
        {
            ViewState["CSRFToken"] = Session["CSRFToken"].ToString();
        }
        key1 = "607490BE-18CA-43D7-B11A-57E2621B";
        key2 = "2D59831C-78AC-42";
    }
    
    protected void btnLogin_Click(object sender, EventArgs e)
    {
        try
        {
            long user = Convert.ToInt64(AppDetails.GetActiveUser());
            clsLogin login = clsLogin.GetList.Find(c => c.UserId == user);
            if (txtPwd.Value.Trim().Length < 64)
            {
                txtPwd.Value = clsCrypto.ComputeSHA256(txtPwd.Value.Trim());
                txtCpwd.Value = clsCrypto.ComputeSHA256(txtCpwd.Value.Trim());
            }
            if (txtoldpwd.Value != login.Password)
            {
                ClientScripts.Alert("Old Password Did not Matched");

            }
            else if (txtoldpwd.Value == txtPwd.Value)
            {
                ClientScripts.Alert("Old Password and new password should not same");

            }

            else if (txtCpwd.Value != txtPwd.Value)
            {
                logger.Info("New Password and Confirm Password Didn't Matched.  user:" + login.UserName);
                ClientScripts.Alert("New Password and Confirm Password Didn't Matched. Please Try Again");

            }
            else if (clsPasswordHistory.checkPassword(user, txtPwd.Value))
            {
                logger.Info("Your new password can not be from your old 3 passwords.  user:" + login.UserName);
                ClientScripts.Alert("Your new password can not be from your old 3 passwords. Please choose a new password.");

            }
            else
            {
                logger.Info("password changed.  user:"+ login.UserName);
                login.Password = txtPwd.Value;
                login.update_Data();
                removecookie();
                ClientScripts.Call("alert('Password Change Successfully! Please Login Again to Enter in Your Account.');location.href='login.aspx';");
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while changing password. Please try again later.");
        }
    }

    public void removecookie()
    {
        try
        {
            clsUserLog log = new clsUserLog();
            log.LogStatus = "Log out";
            log.UserID = Convert.ToInt64(AppDetails.GetActiveUser());
            log.UserSystem = SystemDetails.GetUser_IP();
            log.insert_Data();
            if (Application["Login"] != null)
            {
                List<LoginUser> users = Application["Login"] as List<LoginUser>;
                LoginUser user = users.Find(c => c.userid == log.UserID.Value.ToString());
                if (user != null)
                {
                    users.Remove(user);
                }
            }
            Response.Cookies.Clear();
            Response.Cookies["AA_User"].Expires = SystemDetails.IndiaNow;
            Response.Cookies["AA_Type"].Expires = SystemDetails.IndiaNow;
            Response.Cookies["AA_User"].Value = null;
            Response.Cookies["AA_Name"].Expires = SystemDetails.IndiaNow;
            Response.Cookies["AA_Name"].Value = null;
            Response.Cookies["AA_Type"].Value = null;
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while logging out.");
        }
    }
}