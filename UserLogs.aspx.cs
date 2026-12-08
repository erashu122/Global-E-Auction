using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;

public partial class CreateUser : System.Web.UI.Page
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

    protected void fill_Grid()
    {
         List<clsUserLog> logs=clsUserLog.GetList;
        logs = ((ddlOrder.SelectedItem.Value.ToLower() == "asc") ? logs.OrderBy(c => c.GetType().GetProperty(ddlSort.SelectedItem.Value).GetValue(c, null)) : logs.OrderByDescending(c => c.GetType().GetProperty(ddlSort.SelectedItem.Value).GetValue(c, null))).ToList();
        gvDetails.DataSource = logs.ToList();
        gvDetails.DataBind();
    }

    protected void gvDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
    }
    protected void gvDetails_RowEditing(object sender, GridViewEditEventArgs e)
    {

    }
    protected void gvDetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
    }
    protected void gvDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
    }
    protected void btnSort_Click(object sender, EventArgs e)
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
    protected void gvDetails_PageIndexChanged(object sender, EventArgs e)
    {
        
    }
    protected void gvDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvDetails.PageIndex = e.NewPageIndex;
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
}