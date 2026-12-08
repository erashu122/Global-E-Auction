using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;

public partial class subadmin : System.Web.UI.MasterPage
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {

                if ((Request.Cookies.Count == 0) || (Request.Cookies == null))
                     Response.Redirect("default.aspx",false);

                string url = "?requestURL=" + Request.Url.Segments[Request.Url.Segments.Count() - 1];
                
                if ((AppDetails.GetActiveUser() != "") && (AppDetails.GetUserType() != ""))
                {
                    string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
                    if (string.IsNullOrEmpty(type))
                    {
                        var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
                        type = rg.UserType;
                    }
                    var userLog = clsUserLog.GetLatestLogForUser(Convert.ToInt64(AppDetails.GetActiveUser()));
                    if (userLog.Logintoken == null)
                    {
                        Response.Redirect("login.aspx", false);
                        return;
                    }
                    else if (type.ToLower() != "subadmin")
                    {
                        Session["AA_Type"] = type;
                        Response.Redirect(AppDetails.getIndexPage(type), false);
                        HttpContext.Current.ApplicationInstance.CompleteRequest();
                        HttpContext.Current.Request.Cookies["AA_Type"].Value = clsCrypto.Encrypt(type);
                        return;

                    }
                    
                }
                else
                {
                    Response.Redirect("login.aspx" + url, false);
                }
                
            }
        }

        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
}
