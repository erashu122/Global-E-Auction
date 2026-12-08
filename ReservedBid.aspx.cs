using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using NLog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class ReservedBid : System.Web.UI.Page
{
    //static clsBid[] arraybid;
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
                if (Session["EventId"] != null)
                    lblEventID.Text = Session["EventID"].ToString();

                if (lblEventID.Text != "0")
                    Bindgrid(Convert.ToInt64(Session["EventID"].ToString()));
                else
                    Response.Redirect("login.aspx",false);
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
    
    protected List<clsSubEvent> GetUserEvents(List<clsSubEvent> Events)
    {
        long user = Convert.ToInt64(AppDetails.GetActiveUser());
        List<clsSubEvent> even = new List<clsSubEvent>();
        foreach (clsSubEvent eve in Events)
        {
            List<clsEventPermission> subEvent = clsEventPermission.GetList.FindAll(c => c.SubEventID == eve.ID && c.UserID == user);
            if (subEvent.Count()  != 0)
                even.Add(eve);
        }        
        return even;
    }
    protected void btnfind_Click(object sender, EventArgs e)
    {
        try
        {
            Bindgrid(Convert.ToInt64(lblEventID.Text));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }

    public void Bindgrid(long EventID)
    {
        List<clsSubEvent> subevent = GetUserEvents(clsSubEvent.GetList.FindAll(c=>c.EventID == EventID));
        long user = Convert.ToInt64(AppDetails.GetActiveUser());
        List<clsEventPermission> Permits = clsEventPermission.GetList;
        for (int i = 0; i < subevent.Count;i++ )
        {
            clsSubEvent cls = subevent[i];
            clsEventPermission permit = Permits.Find(a => (a.SubEventID == cls.ID) && (a.UserID == user));
            if (permit != null)
            {
                cls.Delete = permit.ReservePrice;
            }
            if (cls.Start.CompareTo(SystemDetails.IndiaNow) < 0)
            {
                subevent.Remove(cls);
                i--;
            }
        }

        gvdocument.DataSource = subevent;
        gvdocument.DataBind();
    }

    protected void gvdocument_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowIndex == -1)
                return;
            e.Row.Cells[0].Text = (e.Row.RowIndex + 1).ToString();
            (e.Row.Cells[7].FindControl("txtReserve") as TextBox).Visible = (e.Row.Cells[8].Text.ToLower() == "true");
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void gvdocument_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvdocument.PageIndex = e.NewPageIndex;
            Bindgrid(Convert.ToInt64(lblEventID.Text));//, ddsortby.SelectedItem.Value, ddorderby.SelectedItem.Value);
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void lbutSAve_Click(object sender, EventArgs e)
    {
        try
        {
            clsInspectionBid inspectbid = new clsInspectionBid();
            inspectbid.ActiveUser = AppDetails.GetActiveUser();
            inspectbid.EventID = Convert.ToInt64(lblEventID.Text);
            inspectbid.UserId = Convert.ToInt64(AppDetails.GetActiveUser());
            inspectbid.UserSystem = SystemDetails.GetUser_IP();

            for (int i = 0; i < gvdocument.Rows.Count; i++)
            {
                if (Convert.ToDateTime(gvdocument.Rows[i].Cells[4].Text).CompareTo(SystemDetails.IndiaNow) < 0)
                    continue;
                inspectbid.SubEventID = Convert.ToInt64(gvdocument.Rows[i].Cells[1].Text);
                inspectbid.delete_Data();
                inspectbid.InspectionTime = SystemDetails.IndiaNow;
                inspectbid.Amount = Convert.ToDouble((gvdocument.Rows[i].Cells[1].FindControl("txtReserve") as TextBox).Text);
                inspectbid.insert_Data();
            }
            ClientScripts.Call("alert(Reserved bid saved successfully); location.href='Index-Invi.aspx';");
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An unexpected error occurred while saving your bid. Please try again.");
        }
    }
}