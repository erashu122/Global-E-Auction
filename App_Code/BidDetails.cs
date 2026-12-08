using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for BidDetails
/// </summary>
public class BidDetails
{
	public BidDetails()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    #region Data Member
    public string _lastbid, _highestbid, _enddate, _endtime, _rank1;
    public string lastbid
    {
        get { return _lastbid; }
        set { _lastbid = value; }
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
    public string rank1
    {
        get { return _rank1; }
        set { _rank1 = value; }
    }
    #endregion

  
}