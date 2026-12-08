using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using NLog;
using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class RankwiseReport : System.Web.UI.Page
{
    //static clsBid[] arraybid;
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
		string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
		if (string.IsNullOrEmpty(type))
		{
			var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
			type = rg.UserType;
		}
		if (type.ToLower() == "client")
            MasterPageFile = AppDetails.getMasterPage(type);
        string queryEventId = Request.QueryString["eventid"];
        if (type.ToLower() == "invigilator" && !string.IsNullOrEmpty(queryEventId))
        {
            
            MasterPageFile = AppDetails.getMasterPage(type);
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Bindevent();
                BindSubevent();
                string queryEventId = Request.QueryString["eventid"];
                if (!string.IsNullOrEmpty(queryEventId))
                {
                   var id = clsCrypto.Decrypt(queryEventId);

                    ddlevent.SelectedValue = id;
                    ddlevent.Enabled = false;
                    btnfind.Enabled = false;
                    Bindgrid(Convert.ToInt64(id));

                }
                            
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
    protected List<clsEvent> GetUserEvents(List<clsEvent> Events)
    {
        List<clsEvent> even = new List<clsEvent>();
        long user = Convert.ToInt64(AppDetails.GetActiveUser());
        var permitIDs = clsEventPermission.GetEventIdsForUser(user);
        even = Events.FindAll(d => permitIDs.Contains(d.ID));
        return even;
    }
    public void Bindevent()
    {
        try
        {
            List<clsEvent> events = clsEvent.GetList;
			string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
			if (string.IsNullOrEmpty(type))
			{
				var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
				type = rg.UserType;
			}
			if (type.ToLower() != "administrator" && type.ToLower() != "client")
                events = GetUserEvents(clsEvent.GetList);
                
            events.Remove(events.Find(a => a.ID == 0));
            ddlevent.DataSource = events.FindAll(c => c.EventType != "Tenders").OrderByDescending(c => c.ID);
            ddlevent.DataTextField = "EventName";
            ddlevent.DataValueField = "ID";
            ddlevent.DataBind();
            ddlevent.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));

            ddluser.DataSource = clsLogin.GetList.FindAll(c => c.UserType != "Administrator" && c.Inactive == 1).OrderBy(c => c.UserName).OrderBy(c => c.UserType).ToList();
            ddluser.DataTextField = "Userwithtype";
            ddluser.DataValueField = "userid";
            ddluser.DataBind();
            ddluser.Items.Insert(0, (new System.Web.UI.WebControls.ListItem("Select", "0")));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading events. Please try again later.");
        }
    }
    protected void btnfind_Click(object sender, EventArgs e)
    {
        try
        {
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }

    public void Bindgrid(long EventID)
    {
        
        List<clsTncAccept> tncs = clsTncAccept.GetList;
        tncs = tncs.FindAll(c => c.EventID == EventID);
        List<clsBid> bidding = new List<clsBid>();
        bidding = bidding.FindAll(c => c.EventID == EventID);
        string ipaddress = "";
        clsEvent evt = clsEvent.GetList.Find(c => c.ID == EventID);
       
        List<clsBid> bids = clsBid.GetBidsbyId(Convert.ToInt64(EventID));
        if (ddsubecent.SelectedIndex != 0)
            bids = bids.FindAll(c => c.SubEventID == Convert.ToInt64(ddsubecent.SelectedItem.Value));
        if (evt.EventType == "Reverse Auction")
            bids = bids.OrderBy(c => Convert.ToDouble(c.Amount)).ToList();
        else
            bids = bids.OrderByDescending(c => Convert.ToDouble(c.Amount)).ToList();
       
        ranks rank = new ranks();
         clsRegister reg = new clsRegister();
         List<ranks> ranking = new List<ranks>();
    List<clsRegister> registers = clsRegister.GetList;
        List<clsSubEvent> sevts = clsSubEvent.GetList.FindAll(c => c.EventID == EventID);// && !bids.Select(ab => ab.SubEventID).Contains(c.ID));
        var ttlbids = clsEvent.GetList.Select(c => c.ID == EventID).Count();
        string type = (evt.EventType == "Tenders" ? "Tenders" : "Auctions");
        List<clsQuotation> quotations = clsQuotation.GetList.FindAll(c => c.EventID == evt.ID);

        var ttlbidders = clsEvent.GetList.Select(c => c.ID == EventID).Count();
        List<clsBid> bieds = clsBid.GetBidsbyId(Convert.ToInt64(EventID));
        List<clsEventPermission> bidsttl = clsEventPermission.GetPermissionbyId(Convert.ToInt64(EventID));
        List<clsSubEvent> subs = clsSubEvent.GetList;
        List<clsQuotation> quotes = clsQuotation.GetList.FindAll(c => c.EventID == EventID);
       
        if (ddsubecent.SelectedIndex != 0)
        {
            sevts = sevts.FindAll(c => c.ID == Convert.ToInt64(ddsubecent.SelectedItem.Value));
            
        }
       
        foreach (clsSubEvent se in sevts)
        {
            List<clsEvent> activebidder;
            rank = new ranks();
            var ttbidd = bids.FindAll(c => c.SubEventID == se.ID && c.Failed!=1);
            rank.totalbids = ttbidd.Distinct().Where(x => Convert.ToDouble(x.Amount) != se.StartValue).Count();
            if (ddsubecent.SelectedIndex != 0)
            {
                if (evt.EventType == "Tenders")
                {
                    var qauotes = quotes.FindAll(c => c.SubEventID == Convert.ToInt64(ddsubecent.SelectedItem.Value));

                    var activebidr = from b in qauotes
                                     join u in registers on b.UserId.Value equals u.UserID.Value
                               select new {   Email = u.EmailId};
                    rank.totalbidders = activebidr.Distinct().Count();
                }
                else
                {
                    var beieds = bieds.FindAll(c => c.SubEventID == Convert.ToInt64(ddsubecent.SelectedItem.Value));
                    var activebidr = from b in beieds
                                     join u in registers on b.UserId.Value equals u.UserID.Value
                               select new {  Email = u.EmailId };
                    rank.totalbidders = activebidr.Distinct().Count();
                }
               var biedsttl = bidsttl.FindAll(c => c.SubEventID == Convert.ToInt64(ddsubecent.SelectedItem.Value));
                activebidder = clsEvent.GetList.FindAll(c => c.ID == Convert.ToInt64(ddsubecent.SelectedItem.Value));
                 var dfss = from b in biedsttl
                            join u in registers on b.UserID.Value equals u.UserID.Value
                           select new { Email = u.EmailId, SubEventID=b.SubEventID, Status = getStatus(b.EventID, b.SubEventID, b.UserID, tncs, bidding, quotations, type, out ipaddress) };
                var pp = dfss.Where(n => n.Status == "Bided" || n.Status == "Joined but not bided" && n.SubEventID == se.ID);
                rank.loginusers = pp.Count();
                rank.activebidders = dfss.Distinct().Count();

               
            }
            else
            {
                if (evt.EventType == "Tenders")
                {
                    quotes = quotes.FindAll(c => c.SubEventID == se.ID);
                    var activebidr = from b in quotes
                           join u in registers on b.UserId.Value equals u.UserID.Value
                           select new {  Email = u.EmailId };
                    rank.totalbidders = activebidr.Distinct().Count();
                }
                else
                {
                  var  beieds = bieds.FindAll(c => c.SubEventID == se.ID);
                    var activebidr = from b in beieds
                           join u in registers on b.UserId.Value equals u.UserID.Value
                           select new {  Email = u.EmailId };
                    rank.totalbidders = activebidr.Distinct().Count();

                }
                var biedsttl = bidsttl.FindAll(c => c.SubEventID == se.ID);

                var dfss = from b in biedsttl
                           join u in registers on b.UserID.Value equals u.UserID.Value
                           select new { Email = u.EmailId, SubEventID = b.SubEventID, Status = getStatus(b.EventID, b.SubEventID, b.UserID, tncs, bidding, quotations, type, out ipaddress) };
                var pp = dfss.Where(n => n.Status == "Bided" || n.Status == "Joined but not bided" && n.SubEventID == se.ID);
                rank.loginusers = pp.Count();
                rank.activebidders = dfss.Distinct().Count();

                }
          
            rank.EventID = se.EventID.Value;
            rank.Quantity = se.Quantity;// + " " + se.Unit;
            rank.StartPrice = se.StartValuestr;
            rank.SubEventName = se.SubLotName;
            rank.SubEventNo = se.SubEventNo;
            rank.UserID = 0;
            rank.unit = se.Unit;
            rank.WinningBid = "No Bid";
            rank.Rank1 = "N/A";
            rank.Rank2 = "N/A";
            rank.Rank3 = "N/A";
            rank.Rank4 = "N/A";
           
           
           
            if (se.SubEventType == "Forward Auction" || se.SubEventType == "Timed Auction" || se.SubEventType == "Multicurrency Auction")
            {
                var dta = bids.FindAll(c => c.SubEventID == se.ID).GroupBy(c => c.UserId).Select(c => new { users = c.Key, amount = c.Max(a => Convert.ToDouble(a.Amount)) }).ToList();
                dta = dta.OrderByDescending(c => Convert.ToDouble(c.amount)).ToList();
                if (dta.Count > 0)
                {
                    rank.WinningBid = dta[0].amount.ToString();
                    reg = registers.Find(c => c.UserID == dta[0].users);
                    rank.Rank1 = reg.OrganisationName + " (" + dta[0].amount + ")";
                }
                if (dta.Count > 1)
                {
                    reg = registers.Find(c => c.UserID == dta[1].users);
                    rank.Rank2 = reg.OrganisationName + " (" + dta[1].amount + ")";
                }
                if (dta.Count > 2)
                {
                    reg = registers.Find(c => c.UserID == dta[2].users);
                    rank.Rank3 = reg.OrganisationName + " (" + dta[2].amount + ")";
                }
                if (dta.Count > 3)
                {
                    reg = registers.Find(c => c.UserID == dta[3].users);
                    rank.Rank4 = reg.OrganisationName + " (" + dta[3].amount + ")";
                }
            }
            if (se.SubEventType == "Reverse Auction")
            {
                var dta = bids.FindAll(c => c.SubEventID == se.ID).GroupBy(c => c.UserId).Select(c => new { users = c.Key, amount = c.Min(a => Convert.ToDouble(a.Amount)) }).ToList();
                dta = dta.OrderBy(c => c.amount).ToList();
                if (dta.Count > 0)
                {
                    rank.WinningBid = dta[0].amount.ToString();
                    reg = registers.Find(c => c.UserID == dta[0].users);
                    rank.Rank1 = reg.OrganisationName + " (" + dta[0].amount + ")";
                }
                if (dta.Count > 1)
                {
                    reg = registers.Find(c => c.UserID == dta[1].users);
                    rank.Rank2 = reg.OrganisationName + " (" + dta[1].amount + ")";
                }
                if (dta.Count > 2)
                {
                    reg = registers.Find(c => c.UserID == dta[2].users);
                    rank.Rank3 = reg.OrganisationName + " (" + dta[2].amount + ")";
                }
                if (dta.Count > 3)
                {
                    reg = registers.Find(c => c.UserID == dta[3].users);
                    rank.Rank4 = reg.OrganisationName + " (" + dta[3].amount + ")";
                }
            }
            if (se.SubEventType == "Dutch Auction")
            {
                var dta = bids.FindAll(c => c.SubEventID == se.ID &&  c.Failed != 1).GroupBy(c => c.UserId).Select(c => new { users = c.Key, amount = c.Min(a => a.Amount) }).ToList();
                dta = dta.OrderBy(c => c.amount).ToList();
                if (dta.Count > 0)
                {
                    if (dta.Count > 1)
                    {
                        rank.WinningBid = dta[1].amount.ToString();
                        reg = registers.Find(c => c.UserID == dta[1].users);
                        rank.Rank1 = reg.OrganisationName + " (" + dta[1].amount + ")";
                        reg = registers.Find(c => c.UserID == dta[0].users);
                        rank.Rank2 = reg.OrganisationName + " (" + dta[0].amount + ")";
                    }
                    else
                    {
                        rank.WinningBid = dta[0].amount.ToString();
                        reg = registers.Find(c => c.UserID == dta[0].users);
                        rank.Rank1 = reg.OrganisationName + " (" + dta[0].amount + ")";

                    }
                    if (dta.Count > 2)
                    {
                        reg = registers.Find(c => c.UserID == dta[2].users);
                        rank.Rank3 = reg.OrganisationName + " (" + dta[2].amount + ")";
                    }
                    if (dta.Count > 3)
                    {
                        reg = registers.Find(c => c.UserID == dta[3].users);
                        rank.Rank4 = reg.OrganisationName + " (" + dta[3].amount + ")";
                    }
                }
            }
            if (se.SubEventType == "Forward Auction")
            {
                var reservedata = clsReservePrice.GetList.Find(c => c.n_SubEventID == se.ID);
                if (tblH1status.GetList.Any(x => x.SubEventID == se.ID & x.c_bidStatus))
                {
                    rank.status = "Approved By BHEL";
                }
                else if (tblH1status.GetList.Any(x => x.SubEventID == se.ID & !x.c_bidStatus))
                {
                    rank.status = "Rejected By BHEL";
                }
                else if (rank.WinningBid != "No Bid"&&reservedata != null && reservedata.reserve_price <= Convert.ToDouble(rank.WinningBid))
                {
                    rank.status = "Auto Sold";
                }
                else if (rank.WinningBid != "No Bid" && reservedata != null && (reservedata.reserve_price - (reservedata.reserve_price * reservedata.sta_price / 100)) <= Convert.ToDouble(rank.WinningBid))
                {

                    rank.status = "Within STA";


                }
                else
                {
                    rank.status = "Not Sold";
                }
            }
            ranking.Add(rank);
            
        }


        var data = from bid in bids group bid by new { bid.SubEventID, bid.UserName } into newBid select newBid;
        foreach (var dats in data)
            bidding.Add(dats.ToList().First());
        
        gvdocument.Columns[11].Visible = true;
        gvdocument.Columns[12].Visible = true;
        gvdocument.DataSource = ranking;
        printbtn.Visible = (ranking.Any()) ? true : false;
        //gvdocument.DataSource = bidding.OrderBy(c=>c.SubEventID).ToList();
        gvdocument.DataBind();
        gvdocument.Columns[11].Visible = false;
        gvdocument.Columns[12].Visible = false;
        Session["ranking"] = ranking;


    }

    public void BindSubevent()
    {
        try
        {
            List<clsSubEvent> _subevent = clsSubEvent.GetList.FindAll(c => c.EventID == Convert.ToInt64(ddlevent.SelectedItem.Value));
            clsSubEvent sub = new clsSubEvent();
            ddsubecent.DataSource = _subevent;
            ddsubecent.DataTextField = "SubEventName";
            ddsubecent.DataValueField = "ID";
            ddsubecent.DataBind();
            ddsubecent.Items.Insert(0, (new System.Web.UI.WebControls.ListItem("All Sub Event", "0")));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading sub events. Please try again later.");
        }
    }
    public string Status(string bidstatus)
    {
        return (bidstatus == "A") ? "Auto" : "Manual";
    }

    private string getStatus(decimal? eventID, decimal? subEventID, decimal? userID, List<clsTncAccept> tncs, List<clsBid> bidding, List<clsQuotation> quotation, string type, out string usersystem)
    {
        string status = "Not Joined";
        usersystem = "";
        long count = 0;
        string username = "";
        if (type == "Tenders")
        {
            quotation = quotation.FindAll(c => c.SubEventID.Value == subEventID.Value && c.UserId.Value == userID.Value);
            count = quotation.Count;
            if (count > 0)
                username = quotation.First().UserName;
        }
        else
        {
            bidding = bidding.FindAll(c => c.SubEventID.Value == subEventID.Value && c.UserId.Value == userID.Value);
            count = bidding.Count;
            if (count > 0)
                username = bidding[0].UserSystem;
        }
        if (count > 0)
        {
            status = "Bided";
            usersystem = username;
        }
        else
        {
            tncs = tncs.FindAll(c => c.EventID.Value == eventID.Value && c.UserID.Value == userID.Value);
            if (tncs.Count > 0)
            {
                status = "Joined but not bided";
                usersystem = tncs[0].UserSystem;
            }
        }
        return status;
    }

    protected void ddlevent_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            clsEvent even = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
            if (even != null && even.Start.CompareTo(DateTime.Now) < 0 && even.End.CompareTo(DateTime.Now) > 0)
            {
                ddlevent.SelectedIndex = 0;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not see Live event reports');", true);


            }
            else if (even != null && even.Is_Active != true)
            {
                ddlevent.SelectedIndex = 0;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not see report because this event approval is not approved ');", true);

            }
            else
            {

                BindSubevent();
                clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));

                if (evt.EventType == "Reverse Auction" || evt.EventType == "Dutch Auction")
                {
                    gvdocument.Columns[5].HeaderText = "Start Bid Price (Rs.)";
                    gvdocument.Columns[6].HeaderText = "Lowest Bid (" + evt.Currency + ")";
                    gvdocument.Columns[7].HeaderText = "L1 Party";
                    gvdocument.Columns[8].HeaderText = "L2 Party";
                    gvdocument.Columns[9].HeaderText = "L3 Party";
                    gvdocument.Columns[10].HeaderText = "L4 Party";
                }
                else
                {

                    gvdocument.Columns[5].HeaderText = "Start Bid Price (" + evt.Currency + ")";
                    gvdocument.Columns[6].HeaderText = "Highest Bid (" + evt.Currency + ")";
                    gvdocument.Columns[2].HeaderText = "Item";
                    gvdocument.Columns[3].HeaderText = "Quantity";
                    gvdocument.Columns[7].HeaderText = "H1 Party";
                    gvdocument.Columns[8].HeaderText = "H2 Party";
                    gvdocument.Columns[9].HeaderText = "H3 Party";
                    gvdocument.Columns[10].HeaderText = "H4 Party";
                }
                //Transportation Auction
                if (evt.AuctionSubType == "Transportation Auction")
                {
                    gvdocument.Columns[6].HeaderText = "Lowest Bid (Rs.)";
                    gvdocument.Columns[2].HeaderText = "Destination";
                    gvdocument.Columns[3].HeaderText = "Types of Truck";
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void btnexcel_Click(object sender, EventArgs e)
    {
        try
        {
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);

            // Grid settings
            gvdocument.AllowPaging = false;
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));
            gvdocument.Columns[12].Visible = false;
            gvdocument.Columns[11].Visible = false;

            // Apply inline styles to GridView (important for Excel)
            gvdocument.HeaderStyle.BackColor = System.Drawing.ColorTranslator.FromHtml("#012b02");
            gvdocument.HeaderStyle.ForeColor = System.Drawing.Color.White;
            gvdocument.HeaderStyle.Font.Bold = true;
            gvdocument.RowStyle.BackColor = System.Drawing.Color.White;
            gvdocument.RowStyle.ForeColor = System.Drawing.Color.Black;
            gvdocument.BorderStyle = BorderStyle.Solid;

            // Render Grid
            gvdocument.RenderControl(hw);

            // ❌ DO NOT replace quotes or remove lines (breaks HTML)
            // string gridHTML = sw.ToString().Replace("'", "'").Replace(System.Environment.NewLine, "");
            string gridHTML = sw.ToString();

            // ✅ Remove external CSS links from header (MAIN FIX)
            string header = ClientScripts.getHeaderExcel();
            header = System.Text.RegularExpressions.Regex.Replace(
                header,
                "<link.*?>",
                "",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
            );

            // Replace image path
            header = header.Replace("_imagepath", "https://globaleauction.com/resources/images/logo_small.png");

            // Title
            header += "<h1 style='text-align:center;font-family:serif;font-size:25px;color:black;'><u>Rank Wise Report</u></h1>";

            // Event details
            clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));

            string hdr = "<p style='text-align:left;font-family:serif;font-size:14px;color:black'>" +
                         "<b>Organization : </b><span style='color:blue'>" + evt.Onbehalf + "</span><br/>" +
                         "<b>Event Name : </b><span style='color:blue'>" + ddlevent.SelectedItem.Text + "</span><br/>" +
                         "<b>Event Type : </b><span style='color:blue'>" + evt.EventType + "</span><br/>" +
                         "<b>Bid Started At : </b><span style='color:blue'>" + evt.Start.ToString("dd-MMM-yyyy hh:mm:ss tt") + "</span><br/>" +
                         "<b>Bid Ended At : </b><span style='color:blue'>" + evt.End.ToString("dd-MMM-yyyy hh:mm:ss tt") + "</span>" +
                         "</p>";

            // Build final HTML (Excel-friendly)
            StringBuilder sb = new StringBuilder();

            sb.Append("<html xmlns:x='urn:schemas-microsoft-com:office:excel'>");
            sb.Append("<head>");
            sb.Append("<meta http-equiv='Content-Type' content='text/html; charset=utf-8'/>");

            // ✅ Excel-safe styles
            sb.Append("<style>");
            sb.Append("table {border-collapse:collapse; width:100%;}");
            sb.Append("th {background-color:#012b02; color:white; border:1px solid black; padding:5px;}");
            sb.Append("td {border:1px solid black; padding:5px;}");
            sb.Append("</style>");

            sb.Append("</head><body>");

            sb.Append(header);
            sb.Append(hdr);

            // ✅ Ensure table styling applies
            gridHTML = gridHTML.Replace("<table", "<table border='1' style='border-collapse:collapse;width:100%;'");

            sb.Append(gridHTML);

            // Footer (also clean it)
            string footer = ClientScripts.getFooter();
            footer = System.Text.RegularExpressions.Regex.Replace(
                footer,
                "<link.*?>",
                "",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
            );

            sb.Append(footer);

            sb.Append("</body></html>");

            // Response
            Response.Clear();
            Response.Buffer = true;
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";

            Response.AddHeader("content-disposition",
    "attachment; filename=" +
    "Bidlog_" +
    System.Text.RegularExpressions.Regex.Replace(ddlevent.SelectedItem.Text, @"[^\w]", "_").Substring(0, Math.Min(30, System.Text.RegularExpressions.Regex.Replace(ddlevent.SelectedItem.Text, @"[^\w]", "_").Length)) +
    "_" +
    System.Text.RegularExpressions.Regex.Replace(ddsubecent.SelectedItem.Text, @"[^\w]", "_").Substring(0, Math.Min(20, System.Text.RegularExpressions.Regex.Replace(ddsubecent.SelectedItem.Text, @"[^\w]", "_").Length)) +
    ".xls");

            // Optional (reduces warning in some cases)
            Response.AddHeader("X-Content-Type-Options", "nosniff");

            // ✅ Correct write
            Response.Write(sb.ToString());
            Response.Flush();
            Response.End();
            //StringWriter sw = new StringWriter();
            //HtmlTextWriter hw = new HtmlTextWriter(sw);
            //gvdocument.AllowPaging = false;
            //Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));
            //gvdocument.Columns[12].Visible = false;
            //gvdocument.Columns[11].Visible = false;

            //gvdocument.RenderControl(hw);
            //string gridHTML = sw.ToString().Replace("'", "'").Replace(System.Environment.NewLine, "");
            //string header = ClientScripts.getHeaderExcel().Replace("_imagepath", "https://globaleauction.com/resources/images/logo_small.png") + "<br />";
            //header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>Rank Wise Report</u></span></h1>";
            //StringBuilder sb = new StringBuilder();
            //sb.Append(header + "<br/>");
            //sb.Append("<style>table {width:750px;} th,td{padding:3px;} th{color:white; border: 1px solid white; background-color:#012b02;;}</style>");
            //clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
            //string hdr = "<p style='text-align:left;font-family:serif;font-size: 20px;color:black'> " +
            //                    "<b>Organization&nbsp;&nbsp; : </b><span style='color:blue'>" + evt.Onbehalf + "</span>" +
            //                    "<br/><b>Event Name&nbsp;&nbsp;&nbsp; : </b><span style='color:blue'>" + ddlevent.SelectedItem.Text + "</span>" +
            //                    "<br/><b>Event Type &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;: </b><span style='color:blue'>" + evt.EventType + "</span>" +
            //                    "<br/><b>Bid Started At : </b><span style='color:blue'>" + evt.Start.ToString("dd-MMM-yyyy hh:mm:ss tt") + "</span>" +
            //                    "<br/><b>Bid Ended At&nbsp;&nbsp; : </b><span style='color:blue'>" + evt.End.ToString("dd-MMM-yyyy hh:mm:ss tt") + "</span>" +
            //                "</p>";
            //sb.Append(hdr);
            //sb.Append(gridHTML);
            ////string sg = clsSignature.DefaultSign;
            //sb.Append(ClientScripts.getFooter());
            //Response.ClearContent();
            //Response.Buffer = true;
            //Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Bidlog_" + ddlevent.SelectedItem.Text + "_" + ddsubecent.SelectedItem.Text + ".xls"));
            //Response.ContentType = "application/ms-excel";
            //Response.Write(sb);
            //HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while exporting excel file. Please try again later.");
        }

    }
    //protected void btnexcel_Click(object sender, EventArgs e)
    //{
    //    Response.ClearContent();
    //    Response.Buffer = true;
    //    Response.AddHeader("content-disposition",string.Format("attachment; filename={0}","Bidlog.xls"));
    //    Response.ContentType = "application/ms-excel";
    //    StringWriter sw = new StringWriter();


    //    HtmlTextWriter htw = new HtmlTextWriter(sw);
    //    gvdocument.AllowPaging = false;
    //    gvdocument.DataBind();
    //    gvdocument.RenderControl(htw);
    //    string gridHTML = "<h3 style='text-align:center;'>Bidlogs Details</h3>" + sw.ToString().Replace("'", "'").Replace(System.Environment.NewLine, "");
    //    sw.Write(gridHTML);
    //    Response.Write(sw.ToString());
    //    HttpContext.Current.ApplicationInstance.CompleteRequest();
    //    gvdocument.AllowPaging = true;
    //}
    protected void btnpdf_Click(object sender, EventArgs e)
    {
        try
        {
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            gvdocument.AllowPaging = false;
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));
            gvdocument.Columns[12].Visible = false;
            gvdocument.Columns[11].Visible = false;
            gvdocument.RenderControl(hw);
            string gridHTML = sw.ToString().Replace("'", "'").Replace(System.Environment.NewLine, "");
            string header = ClientScripts.getHeader().Replace("_imagepath", Server.MapPath("resources/images/logo.png")) + "<br />";
            header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>Rank Wise Report</u></span></h1>";
            StringBuilder sb = new StringBuilder();
            sb.Append(header + "<br/>");
            sb.Append("<style>table {width:750px;} th,td{padding:3px;} th{color:white; border: 1px solid white; background-color:#012b02;;}</style>");
            clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
            string hdr = "<p style='text-align:left;font-family:serif;font-size: 20px;color:black'> " +
                                "<b>Organization&nbsp;&nbsp; : </b><span style='color:blue'>" + evt.Onbehalf + "</span>" +
                                "<br/><b>Event Name&nbsp;&nbsp;&nbsp; : </b><span style='color:blue'>" + ddlevent.SelectedItem.Text + "</span>" +
                                "<br/><b>Event Type &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;: </b><span style='color:blue'>" + evt.EventType + "</span>" +
                                "<br/><b>Bid Started At : </b><span style='color:blue'>" + evt.Start.ToString("dd-MMM-yyyy hh:mm:ss tt") + "</span>" +
                                "<br/><b>Bid Ended At&nbsp;&nbsp; : </b><span style='color:blue'>" + evt.End.ToString("dd-MMM-yyyy hh:mm:ss tt") + "</span>" +
                            "</p>";
            sb.Append(hdr);
            sb.Append(gridHTML);
            //string sg = clsSignature.DefaultSign;
            sb.Append(ClientScripts.getFooter());
            Response.ClearContent();
            Response.ContentType = "application.pdf";
            Response.AddHeader("content-disposition", "attachment;filename=RankAnalysis_" + ddlevent.SelectedItem.Text + "_" + ddsubecent.SelectedItem.Text + ".pdf");
            //Response.Cache.SetCacheability(HttpCacheability.NoCache);

            StringReader sr = new StringReader(sb.ToString());
            iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 10f, 10f, 20f, 0f);
            pdfDoc.SetPageSize(iTextSharp.text.PageSize.A4.Rotate());
            //if (chkLandscape.Checked) pdfDoc.SetPageSize(iTextSharp.text.PageSize.A4.Rotate());
            iTextSharp.text.pdf.PdfWriter writer = iTextSharp.text.pdf.PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
            pdfDoc.Open();
            //htmlparser.Parse(sr);
            iTextSharp.tool.xml.XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);
            pdfDoc.Close();
            Response.Write(pdfDoc);
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while exporting pdf file. Please try again later.");
        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        /*Verifies that the control is rendered */
    }
    protected void gvdocument_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvdocument.PageIndex = e.NewPageIndex;
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    string subeventName = "";
    int k = 0;
    List<clsEvent> events;
    class ranks
    {
        public string SubEventNo { get; set; }
        public string SubEventName { get; set; }
        public string Quantity { get; set; }
        public string unit { get; set; }
        public string StartPrice { get; set; }
        public string WinningBid { get; set; }
        public string Rank1 { get; set; }
        public string Rank2 { get; set; }
        public string Rank3 { get; set; }
        public string Rank4 { get; set; }
        public long UserID { get; set; }
        public decimal EventID { get; set; }
        public int totalbidders { get; set; }
        public int totalbids { get; set; }
        public int loginusers { get; set; }
        public int activebidders { get; set; }
        public string status { get; set; }
    }
    protected void gvdocument_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));

                if (evt.EventType == "Reverse Auction" || evt.EventType == "Dutch Auction")
                {
                    gvdocument.Columns[5].HeaderText = "Start Bid Price (Rs.)";
                    gvdocument.Columns[6].HeaderText = "Lowest Bid (" + evt.Currency + ")";
                    gvdocument.Columns[7].HeaderText = "L1 Party";
                    gvdocument.Columns[8].HeaderText = "L2 Party";
                    gvdocument.Columns[9].HeaderText = "L3 Party";
                    gvdocument.Columns[10].HeaderText = "L4 Party";
                }
                else
                {

                    gvdocument.Columns[5].HeaderText = "Start Bid Price (" + evt.Currency + ")";
                    gvdocument.Columns[6].HeaderText = "Highest Bid (" + evt.Currency + ")";
                    gvdocument.Columns[2].HeaderText = "Item";
                    gvdocument.Columns[3].HeaderText = "Quantity";
                    gvdocument.Columns[7].HeaderText = "H1 Party";
                    gvdocument.Columns[8].HeaderText = "H2 Party";
                    gvdocument.Columns[9].HeaderText = "H3 Party";
                    gvdocument.Columns[10].HeaderText = "H4 Party";
                }
                //Transportation Auction
                if (evt.AuctionSubType == "Transportation Auction")
                {
                    gvdocument.Columns[6].HeaderText = "Lowest Bid (Rs.)";
                    gvdocument.Columns[2].HeaderText = "Destination";
                    gvdocument.Columns[3].HeaderText = "Types of Truck";
                }
                if (evt.EventType == "Forward Auction")
                {
                    gvdocument.Columns[17].Visible = true;
                }
                else 
                    {
                        gvdocument.Columns[17].Visible = false;
                    }
                
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }







}
