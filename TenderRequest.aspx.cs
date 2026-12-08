using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;



public partial class TenderRequest : System.Web.UI.Page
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
                gdtndrreq.DataSource = clsTenderRequest.GetList;
                gdtndrreq.DataBind();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }

    protected void gdtndrreq_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string eventid = gdtndrreq.Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text;
            string userid = gdtndrreq.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text;

            if (e.CommandName == "Remove")
            {
                clsTenderRequest req = clsTenderRequest.GetList.ToList().Find(c => (c.EventId == Convert.ToInt64(eventid)) && (c.Userid == Convert.ToInt64(userid)));
                if (req != null)
                {
                    req.delete_Data();
                    gdtndrreq.DataSource = clsTenderRequest.GetList;
                    gdtndrreq.DataBind();
                }
            }
            else
            {
                Session["EventId"] = eventid;
                Session["userid"] = userid;
                Response.Redirect("Permissions.aspx", false);
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding data. Please try again later.");
        }
    }
    protected void gdtndrreq_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gdtndrreq.PageIndex = e.NewPageIndex;
            gdtndrreq.DataSource = clsTenderRequest.GetList;
            gdtndrreq.DataBind();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding data. Please try again later.");
        }
    }
}