using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


/// <summary>
/// Summary description for clsBiddetails
/// </summary>
public class clsBiddetails
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    public clsBiddetails()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    #region Data Member
    private string _lastbid, _highestbid, _enddate, _endtime, _SubevntId, _details, _currentRank;
    private string _end, _extend;
    private double _rank1;
    private int _bidsCount, _bidderCount;
   
    public string lastbid
    {
        get { return _lastbid; }
        set { _lastbid = value; }
    }
    public string CurrentRank
    {
        get { return _currentRank; }
        set { _currentRank = value; }
    }
    public int BidsCount {
        set { _bidsCount = value; }
        get { return _bidsCount; }
    }
    public int BidderCount
    {
        set { _bidderCount = value; }
        get { return _bidderCount; }
    }
    public string Extends
    {
        get { return _extend; }
        set { _extend = value; }
    }

    public string highestbid
    {
        get { return _highestbid; }
        set { _highestbid = value; }
    }
    public string enddate
    {
        get { return _enddate; }
        set { _enddate = value; }
    }
    public string endtime
    {
        get { return _endtime; }
        set { _endtime = value; }
    }
    public double rank1
    {
        get { return _rank1; }
        set { _rank1 = value; }
    }
    public string SubevntId
    {
        get { return _SubevntId; }
        set { _SubevntId = value; }
    }
    public string End
    {
        get { return _end; }
        set { _end = value; }
    }
    public string Details
    {
        get { return _details; }
        set { _details = value; }
    }
    #endregion

    public static clsBiddetails Getdata(string SubeventID, List<clsSubEvent> arrSubEvent, ref List<clsBid> bids, long _userID)
    {
        if (arrSubEvent == null)
            arrSubEvent = clsSubEvent.GetList;
        clsSubEvent subevent = arrSubEvent.ToList().Find(a => a.ID == Convert.ToInt64(SubeventID));
        clsBiddetails responsedata = new clsBiddetails();
        //For the user highest bid amount accroding to subevent id and currebt user id
        if ((bids == null) || (bids.Count == 0))
            bids = clsBid.GetList;

        
        

        List<clsBid> arraybid = bids.FindAll(c => c.SubEventID == Convert.ToInt64(SubeventID) && c.UserId==_userID);
        arraybid = ((subevent.SubEventType == "Reverse Auction" || subevent.SubEventType == "Dutch Auction") ? arraybid.OrderBy(c => c.Amount) : arraybid.OrderByDescending(c => c.Amount)).ToList();
        if (arraybid.Count() > 0)
            responsedata._lastbid = double.Parse(arraybid.First().Amount).ToString("F2");
        else
            responsedata._lastbid = "0.00";
        //Ends Here

        //For the sub event highest bid amount according to subevent id
        List<clsBid> arrayhighestbid = bids.FindAll(c => c.SubEventID == Convert.ToInt64(SubeventID));
        if (arrayhighestbid.Count() > 0)
            responsedata._highestbid = (subevent.SubEventType == "Reverse Auction" || subevent.SubEventType == "Dutch Auction") ? arrayhighestbid.Min(c => double.Parse(c.Amount)).ToString("f2") : arrayhighestbid.Max(c => double.Parse(c.Amount)).ToString("f2");
        else
            responsedata._highestbid = "0.00";

        responsedata._bidderCount = arrayhighestbid.GroupBy(c => c.UserId).Count();
        responsedata._bidsCount = arrayhighestbid.Count();
        //Ends Here

        //For sub event details according to sub event id 
       
        //clsSubEvent[] arraysubevent = clsSubEvent.Select(arrSubEvent, clsSubEvent.FindAll("ID == Convert.ToInt64(SubeventID), ));
        

        responsedata._enddate = subevent.EndDate.Value.ToString("dd-MMM-yyyy");
        responsedata._endtime = subevent.EndTime.ToString();
        responsedata._SubevntId = subevent.ID.ToString();
        responsedata._end = subevent.End.ToString();
        responsedata._details = subevent.Details == null ? "" : subevent.Details;
        responsedata._extend = subevent.Delete==1 ? "Time Extends" : "";
        responsedata.rank1 = Math.Round((responsedata._highestbid != "0.00") ?
                                    Convert.ToDouble(responsedata._highestbid) + subevent.Increment :
                                    subevent.StartValue.Value + subevent.Increment, 2);
        //Ends Here
        arrSubEvent[arrSubEvent.ToList().FindIndex(a => a.ID == subevent.ID)].Delete = 0;
        //For the rank1 bid aamount
        if (arrayhighestbid.Count > 0)
            responsedata._rank1 = double.Parse(arrayhighestbid.First().Amount) + subevent.Increment;
        else
            responsedata.rank1 = subevent.StartValue.Value + subevent.Increment;
        return responsedata;
        //Ends Here

    }

    public static clsBiddetails Getdata(clsSubEvent arrSubEvent, ref List<clsBid> bids, long _userID)
    {
        clsBiddetails responsedata = new clsBiddetails();
        responsedata._lastbid = "0.00";
        responsedata._highestbid = "0.00";
        try
        {
            //For the user highest bid amount accroding to subevent id and currebt user id
            if (bids == null)
            {
                bids = clsBid.GetList;
                //GenralFunction.writelogs("Bids Renewed : " + System.DateTime.Now.ToString(), "log.txt");
            }
            //string sort = "";
            //sort = (arrSubEvent.SubEventType == "Reverse Auction") ? "ASC" : "Desc";


            List<clsBid> arraybid = new List<clsBid>();

            arraybid = bids.FindAll(c => (c.SubEventID == arrSubEvent.ID));
            responsedata.BidsCount = arraybid.Count;
            if (arraybid.Count() > 0)
                responsedata._highestbid = (arrSubEvent.SubEventType == "Reverse Auction" || arrSubEvent.SubEventType == "Dutch Auction") ? arraybid.Min(c => double.Parse(c.Amount)).ToString("f2") : arraybid.Max(c => double.Parse(c.Amount)).ToString("f2");

            arraybid = arraybid.FindAll(c => (c.UserId == _userID));
            if (arraybid.Count() > 0)
                responsedata._lastbid = (arrSubEvent.SubEventType == "Reverse Auction" || arrSubEvent.SubEventType == "Dutch Auction") ? arraybid.Min(c => double.Parse(c.Amount)).ToString("f2") : arraybid.Max(c => double.Parse(c.Amount)).ToString("f2");
            List<clsBid> bidsss = bids.FindAll(c => c.SubEventID == arrSubEvent.ID);
            var dataRank = (arrSubEvent.SubEventType == "Reverse Auction" || arrSubEvent.SubEventType == "Dutch Auction") ?
                bidsss.GroupBy(c => new { c.UserId }).Select(c => new { c.Key.UserId, bidAmt = c.Min(a => Convert.ToDouble(a.Amount)), bidDate = c.Max(a => a.BidDateTime) }) :
                bidsss.GroupBy(c => new { c.UserId }).Select(c => new { c.Key.UserId, bidAmt = c.Max(a => Convert.ToDouble(a.Amount)), bidDate = c.Max(a => a.BidDateTime) });
            var dttt = (arrSubEvent.SubEventType == "Reverse Auction" || arrSubEvent.SubEventType == "Dutch Auction" ? dataRank.OrderBy(c => c.bidAmt).ThenBy(c => c.bidDate) : dataRank.OrderByDescending(c => c.bidAmt).ThenBy(c => c.bidDate));
            responsedata._currentRank = (dttt.ToList().FindIndex(c => c.UserId == _userID) + 1).ToString();
           
            responsedata._enddate = arrSubEvent.EndDate.Value.ToString("dd-MMM-yyyy");
            responsedata._endtime = arrSubEvent.EndTime.ToString();
            responsedata._SubevntId = arrSubEvent.ID.ToString();
            responsedata._end = arrSubEvent.End.ToString();
            responsedata._details = arrSubEvent.Details == null ? "" : arrSubEvent.Details;
            responsedata._extend = arrSubEvent.Delete == 1 ? "Time Extends" : "";
          
            if (arrSubEvent.SubEventType=="Dutch Auction")
            {
                responsedata.rank1 = Math.Round((responsedata._highestbid != "0.00") ?
                                      Convert.ToDouble(responsedata._highestbid) :
                                      arrSubEvent.StartValue.Value ,2);

            }
            else
            {
                
                responsedata.rank1 = Math.Round((responsedata._highestbid != "0.00") ?Convert.ToDouble(responsedata._highestbid) + arrSubEvent.Increment :arrSubEvent.StartValue.Value + arrSubEvent.Increment, 2);
            }
           
            
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            responsedata._enddate = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
            responsedata._endtime = SystemDetails.IndiaNow.TimeOfDay.ToString();
            responsedata._SubevntId = "0";
            responsedata._end = SystemDetails.IndiaNow.ToString();
            responsedata._details = "";
            responsedata._extend = "";
            responsedata.rank1 = 0;
            responsedata.CurrentRank = "0";
        }
        return responsedata;


    }
}



public class BidInsert
{
    clsBid bid;
    public BidInsert(long _eventId, long _subeventId, double _bidamount, long userid, string bidstatus, string usersystem,double? A_amount=1)
    {
        bid = new clsBid();
        bid.EventID = _eventId;
        bid.Amount = clsCrypto.Encrypt(_bidamount.ToString());
        bid.BidDate = SystemDetails.IndiaNow;
        bid.BidTime = new TimeSpan(bid.BidDate.Value.TimeOfDay.Hours, bid.BidDate.Value.TimeOfDay.Minutes, bid.BidDate.Value.TimeOfDay.Seconds);
        bid.BidDate = bid.BidDate.Value.Date;
        bid.BidStatus = bidstatus;
        bid.SubEventID = _subeventId;
        bid.UserId = userid;
        bid.UserSystem = usersystem;
        bid.A_amount = A_amount;
    }

    public void Insert()
    { bid.insert_Data(); }
}
public class DutchBidInsert
{
    clsBid bid;
    public DutchBidInsert(long _eventId, long _subeventId, double _bidamount, long userid, string bidstatus, string usersystem, double? A_amount = 1,short? _isdelete=0)
    {
        bid = new clsBid();
        bid.EventID = _eventId;
        bid.Amount = clsCrypto.Encrypt(_bidamount.ToString());
        bid.BidDate = SystemDetails.IndiaNow;
        bid.BidTime = new TimeSpan(bid.BidDate.Value.TimeOfDay.Hours, bid.BidDate.Value.TimeOfDay.Minutes, bid.BidDate.Value.TimeOfDay.Seconds);
        bid.BidDate = bid.BidDate.Value.Date;
        bid.BidStatus = bidstatus;
        bid.SubEventID = _subeventId;
        bid.UserId = userid;
        bid.UserSystem = usersystem;
        bid.A_amount = A_amount;
        bid.Failed = _isdelete;
    }

    public void Insert()
    { bid.insert_Data(); }
}
public class AutoBidInsert
{
    //01141527707
    clsAutoBid bid;
    public AutoBidInsert(long _eventId, long _subeventId, double _bidamount, long userid, string bidstatus, string usersystem)
    {
        bid = new clsAutoBid();
        bid.EventID = _eventId;
        bid.ActiveUser = userid.ToString();
        bid.Amount = clsCrypto.Encrypt(_bidamount.ToString());
        bid.BidDate = SystemDetails.IndiaNow;
        bid.BidTime = new TimeSpan(bid.BidDate.Value.TimeOfDay.Hours, bid.BidDate.Value.TimeOfDay.Minutes, bid.BidDate.Value.TimeOfDay.Seconds);
        bid.BidDate = bid.BidDate.Value.Date;
        bid.SubEventID = _subeventId;
        bid.Userid = userid;
        bid.BidStatus = "A";
        bid.UserSystem = usersystem;
    }
    public void Insert()
    { bid.insert_Data(); }
}

public class bidinfo
{
    public static List<clsBid> getBids;
}
public class currencyinfo
{
    public  decimal amount { get; set; }
    public int id { get; set; }
    public string currency_name { get; set; }
}
