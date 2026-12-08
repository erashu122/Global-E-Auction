using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Threading;
using NLog;

public partial class dutchGrid_details : System.Web.UI.Page
{
    static List<clsSubEvent> subEvents;
    static List<clsEvent> events;
    static List<clsBid> bids;
    static List<clsEventPermission> permits;
    static double? Getcurrentcurrencyamt;
    static bool locked;
    static bool isbid;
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
                FillSubeventbyEvent(id);
                long evt = Convert.ToInt64(id);
                events = clsEvent.GetList;
                clsEvent et = events.Find(a => a.ID == evt && a.EventType == "Dutch Auction");
                permits = clsEventPermission.GetList;
                subEvents = clsSubEvent.GetList.FindAll(C => C.EventNo == et.EventNo && (C.End.CompareTo(SystemDetails.IndiaNow) > -1));
                if (et != null && subEvents != null && subEvents.Count > 0)
                {
                    string data = subEvents[0].SubEventNo;
                    dec_time.Value = subEvents[0].decrement_time.ToString();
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
            ClientScripts.Alert("An error occurred while loading page. Please try again later.");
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
        try
        {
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
        catch(Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading event. Please try again later.");
        }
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
                isbid = (EnteredBid > 0) ? true : false;
                double HighestBid = 0;
                double HighestAutoBid = 0;
                if (bids == null) bids = new List<clsBid>();
                if (bids.Count == 0)
                    bids = clsBid.GetList;

                FillSubeventbySubEvent(SubEventId);
                List<clsBid> arraybid = bids.FindAll(c => c.SubEventID == Convert.ToInt64(SubEventId));
                clsSubEvent se = subEvents.Find(a => a.ID == Convert.ToInt64(SubEventId));

                arraybid = (se.SubEventType == "Dutch Auction") ? arraybid.OrderBy(c => c.Amount).ToList() : arraybid.OrderByDescending(c => c.Amount).ToList();
                Evt_type = se.SubEventType;
                HighestBid = (arraybid.Count > 0) ? double.Parse(arraybid.First().Amount) : ((se.SubEventType == "Dutch Auction" && se.StartValue.Value == 0) ? (EnteredBid - se.Increment) : se.StartValue.Value);
                  if (EnteredBid == HighestAutoBid & isbid)
                {
                    locked = false;
                    return "bidequal";
                }
                long userid = Convert.ToInt64(AppDetails.GetActiveUser());
                string AuctionSubType = "";

                double nextbid = Convert.ToDouble((HighestBid + se.Increment).ToString("f2"));
                EnteredBid = (EnteredBid > 0) ? EnteredBid : nextbid;
                if (events == null)
                    events = clsEvent.GetList;
                clsEvent evt = events.Find(c => c.ID == se.EventID);// to be modified
                if (evt != null)
                    AuctionSubType = evt.AuctionSubType;
                if (AuctionSubType == "Rank Auction")
                {
                    List<clsBid> myBids = arraybid.FindAll(C => C.UserId == userid);
                    myBids = (se.SubEventType == "Dutch Auction") ? myBids.OrderBy(c => c.Amount).ToList() : myBids.OrderByDescending(c => c.Amount).ToList();
                    double newBid = (myBids.Count > 0) ? double.Parse(myBids.First().Amount) : se.StartValue.Value;
                    //Check for reducing or increasing his bids
                    if (EnteredBid>0 &&(EnteredBid >= newBid) && se.SubEventType == "Dutch Auction")
                    {
                        locked = false;
                        return "Invalid Higher";
                    }
                    else if (EnteredBid > 0 && EnteredBid <= newBid && se.SubEventType != "Dutch Auction")
                    {
                        locked = false;
                        return "Invalid Lower";
                    }

                    if (EnteredBid > 0 && EnteredBid == se.StartValue.Value)
                    {
                        locked = false;
                        return "Invalid";
                    }
                    else if (EnteredBid > 0 && (EnteredBid >= se.StartValue.Value) && se.SubEventType == "Dutch Auction")
                    {
                        locked = false;
                        return "Invalid Higher";
                    }
                    else if (EnteredBid > 0 && EnteredBid <= se.StartValue.Value && se.SubEventType != "Dutch Auction")
                    {
                        locked = false;
                        return "Invalid Lower";
                    }

                    locked = false;
                    InsertBid(se, Convert.ToInt64(SubEventId), EnteredBid, se.Increment); //input bid
                    return "Sucess";
                }

               
                    double minimumicrement = se.Increment;
                    if (EnteredBid > 0 && (((EnteredBid <= nextbid) && se.SubEventType != "Dutch Auction") || (EnteredBid >= nextbid && se.SubEventType == "Dutch Auction")))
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
            clbid.UserId = Convert.ToInt64(AppDetails.GetActiveUser());
            clbid.ActiveUser = clbid.UserId.ToString();
            clbid.Amount = _bidamount.ToString(); 
            clbid.EventID = _subevent.EventID;
            clbid.SubEventID = _subeventId;
            clbid.BidDate = SystemDetails.IndiaNow;
            clbid.A_amount = 1;
            clbid.BidTime = new TimeSpan(clbid.BidDate.Value.TimeOfDay.Hours, clbid.BidDate.Value.TimeOfDay.Minutes, clbid.BidDate.Value.TimeOfDay.Seconds);
            clbid.BidDate = SystemDetails.IndiaNow.Date;
            clbid.Failed = Convert.ToInt16((isbid) ? 0:1);
            clbid.Delete = Convert.ToInt16((isbid) ? 0 : 1);
            clbid.UserSystem = SystemDetails.GetUser_IP();
            clbid.BidStatus = "B";
            bids.Add(clbid);// Thread Throw
            //clsBid.GetList.Add(clbid);//To be checked
            bidinfo.getBids = bids;
            Thread t1 = new Thread(new ThreadStart(new DutchBidInsert(Convert.ToInt64(clbid.EventID.Value), Convert.ToInt64(clbid.SubEventID.Value), double.Parse(clbid.Amount), Convert.ToInt64(clbid.UserId.Value), clbid.BidStatus, clbid.UserSystem, clbid.A_amount, clbid.Delete.Value).Insert));
            t1.Start();
            #region Closing Time
            //Add Time if Exceed 
            clsEvent evt = clsEvent.GetList.Find(c => c.ID == _subevent.EventID.Value);
            int autoExtend = evt.AutoExtension.Value;
            _subevent.Delete = 0;
            bool d = (bool)_subevent.is_continue;
            ///Check For Event Type : Timed Auction
            if (isbid ||(!d&& _subevent.expected_amount> (_bidamount+_subevent.Increment)))
            {
                
                   TimeSpan _acctualendtime = _subevent.EndTime.Value;
                DateTime _acctualenddate = _subevent.EndDate.Value;


                _subevent.EndDate = Convert.ToDateTime(DateTime.Now);

                _subevent.EndTime = Convert.ToDateTime(DateTime.Now).TimeOfDay;

                subEvents[subEvents.FindIndex(a => a.ID == _subevent.ID)].EndTime = _subevent.EndTime;
                subEvents[subEvents.FindIndex(a => a.ID == _subevent.ID)].EndDate = _subevent.EndDate;

                Thread t4 = new Thread(new ThreadStart(new clsSubEventClosingTime(Convert.ToInt64(clbid.EventID), Convert.ToInt64(clbid.SubEventID), Convert.ToInt64(clbid.UserId), clbid.ActiveUser, clbid.UserSystem, _acctualenddate, _acctualendtime, _subevent.EndDate.Value, _subevent.EndTime.Value, _subevent.StartDate.Value, _subevent.StartTime.Value).Insert1));
                t4.Start();

                _subevent.Delete = 1;
            }
            #endregion

            
        }
    }

     
}