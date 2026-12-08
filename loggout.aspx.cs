using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class loggout : System.Web.UI.Page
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
            clsUserLog log = new clsUserLog();
            log.LogStatus = "Log out";
            log.UserID = Convert.ToInt64(AppDetails.GetActiveUser());
            log.UserSystem = SystemDetails.GetUser_IP();
            log.insert_Data();
            Response.Cookies.Clear();
            Response.Cookies["AA_User"].Expires = SystemDetails.IndiaNow;
            Response.Cookies["AA_Type"].Expires = SystemDetails.IndiaNow;
            Response.Cookies["AA_Name"].Expires = SystemDetails.IndiaNow;
            Response.Cookies["AA_Name"].Value = null;
            Response.Cookies["AA_User"].Value = null;
            Response.Cookies["AA_Type"].Value = null;
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("You have been logged out successfully.");
        }
    }
    
    protected void btnLogin_Click(object sender, EventArgs e)
    {
        
    }
}