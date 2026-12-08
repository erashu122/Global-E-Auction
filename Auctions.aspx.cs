   using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;


public partial class Auctions : System.Web.UI.Page
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        try
        {
            ViewStateUserKey = Session.SessionID;
            string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
            if (string.IsNullOrEmpty(type))
            {
                var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
                type = rg.UserType;
            }
            if (type == "invigilator")
            {
                MasterPageFile = AppDetails.getMasterPage(type);
            }
            else if (type == "")
            {
                this.MasterPageFile = "FrontPage.master";
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while initializing the page. Please try again later.");
        }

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
            }
            Response.AppendHeader("Refresh", "120");
            fill_Data();
            gvRemUser.Columns[6].Visible = false;
            if (AppDetails.GetUserType() != "")
            {
                string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
                if (string.IsNullOrEmpty(type))
                {
                    var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
                    type = rg.UserType;
                }
                if (type.ToLower() == "invigilator")
                {
                    gvRemUser.Columns[6].Visible = true;
                }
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
        MyEvents = clsEvent.GetList.ToArray();
    }
    static clsEvent[] MyEvents;
    protected void fill_Data()
    {
        List<clsDocument> documents = clsDocument.GetList;
        List<clsEvent> Events = clsEvent.GetActiveList();
        List<clsEvent> Auctions = Events.FindAll(c => c.EventType != "Tenders");
        string user = AppDetails.GetActiveUser();
        long userId;
        clsRegister reg = long.TryParse(user, out userId) ? clsRegister.GetbyId(userId) : null;
        string type = "";
        if (reg != null)
            type = reg.Type;
        if (type.ToLower() == "buyer")
            Auctions = Auctions.FindAll(c => c.EventType == "Forward Auction" || c.EventType == "Dutch Auction" || c.EventType == "Timed Auction" || c.EventType == "Japanese Auction" || c.EventType == "Multicurrency Auction");
        else if (type.ToLower() == "seller")
            Auctions = Auctions.FindAll(c => c.EventType == "Reverse Auction" );

        var documentEvents = documents.Select(d => (decimal?)d.EventId).ToHashSet();
        var approvedDocumentEvents = documents.Where(d => d.status == 2).Select(d => (decimal?)d.EventId).ToHashSet();
        Auctions = Auctions.FindAll(c => !documentEvents.Contains(c.ID) || approvedDocumentEvents.Contains(c.ID));
        DateTime now = SystemDetails.IndiaNow;
        List<clsEvent> AuctionLive = Auctions.FindAll(c => c.Start <= now && c.End >= now).OrderBy(c => c.Start).ToList();
        List<clsEvent> AuctionComing = Auctions.FindAll(c => c.Start >= now).OrderBy(c => c.Start).ToList();
        if (user != "")
        {
            AuctionLive = GetUserEvents(AuctionLive);
            //AuctionComing = GetUserEvents(AuctionComing);
        }
        lotCounts = clsSubEvent.GetLotCounts(AuctionLive.Concat(AuctionComing).Select(c => (decimal)c.ID));
        gvAddUser.DataSource = AuctionLive;
        gvAddUser.DataBind();
                
        gvRemUser.DataSource = AuctionComing;
        gvRemUser.DataBind();
    }
    protected List<clsEvent> GetUserEvents(List<clsEvent> Events)
    {
        long userid = Convert.ToInt64(AppDetails.GetActiveUser());
        var permitIDs = clsEventPermission.GetEventIdsForUser(userid);
        Events = Events.FindAll(c => permitIDs.Contains(c.ID));
        return Events;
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
            ClientScripts.Alert("An error occurred while binding the page. Please try again later.");
        }
    }
    private Dictionary<decimal, int> lotCounts;
    private List<clsReservePrice> reservePrices;
    protected void gvAddUser_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowIndex < 0)
                return;

            if (AppDetails.GetActiveUser() == "")
            {
                (sender as GridView).Columns[8].Visible = false;
                
            }            

            int lotCount;
            lotCounts.TryGetValue(Convert.ToInt64(e.Row.Cells[0].Text), out lotCount);
            e.Row.Cells[1].Text = (e.Row.RowIndex + 1).ToString();
            e.Row.Cells[5].Text = lotCount.ToString();

            if ((sender as GridView).ID == "gvAddUser")
            {
                if (AppDetails.GetUserType() != "")
                {
                    string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
                    if (string.IsNullOrEmpty(type))
                    {
                        var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
                        type = rg.UserType;
                    }
                    if (type.ToLower() == "customer" || type.ToLower() == "premiumuser")
                    {
                        string auctiontype = (e.Row.Cells[3].Text == "Japanese Auction") ? "JapaneseGrid_details.aspx" : (e.Row.Cells[3].Text == "Multicurrency Auction") ? "multicurrency_details.aspx" : (e.Row.Cells[3].Text == "Dutch Auction") ? "dutchGrid_details.aspx" : "grid_details.aspx";
                        ((HyperLink)e.Row.Cells[8].FindControl("LinkButton1")).NavigateUrl = auctiontype + "?key=" + clsCrypto.Encrypt("AcCuRaTeAuCtIoNeErS") + "&value=" + clsCrypto.Encrypt("^c(uR@79AuC+1oN9Er$") + "&id=" + clsCrypto.Encrypt(e.Row.Cells[0].Text);

                    }
                    else if (type.ToLower() == "invigilator")
                    {
                        var sub = clsSubEvent.GetsubeventById(Convert.ToInt64(e.Row.Cells[0].Text));
                        if (sub!= null&&sub.Count > 0 && sub[0].SubEventType == "Forward Auction")
                        {
                            if (reservePrices == null)
                                reservePrices = clsReservePrice.GetList;
                            bool isReserve = sub.All(lot => reservePrices.Any(price => price.n_SubEventID == lot.ID));
                            if (!isReserve)
                            {
                                ((HyperLink)e.Row.Cells[8].FindControl("LinkButton1")).NavigateUrl = "javascript:void(0);";
                                ((HyperLink)e.Row.Cells[8].FindControl("LinkButton1")).Attributes["onclick"] =
                                    "alert('Reserve price is not set in all subevents.'); return false;";
                                return;
                            }
                        }
                        ((HyperLink)e.Row.Cells[8].FindControl("LinkButton1")).NavigateUrl = "Inspection.aspx?key=" + clsCrypto.Encrypt("AcCuRaTeAuCtIoNeErS") + "&value=" + clsCrypto.Encrypt("^c(uR@79AuC+1oN9Er$") + "&id=" + clsCrypto.Encrypt(e.Row.Cells[0].Text);
                    }
                }
            }
            else if ((sender as GridView).ID != "gvAddUser")
            {
                if (AppDetails.GetUserType() != "")
                {
                    string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
                    if (string.IsNullOrEmpty(type))
                    {
                        var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
                        type = rg.UserType;
                    }
                    if (type.ToLower() == "customer" || type.ToLower() == "premiumuser")
                    {
                        ((HyperLink)e.Row.Cells[8].FindControl("LinkButton1")).NavigateUrl = "grid_details.aspx?key=" + clsCrypto.Encrypt("AcCuRaTeAuCtIoNeErS") + "&value=" + clsCrypto.Encrypt("^c(uR@79AuC+1oN9Er$") + "&id=" + clsCrypto.Encrypt(e.Row.Cells[0].Text);
                    }
                    else if (type.ToLower() == "invigilator")
                    {
                        ((HyperLink)e.Row.Cells[8].FindControl("LinkButton1")).NavigateUrl = "Inspection.aspx?key=" + clsCrypto.Encrypt("AcCuRaTeAuCtIoNeErS") + "&value=" + clsCrypto.Encrypt("^c(uR@79AuC+1oN9Er$") + "&id=" + clsCrypto.Encrypt(e.Row.Cells[0].Text);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding the page. Please try again later.");
        }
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
            ClientScripts.Alert("An error occurred while binding the page. Please try again later.");
        }
    }
    protected void gvRemUser_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "View")
            {
                //Session["EventID"] = (sender as GridView).Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text;
                //Response.Redirect("viewevent.aspx", false);
                Response.Redirect("viewevt.aspx?EventID=" + clsCrypto.Encrypt((sender as GridView).Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text), false);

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
            ClientScripts.Alert("An error occurred while binding the page. Please try again later.");
        }
    }
}
