using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;


/// <summary>
/// Summary description for clsSubEventClosingTime
/// </summary>
public class clsSubEventClosingTime
{
    clsAuctionBid clbid;
    List<clsAuctionBid> clbid1;
    clsSubEvent se ;
    List<clsSubEvent> se1;
    long _subeventID;
    private ManualResetEvent _doneEvent;
    public clsSubEventClosingTime(long _EventID, long _SubEventId, long _Userid, string _ActiveUser, string _UserSystem, DateTime _EndDate, TimeSpan _EndTime, DateTime _ExpandedDate, TimeSpan _ExpendedTime, DateTime _StartDate, TimeSpan _StartTime, ManualResetEvent doneEvent)
	{
        clbid = new clsAuctionBid();
        clbid.EventID = _EventID;
        clbid.SubEventId = _SubEventId;
        clbid.UserId = _Userid;
        clbid.ActiveUser = _ActiveUser;
        clbid.UserSystem = _UserSystem;
        clbid.EndDate = _EndDate;
        clbid.EndTime = _EndTime;
        clbid.ExpendedTime = _ExpendedTime;
        se = clsSubEvent.GetList.Find(c => c.ID == _subeventID);
        se.StartDate = _StartDate;
        se.StartTime = _StartTime;
        se.EndDate = _ExpandedDate;
        se.EndTime = _ExpendedTime;
        _doneEvent = doneEvent;
	}
    public clsSubEventClosingTime(clsAuctionBid AuctBid, clsSubEvent subEve, ManualResetEvent doneEvent)
    {
        clbid = AuctBid;
        se = subEve;
        _doneEvent = doneEvent;
    }

    public clsSubEventClosingTime(List<clsAuctionBid> AuctBid, List<clsSubEvent> subEve, long subEventID)
    {
        clbid1 = AuctBid;
        se1 = subEve;
        _subeventID = subEventID;
    }

    public clsSubEventClosingTime(long _EventID, long _SubEventId, long _Userid, string _ActiveUser, string _UserSystem, DateTime _EndDate, TimeSpan _EndTime, DateTime _ExpandedDate, TimeSpan _ExpendedTime, DateTime _StartDate, TimeSpan _StartTime)
    {
        clbid = new clsAuctionBid();
        clbid.EventID = _EventID;
        clbid.SubEventId = _SubEventId;
        clbid.UserId = _Userid;
        clbid.ActiveUser = _ActiveUser;
        clbid.UserSystem = _UserSystem;
        clbid.EndDate = _EndDate;
        clbid.EndTime = _EndTime;
        clbid.ExpendedTime = _ExpendedTime;
        se = clsSubEvent.GetList.Find(c => c.ID == _SubEventId);
        se.StartDate = _StartDate;
        se.StartTime = _StartTime;
        se.EndDate = _ExpandedDate;
        se.EndTime = _ExpendedTime;
        _doneEvent = new ManualResetEvent(false);
        //_doneEvent = doneEvent;
    }
    public clsSubEventClosingTime(clsSubEvent[] Events, long _Userid, string _ActiveUser, string _UserSystem, DateTime _EndDate, TimeSpan _EndTime)
    {
        clbid1 = new List<clsAuctionBid>();
        se1 = new List<clsSubEvent>();
        foreach (clsSubEvent see in Events)
        {
            clbid = new clsAuctionBid();
            clbid.EventID = Convert.ToInt64(see.EventID);
            clbid.SubEventId = Convert.ToInt64(see.ID);
            clbid.UserId = _Userid;
            clbid.ActiveUser = _ActiveUser;
            clbid.UserSystem = _UserSystem;
            clbid.EndDate = _EndDate;
            clbid.EndTime = _EndTime;
            clbid.ExpendedTime = see.EndTime;
            clbid1.Add(clbid);
            se1.Add(see);
        }
        _doneEvent = new ManualResetEvent(false);
    }
    private enum DateComparisonResult
    {
        Earlier = -1,
        Later = 1,
        TheSame = 0
    };
    /* public void Insert()
    {
        for (int i = 0; i < se1.Count; i++)
        {
            clbid1[i].insert_Data();
            se1[i].update_Data();
            GenralFunction.writelogs("SET " + i + " updated : " + se1[i].ToString());
            clsEvent even = clsEvent.GetList.Find(a => a.ID == se1[i].EventID);
            if (even.End.CompareTo(se1[i].End) == (int)DateComparisonResult.Earlier)
            {
                even.EndDate = se1[i].EndDate;
                even.EndTime = se1[i].EndTime;
                even.update_Data();
            }
        }
    }*/

    
    public void ThreadPoolCallback(Object threadContext)
    {
        int i = (int)threadContext;
        
        Insert();
        _doneEvent.Set();
    }

    public void Insert1()
    {
        GenralFunction.writelogs(se.SerialNo.ToString(), "logs.txt");
        clbid.insert_Data();
        se.ActiveUser = clbid.ActiveUser;
        se.UserSystem = clbid.UserSystem;
        se.update_Data();
        //GenralFunction.writelogs("SET " + i + " updated : " + se1[i].ToString());
        clsEvent even = clsEvent.GetList.Find(a => a.ID == se.EventID);
        if (even.End.CompareTo(se.End) == (int)DateComparisonResult.Earlier)
        {
            even.UserSystem = clbid.UserSystem;
            even.ActiveUser = clbid.ActiveUser;
            even.EndDate = se.EndDate;
            even.EndTime = se.EndTime;
            even.update_Data();
        }
    }

    public void Insert()
    {
        clsEvent even= new clsEvent();
        
        even = clsEvent.GetList.Find(a => a.ID == se1[0].EventID);
        
        foreach (clsSubEvent sevt in se1)
        {            
            GenralFunction.writelogs(sevt.SubLotName + " " + sevt.End, "logs.txt");
            if (even.End.CompareTo(sevt.End) == (int)DateComparisonResult.Earlier)
            {
                even.EndDate = sevt.EndDate;
                even.EndTime = sevt.EndTime;
                even.update_Data();
            }
        }

        se = se1.Find(c => c.ID == _subeventID);
        se.update_Data();
        se.update_DataTimed();
        
        string Data = "";
        //foreach (clsAuctionBid aBid in clbid1)
        //{
        //    if (Data != "")
        //        Data += ", ";

        //    Data += "('" + aBid.EventID + "','" + aBid.SubEventId + "', '" + aBid.Userid + "','" + aBid.UserSystem + "', '" + aBid.ActiveUser + "','" + aBid.Enddate + "', 'NOW()', 'NOW()','" + aBid.EndTime + "', '" + aBid.ExpendedTime + "','0')";
        //}
        clsAuctionBid.insert_BulkData(clbid1);
    }
    
}


public class loginInfo
{
    public long EventID { get; set; }

    public static loginInfo CurrentEvent {
        get { return HttpContext.Current.Session["Event"] as loginInfo; }
        set { HttpContext.Current.Session["Event"] = value; }
    }
}