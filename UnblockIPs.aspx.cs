using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;

public partial class CreateEvent : System.Web.UI.Page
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
                fill_Grid();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
    
    protected void gvblock_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Select")
            {
                string id = gvblock.Rows[Convert.ToInt32(e.CommandArgument)].Cells[2].Text;
                clsLoginFail faillogin = new clsLoginFail();
                faillogin.ID = Convert.ToInt32(id);
                faillogin.delete_Data();
                fill_Grid();
            }
            else if (e.CommandName == "Delete")
            {
                string id = gvblock.Rows[Convert.ToInt32(e.CommandArgument)].Cells[2].Text;
                clsLoginFail faillogin = new clsLoginFail();
                faillogin.ID = Convert.ToInt32(id);
                faillogin.delete_Data();
                fill_Grid();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void gvblock_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowIndex > -1)
            {
                clsLogin login = clsLogin.GetList.Find(c => c.UserId == Convert.ToInt32(e.Row.Cells[3].Text));
                if (login != null)
                    e.Row.Cells[4].Text = login.UserName;
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void gvblock_PageIndexChanged(object sender, EventArgs e)
    {
        try
        {
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }

    private void fill_Grid()
    {
        try
        {
            gvblock.DataSource = clsLoginFail.GetList.ToList().FindAll(c => c.Attempt >= 3);
            //gvblock.DataSource = clsLoginFail.Select(clsLoginFail.GetList, clsLoginFail.FindAll("Attempt == 3, ));
            gvblock.DataBind();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void gvblock_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvblock.PageIndex = e.NewPageIndex;
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void gvblock_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

    }
}