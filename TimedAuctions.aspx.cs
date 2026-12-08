
   using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;


public partial class TimedAuctions : System.Web.UI.Page
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
        if (AppDetails.GetUserType().Trim() == "")
            this.MasterPageFile = "FrontPage.master";
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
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
                    gvRemUser.Columns[6].Visible = true;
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

        List<clsEvent> Events = clsEvent.GetList;
        List<clsEvent> Auctions = Events.FindAll(c => c.EventType != "Tenders" );
        string user = AppDetails.GetActiveUser();
        long userId;
        clsRegister reg = long.TryParse(user, out userId) ? clsRegister.GetbyId(userId) : null;
        string type = "";
        if (reg != null)
            type = reg.Type;
        if (type.ToLower() == "buyer")
            Auctions = Auctions.FindAll(c => c.EventType == "Timed Auction");
        else if (type.ToLower() == "seller")
            Auctions = Auctions.FindAll(c => c.EventType == "Timed Auction");

        List<clsEvent> AuctionLive = Auctions.FindAll(c => c.Start <= SystemDetails.IndiaNow && c.End >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();
        List<clsEvent> AuctionComing = Auctions.FindAll(c => c.Start >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();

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
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    private Dictionary<decimal, int> lotCounts;
    protected void gvAddUser_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowIndex < 0)
                return;

            if (AppDetails.GetActiveUser() == "")
            {
                (sender as GridView).Columns[7].Visible = false;
                e.Row.Cells[7].Visible = false;
            }
            else if (AppDetails.GetActiveUser() == "")
            {
                (sender as GridView).Columns[7].Visible = false;
                e.Row.Cells[7].Visible = false;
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
                        ((HyperLink)e.Row.Cells[7].FindControl("LinkButton1")).NavigateUrl = "grid_details.aspx?key=" + clsCrypto.Encrypt("AcCuRaTeAuCtIoNeErS") + "&value=" + clsCrypto.Encrypt("^c(uR@79AuC+1oN9Er$") + "&id=" + clsCrypto.Encrypt(e.Row.Cells[0].Text);
                    else if (type.ToLower() == "invigilator")
                        ((HyperLink)e.Row.Cells[7].FindControl("LinkButton1")).NavigateUrl = "Inspection.aspx?key=" + clsCrypto.Encrypt("AcCuRaTeAuCtIoNeErS") + "&value=" + clsCrypto.Encrypt("^c(uR@79AuC+1oN9Er$") + "&id=" + clsCrypto.Encrypt(e.Row.Cells[0].Text);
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
                        ((HyperLink)e.Row.Cells[8].FindControl("LinkButton1")).NavigateUrl = "grid_details.aspx?key=" + clsCrypto.Encrypt("AcCuRaTeAuCtIoNeErS") + "&value=" + clsCrypto.Encrypt("^c(uR@79AuC+1oN9Er$") + "&id=" + clsCrypto.Encrypt(e.Row.Cells[0].Text);
                    else if (type.ToLower() == "invigilator")
                        ((HyperLink)e.Row.Cells[8].FindControl("LinkButton1")).NavigateUrl = "Inspection.aspx?key=" + clsCrypto.Encrypt("AcCuRaTeAuCtIoNeErS") + "&value=" + clsCrypto.Encrypt("^c(uR@79AuC+1oN9Er$") + "&id=" + clsCrypto.Encrypt(e.Row.Cells[0].Text);
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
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
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void gvRemUser_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "View")
            {
                Session["EventID"] = (sender as GridView).Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text;
                Response.Redirect("viewevent.aspx");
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
}
