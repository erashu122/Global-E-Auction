using NLog;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Inspection : System.Web.UI.Page
{
    [ThreadStatic] private static List<clsSubEvent> arraysubevent;
    [ThreadStatic] private static List<clsBid> bids;
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    [WebMethod]
    public static string GetDate()
    {
        return SystemDetails.IndiaNow.ToString("dd-MMM-yyyy hh:mm:ss");
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            if (!IsPostBack)
            {
                arraysubevent = null;
                txtEvent.Text = HttpContext.Current.Request.QueryString["ID"];
                txtEvent.Style[HtmlTextWriterStyle.Display] = "none";
                Label3.Text = AppDetails.GetUserName();
                string id = clsCrypto.Decrypt(txtEvent.Text);
                long evt = Convert.ToInt64(id);
                clsEvent et = clsEvent.GeteventsbyId(evt);
                if (et != null)
                {
                    txtType.Text = (et.AuctionSubType == "Transportation Auction" ? et.AuctionSubType : et.EventType);
                    txtType.Style[HtmlTextWriterStyle.Display] = "none";
                    txtSubType.Text = et.AuctionSubType;
                    txtSubType.Style[HtmlTextWriterStyle.Display] = "none";

                    Label2.Text = et.EventName;
                    Label1.Text = et.Onbehalf;
                }

            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }

    public static void FillSubevent()
    {
        if (arraysubevent == null)
        {
            string id = clsCrypto.Decrypt(HttpContext.Current.Request.QueryString["ID"]);
            long evt = Convert.ToInt64(id);
            arraysubevent = clsSubEvent.GetsubeventById(evt);
        }
    }

    public static List<clsSubEvent> GetUserEvents(List<clsSubEvent> SubEvents)
    {
        List<clsSubEvent> events = new List<clsSubEvent>();
        long auser = Convert.ToInt64(AppDetails.GetActiveUser());
        List<clsEventPermission> permits = clsEventPermission.GetList;
        foreach (clsSubEvent se in SubEvents)
        {
            if (permits.FindAll(c => c.SubEventID == se.ID && c.UserID == auser).Count() != 0)
                events.Add(se);
        }
        return events;
    }

    [WebMethod]
    public static List<clsSubEvent> Filldata(string EventId)
    {
        long eid = Convert.ToInt64(clsCrypto.Decrypt(EventId));
        arraysubevent = clsSubEvent.GetsubeventById(eid);
        FillBid();
        bids = clsBid.GetBidsbyId(eid);
        List<clsSubEvent> arr = arraysubevent.FindAll(c => c.EventID == eid && c.Start <= SystemDetails.IndiaNow && c.End >= SystemDetails.IndiaNow);
        arr = GetUserEvents(arr);
        return arr;
    }

    public static void FillBid()
    {
        string id = clsCrypto.Decrypt(HttpContext.Current.Request.QueryString["ID"]);
        long evt = Convert.ToInt64(id);
        //if (bidinfo.getBids == null)
        bidinfo.getBids = clsBid.GetBidsbyId(evt);
        bids = bidinfo.getBids;
    }
    [WebMethod]
    public static clsBiddetails Getdata(string SubeventID)
    {
        bids = null;
        return clsBiddetails.Getdata(SubeventID, arraysubevent, ref bids, Convert.ToInt64(AppDetails.GetActiveUser()));
    }
    public static void FillSubeventbySubEvent(string SubEventId)
    {
        long subEventId = Convert.ToInt64(SubEventId);
        //List<clsSubEvent> allLots = clsSubEvent.GetList ?? new List<clsSubEvent>();
        clsSubEvent lot = clsSubEvent.GetbyId(subEventId);
        if (lot == null || !lot.EventID.HasValue)
        {
            arraysubevent = new List<clsSubEvent>();
            return;
        }

        long eventId = Convert.ToInt64(lot.EventID.Value);
        arraysubevent = (clsSubEvent.GetsubeventById(eventId) ?? new List<clsSubEvent>())
            .Where(x => x.EventID == eventId)
            .ToList();
    }
    [WebMethod]
    //public static List<clsBiddetails> GetData(List<string> SubeventID)
    //{
    //    List<clsBiddetails> bidss = new List<clsBiddetails>();
    //    bids = null;
    //    FillBid();
    //    if (SubeventID.Count() != 0)
    //        FillSubeventbySubEvent(SubeventID[0]);

    //    clsSubEvent subevt;
    //    clsBiddetails bid1;
    //    long userid = Convert.ToInt64(AppDetails.GetActiveUser());
    //    foreach (string SubeventID1 in SubeventID)
    //    {
    //        subevt = arraysubevent.Find(c => c.ID == Convert.ToInt64(SubeventID1));
    //        bid1 = clsBiddetails.Getdata(SubeventID1, arraysubevent, ref bids, userid);

    //        bidss.Add(bid1);
    //    }
    //    return bidss;
    //}
    public static List<clsBiddetails> GetData(List<string> SubeventID)
    {
        List<clsBiddetails> result = new List<clsBiddetails>();
        if (SubeventID == null || SubeventID.Count == 0)
            return result;

        long userId = Convert.ToInt64(AppDetails.GetActiveUser());
        bids = null;
        FillBid();
        foreach (string idText in SubeventID)
        {
            long subEventId;
            if (!long.TryParse(idText, out subEventId))
                continue;


            clsSubEvent lot = clsSubEvent.GetbyId(subEventId);
            if (lot == null)
                continue;

            // clsBiddetails receives only bids for this lot's event.
            //bids = clsBid.GetbyId(Convert.ToInt64(lot.EventID.Value)) ?? new List<clsBid>();
            result.Add(clsBiddetails.Getdata(idText, arraysubevent, ref bids, userId));
        }
        return result;
    }
}