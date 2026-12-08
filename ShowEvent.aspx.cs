using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data;
using System.IO;
using NLog;

public partial class ShowEvent : System.Web.UI.Page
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
                List<clsEvent> events = clsEvent.GetList.OrderBy(c => c.Start).ToList();
                events = events.FindAll(c => c.Start >= SystemDetails.IndiaNow);
                GridView1.DataSource = events;
                GridView1.DataBind();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
    private void fillGrid()
    {
    
    }

    protected void btnsubmit_Click(object sender, EventArgs e)
    {
       
    }
    
    protected void Next_Click(object sender, EventArgs e)
    {
        
    }

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            int rowIndex = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "Select")
            {

            }
            if (e.CommandName == "Edit")
            {
                Response.Cookies["AW_Event"].Value = GridView1.Rows[rowIndex].Cells[0].Text;
                Response.Cookies["AW_Upcoming"].Value = GridView1.Rows[rowIndex].Cells[3].Text;
                Response.Cookies["AW_Ending"].Value = GridView1.Rows[rowIndex].Cells[4].Text;
                Response.Redirect("TimePanel", false);
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }

    protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
       
    }
    
    protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

    }
}