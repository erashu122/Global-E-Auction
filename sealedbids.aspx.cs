using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;


public partial class sealedbids : System.Web.UI.Page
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
            fill_Data();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
    protected void fill_Data()
    {
        List<clsEvent> Events = clsEvent.GetList;
        List<clsEvent> Tenders = Events.FindAll(c => c.EventType == "Tenders" && c.TimeExtension == 3);

        List<clsEvent> TenderLive = Tenders.FindAll(c => c.Start <= SystemDetails.IndiaNow && c.End >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();
        TenderLive = GetUsertender(TenderLive);
        gvLiveTender.DataSource = TenderLive;
        gvLiveTender.DataBind();

        List<clsEvent> TenderComing = Tenders.FindAll(c => c.Start >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();
        TenderComing = GetUsertender(TenderComing);
        gvUpCTender.DataSource = TenderComing;
        gvUpCTender.DataBind();
    }
    protected List<clsEvent> GetUsertender(List<clsEvent> Tenders)
    {
        List<clsEventPermission> permissions = clsEventPermission.GetList;
        string activuser = AppDetails.GetActiveUser();
        Tenders.ForEach(c => c.Delete = (short)((permissions.Find(a => (a.UserID == Convert.ToInt64(activuser) && a.EventID == c.ID)) != null) ? 1 : 0));
        return Tenders;
    }
    protected void Timer1_Tick(object sender, EventArgs e)
    {
        try
        {
            fill_Data();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    static List<clsSubEvent> subs;
    protected void gvUpCTender_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowIndex < 0)
                return;

            if (subs == null)
                subs = clsSubEvent.GetList;

            List<clsSubEvent> sub = subs.FindAll(c => c.EventID == Convert.ToInt64(e.Row.Cells[0].Text));
            e.Row.Cells[1].Text = (e.Row.RowIndex + 1).ToString();
            e.Row.Cells[4].Text = sub.Count().ToString();
            if (e.Row.Cells.Count == 12)
            {
                if (e.Row.Cells[10].Text != "3")
                    e.Row.Cells[11].Text = "<i class='fa fa-ban fa-2x'></i>";
                else
                    e.Row.Cells[9].Text = "<i class='fa fa-ban fa-2x'></i>";
            }
            if (e.Row.Cells[5].Text == "1")
                e.Row.Cells[7].Text = "<i class='fa fa-check-circle fa-2x'></i>";
            else
            {
                if (e.Row.Cells.Count == 12)
                {
                    e.Row.Cells[8].Text = "<i class='fa fa-ban fa-2x'></i>";
                    e.Row.Cells[9].Text = "<i class='fa fa-ban fa-2x'></i>";
                    e.Row.Cells[11].Text = "<i class='fa fa-ban fa-2x'></i>";
                }
                else
                {
                    e.Row.Cells[8].Text = "<i class='fa fa-ban fa-2x'></i>";
                    if (e.Row.Cells.Count > 9)
                        e.Row.Cells[9].Text = "<i class='fa fa-ban fa-2x'></i>";
                }
                string activuser = AppDetails.GetActiveUser();
                clsTenderRequest req = clsTenderRequest.GetList.Find(c => c.Userid == Convert.ToInt64(activuser) && c.EventId == Convert.ToInt64(e.Row.Cells[0].Text));
                if (req != null)
                    if (req.EventName != "" && req.UserName != "")
                        e.Row.Cells[7].Text = "<i class='fa fa-clock-o fa-2x'></i>";

            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }

    }
    protected void gvAddUser_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            ((GridView)sender).PageIndex = e.NewPageIndex;
            fill_Data();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void gvLiveTender_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            GridView gv = sender as GridView;
            if (e.CommandName == "Request")
            {
                clsTenderRequest tr = new clsTenderRequest();
                tr.Userid = Convert.ToInt64(AppDetails.GetActiveUser());
                tr.EventId = Convert.ToInt64(gv.Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text);
                tr.ActiveUser = AppDetails.GetActiveUser();
                tr.UserSystem = SystemDetails.GetUser_IP();
                tr.insert_Data();
                ClientScripts.Alert("Request sent successfully");
            }

            Response.Cookies["EventID"].Value = (sender as GridView).Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text;

            if (e.CommandName == "View")
            {
                Session["EventID"] = (sender as GridView).Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text;
                Response.Redirect("viewevent.aspx");
            }
            if (e.CommandName == "Select")
            {
                if (gv.Rows[Convert.ToInt32(e.CommandArgument)].Cells[10].Text != "3")
                    Response.Redirect("TenderList.aspx",false);
            }
            if (e.CommandName == "Tender")
            {
                if (gv.Rows[Convert.ToInt32(e.CommandArgument)].Cells[10].Text == "3")
                    Response.Redirect("TenderDetails.aspx?id=" + clsCrypto.Encrypt(gv.Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text), false);
            }
            if (e.CommandName == "EMDSubmit")
            {
                var data = (sender as GridView).Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text;
                Response.Redirect("AcceptEMDDetails.aspx?ID=" + clsCrypto.Encrypt(data));
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
}