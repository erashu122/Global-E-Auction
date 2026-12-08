using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class griddetail : System.Web.UI.Page
{
    static List<clsSubEvent> subEvents;
    static clsEvent events;
    static List<clsBid> bids;
    static List<clsAutoBid> autoBids;
    static List<clsEventPermission> permits;
    static double? Getcurrentcurrencyamt;
    static bool locked;
    static long evt;
    private static readonly object _bidLock = new object();
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    public static bool CheckLogin()
    {
        if ((HttpContext.Current.Request.Cookies.Count == 0) || (HttpContext.Current.Request.Cookies == null))
            return false;

        if (HttpContext.Current.Request.Cookies["AA_Type"].Value != "")
        {

            if (HttpContext.Current.Request.Cookies["AA_Type"].Value != "e/PN+7Lc71b5wkzt2gAMIAYeRU+GizR0j8O5f8g4c6U="
             && HttpContext.Current.Request.Cookies["AA_Type"].Value != "rr5Wddu2buz5UA+G9dT9Ucj/eOlQpQPpxXStNyfzZdQ="
             && HttpContext.Current.Request.Cookies["AA_Type"].Value != "eIHM+BunzuoeIxT+vbGPwsjKGEvoRIkAJ1003lbAWGo="
             && HttpContext.Current.Request.Cookies["AA_Type"].Value != "vQTGzr8ye7uUV7/aNsz30pPvYKr2DCr5kkcqhTNnHyw=")

                return false;
            else return true;
        }
        else
            return false;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        #region Login
        if ((Request.Cookies.Count == 0) || (Request.Cookies == null))
            Response.Redirect("default.aspx", false);

        string url = "?requestURL=" + Request.Url.Segments[Request.Url.Segments.Count() - 1];
        if ((AppDetails.GetUserType() != "") && (AppDetails.GetActiveUser() != ""))
        {
            string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
            if (string.IsNullOrEmpty(type))
            {
                var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
                type = rg.UserType;
            }
            if (type.ToLower() != "customer" && type.ToLower() != "premiumuser")
                Response.Redirect("login.aspx", false);
        }
        else
            Response.Redirect("login.aspx" + url, false);


        #endregion
        //ClientScripts.Alert(Request.Cookies["AA_Type"].Value);
        if (!IsPostBack)
        {
            //subEvents = null;
            if (string.IsNullOrEmpty(HttpContext.Current.Request.QueryString["ID"]))
            {
                Response.Redirect(AppDetails.getIndexPage(Session["AA_Type"].ToString()), false);
            }
            txtEvent.Text = HttpContext.Current.Request.QueryString["ID"];
            txtEvent.Style[HtmlTextWriterStyle.Display] = "none";
            string id = clsCrypto.Decrypt(txtEvent.Text);
             evt = Convert.ToInt64(id);
            subEvents = clsSubEvent.GetsubeventById(evt);

            events = clsEvent.GeteventsbyId(evt);
            permits = clsEventPermission.GetPermissionbyId(evt);
            //subEvents = clsSubEvent.GetList.FindAll(C => (C.End.CompareTo(SystemDetails.IndiaNow) > -1));
            if (events != null && subEvents.Count > 0)
            {
                string data = subEvents[0].SubEventNo;
                lblEvent.Text = events.EventName;
                lblonbehalf.Text = events.Onbehalf;
                txtType.Text = (events.AuctionSubType == "Transportation Auction" ? events.AuctionSubType : events.EventType);
                txtSubType.Text = events.AuctionSubType;
                long userid = Convert.ToInt64(AppDetails.GetActiveUser());
                if (!clsTncAccept.UserExists(evt, userid))
                {
                    ClientScripts.Call("alert('You have not accepted Terms and Condition. Please Accept Terms and condition first'); location.href='AcceptTnc.aspx?id=" + txtEvent.Text + "'");
                     }
                msg.InnerHtml = "<center><span style='font-weight: bold; font-size: 20px; color: blue;'>Global e-Auction is not responsible for any bid entered in the last few seconds.                                Bidders are also informed that if any bid is entered in last " + ((events.EventType != "Timed Auction") ? events.TimeExtension + " minutes there will be an auto extension of " + events.AutoExtension.ToString() + " minutes." : "" + events.TimeExtension.ToString() + " minutes there will be an auto extension of " + events.AutoExtension.ToString() + " minute.") + "</span></center>";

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
        if (string.IsNullOrEmpty(EventId)) return;

        subEvents = clsSubEvent.GetsubeventById(evt).FindAll(x => x.End.CompareTo(SystemDetails.IndiaNow) > -1);
    }

   
    public static void FillSubeventbySubEvent(string SubEventId)
    {
        logger.Info("evt:" + evt);
        subEvents = clsSubEvent.GetsubeventById(evt).FindAll(x => x.End.CompareTo(SystemDetails.IndiaNow) > -1);
        if (subEvents != null)
        {
            List<clsSubEvent> ses = subEvents.FindAll(c => c.ID == Convert.ToInt64(SubEventId));
            if (ses.Count() == 0)
                subEvents = clsSubEvent.GetsubeventById(evt).FindAll(x => x.End.CompareTo(SystemDetails.IndiaNow) > -1);
        }
       
            
    }

    public static List<clsSubEvent> GetUserEvents(List<clsSubEvent> SubEvents, string EventId)
    {

        List<clsEventPermission> permit = new List<clsEventPermission>();
        if (permits == null)
            permits = clsEventPermission.GetPermissionbyId(evt);
        permit = permits;
        long userid = Convert.ToInt64(AppDetails.GetActiveUser());
        permit = permit.FindAll(c => c.UserID == userid);
        List<clsSubEvent> events = new List<clsSubEvent>();
        events = SubEvents.Where(c => (permit.Select(p => p.SubEventID).Contains(c.ID))).ToList();
        return events;
    }

    [WebMethod]
    public static string getAuctionMessage(string EventID)
    {
        EventID = clsCrypto.Decrypt(EventID);
        return clsAuctionFlashMsg.getLatestMessage(EventID);
    }
    [WebMethod]
    public static List<clsSubEvent> Filldata(string EventId)
    {
        List<clsSubEvent> sub = null;
        if (!CheckLogin())
            return new List<clsSubEvent>();
        EventId = clsCrypto.Decrypt(EventId);
        var dt = clsEvent.GeteventsbyId(Convert.ToInt32(EventId));
        if (dt != null && dt.Is_Active == true)
        {
            FillSubeventbyEvent(EventId);
            sub = subEvents.FindAll(c => c.Start.CompareTo(SystemDetails.IndiaNow) <= 0 && c.End.CompareTo(SystemDetails.IndiaNow) >= 0);//
            sub = GetUserEvents(sub, EventId);
        }
        return sub;
    }
    [WebMethod]
    public static List<string> getDateTime(string EventId)
    {
        EventId = clsCrypto.Decrypt(EventId);

        clsEvent eventsdt = clsEvent.GeteventsbyId(Convert.ToInt32(EventId));
        List<string> dts = new List<string>();
        dts.Add(eventsdt.Start.ToString("dd-MMM-yyyy HH:mm:ss"));
        dts.Add(eventsdt.End.ToString("dd-MMM-yyyy HH:mm:ss"));
        dts.Add((Convert.ToBoolean(eventsdt.Is_Active)) ? "1" : "0");
        return dts;

    }
    [WebMethod]
    public static List<clsBiddetails> GetData(List<string> SubeventID)
    {
        List<clsBiddetails> bidss = new List<clsBiddetails>();
        bids = clsBid.GetBidsbyId(evt);
        if (SubeventID.Count() != 0)
            FillSubeventbySubEvent(SubeventID[0]);

        clsSubEvent subevt;
        clsBiddetails bid1;
        long userid = Convert.ToInt64(AppDetails.GetActiveUser());
        foreach (string SubeventID1 in SubeventID)
        {
            subevt = subEvents.Find(c => c.ID == Convert.ToInt64(SubeventID1));
            if (subevt != null)
            {
                bid1 = clsBiddetails.Getdata(subevt, ref bids, userid);
                bidss.Add(bid1);
            }
            else
            {
                continue;
            }
            
        }
        return bidss;
    }
    [WebMethod]
    public static string MyBid(string SubEventId, string Amount)
    {
        string returnvalue = string.Empty;
        try
        {
            if (!CheckLogin())
                return "invalidlogin";
            string Evt_type = "";
            lock (_bidLock)
            {
                
                double EnteredBid = Convert.ToDouble(Amount);
                double HighestBid = 0;
                double HighestAutoBid = 0;
                if (autoBids == null)
                    autoBids = clsAutoBid.GetautoBidsbyId(evt);
                if (bids == null) bids = new List<clsBid>();
                if (bids.Count == 0)
                    bids = clsBid.GetBidsbyId(evt);

                FillSubeventbySubEvent(SubEventId);
                List<clsBid> arraybid = bids.FindAll(c => c.SubEventID == Convert.ToInt64(SubEventId));
                List<clsAutoBid> arrayAutoBid = autoBids.FindAll(c => c.SubEventID == Convert.ToInt64(SubEventId));
                clsSubEvent se = subEvents.Find(a => a.ID == Convert.ToInt64(SubEventId));

                arraybid = (se.SubEventType == "Reverse Auction" || se.SubEventType == "Dutch Auction") ? arraybid.OrderBy(c => double.Parse(c.Amount)).ToList() : arraybid.OrderByDescending(c => double.Parse(c.Amount)).ToList();
                Evt_type = se.SubEventType;
                HighestBid = (arraybid.Count > 0) ? double.Parse(arraybid.First().Amount) : (((se.SubEventType == "Reverse Auction" || se.SubEventType == "Dutch Auction") && se.StartValue.Value == 0) ? (EnteredBid - se.Increment) : se.StartValue.Value);
                if (arrayAutoBid.Count > 0)
                    HighestAutoBid = (se.SubEventType == "Reverse Auction" || se.SubEventType == "Dutch Auction") ? arrayAutoBid.Min(c => double.Parse(c.Amount)) : arrayAutoBid.Max(c => double.Parse(c.Amount));
                if (EnteredBid == HighestAutoBid)
                {
                    
                    return "bidequal";
                }
                long userid = Convert.ToInt64(AppDetails.GetActiveUser());
                string AuctionSubType = "";
                double nextbid = Convert.ToDouble((HighestBid + se.Increment).ToString("f2"));
                if (events == null)
                    events = clsEvent.GeteventsbyId(evt);
                if (events != null)
                    AuctionSubType = events.AuctionSubType;
                if (AuctionSubType == "Rank Auction")
                {
                    List<clsBid> myBids = arraybid.FindAll(C => C.UserId == userid);
                    myBids = (se.SubEventType == "Reverse Auction" || se.SubEventType == "Dutch Auction") ? myBids.OrderBy(c => c.Amount).ToList() : myBids.OrderByDescending(c => c.Amount).ToList();
                    double newBid = (myBids.Count > 0) ? double.Parse(myBids.First().Amount) : se.StartValue.Value;
                    //Check for reducing or increasing his bids
                    if ((EnteredBid >= newBid) && (se.SubEventType == "Reverse Auction" || se.SubEventType == "Dutch Auction"))
                    {
                        
                        return "Invalid Higher";
                    }
                    else if (EnteredBid <= newBid && se.SubEventType != "Reverse Auction" && se.SubEventType != "Dutch Auction")
                    {
                        
                        return "Invalid Lower";
                    }

                    if (EnteredBid == se.StartValue.Value)
                    {
                        
                        return "Invalid";
                    }
                    else if ((EnteredBid >= se.StartValue.Value) && (se.SubEventType == "Reverse Auction" || se.SubEventType == "Dutch Auction"))
                    {
                        
                        return "Invalid Higher";
                    }
                    else if (EnteredBid <= se.StartValue.Value && se.SubEventType != "Reverse Auction" && se.SubEventType != "Dutch Auction")
                    {
                        
                        return "Invalid Lower";
                    }

                    
                    InsertBid(se, Convert.ToInt64(SubEventId), EnteredBid, se.Increment); //input bid
                    logger.Info("bid placed  by :" + AppDetails.GetUserName() + "  for subevent " + SubEventId);

                    return "Sucess";
                }
                logger.Info("EnteredBid: " + EnteredBid + ", HighestBid: " + HighestBid + ", nextbid: " + nextbid + ", increment: " + se.Increment);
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
                            InsertBid(se, Convert.ToInt64(SubEventId), EnteredBid, minimumicrement);
                            logger.Info("bid placed  by :" + AppDetails.GetUserName() + "  for subevent " + SubEventId);
                            //input bid
                            returnvalue = "Sucess";
                        }
                    }
                    else
                        returnvalue = "Invalid";
                }
                
            }

        }
        catch (Exception ex)
        {
            logger.Error(ex.ToString());
            logger.Error("Error in MyBid: " + ex.Message);
            ClientScripts.Alert("An error occurred while placing your bid. Please try again later.");
            
        }
        return returnvalue;
    }

    public static void InsertBid(clsSubEvent _subevent, long _subeventId, double _bidamount, double _minimumicrement)
    {
        if (_bidamount > 0)
        {
            #region AutoBidBefore

            List<clsAutoBid> arrayautobid = autoBids.FindAll(c => c.SubEventID == _subeventId);//.OrderByDescending(c => c.Amount).ToList();
            arrayautobid = ((_subevent.SubEventType != "Reverse Auction" && _subevent.SubEventType != "Dutch Auction") ? arrayautobid.OrderByDescending(c => c.Amount) : arrayautobid.OrderBy(c => c.Amount)).ToList();
            if (arrayautobid.Count() > 0)
            {
                double AutobidHighestamount = double.Parse(arrayautobid.First().Amount);
                double nextBid = _bidamount;// + _minimumicrement;

                //Check For Reverse Auctions
                if ((AutobidHighestamount < nextBid && _subevent.SubEventType != "Reverse Auction" && _subevent.SubEventType != "Dutch Auction") || (AutobidHighestamount > nextBid && _subevent.SubEventType == "Reverse Auction"))
                {
                    if ((bids.Exists(C => C.SubEventID == _subeventId && C.UserId == arrayautobid[0].Userid && double.Parse(C.Amount) == AutobidHighestamount)))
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
                            Thread t2 = new Thread(() =>
                            {
                                try
                                {
                                    new BidInsert(
                                       Convert.ToInt64(bidcl.EventID), Convert.ToInt64(bidcl.SubEventID), double.Parse(bidcl.Amount), Convert.ToInt64(bidcl.UserId), bidcl.BidStatus, bidcl.UserSystem, bidcl.A_amount).Insert();
                                    lock (bids)
                                    {
                                        bids.Add(bidcl);
                                        bidinfo.getBids = bids;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    logger.Error(ex); // NLog
                                }
                            });
                            t2.Start();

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

            Thread t1 = new Thread(() =>
            {
                try
                {
                    new BidInsert(
                       Convert.ToInt64(clbid.EventID.Value),
                        Convert.ToInt64(clbid.SubEventID.Value),
                        double.Parse(clbid.Amount),
                        Convert.ToInt64(clbid.UserId.Value),
                        clbid.BidStatus,
                        clbid.UserSystem,
                        clbid.A_amount).Insert();
                    lock (bids)
                    {
                        bids.Add(clbid);
                        bidinfo.getBids = bids;
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex); // NLog
                }
            });
            t1.Start();
            #region Closing Time
            //Add Time if Exceed 
            clsEvent evenst = clsEvent.GeteventsbyId(Convert.ToInt32(_subevent.EventID));
            int autoExtend = evenst.AutoExtension.Value;
            _subevent.Delete = 0;
            ///Check For Event Type : Timed Auction
            if (_subevent.End.Subtract(SystemDetails.IndiaNow).TotalSeconds < (evenst.TimeExtension * 60))
            {
                logger.Info("left time in second :");
                TimeSpan _acctualendtime = _subevent.EndTime.Value;
                DateTime _acctualenddate = _subevent.EndDate.Value;
                if (_subevent.SubEventType == "Timed Auction")
                {
                    List<clsSubEvent> TimedSubEvent = subEvents;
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

                        Thread t5 = new Thread(() =>
                       {
                           try
                           {
                               new clsSubEventClosingTime(
                                  Convert.ToInt32(aucBid.EventID), Convert.ToInt32(aucBid.SubEventId), Convert.ToInt32(aucBid.UserId), aucBid.ActiveUser, aucBid.UserSystem, _acctualenddate, _acctualendtime, subEvents[indx].EndDate.Value, subEvents[indx].EndTime.Value, subEvents[indx].StartDate.Value, subEvents[indx].StartTime.Value).Insert1();
                               lock (aucBids)
                               {
                                   aucBids.Add(aucBid);
                               }
                           }
                           catch (Exception ex)
                           {
                               logger.Error(ex); // NLog
                           }
                       });
                        t5.Start();
                    }
                }
                else
                {
                    DateTime endDateTime = _subevent.EndDate.Value.Date + _subevent.EndTime.Value;

                    endDateTime = endDateTime.AddMinutes(autoExtend);

                    _subevent.EndDate = endDateTime.Date;
                    _subevent.EndTime = endDateTime.TimeOfDay; // TimeSpan

                    subEvents[subEvents.FindIndex(a => a.ID == _subevent.ID)].EndTime = endDateTime.TimeOfDay;
                    subEvents[subEvents.FindIndex(a => a.ID == _subevent.ID)].EndDate = endDateTime.Date;

                    Thread t4 = new Thread(() =>
                    {
                        try
                        {
                            new clsSubEventClosingTime(
                               Convert.ToInt64(clbid.EventID), Convert.ToInt64(clbid.SubEventID), Convert.ToInt64(clbid.UserId), clbid.ActiveUser, clbid.UserSystem, _acctualenddate, _acctualendtime, _subevent.EndDate.Value, _subevent.EndTime.Value, _subevent.StartDate.Value, _subevent.StartTime.Value).Insert1();
                        }
                        catch (Exception ex)
                        {
                            logger.Error(ex); // NLog
                        }
                    });
                    t4.Start();
                }
                _subevent.Delete = 1;
            }
            #endregion

            if (autoBids == null)
                autoBids = clsAutoBid.GetautoBidsbyId(Convert.ToInt32(_subevent.EventID));
            #region AutobidAfter
            ///summary
            ///When Auto Bid is higher than normal bid
            arrayautobid = autoBids.FindAll(c => c.SubEventID == _subeventId);//.OrderByDescending(c => c.Amount).ToList();
            arrayautobid = ((_subevent.SubEventType != "Reverse Auction" && _subevent.SubEventType != "Dutch Auction") ? arrayautobid.OrderByDescending(c => c.Amount) : arrayautobid.OrderBy(c => c.Amount)).ToList();
            if (arrayautobid.Count() > 0)
            {
                double AutobidHighestamount = double.Parse(arrayautobid.First().Amount);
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
                            Thread t2 = new Thread(() =>
                        {
                            try
                            {
                                new BidInsert(
                                   Convert.ToInt64(bidcl.EventID), Convert.ToInt64(bidcl.SubEventID), double.Parse(bidcl.Amount), Convert.ToInt64(bidcl.UserId), bidcl.BidStatus, bidcl.UserSystem, bidcl.A_amount).Insert();
                                lock (bids)
                                {
                                    bids.Add(bidcl);
                                    bidinfo.getBids = bids;
                                }
                            }
                            catch (Exception ex)
                            {
                                logger.Error(ex); // NLog
                            }
                        });
                            t2.Start();
                        }
                    }
                }

            }
            #endregion
        }
    }


    public static string Insert_AutoBid(long _eventId, long _subeventId, double _bidamount, double _minimumicrement)
    {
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
            Thread t1 = new Thread(() =>
            {
                try
                {
                    new AutoBidInsert(
                       Convert.ToInt64(clbid.EventID), Convert.ToInt64(clbid.SubEventID), double.Parse(clbid.Amount), Convert.ToInt64(clbid.Userid), clbid.BidStatus, clbid.UserSystem).Insert();
                    lock (autoBids)
                    {
                        autoBids.Add(clbid);
                        // bidinfo.getBids = bids;
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex); // NLog
                }
            });
            t1.Start();
            Savebidafterautobid(Convert.ToInt64(clbid.EventID), Convert.ToInt64(clbid.SubEventID), Convert.ToInt64(clbid.Userid));
            returnvalue = "Sucess";
        }
        else
            returnvalue = "Invalid Amount";
        return returnvalue;
    }
    public static void Savebidafterautobid(long _eventid, long _subevetId, long _UserId)
    {
        logger.Info("Savebidafterautobid start");
        if (bids == null || bids.Count == 0)
            bids = clsBid.GetBidsbyId(_eventid);
        //FillSubeventbySubEvent(_subevetId.ToString());
        clsBid[] arraybid = bids.FindAll(c => (c.SubEventID == _subevetId)).ToArray();
        clsSubEvent se = subEvents.ToList().Find(a => a.ID == _subevetId);

        arraybid = (se.SubEventType == "Reverse Auction") ? arraybid.OrderBy(c => Convert.ToDouble(c.Amount)).ToArray() : arraybid.OrderByDescending(c => Convert.ToDouble(c.Amount)).ToArray();

        double HighestBid = 0;
        if (arraybid.Length > 0)
            HighestBid = double.Parse(arraybid[0].Amount) + se.Increment;
        else
            HighestBid = se.StartValue.Value + se.Increment;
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
            // bids.Add(clbid);
            //clsBid.GetList.Add(clbid);
            //bidinfo.getBids = bids;
            Thread t1 = new Thread(() =>
            {
                try
                {
                    new BidInsert(
                       Convert.ToInt64(clbid.EventID),
                        Convert.ToInt64(clbid.SubEventID),
                        double.Parse(clbid.Amount),
                        Convert.ToInt64(clbid.UserId),
                        clbid.BidStatus,
                        clbid.UserSystem,
                        clbid.A_amount).Insert();
                    lock (bids)
                    {
                        bids.Add(clbid);
                        bidinfo.getBids = bids;
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex); // NLog
                }
            });
            t1.Start();
            #region Closing Time
            //Add Time if Exceed 
            clsEvent events = clsEvent.GeteventsbyId(Convert.ToInt32(se.EventID));
            int autoExtend = events.AutoExtension.Value;
            se.Delete = 0;
            ///Check For Event Type : Timed Auction
            if (se.End.Subtract(SystemDetails.IndiaNow).TotalSeconds < events.TimeExtension * 60)
            {
                TimeSpan _acctualendtime = se.EndTime.Value;
                DateTime _acctualenddate = se.EndDate.Value;
                if (se.SubEventType == "Timed Auction")
                {
                    //if (se.End.Subtract(SystemDetails.IndiaNow).TotalSeconds < 61)
                    //{

                    //clsSubEvent[] TimedSubEvent = clsSubEvent.Select(subEvents, "SerialNo ASC", clsSubEvent.FindAll("EventId == _subevent.EventID, LogOP.AND), clsSubEvent.FindAll("End", Op.GreaterThanOrEqual, SystemDetails.IndiaNow, ));
                    List<clsSubEvent> TimedSubEvent = subEvents.FindAll(c => (c.SerialNo >= se.SerialNo) && (c.End.CompareTo(SystemDetails.IndiaNow) > -1)).OrderBy(c => c.SerialNo).ToList();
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
                        // aucBids.Add(aucBid);
                        Thread t5 = new Thread(() =>
                        {
                            try
                            {
                                new clsSubEventClosingTime(
                                  Convert.ToInt32(aucBid.EventID), Convert.ToInt32(aucBid.SubEventId), Convert.ToInt32(aucBid.UserId), aucBid.ActiveUser, aucBid.UserSystem, _acctualenddate, _acctualendtime, subEvents[indx].EndDate.Value, subEvents[indx].EndTime.Value, subEvents[indx].StartDate.Value, subEvents[indx].StartTime.Value).Insert1();
                                lock (aucBids)
                                {
                                    aucBids.Add(aucBid);
                                }
                            }
                            catch (Exception ex)
                            {
                                logger.Error(ex); // NLog
                            }
                        });
                        // Thread t5 = new Thread(new ThreadStart(new clsSubEventClosingTime(Convert.ToInt32(aucBid.EventID), Convert.ToInt32(aucBid.SubEventId), Convert.ToInt32(aucBid.UserId), aucBid.ActiveUser, aucBid.UserSystem, _acctualenddate, _acctualendtime, subEvents[indx].EndDate.Value, subEvents[indx].EndTime.Value, subEvents[indx].StartDate.Value, subEvents[indx].StartTime.Value).Insert1));
                        t5.Start();
                    }

                    // }
                }
                else
                {
                    if (se.End.Add(new TimeSpan(0, autoExtend, 0)).Date.CompareTo(se.EndDate) > 0)
                        se.EndDate = se.EndDate.Value.AddDays(1);

                    se.EndTime = se.EndTime.Value.Add(new TimeSpan(0, autoExtend, 0));

                    subEvents[subEvents.ToList().FindIndex(a => a.ID == se.ID)].EndTime = se.EndTime;
                    subEvents[subEvents.ToList().FindIndex(a => a.ID == se.ID)].EndDate = se.EndDate;
                    Thread t4 = new Thread(() =>
                    {
                        try
                        {
                            new clsSubEventClosingTime(
                              Convert.ToInt64(clbid.EventID), Convert.ToInt64(clbid.SubEventID), Convert.ToInt64(clbid.UserId), clbid.ActiveUser, clbid.UserSystem, _acctualenddate, _acctualendtime, se.EndDate.Value, se.EndTime.Value, se.StartDate.Value, se.StartTime.Value).Insert1();

                        }
                        catch (Exception ex)
                        {
                            logger.Error(ex); // NLog
                        }
                    });
                    //Thread t4 = new Thread(new ThreadStart(new clsSubEventClosingTime(Convert.ToInt64(clbid.EventID), Convert.ToInt64(clbid.SubEventID), Convert.ToInt64(clbid.UserId), clbid.ActiveUser, clbid.UserSystem, _acctualenddate, _acctualendtime, se.EndDate.Value, se.EndTime.Value, se.StartDate.Value, se.StartTime.Value).Insert1));
                    t4.Start();
                }
                se.Delete = 1;
            }
            #endregion
        }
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
        string returnvalue = string.Empty;
        try
        {
            if (!CheckLogin())
                return "invalidlogin";
            double EnteredBid = Convert.ToDouble(Amount.Trim());
            double HighestBid = 0;

            if (autoBids == null)
                autoBids = clsAutoBid.GetautoBidsbyId(Convert.ToInt64(EventId));

            //clsAutoBid[] arrayautobid = clsAutoBid.Select(autoBids.ToArray(), "Amount desc", clsAutoBid.FindAll("EventID == Convert.ToInt64(EventId), LogOP.AND), clsAutoBid.FindAll("SubEventId == Convert.ToInt64(SubEventId), ));
            List<clsAutoBid> arrayautobid = autoBids.FindAll(c => (c.SubEventID == Convert.ToInt64(SubEventId)));///*.OrderByDescending(o => o.Amount)*/.ToArray();
            if (bids == null || bids.Count != 0)
                bids = clsBid.GetBidsbyId(Convert.ToInt64(EventId));

            FillSubeventbySubEvent(SubEventId);
            //clsBid[] arraybid = clsBid.Select(bids.ToArray(), /*clsBid.FindAll("EvenId == Convert.ToInt64(EventId), LogOP.AND),*/ clsBid.FindAll("SubEventId == Convert.ToInt64(SubEventId), ));
            List<clsBid> arraybid = bids.FindAll(c => (c.SubEventID == Convert.ToInt64(SubEventId)));

            clsSubEvent se = subEvents.ToList().Find(a => a.ID == Convert.ToInt64(SubEventId));
            arraybid = (se.SubEventType == "Reverse Auction" || se.SubEventType == "Dutch Auction") ? arraybid.OrderBy(c => double.Parse(c.Amount)).ToList() : arraybid.OrderByDescending(c => double.Parse(c.Amount)).ToList();
            arrayautobid = (se.SubEventType == "Reverse Auction" || se.SubEventType == "Dutch Auction") ? arrayautobid.OrderBy(c => double.Parse(c.Amount)).ToList() : arrayautobid.OrderByDescending(c => double.Parse(c.Amount)).ToList();

            HighestBid = (arrayautobid.Count() > 0) ? double.Parse(arrayautobid[0].Amount) : ((arraybid.Count > 0) ? double.Parse(arraybid[0].Amount) : se.StartValue.Value);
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
                double lastbid = ((arraybid.Count > 0) ? double.Parse(arraybid[0].Amount) : se.StartValue.Value);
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
                                                            // bids.Add(clbid);
                                                            //clsBid.GetList.Add(clbid);//To be checked

                        // bidinfo.getBids = bids;
                        Thread t1 = new Thread(() =>
                        {
                            try
                            {
                                new BidInsert(
                                   Convert.ToInt64(clbid.EventID), Convert.ToInt64(clbid.SubEventID), double.Parse(clbid.Amount), Convert.ToInt64(clbid.UserId), clbid.BidStatus, clbid.UserSystem, clbid.A_amount).Insert();
                                lock (bids)
                                {
                                    bids.Add(clbid);
                                    bidinfo.getBids = bids;
                                }
                            }
                            catch (Exception ex)
                            {
                                logger.Error(ex); // NLog
                            }
                        });
                        //  Thread t1 = new Thread(new ThreadStart(new BidInsert(Convert.ToInt64(clbid.EventID), Convert.ToInt64(clbid.SubEventID), double.Parse(clbid.Amount), Convert.ToInt64(clbid.UserId), clbid.BidStatus, clbid.UserSystem, clbid.A_amount).Insert));
                        t1.Start();
                    }
                    returnvalue = Insert_AutoBid(Convert.ToInt64(EventId), Convert.ToInt64(SubEventId), EnteredBid, se.Increment); //input auto bid
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while placing your autobid. Please try again later.\"");
        }
        return returnvalue;
    }

    [WebMethod]
    public static string acceptbid(string SubEventId)
    {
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
        new BidInsert(Convert.ToInt32(clbid.EventID), Convert.ToInt32(clbid.SubEventID), Convert.ToDouble(clbid.Amount), Convert.ToInt32(clbid.UserId), "B", clbid.UserSystem, 0).Insert();
        return "Success";
    }
}