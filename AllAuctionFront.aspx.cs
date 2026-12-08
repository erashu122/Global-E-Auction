using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;


public partial class AllAuctionFront : System.Web.UI.Page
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
                Response.AppendHeader("Refresh", "120");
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
    //[WebMethod]
    //public static clsEvent[] getLiveAuctions()
    //{
    //    clsEvent[] Auctions = clsEvent.Select(MyEvents, clsEvent.FindAll("EventType", Op.NotEquals, "Tenders", ));
    //    clsEvent[] AuctionLive = clsEvent.Select(Auctions, "Start ASC", clsEvent.FindAll("Start", Op.LessThanOrEqual, SystemDetails.IndiaNow, LogOP.AND), clsEvent.FindAll("End", Op.GreaterThanOrEqual, SystemDetails.IndiaNow, ));
    //    //AuctionLive = GetUserEvents(AuctionLive);
    //    //if (AuctionLive.Length > 5) Array.Resize<clsEvent>(ref AuctionLive, 5);
    //    return AuctionLive;
    //}

    //[WebMethod]
    //public static clsEvent[] getUpcomingAuctions()
    //{
    //    clsEvent[] Auctions = clsEvent.Select(MyEvents, clsEvent.FindAll("EventType", Op.NotEquals, "Tenders", ));
    //    clsEvent[] AuctionComing = clsEvent.Select(Auctions, "Start ASC", clsEvent.FindAll("Start", Op.GreaterThanOrEqual, SystemDetails.IndiaNow, ));
    //    //AuctionComing = GetUserEvents(AuctionComing);
    //    //if (AuctionComing.Length > 5) Array.Resize<clsEvent>(ref AuctionComing, 5);
    //    return AuctionComing;
    //}
    
    //[WebMethod]
    //public static clsEvent[] getLiveTenders()
    //{
    //    clsEvent[] Tenders = clsEvent.Select(MyEvents, clsEvent.FindAll("EventType == "Tenders", ));
    //    clsEvent[] TenderLive = clsEvent.Select(Tenders, "Start ASC", clsEvent.FindAll("Start", Op.LessThanOrEqual, SystemDetails.IndiaNow, LogOP.AND), clsEvent.FindAll("End", Op.GreaterThanOrEqual, SystemDetails.IndiaNow, ));
    //    //AuctionLive = GetUserEvents(AuctionLive);
    //    if (TenderLive.Length > 5) Array.Resize<clsEvent>(ref TenderLive, 5);
    //    return TenderLive;
    //}

    //[WebMethod]
    //public static clsEvent[] getUpcomingTenders()
    //{
    //    clsEvent[] Tenders = clsEvent.Select(MyEvents, clsEvent.FindAll("EventType == "Tenders", ));
    //    clsEvent[] TenderComing = clsEvent.Select(Tenders, "Start ASC", clsEvent.FindAll("Start", Op.GreaterThanOrEqual, SystemDetails.IndiaNow, ));
    //    //AuctionComing = GetUserEvents(AuctionComing);
    //    if (TenderComing.Length > 5) Array.Resize<clsEvent>(ref TenderComing, 5);
    //    return TenderComing;
    //}

    protected void fill_Data()
    {
        MyEvents = clsEvent.GetList; 
        List<clsEvent> Auctions = MyEvents.FindAll(c => c.EventType != "Tenders");
        List<clsEvent> Tenders = MyEvents.FindAll(c => c.EventType == "Tenders");
        List<clsEvent> AuctionLive = Auctions.FindAll(c => c.Start <= SystemDetails.IndiaNow && c.End >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();
        gvAddUser.DataSource = AuctionLive;
        gvAddUser.DataBind();
        // 1366/14251/00824 05/03/2014 10:32:52
        List<clsEvent> AuctionComing = Auctions.FindAll(c => c.Start >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();
        gvRemUser.DataSource = AuctionComing;
        gvRemUser.DataBind();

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
                tr.insert_Data();
                ClientScripts.Alert("Request send sucussfully");
                fill_Data();
            }
            if (e.CommandName == "View")
            {
                Response.Redirect("viewevt.aspx?EventID=" + clsCrypto.Encrypt((sender as GridView).Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text), false);
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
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
                e.Row.Cells[4].Text = sub.Count().ToString();
            else
                e.Row.Cells[5].Text = sub.Count().ToString();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }

    }
}