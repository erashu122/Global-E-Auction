using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class logout : System.Web.UI.Page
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
            if (Application["Login"] != null)
            {
                List<LoginUser> users = Application["Login"] as List<LoginUser>;
                LoginUser user = users.Find(c => c.userid == log.UserID.Value.ToString());
                if (user != null)
                {
                    users.Remove(user);
                }      
            }
            // Clear session and cookies
            Session.Clear();
            Session.Abandon();
            Response.Cookies.Clear();
            ClearCookies();

            // Prevent caching
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
            Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
            Response.Cache.SetValidUntilExpires(false);

        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            Response.Cookies.Clear();
            ClearCookies();
            ClientScripts.Alert("You have been logged out successfully.");
        }
        
    }

    /// <summary>
    /// 
    /// </summary>
    private void ClearCookies()
    {
        HttpCookieCollection cookies = HttpContext.Current.Request.Cookies;
        if (cookies != null && cookies.Count > 0)
        {
            foreach (var key in cookies.AllKeys)
            {
                Response.Cookies[key].Expires = SystemDetails.IndiaNow;
                Response.Cookies[key].Value = null;
            }
        }
    }
}