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


public partial class TenderList : System.Web.UI.Page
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
                if (Request.Cookies["EventId"] != null)
                    lblEventID.Text = Request.Cookies["EventID"].Value;
                List<clsEMDDetail> emds = clsEMDDetail.GetList;
                long uid = Convert.ToInt64(AppDetails.GetActiveUser());
                clsEMDDetail emd = emds.Find(c => c.UserID == uid && c.EventID.Value == Convert.ToInt64(lblEventID.Text));
                if (emd == null)
                {
                    ClientScripts.Call("alert('You have not accepted Terms and Condition. Please Accept Terms and condition first'); location.href='AcceptEMDDetails.aspx?id=" + clsCrypto.Encrypt(lblEventID.Text) + "';");
                }
                if (emds.Count > 0)
                    if (lblEventID.Text != "0")
                        Bindgrid(Convert.ToInt64(lblEventID.Text));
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
            List<clsEventPermission> subEvent = clsEventPermission.GetList.FindAll(c=>c.SubEventID == eve.ID && c.UserID == user);
            if (subEvent.Count() != 0)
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
            ClientScripts.Alert("An error occurred while binding data. Please try again later.");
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
            clsEventPermission permit = Permits.ToList().Find(a => (a.SubEventID == cls.ID) && (a.UserID == user));
            if (permit == null)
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

            clsTenderDoc tdoc = new clsTenderDoc();
            tdoc.SubEventID = Convert.ToInt64(e.Row.Cells[1].Text);
            tdoc.UserID = Convert.ToInt64(AppDetails.GetActiveUser());
            List<clsTenderDoc> lstTDoc = clsTenderDoc.GetList;
            tdoc = lstTDoc.Find(a => (a.SubEventID == tdoc.SubEventID) && (a.UserID == tdoc.UserID));
            if (tdoc != null)
            {
                HyperLink hlink = (HyperLink)e.Row.Cells[6].FindControl("hlkFile");
                hlink.NavigateUrl = tdoc.NewFilePath;
                hlink.Text = "View File";
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding data. Please try again later.");
        }
    }
    protected void gvdocument_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvdocument.PageIndex = e.NewPageIndex;
            Bindgrid(Convert.ToInt64(lblEventID.Text));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding data. Please try again later.");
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
                inspectbid.InspectionTime = SystemDetails.IndiaNow;
                inspectbid.Amount = Convert.ToDouble((gvdocument.Rows[i].Cells[1].FindControl("txtReserve") as TextBox).Text);
                inspectbid.insert_Data();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while saving data. Please try again later.");
        }
    }
    protected void gvdocument_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Upload")
            {
                Session["SubEventID"] = gvdocument.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text;
                Response.Redirect("UploadTender.aspx");
            }
            else if (e.CommandName == "Remove")
            {
                clsTenderDoc tdoc = new clsTenderDoc();
                tdoc.SubEventID = Convert.ToInt64(gvdocument.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text);
                tdoc.UserID = Convert.ToInt64(AppDetails.GetActiveUser());
                List<clsTenderDoc> lstTDoc = clsTenderDoc.GetList;
                tdoc = lstTDoc.Find(a => (a.SubEventID == tdoc.SubEventID) && (a.UserID == tdoc.UserID));
                if (tdoc != null)
                {
                    //File.Delete(Server.MapPath(tdoc.NewFilePath));
                    tdoc.delete_Data();
                }

            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding data. Please try again later.");
        }
    }
}