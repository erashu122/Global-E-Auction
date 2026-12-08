using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;

public partial class Index_New : System.Web.UI.Page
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
            if (!Page.IsPostBack)
            {
                Response.AppendHeader("Refresh", "120");
                //bindDummyRow();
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

    protected void bindDummyRow()
    {
        clsEvent[] ev = new clsEvent[1];
        ev[0] = new clsEvent();

        gvAddUser.DataSource = ev;
        gvAddUser.DataBind();
    }

    static List<clsEvent> MyEvents;
    [WebMethod]
    public static List<clsEvent> getLiveAuctions()
    {
        SetMyEvent();
        List<clsEvent> Auctions = MyEvents.FindAll(c=>c.EventType != "Tenders");
        List<clsEvent> AuctionLive = Auctions.FindAll(c=>c.Start <= SystemDetails.IndiaNow && c.End>=SystemDetails.IndiaNow).OrderBy(c=>c.Start).ToList();
        AuctionLive = GetUserEvents(AuctionLive);
        if (AuctionLive.Count() > 5) AuctionLive.RemoveRange(5, AuctionLive.Count() -5);
        return AuctionLive;
    }

    [WebMethod]
    public static List<clsEvent> getUpcomingAuctions()
    {
        List<clsEvent> Auctions = MyEvents.FindAll(c=>c.EventType != "Tenders");
        List<clsEvent> AuctionComing = Auctions.FindAll(c=>c.Start >=SystemDetails.IndiaNow).OrderBy(c=>c.Start).ToList();
        //AuctionComing = GetUserEvents(AuctionComing);
        if (AuctionComing.Count() > 5) AuctionComing.RemoveRange(5, AuctionComing.Count() -5);
        return AuctionComing;
    }
    [WebMethod]
    public static List<clsEvent> getLiveTenders()
    {
        List<clsEvent> Tenders = MyEvents.FindAll(c=>c.EventType == "Tenders");
        List<clsEvent> TenderLive = Tenders.FindAll(c=>c.Start<=SystemDetails.IndiaNow && c.End>=SystemDetails.IndiaNow).OrderBy(c=>c.Start).ToList();
        TenderLive = GetUsertender(TenderLive);
        if (TenderLive.Count() > 5) TenderLive.RemoveRange(5, TenderLive.Count() -5);
        return TenderLive;
    }

    [WebMethod]
    public static List<clsEvent> getUpcomingTenders()
    {
        List<clsEvent> Tenders = MyEvents.FindAll(c=>c.EventType == "Tenders");
        List<clsEvent> TenderComing = Tenders.FindAll(c=>c.Start>=SystemDetails.IndiaNow).OrderBy(c=>c.Start).ToList();
        TenderComing = GetUsertender(TenderComing);
        if (TenderComing.Count() > 5) TenderComing.RemoveRange(5, TenderComing.Count() -5);
        return TenderComing;
    }
    protected static void SetMyEvent()
    {
        if (MyEvents == null)
            MyEvents = clsEvent.GetList;
    }
    protected void fill_Data()
    {
        //if (MyEvents == null)
        //{
        //    Thread t1 = new Thread(new ThreadStart(GetEvents));
        //    t1.Start();
        //}
        MyEvents = clsEvent.GetList;//, clsEvent.FindAll("EventType", Op.NotEquals, "Tenders", ));
        List<clsEvent> Auctions = MyEvents.FindAll(c=>c.EventType != "Tenders");
        List<clsEvent> Tenders = MyEvents.FindAll(c=>c.EventType == "Tenders");

        List<clsEvent>  AuctionLive = Auctions.OrderBy(c=>c.Start).ToList().FindAll(c=>c.Start <= SystemDetails.IndiaNow && c.End >= SystemDetails.IndiaNow);
        AuctionLive = GetUserEvents(Auctions);
        if (AuctionLive.Count() > 5) AuctionLive.RemoveRange(5, AuctionLive.Count() -5);
        gvAddUser.DataSource = AuctionLive;
        gvAddUser.DataBind();
        
        List<clsEvent> AuctionComing = Auctions.FindAll(c=>c.Start >=SystemDetails.IndiaNow).OrderBy(c=>c.Start).ToList();
        //AuctionComing = GetUserEvents(AuctionComing);
        if (AuctionComing.Count() > 5) AuctionComing.RemoveRange(5, AuctionComing.Count() -5);
        gvRemUser.DataSource = AuctionComing;
        gvRemUser.DataBind();
        
        List<clsEvent> TenderLive = Tenders.FindAll(c=>c.Start<=SystemDetails.IndiaNow && c.End>=SystemDetails.IndiaNow).OrderBy(c=>c.Start).ToList();
        TenderLive = GetUsertender(TenderLive);
        if (TenderLive.Count() > 5) TenderLive.RemoveRange(5, TenderLive.Count() -5);
        gvLiveTender.DataSource = TenderLive;
        gvLiveTender.DataBind();
     
        List<clsEvent> TenderComing = Tenders.FindAll(c=>c.Start>=SystemDetails.IndiaNow).OrderBy(c=>c.Start).ToList();
        TenderComing = GetUsertender(TenderComing);
        if (TenderComing.Count() > 5) TenderComing.RemoveRange(5, TenderComing.Count() -5);
        gvUpCTender.DataSource = TenderComing;
        gvUpCTender.DataBind();
    }

    protected static List<clsEvent> GetUserEvents(List<clsEvent> Events)
    {
        List<clsEvent> even = new List<clsEvent>();
        long user = Convert.ToInt64(AppDetails.GetActiveUser());
        var permitIDs = clsEventPermission.GetEventIdsForUser(user);
        even = Events.FindAll(d => permitIDs.Contains(d.ID));
        return even;
    }
    protected static List<clsEvent> GetUsertender(List<clsEvent> Tenders)
    {
        long user = Convert.ToInt64(AppDetails.GetActiveUser());
        List<clsEventPermission> EventPermission = clsEventPermission.GetList.ToList();
        for (int i = 0; i < Tenders.Count(); i++)
        {
            List<clsEventPermission> subEvent = EventPermission.FindAll(c => (c.EventID == Tenders[i].ID) && (c.UserID == user));
            Tenders[i].Delete = (short)((subEvent.Count() != 0) ? 1 : 0);
        }
        return Tenders;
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
                    ((HyperLink)e.Row.Cells[7].FindControl("LinkButton1")).NavigateUrl = "grid_details.aspx?key=" + clsCrypto.Encrypt("AcCuRaTeAuCtIoNeErS") + "&value=" + clsCrypto.Encrypt("^c(uR@79AuC+1oN9Er$") + "&id=" + clsCrypto.Encrypt(e.Row.Cells[0].Text);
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
                ClientScripts.Alert("Request send sucussfully");
                fill_Data();
            }
            if (e.CommandName == "View")
            {
                Session["EventID"] = (sender as GridView).Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text;
                Response.Redirect("viewevent.aspx", false);
            }
            if (e.CommandName == "Select")
            {
                Session["EventID"] = (sender as GridView).Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text;
                Response.Redirect("TenderList.aspx",false);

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
            Response.Redirect("grid_details.aspx?key=" + clsCrypto.Encrypt("AcCuRaTeAuCtIoNeErS") + "&value=" + clsCrypto.Encrypt("^c(R@79AuC+1oN9Er$") + "&id=" + clsCrypto.Encrypt("Accu^" + gvr.Cells[0].Text + "^EEr$"));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("Oops! Something went wrong while trying to redirect you. Please try again or contact support.");
        }
    }
}