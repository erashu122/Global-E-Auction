using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;


public partial class BlockRequest : System.Web.UI.Page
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
            if (Session["CSRFToken"] == null)
            {
                Session["CSRFToken"] = Guid.NewGuid().ToString();
            }
            if (!IsPostBack)
            {
                ViewState["CSRFToken"] = Session["CSRFToken"].ToString();
            }
            gvDetails.DataSource = clsRequestUnblock.GetList.FindAll(c => c.ReadStatus == 0);
            gvDetails.DataBind();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }

    protected void gdeditform_PageIndexChanged(object sender, EventArgs e)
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
        string sort = ddlSort.SelectedItem.Value + " " + ddlSort.SelectedItem.Value;
        List<clsRequestUnblock> reqs = clsRequestUnblock.GetList.FindAll(c => c.ReadStatus == 0);
        reqs = ((ddlOrder.SelectedItem.Value.ToLower() == "asc") ? reqs.OrderBy(c => c.GetType().GetProperty(ddlSort.SelectedItem.Value).GetValue(c, null)) : reqs.OrderByDescending(c => c.GetType().GetProperty(ddlSort.SelectedItem.Value).GetValue(c, null))).ToList();
        gvDetails.DataSource = reqs;
        gvDetails.DataBind();
    }
    protected void gvDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Edit")
            {

                clsRequestUnblock req = clsRequestUnblock.GetList.Find(c => c.ID == Convert.ToInt64(gvDetails.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text));
                req.ReadStatus = 1;
                req.update_Data();

                clsLoginFail logn = clsLoginFail.GetList.Find(c => c.UserSystem == gvDetails.Rows[Convert.ToInt32(e.CommandArgument)].Cells[3].Text);
                if (logn != null)
                    logn.delete_Data();

                gvDetails.DataSource = clsRequestUnblock.GetList.FindAll(c => c.ReadStatus == 0);
                gvDetails.DataBind();
            }
            else if (e.CommandName == "Delete")
            {
                clsRequestUnblock req = clsRequestUnblock.GetList.Find(c => c.ID == Convert.ToInt64(gvDetails.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text));
                req.delete_Data();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void gvDetails_RowEditing(object sender, GridViewEditEventArgs e)
    {

    }
    protected void gvDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowIndex > -1)
            {
                clsLogin login = clsLogin.GetList.Find(c => c.UserId == Convert.ToInt32(e.Row.Cells[2].Text));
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
    protected void gvDetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

    }
}