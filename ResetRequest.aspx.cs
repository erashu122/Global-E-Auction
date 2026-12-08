using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;


public partial class ResetRequest : System.Web.UI.Page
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
                MV1.ActiveViewIndex = 0;
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }

    private void fill_Grid()
    {
        try
        {
            gvDetails.DataSource = clsPwdReset.GetList;
            gvDetails.DataBind();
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
            MV1.ActiveViewIndex = 1;
            clsLogin login = clsLogin.GetList.Find(c => c.UserId == Convert.ToInt64(gvDetails.Rows[Convert.ToInt32(e.CommandArgument)].Cells[2].Text));
            login.DefaultPassword = Guid.NewGuid().GetHashCode().ToString().Replace('-', ' ').Trim();
            txtPwd.Value = login.DefaultPassword;
            login.update_Data();

            clsPwdReset reset = clsPwdReset.GetList.Find(c => c.UserId == login.UserId);
            reset.delete_Data();
            fill_Grid();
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
                e.Row.Cells[4].Text = login.UserName;
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void btnSend_Click(object sender, EventArgs e)
    {
        MV1.ActiveViewIndex = 0;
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