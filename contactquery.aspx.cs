using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;

public partial class contactquery : System.Web.UI.Page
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
            gdeditform.DataSource = GetContactList();
            gdeditform.DataBind();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
    protected List<tblcontact> GetContactList()
    {
       
        List<tblcontact> contactlist = tblcontact.GetList.OrderByDescending(x=>x.datetime).ToList();
        
        return contactlist;
    }

    protected void gdeditform_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gdeditform.PageIndex = e.NewPageIndex;
            gdeditform.DataSource = GetContactList();
            gdeditform.DataBind();
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("An error occurred while processing your request. Please try again later.");
        }
    }
}