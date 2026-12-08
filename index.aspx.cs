using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;


public partial class index : System.Web.UI.Page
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
                List<clsLogin> logs = clsLogin.GetList.ToList();
                fill_InactiveUserGrid(logs);
                fill_IpUnblockGrid(logs);
                fill_TenderRequests();
                fill_PasswordReset(logs);
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }

    private void fill_PasswordReset(List<clsLogin> logs)
    {
        List<clsPwdReset> pwdresets = clsPwdReset.GetList.ToList();
        if (pwdresets.Count() > 5) pwdresets.RemoveRange(5,pwdresets.Count() - 5);

       // pwdresets.ForEach(c => c.ActiveUser = (logs.Find(a => a.UserId == c.UserId) == null ? "" : logs.Find(a => a.UserId == c.UserId).UserName));
        GridView1.DataSource = pwdresets;
        GridView1.DataBind();
    }
    protected void gvDetails1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowIndex > -1)
            {
                clsLogin login = clsLogin.GetList.Find(c => c.UserId == Convert.ToInt32(e.Row.Cells[1].Text));
                e.Row.Cells[3].Text = login.UserName;
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    private void fill_TenderRequests()
    {
        List<clsTenderRequest> TenderReqs = clsTenderRequest.GetList;
        if (TenderReqs.Count() > 5) TenderReqs.RemoveRange(5, TenderReqs.Count() - 5);
        gdtndrreq.DataSource = TenderReqs;
        gdtndrreq.DataBind();
    }

    private void fill_IpUnblockGrid(List<clsLogin> logs)
    {
        List<clsRequestUnblock> IpUnblocks = clsRequestUnblock.GetList.ToList();
        IpUnblocks = IpUnblocks.FindAll(c => (c.ReadStatus == 0));
        if (IpUnblocks.Count() > 5) IpUnblocks.RemoveRange(5, IpUnblocks.Count() - 5);
        IpUnblocks.ForEach(c => c.ActiveUser = (logs.Find(a => a.UserId == c.UserID) == null ? "" : logs.Find(a => a.UserId == c.UserID).UserName));
        gvDetails.DataSource = IpUnblocks;
        gvDetails.DataBind();
    }
    protected void fill_InactiveUserGrid(List<clsLogin> logs)
    {
        List<clsRegister> registers = clsRegister.GetList;
        registers = GetInactiveUser(registers, logs);
        if (registers.Count() > 5) registers.RemoveRange(5, registers.Count() - 5);
        gdeditform.DataSource = registers;
        gdeditform.DataBind();
    }

    protected List<clsRegister> GetInactiveUser(List<clsRegister> Users, List<clsLogin> logs)
    {
        Users = (from u in Users
                 join l in logs on u.UserID equals l.UserId
                 where l.Inactive == 0
                 select u).ToList();

        return Users;
    }
    protected void gdeditform_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Inactive")
            {
                string userid = gdeditform.Rows[Convert.ToInt32(e.CommandArgument)].Cells[6].Text;
                clsLogin login = clsLogin.GetList.Find(c => c.UserId == Convert.ToInt64(userid));
                login.Inactive = 1;
                login.update_Data();
                ClientScripts.Alert("Customer Activated Successfully");
                GenralFunction.SendActiveMail(login.Inactive.Value, login.EmailID, login.UserName);
                List<clsLogin> logs = clsLogin.GetList;
                fill_InactiveUserGrid(logs);
                fill_IpUnblockGrid(logs);
                fill_TenderRequests();
                fill_PasswordReset(logs);
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
   
    protected void gvDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowIndex > -1)
            {
                clsLogin login = clsLogin.GetList.Find(c => c.UserId == Convert.ToInt32(e.Row.Cells[2].Text));
                e.Row.Cells[4].Text = login.UserName;
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }

    protected void gvDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            clsRequestUnblock req = clsRequestUnblock.GetList.Find(c => c.ID == Convert.ToInt64(gvDetails.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text));
            req.ReadStatus = 1;
            req.update_Data();

            clsLoginFail Log = clsLoginFail.GetList.Find(c => c.UserSystem == gvDetails.Rows[Convert.ToInt32(e.CommandArgument)].Cells[3].Text);
            Log.delete_Data();
            ClientScripts.Alert("Ip unblocked Successfully");
            List<clsLogin> logs = clsLogin.GetList;
            fill_InactiveUserGrid(logs);
            fill_IpUnblockGrid(logs);
            fill_TenderRequests();
            fill_PasswordReset(logs);
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void gdtndrreq_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string eventid = gdtndrreq.Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text;
            string userid = gdtndrreq.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text;
            Session["EventId"] = eventid;
            Session["userid"] = userid;
            Response.Redirect("Permissions.aspx");
        }
        catch(Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An unexpected error occurred. Please contact support if the issue persists.");
        }
    }
    [System.Web.Services.WebMethod]
    public static StringAndInt ReadDSC(string base64String)
    {
        //var request = HttpContext.Current.Request;
        //string csrfToken = request.Headers["X-CSRF-Token"];
        //string sessionToken = HttpContext.Current.Session["CSRFToken"] as string;

        //if (string.IsNullOrEmpty(csrfToken) || csrfToken != sessionToken)
        //{
        //    return new StringAndInt { };
        //}
        return DscImplementation.VerifyDSC(base64String);
    }
    [System.Web.Services.WebMethod(EnableSession = true)]
    public static string GetdscToken()
    {
        // CSRF Token validation
        //string clientToken = HttpContext.Current.Request.Headers["X-CSRF-Token"];
        //string serverToken = HttpContext.Current.Session["CSRFToken"].ToString();

        //if (string.IsNullOrEmpty(clientToken) || clientToken != serverToken)
        //{
        //    return "Invalid Request";
        //}
        string token = DscImplementation.GetdscToken();
        return token;
    }
}