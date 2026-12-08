using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Threading;
using NLog;

public partial class JapaneseGrid_details : System.Web.UI.Page

{
    static List<clsSubEvent> subEvents;
    static List<clsEvent> events;
    static List<clsBid> bids;
    static List<clsAutoBid> autoBids;
    static List<clsEventPermission> permits;
    static decimal? Getcurrentcurrencyamt;
    static bool locked;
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
        try
        {
            #region Login
            if ((Request.Cookies.Count == 0) || (Request.Cookies == null))
                 Response.Redirect("default.aspx",false);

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
                    Response.Redirect("login.aspx",false);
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
                FillSubeventbyEvent(id);
                long evt = Convert.ToInt64(id);
                events = clsEvent.GetList;
                clsEvent et = events.Find(a => a.ID == evt);
                permits = clsEventPermission.GetList;
                subEvents = clsSubEvent.GetList.FindAll(C => (C.End.CompareTo(SystemDetails.IndiaNow) > -1));
                if (et != null && subEvents.Count > 0)
                {
                    string data = subEvents[0].SubEventNo;
                    lblEvent.Text = et.EventName;
                    lblonbehalf.Text = et.Onbehalf;
                    txtType.Text = (et.AuctionSubType == "Transportation Auction" ? et.AuctionSubType : et.EventType);
                    txtSubType.Text = et.AuctionSubType;
                    long userid = Convert.ToInt64(AppDetails.GetActiveUser());
                    clsTncAccept acc = clsTncAccept.GetList.Find(c => c.EventID == evt && c.UserID == userid);
                    if (acc == null || !acc.Accept.Value)
                        //9557537966//Vishnu//
                        ClientScripts.Call("alert('You have not accepted Terms and Condition. Please Accept Terms and condition first'); location.href='AcceptTnc.aspx?id=" + txtEvent.Text + "'");
                    msg.InnerHtml = "<center><span style='font-weight: bold; font-size: 20px; color: blue;'>Global e-Auction is not responsible for any bid entered in the last few seconds.                                Bidders are also informed that if any bid is entered in last " + ((et.EventType != "Timed Auction") ? "2 minutes there will be an auto extension of " + et.AutoExtension.ToString() + " minutes." : "2 minutes there will be an auto extension of " + et.AutoExtension.ToString() + " minute.") + "</span></center>";
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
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
        if (subEvents != null)
        {
            List<clsSubEvent> ses = subEvents.ToList().Where(c => c.EventID == Convert.ToInt64(EventId)).ToList();
            if (ses.Count() == 0)
            {
                subEvents = clsSubEvent.GetList.FindAll(C => (C.End.CompareTo(SystemDetails.IndiaNow) > -1));
                ses = subEvents.Where(c => c.EventID == Convert.ToInt64(EventId)).ToList();
            }
        }
        if (subEvents == null)
            subEvents = clsSubEvent.GetList.FindAll(C => (C.End.CompareTo(SystemDetails.IndiaNow) > -1));
    }
    public static void FillSubeventbySubEvent(string SubEventId)
    {
        if (subEvents != null)
        {
            List<clsSubEvent> ses = subEvents.FindAll(c => c.ID == Convert.ToInt64(SubEventId));
            if (ses.Count() == 0)
                subEvents = clsSubEvent.GetList.FindAll(C => (C.End.CompareTo(SystemDetails.IndiaNow) > -1));
        }
        if (subEvents == null)
            subEvents = clsSubEvent.GetList.FindAll(C => (C.End.CompareTo(SystemDetails.IndiaNow) > -1));
    }

    public static List<clsSubEvent> GetUserEvents(List<clsSubEvent> SubEvents, string EventId)
    {

        List<clsEventPermission> permit = new List<clsEventPermission>();
        if (permits == null)
            permits = clsEventPermission.GetList;
        permit = permits;
        long userid = Convert.ToInt64(AppDetails.GetActiveUser());
        permit = permit.FindAll(c => c.EventID == Convert.ToInt64(EventId) && c.UserID == userid);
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
        if (clsEvent.GetList.Exists(x => x.ID == Convert.ToInt32(EventId) && Convert.ToBoolean(x.Is_Active)))
        {
            FillSubeventbyEvent(EventId);
            sub = subEvents.FindAll(c => (c.EventID == Convert.ToInt64(EventId) && c.Start.CompareTo(SystemDetails.IndiaNow) <= 0 && c.End.CompareTo(SystemDetails.IndiaNow) >= 0));//
            sub = GetUserEvents(sub, EventId);
        }
        return sub;
    }
    [WebMethod]
    public static List<string> getDateTime(string EventId)
    {
        EventId = clsCrypto.Decrypt(EventId);
        List<clsEvent> evts = clsEvent.GetList;
        clsEvent evt = evts.Find(c => c.ID == Convert.ToInt64(EventId));
        List<string> dts = new List<string>();
        dts.Add(evt.Start.ToString("dd-MMM-yyyy HH:mm:ss"));
        dts.Add(evt.End.ToString("dd-MMM-yyyy HH:mm:ss"));
        dts.Add((Convert.ToBoolean(evt.Is_Active)) ? "1" : "0");
        return dts;

    }
    [WebMethod]
    public static List<clsBiddetails> GetData(List<string> SubeventID)
    {
        List<clsBiddetails> bidss = new List<clsBiddetails>();
        if (SubeventID.Count() != 0)
            FillSubeventbySubEvent(SubeventID[0]);
        clsSubEvent subevt;
        clsBiddetails bid1;
        long userid = Convert.ToInt64(AppDetails.GetActiveUser());
        foreach (string SubeventID1 in SubeventID)
        {
            subevt = subEvents.Find(c => c.ID == Convert.ToInt64(SubeventID1));
            bid1 = clsBiddetails.Getdata(subevt, ref bids, userid);
            bidss.Add(bid1);
        }
        return bidss;
    }
    [WebMethod]
    public static bool permissiondeclined(string SubEventId)
    {
        long userid = Convert.ToInt64(AppDetails.GetActiveUser());
        clsEventPermission.delete_UserData(Convert.ToInt64(SubEventId),userid);
        return true;
    }
    [WebMethod]
    public static bool permissionaccess(string SubEventId)
    {
        
        clsBid bidss = clsBid.GetList.Where (x=>x.SubEventID==Convert.ToInt32(SubEventId)).OrderByDescending(x => x.ID).FirstOrDefault();
        if(bidss!=null)
        {
            bidss.UserId = Convert.ToInt64(AppDetails.GetActiveUser());
            bidss.update_Data();
        }
       
        return true;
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
            if (!locked)
            {
                locked = true;
                double EnteredBid = Convert.ToDouble(Amount);
                double HighestBid = 0;
                if (bids == null) bids = new List<clsBid>();
                if (bids.Count == 0)
                    bids = clsBid.GetList;

                FillSubeventbySubEvent(SubEventId);
                List<clsBid> arraybid = bids.FindAll(c => c.SubEventID == Convert.ToInt64(SubEventId));
                clsSubEvent se = subEvents.Find(a => a.ID == Convert.ToInt64(SubEventId));

                arraybid = (se.SubEventType == "Reverse Auction") ? arraybid.OrderBy(c => c.Amount).ToList() : arraybid.OrderByDescending(c => c.Amount).ToList();
                Evt_type = se.SubEventType;
                HighestBid = (arraybid.Count > 0) ? double.Parse(arraybid.First().Amount) : ((se.SubEventType == "Reverse Auction" && se.StartValue.Value == 0) ? (EnteredBid - se.Increment) : se.StartValue.Value);
               
                long userid = Convert.ToInt64(AppDetails.GetActiveUser());
                string AuctionSubType = "";
                double nextbid = Convert.ToDouble((HighestBid + se.Increment).ToString("f2"));
                if(EnteredBid<1)
                {
                    EnteredBid = nextbid;
                }
                
                if (events == null)
                    events = clsEvent.GetList;
                clsEvent evt = events.Find(c => c.ID == se.EventID);// to be modified
                if (evt != null)
                    AuctionSubType = evt.AuctionSubType;
                if (AuctionSubType == "Rank Auction")
                {
                    List<clsBid> myBids = arraybid.FindAll(C => C.UserId == userid);
                    myBids = (se.SubEventType == "Reverse Auction") ? myBids.OrderBy(c => c.Amount).ToList() : myBids.OrderByDescending(c => c.Amount).ToList();
                    double newBid = (myBids.Count > 0) ? double.Parse(myBids.First().Amount) : se.StartValue.Value;
                    //Check for reducing or increasing his bids
                    if ((EnteredBid >= newBid) && se.SubEventType == "Reverse Auction")
                    {
                        locked = false;
                        return "Invalid Higher";
                    }
                    else if (EnteredBid <= newBid && se.SubEventType != "Reverse Auction")
                    {
                        locked = false;
                        return "Invalid Lower";
                    }

                    if (EnteredBid == se.StartValue.Value)
                    {
                        locked = false;
                        return "Invalid";
                    }
                    else if ((EnteredBid >= se.StartValue.Value) && se.SubEventType == "Reverse Auction")
                    {
                        locked = false;
                        return "Invalid Higher";
                    }
                    else if (EnteredBid <= se.StartValue.Value && se.SubEventType != "Reverse Auction")
                    {
                        locked = false;
                        return "Invalid Lower";
                    }

                    locked = false;
                    InsertBid(se, Convert.ToInt64(SubEventId), EnteredBid, se.Increment); //input bid
                    return "Sucess";
                }

                if ((EnteredBid >= HighestBid) && se.SubEventType == "Reverse Auction")
                    returnvalue = "Invalid Higher";
                else if (EnteredBid <= HighestBid && se.SubEventType != "Reverse Auction")
                    returnvalue = "Invalid Lower";
                else
                {
                    double minimumicrement = se.Increment;
                    if (((EnteredBid <= nextbid) && se.SubEventType == "Reverse Auction") || (EnteredBid >= nextbid && se.SubEventType != "Reverse Auction"))
                    {
                        DateTime dt = subEvents.Find(c => c.ID == Convert.ToInt64(SubEventId)).End;
                        if (SystemDetails.IndiaNow.AddSeconds(3).CompareTo(dt) != -1)
                            returnvalue = "Invalid";
                        else
                        {
                            InsertBid(se, Convert.ToInt64(SubEventId), EnteredBid, minimumicrement); //input bid
                            logger.Info("bid placed  by :" + AppDetails.GetUserName() + "  for subevent " + SubEventId);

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
        {
            logger.Error("Error in MyBid: " + ex.Message);
            ClientScripts.Alert("An error occurred while placing your bid. Please try again later.");
            locked = false;
        }
        return returnvalue;
    }

    public static void InsertBid(clsSubEvent _subevent, long _subeventId, double _bidamount, double _minimumicrement)
    {
        if (_bidamount > 0)
        {
            clsBid clbid = new clsBid();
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
            Thread t1 = new Thread(new ThreadStart(new BidInsert(Convert.ToInt64(clbid.EventID.Value), Convert.ToInt64(clbid.SubEventID.Value), double.Parse(clbid.Amount), Convert.ToInt64(clbid.UserId.Value), clbid.BidStatus, clbid.UserSystem, clbid.A_amount).Insert));
            t1.Start();
            #region Closing Time
            //Add Time if Exceed 
            clsEvent evt = clsEvent.GetList.Find(c => c.ID == _subevent.EventID.Value);
            int autoExtend = evt.AutoExtension.Value;
            _subevent.Delete = 0;
            ///Check For Event Type : Timed Auction
            if (_subevent.End.Subtract(SystemDetails.IndiaNow).TotalSeconds < 121)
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
                        Thread t5 = new Thread(new ThreadStart(new clsSubEventClosingTime(Convert.ToInt32(aucBid.EventID), Convert.ToInt32(aucBid.SubEventId), Convert.ToInt32(aucBid.UserId), aucBid.ActiveUser, aucBid.UserSystem, _acctualenddate, _acctualendtime, subEvents[indx].EndDate.Value, subEvents[indx].EndTime.Value, subEvents[indx].StartDate.Value, subEvents[indx].StartTime.Value).Insert1));
                        t5.Start();
                    }
                }
                else
                {
                    if (_subevent.End.Add(new TimeSpan(0, autoExtend, 0)).Date.CompareTo(_subevent.EndDate) > 0)
                        _subevent.EndDate = _subevent.EndDate.Value.AddDays(1);

                    _subevent.EndTime = _subevent.EndTime.Value.Add(new TimeSpan(0, autoExtend, 0));

                    subEvents[subEvents.FindIndex(a => a.ID == _subevent.ID)].EndTime = _subevent.EndTime;
                    subEvents[subEvents.FindIndex(a => a.ID == _subevent.ID)].EndDate = _subevent.EndDate;

                    Thread t4 = new Thread(new ThreadStart(new clsSubEventClosingTime(Convert.ToInt64(clbid.EventID), Convert.ToInt64(clbid.SubEventID), Convert.ToInt64(clbid.UserId), clbid.ActiveUser, clbid.UserSystem, _acctualenddate, _acctualendtime, _subevent.EndDate.Value, _subevent.EndTime.Value, _subevent.StartDate.Value, _subevent.StartTime.Value).Insert1));
                    t4.Start();
                }
                _subevent.Delete = 1;
            }
            #endregion

           
        }
    }

    //public static void InsertBid(clsSubEvent _subevent, long _subeventId, double _bidamount, double _minimumicrement)
    //{
    //    if (_bidamount > 0)
    //    {
    //        #region AutoBidBefore
    //        ///Summmary///
    //        ///When Auto Bid is lower than Normal Bid

    //        List<clsAutoBid> arrayautobid = autoBids.FindAll(c => c.EventID == _subevent.EventID && c.SubEventID == _subeventId);//.OrderByDescending(c => c.Amount).ToList();
    //        arrayautobid = ((_subevent.SubEventType != "Reverse Auction") ? arrayautobid.OrderByDescending(c => c.Amount) : arrayautobid.OrderBy(c => c.Amount)).ToList();
    //        if (arrayautobid.Count() > 0)
    //        {
    //            double AutobidHighestamount = arrayautobid.First().Amount.Value;
    //            double nextBid = _bidamount;// + _minimumicrement;

    //            //Check For Reverse Auctions
    //            if ((AutobidHighestamount < nextBid && _subevent.SubEventType != "Reverse Auction") || (AutobidHighestamount > nextBid && _subevent.SubEventType == "Reverse Auction"))
    //            {
    //                if ((bids.Exists(C => C.SubEventID == _subeventId && C.UserId == arrayautobid[0].Userid && C.Amount == AutobidHighestamount)))
    //                    goto skipAutoBid;
    //                if (arrayautobid[0].Userid != Convert.ToInt64(AppDetails.GetActiveUser()))
    //                {
    //                    if (nextBid > 0)
    //                    {
    //                        clsBid bidcl = new clsBid();
    //                        bidcl.UserId = arrayautobid.First().Userid;
    //                        bidcl.ActiveUser = AppDetails.GetActiveUser();
    //                        bidcl.Amount = AutobidHighestamount;
    //                        bidcl.EventID = _subevent.EventID;
    //                        bidcl.SubEventID = _subeventId;
    //                        bidcl.BidDate = SystemDetails.IndiaNow.Date;
    //                        bidcl.BidTime = new TimeSpan(SystemDetails.IndiaNow.TimeOfDay.Hours, SystemDetails.IndiaNow.TimeOfDay.Minutes, SystemDetails.IndiaNow.TimeOfDay.Seconds);
    //                        bidcl.Failed = 0;
    //                        bidcl.UserSystem = arrayautobid.First().UserSystem;//SystemDetails.GetUser_IP();
    //                        bidcl.BidStatus = "A";
    //                        bids.Add(bidcl);//Throw Thread
    //                        bidinfo.getBids = bids;
    //                        Thread t2 = new Thread(new ThreadStart(new BidInsert(Convert.ToInt64(bidcl.EventID), Convert.ToInt64(bidcl.SubEventID), bidcl.Amount.Value, Convert.ToInt64(bidcl.UserId), bidcl.BidStatus, bidcl.UserSystem).Insert));
    //                        t2.Start();
    //                    }
    //                }
    //            }
    //        }
    //        #endregion
    //        skipAutoBid:
    //        clsBid clbid = new clsBid();
    //        clbid.UserId = Convert.ToInt64(AppDetails.GetActiveUser());
    //        clbid.ActiveUser = clbid.UserId.ToString();
    //        clbid.Amount = _bidamount;
    //        clbid.EventID = _subevent.EventID;
    //        clbid.SubEventID = _subeventId;
    //        clbid.BidDate = SystemDetails.IndiaNow;
    //        clbid.BidTime = new TimeSpan(clbid.BidDate.Value.TimeOfDay.Hours, clbid.BidDate.Value.TimeOfDay.Minutes, clbid.BidDate.Value.TimeOfDay.Seconds);
    //        clbid.BidDate = SystemDetails.IndiaNow.Date;
    //        clbid.Failed = 0;
    //        clbid.UserSystem = SystemDetails.GetUser_IP();
    //        clbid.BidStatus = "B";
    //        bids.Add(clbid);// Thread Throw
    //        //clsBid.GetList.Add(clbid);//To be checked
    //        bidinfo.getBids = bids;
    //        Thread t1 = new Thread(new ThreadStart(new BidInsert(Convert.ToInt64(clbid.EventID.Value), Convert.ToInt64(clbid.SubEventID.Value), clbid.Amount.Value, Convert.ToInt64(clbid.UserId.Value), clbid.BidStatus, clbid.UserSystem).Insert));
    //        t1.Start();
    //        #region Closing Time
    //        //Add Time if Exceed 
    //        clsEvent evt = clsEvent.GetList.Find(c => c.ID == _subevent.EventID.Value);
    //        int autoExtend = evt.AutoExtension.Value;
    //        _subevent.Delete = 0;
    //        ///Check For Event Type : Timed Auction
    //        if (_subevent.End.Subtract(SystemDetails.IndiaNow).TotalSeconds < 601)
    //        {
    //            TimeSpan _acctualendtime = _subevent.EndTime.Value;
    //            DateTime _acctualenddate = _subevent.EndDate.Value;
    //            if (_subevent.SubEventType == "Timed Auction")
    //            {
    //                List<clsSubEvent> TimedSubEvent = subEvents.ToList().FindAll(c => (c.EventID == _subevent.EventID) &&(c.SerialNo>=_subevent.SerialNo) && (c.End.CompareTo(SystemDetails.IndiaNow) > -1)).OrderBy(c => c.SerialNo).ToList();
    //                int i = 0;

    //                ManualResetEvent[] doneEvents = new ManualResetEvent[TimedSubEvent.Count];
    //                var finished = new CountdownEvent(TimedSubEvent.Count);
    //                List<clsAuctionBid> aucBids = new List<clsAuctionBid>();
    //                clsAuctionBid aucBid;
    //                foreach (clsSubEvent see in TimedSubEvent)
    //                {
    //                    doneEvents[i] = new ManualResetEvent(false);
    //                    if (see.ID != _subevent.ID)
    //                        see.StartTime = see.StartTime.Value.Add(new TimeSpan(0, autoExtend, 0));

    //                    see.EndTime = see.EndTime.Value.Add(new TimeSpan(0, autoExtend, 0));

    //                    int indx = subEvents.ToList().FindIndex(a => a.ID == see.ID);

    //                    subEvents[indx].StartTime = see.StartTime;
    //                    subEvents[indx].StartDate = see.StartDate;
    //                    subEvents[indx].EndTime = see.EndTime;
    //                    subEvents[indx].EndDate = see.EndDate;

    //                    aucBid = new clsAuctionBid();
    //                    aucBid.ActiveUser = clbid.ActiveUser;
    //                    aucBid.EndDate = _acctualenddate;
    //                    aucBid.EndTime = _acctualendtime;
    //                    aucBid.EventID = Convert.ToInt64(see.EventID);
    //                    aucBid.ExpendedTime = see.EndTime;
    //                    aucBid.SubEventId = Convert.ToInt64(see.ID);
    //                    aucBid.UserId = Convert.ToInt64(clbid.UserId);
    //                    aucBid.UserSystem = SystemDetails.GetUser_IP();
    //                    aucBids.Add(aucBid);
    //                    Thread t5 = new Thread(new ThreadStart(new clsSubEventClosingTime(Convert.ToInt32(aucBid.EventID), Convert.ToInt32(aucBid.SubEventId), Convert.ToInt32(aucBid.UserId), aucBid.ActiveUser, aucBid.UserSystem, _acctualenddate, _acctualendtime, subEvents[indx].EndDate.Value, subEvents[indx].EndTime.Value, subEvents[indx].StartDate.Value, subEvents[indx].StartTime.Value).Insert1));
    //                    t5.Start();
    //                }





    //            }
    //        else
    //        {
    //            if (_subevent.End.Add(new TimeSpan(0, autoExtend, 0)).Date.CompareTo(_subevent.EndDate) > 0)
    //                _subevent.EndDate = _subevent.EndDate.Value.AddDays(1);

    //            _subevent.EndTime = _subevent.EndTime.Value.Add(new TimeSpan(0, autoExtend, 0));

    //            subEvents[subEvents.FindIndex(a => a.ID == _subevent.ID)].EndTime = _subevent.EndTime;
    //            subEvents[subEvents.FindIndex(a => a.ID == _subevent.ID)].EndDate = _subevent.EndDate;

    //            Thread t5 = new Thread(new ThreadStart(new clsSubEventClosingTime(Convert.ToInt64(clbid.EventID), Convert.ToInt64(clbid.SubEventID), Convert.ToInt64(clbid.UserId), clbid.ActiveUser, clbid.UserSystem, _acctualenddate, _acctualendtime, _subevent.EndDate.Value, _subevent.EndTime.Value, _subevent.StartDate.Value, _subevent.StartTime.Value).Insert1));
    //            t5.Start();
    //        }
    //            _subevent.Delete = 1;
    //        }
    //        #endregion

    //        if (autoBids == null)
    //            autoBids = clsAutoBid.GetList;
    //        #region AutobidAfter
    //        ///summary
    //        ///When Auto Bid is higher than normal bid
    //        arrayautobid = autoBids.FindAll(c => c.EventID == _subevent.EventID && c.SubEventID == _subeventId);//.OrderByDescending(c => c.Amount).ToList();
    //        arrayautobid = ((_subevent.SubEventType != "Reverse Auction") ? arrayautobid.OrderByDescending(c => c.Amount) : arrayautobid.OrderBy(c => c.Amount)).ToList();
    //        if (arrayautobid.Count() > 0)
    //        {
    //            double AutobidHighestamount = arrayautobid.First().Amount.Value;
    //            double nextBid = _bidamount + _minimumicrement;

    //            //Check For Reverse Auctions
    //            if ((AutobidHighestamount >= nextBid && _subevent.SubEventType != "Reverse Auction") || (AutobidHighestamount <= nextBid && _subevent.SubEventType == "Reverse Auction"))
    //            {
    //                if (arrayautobid[0].Userid != clbid.UserId)
    //                {
    //                    if (nextBid > 0)
    //                    {
    //                        clsBid bidcl = new clsBid();
    //                        bidcl.UserId = arrayautobid.First().Userid;
    //                        bidcl.ActiveUser = AppDetails.GetActiveUser();
    //                        bidcl.Amount = nextBid;
    //                        bidcl.EventID = _subevent.EventID;
    //                        bidcl.SubEventID = _subeventId;
    //                        bidcl.BidDate = SystemDetails.IndiaNow.Date;
    //                        bidcl.BidTime = new TimeSpan(SystemDetails.IndiaNow.TimeOfDay.Hours, SystemDetails.IndiaNow.TimeOfDay.Minutes, SystemDetails.IndiaNow.TimeOfDay.Seconds);
    //                        bidcl.Failed = 0;
    //                        bidcl.UserSystem = arrayautobid.First().UserSystem;//SystemDetails.GetUser_IP();
    //                        bidcl.BidStatus = "A";
    //                        bids.Add(bidcl);//Throw Thread
    //                        bidinfo.getBids = bids;
    //                        Thread t2 = new Thread(new ThreadStart(new BidInsert(Convert.ToInt64(bidcl.EventID), Convert.ToInt64(bidcl.SubEventID), bidcl.Amount.Value, Convert.ToInt64(bidcl.UserId), bidcl.BidStatus, bidcl.UserSystem).Insert));
    //                        t2.Start();
    //                    }
    //                }
    //            }
    //            #region comment
    //            //else if (((AutobidHighestamount >= _bidamount && AutobidHighestamount <= nextBid) && _subevent.SubEventType != "Reverse Auction")
    //            //    || ((AutobidHighestamount <= _bidamount && AutobidHighestamount >= nextBid) && _subevent.SubEventType == "Reverse Auction"))
    //            //{
    //            //    double rondedamount = Math.Round((AutobidHighestamount - _bidamount) / _minimumicrement, 0) * _minimumicrement;
    //            //    //if ((HighestBid + rondedamount) == nextbid)
    //            //    if (rondedamount == _minimumicrement)
    //            //    {
    //            //        clsBid bidcl = new clsBid();
    //            //        bidcl.Userid = arrayautobid[0].Userid;
    //            //        bidcl.ActiveUser = reader.Value;
    //            //        bidcl.Amount = _bidamount;
    //            //        bidcl.EventID = _subevent.EventID;
    //            //        bidcl.SubEventId = _subeventId;
    //            //        bidcl.BidDate = SystemDetails.IndiaNow.Date;
    //            //        bidcl.BidTime = new TimeSpan(SystemDetails.IndiaNow.TimeOfDay.Hours, SystemDetails.IndiaNow.TimeOfDay.Minutes, SystemDetails.IndiaNow.TimeOfDay.Seconds);
    //            //        bidcl.Failed = false;
    //            //        bidcl.UserSystem = SystemDetails.GetUser_IP();
    //            //        bidcl.bidStatus = "A";
    //            //        bids.Add(bidcl);//Throw Thread
    //            //        Thread t3 = new Thread(new ThreadStart(new BidInsert(clbid.EventID, clbid.SubEventId, clbid.Amount, clbid.Userid, clbid.bidStatus, clbid.UserSystem).Insert));
    //            //        t3.Start();

    //            //    }
    //            //}
    //            #endregion
    //        }
    //        #endregion
    //    }
    //}
    public static string Insert_AutoBid(long _eventId, long _subeventId, double _bidamount, double _minimumicrement)
    {
        string returnvalue = string.Empty;
        //Check for negative value
        if (_bidamount > 0)
        {
            clsAutoBid clbid = new clsAutoBid();
            clbid.Userid = Convert.ToInt64(AppDetails.GetActiveUser());
            clbid.Amount =  _bidamount.ToString();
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
            Thread t1 = new Thread(new ThreadStart(new AutoBidInsert(Convert.ToInt64(clbid.EventID), Convert.ToInt64(clbid.SubEventID), double.Parse(clbid.Amount), Convert.ToInt64(clbid.Userid), clbid.BidStatus, clbid.UserSystem).Insert));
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
        if (bids.Count == 0)
            bids = clsBid.GetList;
        FillSubeventbySubEvent(_subevetId.ToString());
        clsBid[] arraybid = bids.FindAll(c => (c.SubEventID == _subevetId)).ToArray();
        clsSubEvent se = subEvents.ToList().Find(a => a.ID == _subevetId);

        arraybid = (se.SubEventType == "Reverse Auction") ? arraybid.OrderBy(c => c.Amount).ToArray() : arraybid.OrderByDescending(c => c.Amount).ToArray();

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
            bids.Add(clbid);
            //clsBid.GetList.Add(clbid);
            bidinfo.getBids = bids;
            Thread t1 = new Thread(new ThreadStart(new BidInsert(Convert.ToInt64(clbid.EventID), Convert.ToInt64(clbid.SubEventID), double.Parse(clbid.Amount), Convert.ToInt64(clbid.UserId), clbid.BidStatus, clbid.UserSystem, clbid.A_amount).Insert));
            t1.Start();
            #region Closing Time
            //Add Time if Exceed 
            clsEvent evt = clsEvent.GetList.Find(c => c.ID == se.EventID.Value);
            int autoExtend = evt.AutoExtension.Value;
            se.Delete = 0;
            ///Check For Event Type : Timed Auction
            if (se.End.Subtract(SystemDetails.IndiaNow).TotalSeconds < 121)
            {
                TimeSpan _acctualendtime = se.EndTime.Value;
                DateTime _acctualenddate = se.EndDate.Value;
                if (se.SubEventType == "Timed Auction")
                {
                    //if (se.End.Subtract(SystemDetails.IndiaNow).TotalSeconds < 61)
                    //{

                    //clsSubEvent[] TimedSubEvent = clsSubEvent.Select(subEvents, "SerialNo ASC", clsSubEvent.FindAll("EventId == _subevent.EventID, LogOP.AND), clsSubEvent.FindAll("End", Op.GreaterThanOrEqual, SystemDetails.IndiaNow, ));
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
                        Thread t5 = new Thread(new ThreadStart(new clsSubEventClosingTime(Convert.ToInt32(aucBid.EventID), Convert.ToInt32(aucBid.SubEventId), Convert.ToInt32(aucBid.UserId), aucBid.ActiveUser, aucBid.UserSystem, _acctualenddate, _acctualendtime, subEvents[indx].EndDate.Value, subEvents[indx].EndTime.Value, subEvents[indx].StartDate.Value, subEvents[indx].StartTime.Value).Insert1));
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

                    Thread t4 = new Thread(new ThreadStart(new clsSubEventClosingTime(Convert.ToInt64(clbid.EventID), Convert.ToInt64(clbid.SubEventID), Convert.ToInt64(clbid.UserId), clbid.ActiveUser, clbid.UserSystem, _acctualenddate, _acctualendtime, se.EndDate.Value, se.EndTime.Value, se.StartDate.Value, se.StartTime.Value).Insert1));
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
            double EnteredBid = Convert.ToDouble(Amount);
            double HighestBid = 0;

            if (autoBids == null)
                autoBids = clsAutoBid.GetList;

            //clsAutoBid[] arrayautobid = clsAutoBid.Select(autoBids.ToArray(), "Amount desc", clsAutoBid.FindAll("EventID == Convert.ToInt64(EventId), LogOP.AND), clsAutoBid.FindAll("SubEventId == Convert.ToInt64(SubEventId), ));
            List<clsAutoBid> arrayautobid = autoBids.FindAll(c => (c.SubEventID == Convert.ToInt64(SubEventId)));///*.OrderByDescending(o => o.Amount)*/.ToArray();
            if (bids.Count != 0)
                bids = clsBid.GetList;

            FillSubeventbySubEvent(SubEventId);
            //clsBid[] arraybid = clsBid.Select(bids.ToArray(), /*clsBid.FindAll("EvenId == Convert.ToInt64(EventId), LogOP.AND),*/ clsBid.FindAll("SubEventId == Convert.ToInt64(SubEventId), ));
            List<clsBid> arraybid = bids.FindAll(c => (c.SubEventID == Convert.ToInt64(SubEventId)));

            clsSubEvent se = subEvents.ToList().Find(a => a.ID == Convert.ToInt64(SubEventId));
            arraybid = (se.SubEventType == "Reverse Auction") ? arraybid.OrderBy(c => c.Amount).ToList() : arraybid.OrderByDescending(c => c.Amount).ToList();
            arrayautobid = (se.SubEventType == "Reverse Auction") ? arrayautobid.OrderBy(c => c.Amount).ToList() : arrayautobid.OrderByDescending(c => c.Amount).ToList();

            HighestBid = (arrayautobid.Count() > 0) ? double.Parse(arrayautobid[0].Amount) : ((arraybid.Count > 0) ? double.Parse(arraybid[0].Amount) : se.StartValue.Value);
            decimal? userid = ((arrayautobid.Count() > 0) ? arrayautobid[0].Userid : ((arraybid.Count > 0) ? arraybid[0].UserId : 0));
            string userIP = ((arrayautobid.Count() > 0) ? arrayautobid[0].UserSystem : ((arraybid.Count > 0) ? arraybid[0].UserSystem : ""));
            if ((EnteredBid <= HighestBid && se.SubEventType != "Reverse Auction") || (EnteredBid >= HighestBid && se.SubEventType == "Reverse Auction"))
            {
                if (EnteredBid == HighestBid)
                    return "Equal";
                return "Lesser";// returnvalue = MyBid(SubEventId, Amount);
            }
            else
            {
                //return "Invalid";
                double minimumicrement = se.Increment;
                double nextbid = HighestBid + minimumicrement;
                double prevBid = HighestBid - minimumicrement;
                double lastbid = ((arraybid.Count > 0) ? double.Parse(arraybid[0].Amount) : se.StartValue.Value);
                returnvalue = "Invalid";

                if ((EnteredBid >= nextbid && se.SubEventType != "Reverse Auction") || (EnteredBid <= nextbid && se.SubEventType == "Reverse Auction"))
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
                        Thread t1 = new Thread(new ThreadStart(new BidInsert(Convert.ToInt64(clbid.EventID), Convert.ToInt64(clbid.SubEventID), double.Parse(clbid.Amount), Convert.ToInt64(clbid.UserId), clbid.BidStatus, clbid.UserSystem, clbid.A_amount).Insert));
                        t1.Start();
                    }
                    returnvalue = Insert_AutoBid(Convert.ToInt64(EventId), Convert.ToInt64(SubEventId), EnteredBid, se.Increment); //input auto bid
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while placing your autobid. Please try again later."); 
        }
        return returnvalue;
    }
}