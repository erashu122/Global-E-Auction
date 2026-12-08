using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;

public partial class Reset : System.Web.UI.Page
{
    
    public string key1 = "", key2 = "";
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            key1 = "607490BE-18CA-43D7-B11A-57E2621B";
            key2 = "2D59831C-78AC-42";
            string key = Request.QueryString["key"];
            if (key == null && Session["key"] == null)
            {
                ClientScripts.Call("location.href = 'login.aspx';");
            }

            if (Session["key"] != null)
                key = Session["Key"].ToString();
            if (key == null)
                Response.Redirect("login.aspx",false);
            key = clsCrypto.Decrypt(key);
            string[] data = key.Split('@');
            if (data.Length != 2)
            {
                ClientScripts.Call("alert('Invalid Key! Please Try Forgot Password Again');window.location='login.aspx';");
                return;
            }
            clsLogin login = clsLogin.GetList.Find(c => c.UserId == Convert.ToInt64(data[0]));
            if (login.UserId == 0)
            {
                ClientScripts.Call("alert('Invalid Key! Please Try Forgot Password Again');window.location='login.aspx';");
                return;
            }

            if (login.DefaultPassword != data[1])
            {
                ClientScripts.Call("alert('Invalid Key! Please Try Forgot Password Again');window.location='login.aspx';");
                return;
            }
            defaultpwd.Text = data[1];
            lbluserid.Text = data[0];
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
            clsLogin login = clsLogin.GetList.Find(c => c.UserId == Convert.ToInt64(lbluserid.Text));
           

            if (defaultpwd.Text != login.DefaultPassword)
            {
                ClientScripts.Alert("Some Error Occurred. Please Try Again");
                return;
            }

            if (txtCpwd.Value != txtPwd.Value)
            {
                logger.Info("new and confirm password are not matched:" + lbluserid.Text);
                ClientScripts.Alert("New Password and Confirm Password Didn't Matched. Please Try Again");
                return;
            }
            if (txtPwd.Value.Trim().Length < 64)
            {
                txtPwd.Value = clsCrypto.ComputeSHA256(txtPwd.Value.Trim());
            }
            logger.Info("new and confirm password is matched:" + lbluserid.Text);
            login.Password = txtPwd.Value;
            login.update_Data();
            ClientScripts.Call("alert('Password Change Successfully! Please Login Again to Enter in Your Account.');window.location='login.aspx';");
        }
        catch(Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while login. Please try again later.");
        }
    }
}