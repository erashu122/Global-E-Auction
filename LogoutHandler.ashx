<%@ WebHandler Language="C#" Class="LogoutHandler" %>

using System;
using System.Web;

public class LogoutHandler : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        clsUserLog log = new clsUserLog();
        log.LogStatus = "Log out";
        log.UserID = Convert.ToInt64(AppDetails.GetActiveUser());
        log.UserSystem = SystemDetails.GetUser_IP();
        log.insert_Data();
        
        context.Session.Clear();
        context.Session.Abandon();

        if (context.Request.Cookies["ASP.NET_SessionId"] != null)
        {
            context.Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddDays(-1);
        }

        if (context.Request.Cookies[".ASPXAUTH"] != null)
        {
            context.Response.Cookies[".ASPXAUTH"].Expires = DateTime.Now.AddDays(-1);
        }

        context.Response.StatusCode = 200;
        context.Response.End();
    }

    public bool IsReusable
    {
        get { return false; }
    }

}