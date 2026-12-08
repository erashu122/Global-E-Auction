using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;

public partial class Index_Client : System.Web.UI.Page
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
                Response.AppendHeader("Refresh", "60");
                fill_Data();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
    protected static void GetEvents()
    {
        MyEvents = clsEvent.GetList;
    }
    static List<clsEvent> MyEvents;
    [WebMethod]
    public static List<clsEvent> getLiveAuctions()
    {
        List<clsEvent> Auctions = MyEvents.FindAll(c => c.EventType != "Tenders");
        List<clsEvent> AuctionLive = Auctions.FindAll(c => c.Start <= SystemDetails.IndiaNow && c.End >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();
        AuctionLive = GetUserEvents(AuctionLive);
        if (AuctionLive.Count > 5) AuctionLive.RemoveRange(5, AuctionLive.Count() - 5);
        return AuctionLive;
    }
    [WebMethod]
    public static List<clsEvent> getUpcomingAuctions()
    {
        List<clsEvent> Auctions = MyEvents.FindAll(c => c.EventType != "Tenders");
        List<clsEvent> AuctionComing = Auctions.FindAll(c => c.Start >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();
        //AuctionComing = GetUserEvents(AuctionComing);
        if (AuctionComing.Count() > 5) AuctionComing.RemoveRange(5, AuctionComing.Count - 5);
        return AuctionComing;
    }
    protected void fill_Data()
    {
        MyEvents = clsEvent.GetList;
        List<clsEvent> Auctions = MyEvents.FindAll(c => c.EventType != "Tenders");

        List<clsEvent> AuctionLive = Auctions.FindAll(c => c.Start <= SystemDetails.IndiaNow && c.End >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();
        AuctionLive = GetUserEvents(AuctionLive);
        if (AuctionLive.Count() > 5)
            AuctionLive.RemoveRange(5, AuctionLive.Count() - 5);

        gvAddUser.DataSource = AuctionLive;
        gvAddUser.DataBind();
        //1366/14251/00824 05/03/2014 10:32:52

        List<clsEvent> AuctionComing = Auctions.FindAll(c => c.Start >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();

        //AuctionComing = GetUserEvents(AuctionComing);
        if (AuctionComing.Count() > 5) AuctionComing.RemoveRange(5, AuctionComing.Count() - 5);
        gvRemUser.DataSource = AuctionComing;
        gvRemUser.DataBind();
    } 
    protected static List<clsEvent> GetUserEvents(List<clsEvent> Events)
    {
        List<clsEvent> even = new List<clsEvent>();
        long user = Convert.ToInt64(AppDetails.GetActiveUser());
        var permitIDs = clsEventPermission.GetEventIdsForUser(user);
        even = Events.FindAll(d => permitIDs.Contains(d.ID));
        return even;
    }
    static List<clsSubEvent> subs;
    protected void gvRemUser_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowIndex < 0)
                return;
            if (subs == null)
                subs = clsSubEvent.GetList;

            List<clsSubEvent> sub = subs.FindAll(c => c.EventID == Convert.ToInt64(e.Row.Cells[0].Text));
            e.Row.Cells[1].Text = (e.Row.RowIndex + 1).ToString();
            if (((GridView)sender).ID.IndexOf("Tender") > 0)
            {
                e.Row.Cells[4].Text = sub.Count().ToString();
                if (e.Row.Cells[5].Text == "True")
                    e.Row.Cells[7].Text = "<i class='fa fa-check-circle fa-2x'></i>";
                else
                {
                    if (e.Row.Cells.Count == 9)
                        e.Row.Cells[8].Text = "<i class='fa fa-ban fa-2x'></i>";
                    long user = Convert.ToInt64(AppDetails.GetActiveUser());
                    clsTenderRequest req = clsTenderRequest.GetList.Find(c => c.Userid == user && c.EventId == Convert.ToInt64(e.Row.Cells[0].Text));

                    if (req.EventName != "" && req.UserName != "")
                        e.Row.Cells[7].Text = "<i class='fa fa-clock-o fa-2x'></i>";
                }

            }
            else
            {
                e.Row.Cells[5].Text = sub.Count().ToString();
                if ((sender as GridView).ID == "gvAddUser")
                {
                    ((HyperLink)e.Row.Cells[7].FindControl("LinkButton1")).NavigateUrl = "Inspection.aspx?key=" + clsCrypto.Encrypt("AcCuRaTeAuCtIoNeErS") + "&value=" + clsCrypto.Encrypt("^c(uR@79AuC+1oN9Er$") + "&id=" + clsCrypto.Encrypt(e.Row.Cells[0].Text);
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void Unnamed_Tick(object sender, EventArgs e)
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
    protected void gvLiveTender_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Request")
            {
                GridView gv = sender as GridView;
                clsTenderRequest tr = new clsTenderRequest();
                tr.Userid = Convert.ToInt64(AppDetails.GetActiveUser());
                tr.EventId = Convert.ToInt64(gv.Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text);
                tr.ActiveUser = AppDetails.GetActiveUser();
                tr.UserSystem = SystemDetails.GetUser_IP();
                tr.insert_Data();
                ClientScripts.Alert("Request Send Successfully");
                fill_Data();
            }
            else if (e.CommandName == "View")
            {
                Session["EventID"] = (sender as GridView).Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text;
                Response.Redirect("viewevent.aspx", false);
            }
            else if (e.CommandName == "Reserve")
            {
                Session["EventID"] = (sender as GridView).Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text;
                Response.Redirect("ReservedBid.aspx", false);
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        try
        {
            GridViewRow gvr = ((GridViewRow)(sender as LinkButton).Parent.Parent);
            Response.Redirect("inspection.aspx?key=" + clsCrypto.Encrypt("AcCuRaTeAuCtIoNeErS") + "&value=" + clsCrypto.Encrypt("^c(R@79AuC+1oN9Er$") + "&id=" + clsCrypto.Encrypt("Accu^" + gvr.Cells[0].Text + "^EEr$"));
        }
        catch(Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("Oops! Something went wrong while trying to redirect you. Please try again or contact support.");
        }
    }
}