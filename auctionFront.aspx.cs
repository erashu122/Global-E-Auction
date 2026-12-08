using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;


public partial class auctionFront : System.Web.UI.Page
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();

    static List<clsEvent> MyEvents;
    static List<clsSubEvent> subs;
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

    [WebMethod]
    public static List<clsEvent> getLiveAuctions()
    {
        List<clsEvent> Auctions = MyEvents.FindAll(c => c.EventType != "Tenders");
        List<clsEvent> AuctionLive = Auctions.FindAll(c => c.Start <= SystemDetails.IndiaNow && c.End >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();
        //AuctionLive = GetUserEvents(AuctionLive);
        if (AuctionLive.Count() > 5) AuctionLive.RemoveRange(5, AuctionLive.Count() - 5);
        return AuctionLive;
    }

    [WebMethod]
    public static List<clsEvent> getUpcomingAuctions()
    {
        List<clsEvent> Auctions = MyEvents.FindAll(c => c.EventType != "Tenders");
        List<clsEvent> AuctionComing = Auctions.FindAll(c => c.Start >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();
        //AuctionComing = GetUserEvents(AuctionComing);
        if (AuctionComing.Count() > 5) AuctionComing.RemoveRange(5, AuctionComing.Count() - 5);
        return AuctionComing;
    }
    
    [WebMethod]
    public static List<clsEvent> getLiveTenders()
    {
        List<clsEvent> Tenders = MyEvents.FindAll(c => c.EventType == "Tenders");
        List<clsEvent> TenderLive = Tenders.FindAll(c => c.Start <= SystemDetails.IndiaNow && c.End >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();
        //AuctionLive = GetUserEvents(AuctionLive);
        if (TenderLive.Count() > 5) TenderLive.RemoveRange(5, TenderLive.Count() - 5);
        return TenderLive;
    }

    [WebMethod]
    public static List<clsEvent> getUpcomingTenders()
    {
        List<clsEvent> Tenders = MyEvents.FindAll(c => c.EventType == "Tenders");
        List<clsEvent> TenderComing = Tenders.FindAll(c => c.Start >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();
        //AuctionLive = GetUserEvents(AuctionLive);
        if (TenderComing.Count() > 5) TenderComing.RemoveRange(5, TenderComing.Count() - 5);
        return TenderComing;
    }

    protected void fill_Data()
    {
        try
        {
            MyEvents = clsEvent.GetList;
            List<clsEvent> Auctions = MyEvents.FindAll(c => c.EventType != "Tenders");
            List<clsEvent> Tenders = MyEvents.FindAll(c => c.EventType == "Tenders");
            List<clsEvent> AuctionLive = Auctions.FindAll(c => c.Start <= SystemDetails.IndiaNow && c.End >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();
            if (AuctionLive.Count() > 5) AuctionLive.RemoveRange(5, AuctionLive.Count() - 5);
            //AuctionLive = GetUserEvents(AuctionLive);
            gvAddUser.DataSource = AuctionLive;
            gvAddUser.DataBind();
            // 1366/14251/00824 05/03/2014 10:32:52

            List<clsEvent> AuctionComing = Auctions.FindAll(c => c.Start >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();
            if (AuctionLive.Count() > 5) AuctionComing.RemoveRange(5, AuctionComing.Count() - 5);
            gvRemUser.DataSource = AuctionComing;
            gvRemUser.DataBind();

            List<clsEvent> TenderLive = Tenders.FindAll(c => c.Start <= SystemDetails.IndiaNow && c.End >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();
            if (TenderLive.Count() > 5) TenderLive.RemoveRange(5, TenderLive.Count() - 5);
            //TenderLive = GetUsertender(TenderLive);
            gvLiveTender.DataSource = TenderLive;
            gvLiveTender.DataBind();

            List<clsEvent> TenderComing = Tenders.FindAll(c => c.Start <= SystemDetails.IndiaNow && c.End >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();
            if (TenderComing.Count() > 5) TenderComing.RemoveRange(5, TenderComing.Count() - 5);
            //TenderComing = GetUsertender(TenderComing);
            gvUpCTender.DataSource = TenderComing;
            gvUpCTender.DataBind();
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
    

    protected void gvRemUser_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowIndex < 0)
                return;

            subs = clsSubEvent.GetList;

            List<clsSubEvent> sub = subs.FindAll(c => c.EventID == Convert.ToInt64(e.Row.Cells[0].Text));
            e.Row.Cells[1].Text = (e.Row.RowIndex + 1).ToString();
            if (((GridView)sender).ID.IndexOf("Tender") > 0)
                e.Row.Cells[4].Text = sub.Count().ToString();
            else
                e.Row.Cells[5].Text = sub.Count.ToString();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
}