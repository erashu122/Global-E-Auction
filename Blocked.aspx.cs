using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;

public partial class Blocked : System.Web.UI.Page
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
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
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void btnLogin_Click(object sender, EventArgs e)
    {
        try
        {
            clsLogin login = clsLogin.GetList.Find(c => c.UserName == txtUser.Value);
            if (login.UserId == 0)
            {
                ClientScripts.Alert("Invalid Id! Please Mention Email Id Registered with Global E-Auction");
                return;
            }
            string usersys = SystemDetails.GetUser_IP();
            List<clsLoginFail> faillog = clsLoginFail.GetList.FindAll(c => c.UserSystem == usersys);
            if (faillog.Count == 0)
            {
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
            if (!clsRequestUnblock.GetList.Exists(c => c.UserSystem == usersys && c.ReadStatus != 1))
            {
                req.insert_Data();
                ClientScripts.Alert("Data Saved Successfully");
                txtUser.Value = "";
            }
            else
            {
                ClientScripts.Alert("Request is alread Sent. Please Wait For Administrator to Respond.");
            }
        }
        catch(Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while login. Please try again later.");
        }
    }
}