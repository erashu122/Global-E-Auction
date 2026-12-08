using Microsoft.AspNet.SignalR;
using NLog;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class grid_details : System.Web.UI.Page
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    // Mutable auction data must never be shared by concurrent ASP.NET requests.
    // ThreadStatic isolates legacy helper-method state per request thread; entry points
    // below reload the relevant event/lot data before using it.
    [ThreadStatic] private static List<clsSubEvent> subEvents;
    [ThreadStatic] private static clsEvent events;
    [ThreadStatic] private static List<clsBid> bids;
    [ThreadStatic] private static List<clsAutoBid> autoBids;
    [ThreadStatic] private static List<clsEventPermission> permits;
    [ThreadStatic] private static double? Getcurrentcurrencyamt;
    [ThreadStatic] private static bool locked;
    private static readonly ConcurrentDictionary<long, object> LotLocks =
       new ConcurrentDictionary<long, object>();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    private static object GetLotLock(long subEventId)
    {
        return LotLocks.GetOrAdd(subEventId, delegate (long ignored) { return new object(); });
    }

    private static void ResetAuctionContext()
    {
        subEvents = null;
        events = null;
        bids = null;
        autoBids = null;
        permits = null;
        Getcurrentcurrencyamt = null;
        locked = false;
    }

    private static bool LoadLotContext(long subEventId)
    {
        //List<clsSubEvent> allLots = clsSubEvent.GetList ?? new List<clsSubEvent>();
        clsSubEvent lot = clsSubEvent.GetbyId(subEventId);
        if (lot == null || !lot.EventID.HasValue)
            return false;

        long eventId = Convert.ToInt64(lot.EventID.Value);
        subEvents = clsSubEvent.GetsubeventById(eventId) ?? new List<clsSubEvent>();
        //subEvents = subEvents.Where(x => x.EventID == eventId).ToList();
        events = clsEvent.GeteventsbyId(eventId);
        bids = clsBid.GetBidsbyId(eventId) ?? new List<clsBid>();
        autoBids = clsAutoBid.GetautoBidsbyId(eventId) ?? new List<clsAutoBid>();
        permits = clsEventPermission.GetPermissionbyId(eventId) ?? new List<clsEventPermission>();
        return subEvents.Any(x => x.ID == subEventId);
    }
    public static bool CheckLogin()
    {
        HttpContext context = HttpContext.Current;
        if (context == null || context.Request == null || context.Request.Cookies == null)
            return false;

        HttpCookie typeCookie = context.Request.Cookies["AA_Type"];
        if (typeCookie == null || string.IsNullOrWhiteSpace(typeCookie.Value))
            return false;

        string type = typeCookie.Value;
        return type == "e/PN+7Lc71b5wkzt2gAMIAYeRU+GizR0j8O5f8g4c6U="
            || type == "rr5Wddu2buz5UA+G9dT9Ucj/eOlQpQPpxXStNyfzZdQ="
            || type == "eIHM+BunzuoeIxT+vbGPwsjKGEvoRIkAJ1003lbAWGo="
            || type == "vQTGzr8ye7uUV7/aNsz30pPvYKr2DCr5kkcqhTNnHyw=";
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        ResetAuctionContext();
        #region Login
        if ((Request.Cookies.Count == 0) || (Request.Cookies == null))
            Response.Redirect("default.aspx");

        string url = "?requestURL=" + Request.Url.Segments[Request.Url.Segments.Count() - 1];
        if ((AppDetails.GetUserType() != "") && (AppDetails.GetActiveUser() != ""))
        {
            if (AppDetails.GetUserType().ToLower() != "customer" && AppDetails.GetUserType().ToLower() != "premiumuser")
                Response.Redirect("login.aspx");
        }
        else
            Response.Redirect("login.aspx" + url);


        #endregion
        //ClientScripts.Alert(Request.Cookies["AA_Type"].Value);
        if (!IsPostBack)
        {
            //subEvents = null;
            Label1.Text = AppDetails.GetUserName();
            txtEvent.Text = HttpContext.Current.Request.QueryString["ID"];
            txtEvent.Style[HtmlTextWriterStyle.Display] = "none";
            string id = clsCrypto.Decrypt(txtEvent.Text);
            subEvents = null;
            FillSubeventbyEvent(id);
            long evt = Convert.ToInt64(id);
            events = clsEvent.GeteventsbyId(evt);
            clsEvent et = events;
            permits = clsEventPermission.GetPermissionbyId(evt);
            // subEvents = clsSubEvent.GetList.FindAll(C => (C.End.CompareTo(SystemDetails.IndiaNow) > -1));
            if (et != null)
            {
                //string data = subEvents[0].SubEventNo;
                lblEvent.Text = et.EventName;
                lblonbehalf.Text = et.Onbehalf;
                txtType.Text = (et.AuctionSubType == "Transportation Auction" ? et.AuctionSubType : et.EventType);
                txtSubType.Text = et.AuctionSubType;
                long userid = Convert.ToInt64(AppDetails.GetActiveUser());
                if (et.EventType == "Forward Auction")
                {
                    var ids = subEvents.Select(x => x.ID).ToList();

                    bool isReserve = ids.All(d => clsReservePrice.GetList.Any(c => c.n_SubEventID == d));
                    if (!isReserve)
                    {
                        ClientScripts.Call("alert('Reserve price is not set in all subevents.'); location.href='auctions.aspx'");
                    }
                }
                clsTncAccept acc = clsTncAccept.GetList.Find(c => c.EventID == evt && c.UserID == userid);
                if (acc == null || !acc.Accept.Value)
                    //9557537966//Vishnu//
                    ClientScripts.Call("alert('You have not accepted Terms and Condition. Please Accept Terms and condition first'); location.href='AcceptTnc.aspx?id=" + txtEvent.Text + "'");
                msg.InnerHtml = "<center><span style='font-weight: bold; font-size: 20px; color: blue;'>Global e-Auction is not responsible for any bid entered in the last few seconds. Bidders are also informed that if any bid is entered in last " + ((et.EventType != "Timed Auction") ? et.TimeExtension + " minutes there will be an auto extension of " + et.AutoExtension.ToString() + " minutes." : "" + et.TimeExtension.ToString() + " minutes there will be an auto extension of " + et.AutoExtension.ToString() + " minute.") + "</span></center>";
            }
        }
    }

    

    [WebMethod]
    public static string GetDate()
    {
        return SystemDetails.IndiaNow.ToString("dd-MM-yyyy HH:mm:ss");
    }
    public static void FillSubeventbyEvent(string EventId)
    {
        long eventId = Convert.ToInt64(EventId);
        subEvents = (clsSubEvent.GetsubeventById(eventId) ?? new List<clsSubEvent>())
            .Where(lot => lot.EventID == eventId && lot.End.CompareTo(SystemDetails.IndiaNow) >= 0)
            .ToList();
    }

    public static void FillSubeventbySubEvent(string SubEventId)
    {
        long subEventId = Convert.ToInt64(SubEventId);
        //List<clsSubEvent> allLots = clsSubEvent.GetList ?? new List<clsSubEvent>();
        clsSubEvent lot = clsSubEvent.GetbyId(subEventId);
        if (lot == null || !lot.EventID.HasValue)
        {
            subEvents = new List<clsSubEvent>();
            return;
        }

        long eventId = Convert.ToInt64(lot.EventID.Value);
        subEvents = (clsSubEvent.GetsubeventById(eventId) ?? new List<clsSubEvent>())
            .Where(x => x.EventID == eventId)
            .ToList();
    }

    public static List<clsSubEvent> GetUserEvents(List<clsSubEvent> eventLots, string EventId)
    {
        long eventId = Convert.ToInt64(EventId);
        long userId = Convert.ToInt64(AppDetails.GetActiveUser());
        List<clsEventPermission> eventPermissions =
            clsEventPermission.GetPermissionbyId(eventId) ?? new List<clsEventPermission>();

        HashSet<decimal> permittedSubEventIds = new HashSet<decimal>(
            eventPermissions
                .Where(p => p.EventID == eventId && p.UserID.HasValue &&
                            p.UserID.Value == userId && p.SubEventID.HasValue)
                .Select(p => p.SubEventID.Value));

        return (eventLots ?? new List<clsSubEvent>())
            .Where(lot => lot.EventID == eventId && permittedSubEventIds.Contains(lot.ID))
            .OrderBy(lot => lot.SerialNo)
            .ToList();
    }

    [WebMethod]
    public static string getAuctionMessage(string EventID)
    {
        EventID = clsCrypto.Decrypt(EventID);
        return clsAuctionFlashMsg.getLatestMessage(EventID);
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static List<clsSubEvent> Filldata(string EventId)
    {
        if (!CheckLogin())
            return new List<clsSubEvent>();

        try
        {
            if (string.IsNullOrWhiteSpace(EventId))
                return new List<clsSubEvent>();

            long eventId = Convert.ToInt64(clsCrypto.Decrypt(EventId));
            ResetAuctionContext();

            // Always fetch lots for the requested event; never reuse another event's list.
            List<clsSubEvent> currentEventLots =
                clsSubEvent.GetsubeventById(eventId) ?? new List<clsSubEvent>();
            currentEventLots = currentEventLots
                .Where(lot => lot.EventID == eventId)
                .OrderBy(lot => lot.SerialNo)
                .ToList();

            return GetUserEvents(currentEventLots, eventId.ToString());
        }
        catch (Exception ex)
        {
            logger.Error(ex, "Filldata failed for EventId: " + EventId);
            return new List<clsSubEvent>();
        }
    }
    [WebMethod]
    public static List<string> getDateTime(string EventId)
    {
        EventId = clsCrypto.Decrypt(EventId);
        List<clsEvent> evts = clsEvent.GetList;
        clsEvent evt = evts.Find(c => c.ID == Convert.ToInt64(EventId));
        List<string> dts = new List<string>();
        dts.Add(evt.Start.ToString("dd-MMM-yyyy HH:mm:ss"));
        dts.Add(evt.End.ToString("dd-MMM-yyyy HH:mm:ss AM/PM"));
        return dts;

    }
    [WebMethod]
    public static List<clsBiddetails> GetData(string EventId, List<string> SubeventID)
    {
        List<clsBiddetails> result = new List<clsBiddetails>();
        if (!CheckLogin() || SubeventID == null || SubeventID.Count == 0)
            return result;

        long eventId = Convert.ToInt64(clsCrypto.Decrypt(EventId));
        long userId = Convert.ToInt64(AppDetails.GetActiveUser());
        var requestedLots = new HashSet<decimal>();
        foreach (string idText in SubeventID)
        {
            long subEventId;
            if (long.TryParse(idText, out subEventId))
                requestedLots.Add(subEventId);
        }

        var lots = clsSubEvent.GetsubeventById(eventId).Where(lot => requestedLots.Contains(lot.ID)).ToList();
        var permittedLots = GetUserEvents(lots, eventId.ToString());
        if (permittedLots.Count == 0)
            return result;

        var eventBids = clsBid.GetBidsbyId(eventId) ?? new List<clsBid>();
        var bidsByLot = eventBids.ToLookup(bid => bid.SubEventID);
        foreach (clsSubEvent lot in permittedLots)
        {
            var lotBids = bidsByLot[lot.ID].ToList();
            result.Add(clsBiddetails.Getdata(lot, ref lotBids, userId));
        }
        return result;
    }

    [WebMethod]
    public static string MyBid(string SubEventId, string Amount)
    {
        if (!CheckLogin())
            return "invalidlogin";

        long subEventId;
        if (!long.TryParse(SubEventId, out subEventId) || subEventId <= 0)
            return "Invalid";

        lock (GetLotLock(Convert.ToInt64(SubEventId)))
        {
            ResetAuctionContext();
            if (!LoadLotContext(Convert.ToInt64(SubEventId)))
                return "Invalid";

            // Refresh inside the lot lock so validation uses the latest persisted bids.
            //long eventId = Convert.ToInt64(subEvents.First(x => x.ID == subEventId).EventID.Value);
            //bids = clsBid.GetbyId(eventId) ?? new List<clsBid>();
            //autoBids = clsAutoBid.GetbyId(eventId) ?? new List<clsAutoBid>();
            return MyBidCore(SubEventId, Amount);
        }
    }

    private static string MyBidCore(string SubEventId, string Amount)
    {
        string returnvalue = string.Empty;
        try
        {
            
            string Evt_type = "";
            if (!locked)
            {
                locked = true;
                double EnteredBid = Convert.ToDouble(Amount);
                double HighestBid = 0;
                double HighestAutoBid = 0;
                // An empty event-specific list is valid; never fall back to all auctions.
                if (autoBids == null)
                    autoBids = new List<clsAutoBid>();
                if (bids == null)
                    bids = new List<clsBid>();

                //FillSubeventbySubEvent(SubEventId);
                List<clsBid> arraybid = bids.FindAll(c => c.SubEventID == Convert.ToInt64(SubEventId));
                List<clsAutoBid> arrayAutoBid = autoBids.FindAll(c => c.SubEventID == Convert.ToInt64(SubEventId));
                clsSubEvent se = subEvents.Find(a => a.ID == Convert.ToInt64(SubEventId));

                arraybid = (se.SubEventType == "Reverse Auction" || se.SubEventType == "Dutch Auction") ? arraybid.OrderBy(c => Convert.ToDouble(c.Amount)).ToList() : arraybid.OrderByDescending(c => Convert.ToDouble(c.Amount)).ToList();
                Evt_type = se.SubEventType;
                HighestBid = (arraybid.Count > 0) ? Convert.ToDouble(arraybid.First().Amount) : (((se.SubEventType == "Reverse Auction" || se.SubEventType == "Dutch Auction") && se.StartValue.Value == 0) ? (EnteredBid - se.Increment) : Convert.ToDouble(se.StartValue));
                if (arrayAutoBid.Count > 0)
                    HighestAutoBid = (se.SubEventType == "Reverse Auction" || se.SubEventType == "Dutch Auction") ? arrayAutoBid.Min(c => Convert.ToDouble(c.Amount)) : arrayAutoBid.Max(c => Convert.ToDouble(c.Amount));
                if (EnteredBid == HighestAutoBid)
                {
                    locked = false;
                    return "bidequal";
                }
                long userid = Convert.ToInt64(AppDetails.GetActiveUser());
                string AuctionSubType = "";
                double nextbid = Convert.ToDouble((HighestBid + se.Increment).ToString("f2"));
                if (events == null)
                    events = clsEvent.GeteventsbyId(Convert.ToInt64(se.EventID));
                clsEvent evt = events;
                if (evt != null)
                    AuctionSubType = evt.AuctionSubType;
                if (AuctionSubType == "Rank Auction")
                {
                    List<clsBid> myBids = arraybid.FindAll(C => C.UserId == userid);
                    myBids = (se.SubEventType == "Reverse Auction" || se.SubEventType == "Dutch Auction") ? myBids.OrderBy(c => Convert.ToDouble(c.Amount)).ToList() : myBids.OrderByDescending(c => Convert.ToDouble(c.Amount)).ToList();
                    double newBid = (myBids.Count > 0) ? Convert.ToDouble(myBids.First().Amount) : Convert.ToDouble(se.StartValue);
                    //Check for reducing or increasing his bids
                    if ((EnteredBid >= newBid) && (se.SubEventType == "Reverse Auction" || se.SubEventType == "Dutch Auction"))
                    {
                        locked = false;
                        return "Invalid Higher";
                    }
                    else if (EnteredBid <= newBid && se.SubEventType != "Reverse Auction" && se.SubEventType != "Dutch Auction")
                    {
                        locked = false;
                        return "Invalid Lower";
                    }

                    if (EnteredBid == se.StartValue.Value)
                    {
                        locked = false;
                        return "Invalid";
                    }
                    else if ((EnteredBid >= se.StartValue.Value) && (se.SubEventType == "Reverse Auction" || se.SubEventType == "Dutch Auction"))
                    {
                        locked = false;
                        return "Invalid Higher";
                    }
                    else if (EnteredBid <= se.StartValue.Value && se.SubEventType != "Reverse Auction" && se.SubEventType != "Dutch Auction")
                    {
                        locked = false;
                        return "Invalid Lower";
                    }

                    locked = false;
                    InsertBid(se, Convert.ToInt64(SubEventId), EnteredBid, se.Increment); //input bid
                    return "Sucess";
                }

                if ((EnteredBid >= HighestBid) && (se.SubEventType == "Reverse Auction" || se.SubEventType == "Dutch Auction"))
                    returnvalue = "Invalid Higher";
                else if (EnteredBid <= HighestBid && se.SubEventType != "Reverse Auction")
                    returnvalue = "Invalid Lower";
                else if ((EnteredBid < (HighestBid + (se.Increment * 5)) && se.SubEventType == "Reverse Auction") || (EnteredBid > (HighestBid + (se.Increment * 5)) && se.SubEventType != "Reverse Auction"))
                    returnvalue = "InvalidBid";
                else
                {
                    double minimumicrement = se.Increment;
                    if (((EnteredBid <= nextbid) && (se.SubEventType == "Reverse Auction" || se.SubEventType == "Dutch Auction")) || (EnteredBid >= nextbid && se.SubEventType != "Reverse Auction" && se.SubEventType != "Dutch Auction"))
                    {
                        DateTime dt = subEvents.Find(c => c.ID == Convert.ToInt64(SubEventId)).End;
                        if (SystemDetails.IndiaNow.AddSeconds(3).CompareTo(dt) != -1)
                            returnvalue = "Invalid";
                        else
                        {
                            InsertBid(se, Convert.ToInt64(SubEventId), EnteredBid, minimumicrement); //input bid
                            returnvalue = "Sucess";
                        }
                    }
                    else
                        returnvalue = "Invalid";
                }
                locked = false;
            }
            else
            {
                return "Already Processing";
            }

        }
        catch (Exception ex)
        { ClientScripts.Alert(ex.Message); locked = false; }
        return returnvalue;
    }

    private static void BroadcastAuctionUpdate(long eventId, long subEventId)
    {
        try
        {
            if (subEvents == null)
                subEvents = clsSubEvent.GetsubeventById(Convert.ToInt64(eventId));

            clsSubEvent se = subEvents.Find(x => x.ID == subEventId);
            if (se == null)
                return;


            bids = clsBid.GetBidsbyId(Convert.ToInt64(eventId));

            if (permits == null)
                permits = clsEventPermission.GetPermissionbyId(Convert.ToInt64(eventId));

            var hub = GlobalHost.ConnectionManager.GetHubContext<AuctionHub>();

            // IMPORTANT:
            // auctionUpdated is common/auction-wide data. Do NOT send the
            // triggering user's CurrentRank/LastBid to every browser.
            long triggeringUserId = Convert.ToInt64(AppDetails.GetActiveUser());
            clsBiddetails commonDetails = clsBiddetails.Getdata(se, ref bids, triggeringUserId);

            string commonLastBid = commonDetails.lastbid;
            string commonRank = commonDetails.CurrentRank;

            commonDetails.lastbid = "0.00";
            commonDetails.CurrentRank = "0";

            var commonUpdate = new AuctionSignalRUpdate
            {
                EventId = eventId,
                SubEventId = subEventId,
                Bid = commonDetails,
                EndDate = se.EndDate.HasValue ? se.EndDate.Value.ToString("dd-MMM-yyyy") : "",
                EndTime = se.EndTime.HasValue ? se.EndTime.Value.ToString(@"hh\:mm\:ss") : "",
                EndText = se.End.ToString("dd-MMM-yyyy HH:mm:ss")
            };

            // 1. Send only auction-wide values to everyone.
            hub.Clients.Group(AuctionHub.GroupName(eventId))
                .auctionUpdated(commonUpdate);

            // 2. Send PERSONAL LastBid + CurrentRank to every permitted user.
            // This makes User A show rank 1 while User B can simultaneously
            // show rank 2 after the same bid.
            var userIds = permits
                .Where(p => p.EventID == eventId && p.UserID != null)
                .Select(p => Convert.ToInt64(p.UserID))
                .Distinct()
                .ToList();

            // Make sure the user who actually submitted the bid is included.
            if (!userIds.Contains(triggeringUserId))
                userIds.Add(triggeringUserId);

            foreach (long userId in userIds)
            {
                try
                {
                    clsBiddetails personal = clsBiddetails.Getdata(se, ref bids, userId);

                    hub.Clients.Group(AuctionHub.UserGroupName(userId))
                        .auctionMyBidUpdated(new
                        {
                            SubEventId = subEventId,
                            LastBid = personal.lastbid,
                            CurrentRank = personal.CurrentRank,
                            Rank1 = personal.rank1
                        });
                }
                catch
                {
                    // One user's rank calculation must not stop updates for others.
                }
            }
        }
        catch
        {
            // SignalR must never break the bid transaction.
        }
    }

    public static void InsertBid(clsSubEvent _subevent, long _subeventId, double _bidamount, double _minimumicrement)
    {
        try
        {
            if (_bidamount > 0)
            {
                #region AutoBidBefore

                if (autoBids == null) autoBids = clsAutoBid.GetautoBidsbyId(Convert.ToInt64(_subevent.EventID.Value)) ?? new List<clsAutoBid>();
                if (bids == null) bids = clsBid.GetBidsbyId(Convert.ToInt64(_subevent.EventID.Value)) ?? new List<clsBid>();
                if (subEvents == null) subEvents = clsSubEvent.GetsubeventById(Convert.ToInt64(_subevent.EventID.Value)) ?? new List<clsSubEvent>();
                List<clsAutoBid> arrayautobid = autoBids.FindAll(c => c.EventID == _subevent.EventID && c.SubEventID == _subeventId);//.OrderByDescending(c => c.Amount).ToList();
                arrayautobid = ((_subevent.SubEventType != "Reverse Auction" && _subevent.SubEventType != "Dutch Auction") ? arrayautobid.OrderByDescending(c => Convert.ToDouble(c.Amount)) : arrayautobid.OrderBy(c => Convert.ToDouble(c.Amount))).ToList();
                if (arrayautobid.Count() > 0)
                {
                    double AutobidHighestamount = Convert.ToDouble(arrayautobid.First().Amount);
                    double nextBid = _bidamount;// + _minimumicrement;

                    //Check For Reverse Auctions
                    if ((AutobidHighestamount < nextBid && _subevent.SubEventType != "Reverse Auction" && _subevent.SubEventType != "Dutch Auction") || (AutobidHighestamount > nextBid && _subevent.SubEventType == "Reverse Auction"))
                    {
                        if ((bids.Exists(C => C.SubEventID == _subeventId && C.UserId == arrayautobid[0].Userid && Convert.ToDouble(C.Amount) == AutobidHighestamount)))
                            goto skipAutoBid;
                        if (arrayautobid[0].Userid != Convert.ToInt64(AppDetails.GetActiveUser()))
                        {
                            if (nextBid > 0)
                            {
                                clsBid bidcl = new clsBid();
                                bidcl.UserId = arrayautobid.First().Userid;
                                bidcl.ActiveUser = AppDetails.GetActiveUser();
                                bidcl.Amount = AutobidHighestamount.ToString();
                                bidcl.EventID = _subevent.EventID;
                                bidcl.SubEventID = _subeventId;
                                bidcl.A_amount = Convert.ToDouble(Getcurrentcurrencyamt);
                                bidcl.BidDate = SystemDetails.IndiaNow.Date;
                                bidcl.BidTime = new TimeSpan(SystemDetails.IndiaNow.TimeOfDay.Hours, SystemDetails.IndiaNow.TimeOfDay.Minutes, SystemDetails.IndiaNow.TimeOfDay.Seconds);
                                bidcl.Failed = 0;
                                bidcl.UserSystem = arrayautobid.First().UserSystem;//SystemDetails.GetUser_IP();
                                bidcl.BidStatus = "A";
                                bids.Add(bidcl);//Throw Thread
                                bidinfo.getBids = bids;
                                new BidInsert(Convert.ToInt64(bidcl.EventID), Convert.ToInt64(bidcl.SubEventID), Convert.ToDouble(bidcl.Amount), Convert.ToInt64(bidcl.UserId), bidcl.BidStatus, bidcl.UserSystem, bidcl.A_amount).Insert();

                            }
                        }
                    }
                }
            #endregion
            skipAutoBid:
                clsBid clbid = new clsBid();
                clbid.UserId = Convert.ToInt64(AppDetails.GetActiveUser());
                clbid.ActiveUser = clbid.UserId.ToString();
                clbid.Amount = _bidamount.ToString();
                clbid.EventID = _subevent.EventID;
                clbid.SubEventID = _subeventId;
                clbid.BidDate = SystemDetails.IndiaNow;
                clbid.A_amount = Convert.ToDouble(Getcurrentcurrencyamt);
                clbid.BidTime = new TimeSpan(clbid.BidDate.Value.TimeOfDay.Hours, clbid.BidDate.Value.TimeOfDay.Minutes, clbid.BidDate.Value.TimeOfDay.Seconds);
                clbid.BidDate = SystemDetails.IndiaNow.Date;
                clbid.Failed = 0;
                clbid.UserSystem = SystemDetails.GetUser_IP();
                clbid.BidStatus = "B";
                bids.Add(clbid);// Thread Throw
                                //clsBid.GetList.Add(clbid);//To be checked
                bidinfo.getBids = bids;
                new BidInsert(Convert.ToInt64(clbid.EventID.Value), Convert.ToInt64(clbid.SubEventID.Value), Convert.ToDouble(clbid.Amount), Convert.ToInt64(clbid.UserId.Value), clbid.BidStatus, clbid.UserSystem, clbid.A_amount).Insert();
                #region Closing Time
                //Add Time if Exceed 
                clsEvent evt = clsEvent.GetList.Find(c => c.ID == _subevent.EventID.Value);
                int autoExtend = evt.AutoExtension.Value;
                _subevent.Delete = 0;
                ///Check For Event Type : Timed Auction
                if (_subevent.End.Subtract(SystemDetails.IndiaNow).TotalSeconds > 0 && _subevent.End.Subtract(SystemDetails.IndiaNow).TotalSeconds < (evt.TimeExtension * 60))
                {
                    TimeSpan _acctualendtime = _subevent.EndTime.Value;
                    DateTime _acctualenddate = _subevent.EndDate.Value;
                    if (_subevent.SubEventType == "Timed Auction")
                    {
                        List<clsSubEvent> TimedSubEvent = subEvents.ToList().FindAll(c => (c.EventID == _subevent.EventID) && (c.SerialNo >= _subevent.SerialNo) && (c.End.CompareTo(SystemDetails.IndiaNow) > -1)).OrderBy(c => c.SerialNo).ToList();
                        int i = 0;

                        ManualResetEvent[] doneEvents = new ManualResetEvent[TimedSubEvent.Count];
                        var finished = new CountdownEvent(TimedSubEvent.Count);
                        List<clsAuctionBid> aucBids = new List<clsAuctionBid>();
                        clsAuctionBid aucBid;
                        foreach (clsSubEvent see in TimedSubEvent)
                        {
                            doneEvents[i] = new ManualResetEvent(false);
                            if (see.ID != _subevent.ID)
                                see.StartTime = see.StartTime.Value.Add(new TimeSpan(0, autoExtend, 0));

                            see.EndTime = see.EndTime.Value.Add(new TimeSpan(0, autoExtend, 0));

                            int indx = subEvents.ToList().FindIndex(a => a.ID == see.ID);

                            subEvents[indx].StartTime = see.StartTime;
                            subEvents[indx].StartDate = see.StartDate;
                            subEvents[indx].EndTime = see.EndTime;
                            subEvents[indx].EndDate = see.EndDate;

                            aucBid = new clsAuctionBid();
                            aucBid.ActiveUser = clbid.ActiveUser;
                            aucBid.EndDate = _acctualenddate;
                            aucBid.EndTime = _acctualendtime;
                            aucBid.EventID = Convert.ToInt64(see.EventID);
                            aucBid.ExpendedTime = see.EndTime;
                            aucBid.SubEventId = Convert.ToInt64(see.ID);
                            aucBid.UserId = Convert.ToInt64(clbid.UserId);
                            aucBid.UserSystem = SystemDetails.GetUser_IP();

                            aucBids.Add(aucBid);
                            new clsSubEventClosingTime(Convert.ToInt32(aucBid.EventID), Convert.ToInt32(aucBid.SubEventId), Convert.ToInt32(aucBid.UserId), aucBid.ActiveUser, aucBid.UserSystem, _acctualenddate, _acctualendtime, subEvents[indx].EndDate.Value, subEvents[indx].EndTime.Value, subEvents[indx].StartDate.Value, subEvents[indx].StartTime.Value).Insert1();
                        }
                    }
                    else
                    {
                        // Calculate new end date and time together
                        DateTime newEnd = _subevent.End.AddMinutes(autoExtend);

                        // Update subevent date and time
                        _subevent.EndDate = newEnd.Date;
                        _subevent.EndTime = newEnd.TimeOfDay;

                        // Update subEvents list
                        int index = subEvents.FindIndex(a => a.ID == _subevent.ID);

                        if (index >= 0)
                        {
                            subEvents[index].EndTime = _subevent.EndTime;
                            subEvents[index].EndDate = _subevent.EndDate;
                        }

                        // Insert closing time history
                        new clsSubEventClosingTime(
                            Convert.ToInt64(clbid.EventID),
                            Convert.ToInt64(clbid.SubEventID),
                            Convert.ToInt64(clbid.UserId),
                            clbid.ActiveUser,
                            clbid.UserSystem,
                            _acctualenddate,
                            _acctualendtime,
                            _subevent.EndDate.Value,
                            _subevent.EndTime.Value,
                            _subevent.StartDate.Value,
                            _subevent.StartTime.Value
                        ).Insert1();
                    }
                    _subevent.Delete = 1;
                }
                BroadcastAuctionUpdate(Convert.ToInt64(clbid.EventID), Convert.ToInt64(clbid.SubEventID));

                #endregion

                if (autoBids == null)
                    autoBids = clsAutoBid.GetautoBidsbyId(Convert.ToInt64(_subevent.EventID.Value)) ?? new List<clsAutoBid>();
                #region AutobidAfter
                ///summary
                ///When Auto Bid is higher than normal bid
                arrayautobid = autoBids.FindAll(c => c.EventID == _subevent.EventID && c.SubEventID == _subeventId);//.OrderByDescending(c => c.Amount).ToList();
                arrayautobid = ((_subevent.SubEventType != "Reverse Auction" && _subevent.SubEventType != "Dutch Auction") ? arrayautobid.OrderByDescending(c => Convert.ToDouble(c.Amount)) : arrayautobid.OrderBy(c => Convert.ToDouble(c.Amount))).ToList();
                if (arrayautobid.Count() > 0)
                {
                    double AutobidHighestamount = Convert.ToDouble(arrayautobid.First().Amount);
                    double nextBid = _bidamount + _minimumicrement;

                    //Check For Reverse Auctions
                    if ((AutobidHighestamount >= nextBid && _subevent.SubEventType != "Reverse Auction" && _subevent.SubEventType != "Dutch Auction") || (AutobidHighestamount <= nextBid && (_subevent.SubEventType == "Reverse Auction" || _subevent.SubEventType == "Dutch Auction")))
                    {
                        if (arrayautobid[0].Userid != clbid.UserId)
                        {
                            if (nextBid > 0)
                            {
                                clsBid bidcl = new clsBid();
                                bidcl.UserId = arrayautobid.First().Userid;
                                bidcl.ActiveUser = AppDetails.GetActiveUser();
                                bidcl.Amount = nextBid.ToString();
                                bidcl.EventID = _subevent.EventID;
                                bidcl.SubEventID = _subeventId;
                                bidcl.BidDate = SystemDetails.IndiaNow.Date;
                                bidcl.BidTime = new TimeSpan(SystemDetails.IndiaNow.TimeOfDay.Hours, SystemDetails.IndiaNow.TimeOfDay.Minutes, SystemDetails.IndiaNow.TimeOfDay.Seconds);
                                bidcl.Failed = 0;
                                bidcl.UserSystem = arrayautobid.First().UserSystem;//SystemDetails.GetUser_IP();
                                bidcl.BidStatus = "A";
                                bidcl.A_amount = Convert.ToDouble(Getcurrentcurrencyamt);
                                bids.Add(bidcl);//Throw Thread

                                bidinfo.getBids = bids;

                                new BidInsert(Convert.ToInt64(bidcl.EventID), Convert.ToInt64(bidcl.SubEventID), Convert.ToDouble(bidcl.Amount), Convert.ToInt64(bidcl.UserId), bidcl.BidStatus, bidcl.UserSystem, bidcl.A_amount).Insert();
                            }
                        }
                    }

                }
                #endregion

                BroadcastAuctionUpdate(Convert.ToInt64(_subevent.EventID), Convert.ToInt64(_subevent.ID));

            }
        }
        catch (Exception ex)
        {
            logger.Error("Error in InsertBid: " + ex.Message);
        }
    }


    public static string Insert_AutoBid(long _eventId, long _subeventId, double _bidamount, double _minimumicrement)
    {
        try
        {
            logger.Debug("insert autobid start: subeventid " + _subeventId + "   bid amount" + _bidamount);
            string returnvalue = string.Empty;
            //Check for negative value
            if (_bidamount > 0)
            {
                clsAutoBid clbid = new clsAutoBid();
                clbid.Userid = Convert.ToInt64(AppDetails.GetActiveUser());
                clbid.Amount = _bidamount.ToString();
                clbid.EventID = _eventId;
                clbid.SubEventID = _subeventId;
                clbid.BidDate = SystemDetails.IndiaNow.Date;
                int Hour = SystemDetails.IndiaNow.TimeOfDay.Hours;
                int Minut = SystemDetails.IndiaNow.TimeOfDay.Minutes;
                int seconds = SystemDetails.IndiaNow.TimeOfDay.Seconds;
                clbid.BidTime = new TimeSpan(Hour, Minut, seconds);
                clbid.Failed = 0;
                clbid.ModificationDate = SystemDetails.IndiaNow;
                clbid.UserSystem = SystemDetails.GetUser_IP();
                //Check for the auto bid for the same user
                autoBids.Add(clbid);
                new AutoBidInsert(Convert.ToInt64(clbid.EventID), Convert.ToInt64(clbid.SubEventID), Convert.ToDouble(clbid.Amount), Convert.ToInt64(clbid.Userid), clbid.BidStatus, clbid.UserSystem).Insert();
                Savebidafterautobid(Convert.ToInt64(clbid.EventID), Convert.ToInt64(clbid.SubEventID), Convert.ToInt64(clbid.Userid));
                BroadcastAuctionUpdate(Convert.ToInt64(clbid.EventID), Convert.ToInt64(clbid.SubEventID));
                returnvalue = "Sucess";
            }
            else
                returnvalue = "Invalid Amount";
            return returnvalue;
        }
        catch (Exception ex)
        {
            logger.Error("Error in Insert_AutoBid: " + ex.Message);
            return "Error";
        }
    }
    public static void Savebidafterautobid(long _eventid, long _subevetId, long _UserId)
    {
        if (subEvents == null)
        {
            FillSubeventbySubEvent(_subevetId.ToString());
        }

        bids = clsBid.GetBidsbyId(_eventid) ?? new List<clsBid>();
        logger.Debug("bids count: " + bids.Count + ", arraybid[0].UserId is " + (bids.Count > 0 ? bids[0].UserId.ToString() : "N/A"));

        clsBid[] arraybid = bids.FindAll(a => a.SubEventID == _subevetId).ToArray();
        clsSubEvent se = subEvents.Find(a => a.ID == _subevetId);

        arraybid = (se.SubEventType == "Reverse Auction") ? arraybid.OrderBy(c => Convert.ToDouble(c.Amount)).ToArray() : arraybid.OrderByDescending(c => Convert.ToDouble(c.Amount)).ToArray();

        double HighestBid = 0;
        if (arraybid.Length > 0)
            HighestBid = Convert.ToDouble(arraybid[0].Amount) + se.Increment;
        else
            HighestBid = se.StartValue.Value + se.Increment;
        logger.Debug("Savebidafterautobid: HighestBid calculated as " + HighestBid);
        logger.Debug("Savebidafterautobid: current userid is " + _UserId);
        logger.Debug("Savebidafterautobid: arraybid[0].UserId is " + (arraybid.Length > 0 ? arraybid[0].UserId.ToString() : "N/A"));
        if (arraybid.Length == 0 || arraybid[0].UserId != _UserId)//if arry userid is not equal to current user id then take input
        {

            //Input
            clsBid clbid = new clsBid();
            clbid.UserId = _UserId;
            clbid.ActiveUser = _UserId.ToString();
            clbid.Amount = HighestBid.ToString();
            clbid.BidStatus = "A";
            clbid.EventID = _eventid;
            clbid.SubEventID = _subevetId;
            clbid.BidDate = SystemDetails.IndiaNow.Date;
            clbid.A_amount = Convert.ToDouble(Getcurrentcurrencyamt);
            clbid.BidTime = new TimeSpan(SystemDetails.IndiaNow.TimeOfDay.Hours, SystemDetails.IndiaNow.TimeOfDay.Minutes, SystemDetails.IndiaNow.TimeOfDay.Seconds);
            clbid.UserSystem = SystemDetails.GetUser_IP();
            bids.Add(clbid);
            bidinfo.getBids = bids;
            new BidInsert(Convert.ToInt64(clbid.EventID), Convert.ToInt64(clbid.SubEventID), Convert.ToDouble(clbid.Amount), Convert.ToInt64(clbid.UserId), clbid.BidStatus, clbid.UserSystem, clbid.A_amount).Insert();
            #region Closing Time
            //Add Time if Exceed 
            clsEvent evt = clsEvent.GeteventsbyId(Convert.ToInt64(se.EventID.Value));
            int autoExtend = evt.AutoExtension.Value;
            se.Delete = 0;
            ///Check For Event Type : Timed Auction
            if (se.End.Subtract(SystemDetails.IndiaNow).TotalSeconds > 0 && se.End.Subtract(SystemDetails.IndiaNow).TotalSeconds < (evt.TimeExtension * 60))

            { 
                TimeSpan _acctualendtime = se.EndTime.Value;
                DateTime _acctualenddate = se.EndDate.Value;
                if (se.SubEventType == "Timed Auction")
                {
                    List<clsSubEvent> TimedSubEvent = subEvents.FindAll(c => (c.EventID == se.EventID) && (c.SerialNo >= se.SerialNo) && (c.End.CompareTo(SystemDetails.IndiaNow) > -1)).OrderBy(c => c.SerialNo).ToList();
                    int i = 0;

                    ManualResetEvent[] doneEvents = new ManualResetEvent[TimedSubEvent.Count];
                    var finished = new CountdownEvent(TimedSubEvent.Count);
                    List<clsAuctionBid> aucBids = new List<clsAuctionBid>();
                    clsAuctionBid aucBid;
                    foreach (clsSubEvent see in TimedSubEvent)
                    {
                        doneEvents[i] = new ManualResetEvent(false);
                        if (see.ID != se.ID)
                            see.StartTime = see.StartTime.Value.Add(new TimeSpan(0, autoExtend, 0));

                        see.EndTime = see.EndTime.Value.Add(new TimeSpan(0, autoExtend, 0));

                        int indx = subEvents.ToList().FindIndex(a => a.ID == see.ID);

                        subEvents[indx].StartTime = see.StartTime;
                        subEvents[indx].StartDate = see.StartDate;
                        subEvents[indx].EndTime = see.EndTime;
                        subEvents[indx].EndDate = see.EndDate;

                        aucBid = new clsAuctionBid();
                        aucBid.ActiveUser = clbid.ActiveUser;
                        aucBid.EndDate = _acctualenddate;
                        aucBid.EndTime = _acctualendtime;
                        aucBid.EventID = Convert.ToInt64(see.EventID);
                        aucBid.ExpendedTime = see.EndTime;
                        aucBid.SubEventId = Convert.ToInt64(see.ID);
                        aucBid.UserId = Convert.ToInt64(clbid.UserId);
                        aucBid.UserSystem = SystemDetails.GetUser_IP();
                        aucBids.Add(aucBid);
                        new clsSubEventClosingTime(Convert.ToInt32(aucBid.EventID), Convert.ToInt32(aucBid.SubEventId), Convert.ToInt32(aucBid.UserId), aucBid.ActiveUser, aucBid.UserSystem, _acctualenddate, _acctualendtime, subEvents[indx].EndDate.Value, subEvents[indx].EndTime.Value, subEvents[indx].StartDate.Value, subEvents[indx].StartTime.Value).Insert1();
                    }


                }
                else
                {
                    // Calculate new end date and time together
                    DateTime newEnd = se.End.AddMinutes(autoExtend);

                    // Update subevent date and time
                    se.EndDate = newEnd.Date;
                    se.EndTime = newEnd.TimeOfDay;

                    // Update subEvents list
                    int index = subEvents.FindIndex(a => a.ID == se.ID);
                    if (index >= 0)
                    {
                        subEvents[index].EndTime = se.EndTime;
                        subEvents[index].EndDate = se.EndDate;
                    }

                    // Insert closing time history
                    new clsSubEventClosingTime(
                        Convert.ToInt64(clbid.EventID),
                        Convert.ToInt64(clbid.SubEventID),
                        Convert.ToInt64(clbid.UserId),
                        clbid.ActiveUser,
                        clbid.UserSystem,
                        _acctualenddate,
                        _acctualendtime,
                        se.EndDate.Value,
                        se.EndTime.Value,
                        se.StartDate.Value,
                        se.StartTime.Value
                    ).Insert1();
                }
                se.Delete = 1;
            }
            #endregion

            // Push only the changed lot. No client-side grid polling is required.

        }
        BroadcastAuctionUpdate(Convert.ToInt64(_eventid), Convert.ToInt64(_subevetId));
    }
    /// <summary>
    /// Method To insert auto bid
    /// </summary>
    /// <param name="EventId"></param>
    /// <param name="SubEventId"></param>
    /// <param name="Amount"></param>
    /// <param name="UserID"></param>
    /// <returns></returns>
    [WebMethod]
    public static string AutoBid(string EventId, string SubEventId, string Amount)
    {
        if (!CheckLogin())
            return "invalidlogin";

        long eventId;
        long subEventId;
        if (!long.TryParse(EventId, out eventId) ||
            !long.TryParse(SubEventId, out subEventId) || eventId <= 0 || subEventId <= 0)
            return "Invalid";

        lock (GetLotLock(subEventId))
        {
            ResetAuctionContext();
            if (!LoadLotContext(subEventId))
                return "Invalid";

            clsSubEvent lot = subEvents.FirstOrDefault(x => x.ID == subEventId);
            if (lot == null || !lot.EventID.HasValue || Convert.ToInt64(lot.EventID.Value) != eventId)
                return "Invalid";

            //bids = clsBid.GetbyId(eventId) ?? new List<clsBid>();
            //autoBids = clsAutoBid.GetbyId(eventId) ?? new List<clsAutoBid>();
            return AutoBidCore(EventId, SubEventId, Amount);
        }
    }

    private static string AutoBidCore(string EventId, string SubEventId, string Amount)
    {
        string returnvalue = string.Empty;
        try
        {

            
            double EnteredBid = Convert.ToDouble(Amount);
            double HighestBid = 0;

            if (autoBids == null)
                autoBids = clsAutoBid.GetautoBidsbyId(Convert.ToInt64(EventId)) ?? new List<clsAutoBid>();

            //clsAutoBid[] arrayautobid = clsAutoBid.Select(autoBids.ToArray(), "Amount desc", clsAutoBid.FindAll("EventID == Convert.ToInt64(EventId), LogOP.AND), clsAutoBid.FindAll("SubEventId == Convert.ToInt64(SubEventId), ));
            List<clsAutoBid> arrayautobid = autoBids.FindAll(c => (c.SubEventID == Convert.ToInt64(SubEventId)));///*.OrderByDescending(o => o.Amount)*/.ToArray();
            if (bids == null || bids.Count == 0)
                bids = clsBid.GetBidsbyId(Convert.ToInt64(EventId)) ?? new List<clsBid>();

            //FillSubeventbySubEvent(SubEventId);
            //clsBid[] arraybid = clsBid.Select(bids.ToArray(), /*clsBid.FindAll("EvenId == Convert.ToInt64(EventId), LogOP.AND),*/ clsBid.FindAll("SubEventId == Convert.ToInt64(SubEventId), ));
            List<clsBid> arraybid = bids.FindAll(c => (c.SubEventID == Convert.ToInt64(SubEventId)));

            clsSubEvent se = subEvents.ToList().Find(a => a.ID == Convert.ToInt64(SubEventId));
            arraybid = (se.SubEventType == "Reverse Auction" || se.SubEventType == "Dutch Auction") ? arraybid.OrderBy(c => Convert.ToDouble(c.Amount)).ToList() : arraybid.OrderByDescending(c => Convert.ToDouble(c.Amount)).ToList();
            arrayautobid = (se.SubEventType == "Reverse Auction" || se.SubEventType == "Dutch Auction") ? arrayautobid.OrderBy(c => Convert.ToDouble(c.Amount)).ToList() : arrayautobid.OrderByDescending(c => Convert.ToDouble(c.Amount)).ToList();

            HighestBid = (arrayautobid.Count() > 0) ? Convert.ToDouble(arrayautobid[0].Amount) : ((arraybid.Count > 0) ? Convert.ToDouble(arraybid[0].Amount) : Convert.ToDouble(se.StartValue));
            decimal? userid = ((arrayautobid.Count() > 0) ? arrayautobid[0].Userid : ((arraybid.Count > 0) ? arraybid[0].UserId : 0));
            string userIP = ((arrayautobid.Count() > 0) ? arrayautobid[0].UserSystem : ((arraybid.Count > 0) ? arraybid[0].UserSystem : ""));
            if ((EnteredBid <= HighestBid && se.SubEventType != "Reverse Auction" && se.SubEventType != "Dutch Auction") || (EnteredBid >= HighestBid && (se.SubEventType == "Reverse Auction" || se.SubEventType == "Dutch Auction")))
            {
                if (EnteredBid == HighestBid)
                    return "Equal";
                return "Lesser";// returnvalue = MyBid(SubEventId, Amount);
            }
            else if (EnteredBid < (double.Parse(arraybid[0].Amount) / 2) && se.SubEventType == "Reverse Auction" || EnteredBid > (double.Parse(arraybid[0].Amount) * 2) && se.SubEventType != "Reverse Auction")
            {

                return "notValid";// returnvalue = MyBid(SubEventId, Amount);
            }
            else
            {
                //return "Invalid";
                double minimumicrement = se.Increment;
                double nextbid = HighestBid + minimumicrement;
                double prevBid = HighestBid - minimumicrement;
                double lastbid = ((arraybid.Count > 0) ? Convert.ToDouble(arraybid[0].Amount) : Convert.ToDouble(se.StartValue));
                returnvalue = "Invalid";
                if ((EnteredBid >= nextbid && se.SubEventType != "Reverse Auction" && se.SubEventType != "Dutch Auction") || (EnteredBid <= nextbid && (se.SubEventType == "Reverse Auction" || se.SubEventType == "Dutch Auction")))
                {
                    long currentuser = Convert.ToInt64(AppDetails.GetActiveUser());
                    if (prevBid > 0 && ((lastbid <= prevBid && se.SubEventType != "Reverse Auction") || (lastbid >= prevBid && se.SubEventType == "Reverse Auction")) && userid != currentuser)
                    {
                        clsBid clbid = new clsBid();
                        clbid.UserId = userid;
                        clbid.ActiveUser = clbid.UserId.ToString();
                        clbid.UserSystem = userIP;
                        clbid.Amount = HighestBid.ToString();
                        clbid.BidStatus = "A";
                        clbid.EventID = Convert.ToDecimal(EventId);
                        clbid.SubEventID = Convert.ToDecimal(SubEventId);
                        clbid.BidDate = SystemDetails.IndiaNow.Date;
                        clbid.A_amount = Convert.ToDouble(Getcurrentcurrencyamt);
                        clbid.BidTime = new TimeSpan(SystemDetails.IndiaNow.TimeOfDay.Hours, SystemDetails.IndiaNow.TimeOfDay.Minutes, SystemDetails.IndiaNow.TimeOfDay.Seconds);

                        clbid.UserSystem = clbid.UserSystem;//SystemDetails.GetUser_IP();
                        bids.Add(clbid);
                        //clsBid.GetList.Add(clbid);//To be checked

                        bidinfo.getBids = bids;
                        new BidInsert(Convert.ToInt64(clbid.EventID), Convert.ToInt64(clbid.SubEventID), Convert.ToDouble(clbid.Amount), Convert.ToInt64(clbid.UserId), clbid.BidStatus, clbid.UserSystem, clbid.A_amount).Insert();
                    }
                    returnvalue = Insert_AutoBid(Convert.ToInt64(EventId), Convert.ToInt64(SubEventId), EnteredBid, se.Increment); //input auto bid

                }
            }
        }
        catch (Exception ex)
        { ClientScripts.Alert(ex.Message); }
        return returnvalue;
    }
   
    [WebMethod]
    public static string acceptbid(string SubEventId)
    {
        lock (GetLotLock(Convert.ToInt64(SubEventId)))
        {
            ResetAuctionContext();
            if (!LoadLotContext(Convert.ToInt64(SubEventId)))
                return "Invalid";
            
            clsSubEvent se = subEvents.Find(a => a.ID == Convert.ToInt64(SubEventId));
            clsBid clbid = new clsBid();
            clbid.UserId = Convert.ToInt64(AppDetails.GetActiveUser());
            clbid.ActiveUser = clbid.UserId.ToString();
            clbid.Amount = se.StartValue.ToString();
            clbid.EventID = se.EventID;
            clbid.SubEventID = se.ID;
            clbid.BidDate = SystemDetails.IndiaNow;
            clbid.A_amount = 0;
            clbid.BidTime = new TimeSpan(clbid.BidDate.Value.TimeOfDay.Hours, clbid.BidDate.Value.TimeOfDay.Minutes, clbid.BidDate.Value.TimeOfDay.Seconds);
            clbid.BidDate = SystemDetails.IndiaNow.Date;
            clbid.Failed = 0;
            clbid.UserSystem = SystemDetails.GetUser_IP();
            clbid.BidStatus = "B";
            bids.Add(clbid);
            if (clsBid.GetBidsbyId(Convert.ToInt32(se.EventID)).Any(x => x.SubEventID == Convert.ToInt64(SubEventId)))
                return "Invalid";
            new BidInsert(Convert.ToInt32(clbid.EventID), Convert.ToInt32(clbid.SubEventID), Convert.ToDouble(clbid.Amount), Convert.ToInt32(clbid.UserId), "B", clbid.UserSystem, 0).Insert();
            BroadcastAuctionUpdate(Convert.ToInt64(clbid.EventID), Convert.ToInt64(clbid.SubEventID));
            return "Success";
        }
    }
    }
