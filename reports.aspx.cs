using ClosedXML.Excel;
using Microsoft.Win32;
using NLog;
using OfficeOpenXml;
using System;
using System.Activities.Statements;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IdentityModel.Protocols.WSTrust;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class reports : System.Web.UI.Page
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    static List<clsEvent> EventDatas;
    static List<clsRegister> registers;
    private static string type;
    private bool _isExcelExport = false;
    protected void Page_PreInit(object sender, EventArgs e)
    {
        try
        {
            ViewStateUserKey = Session.SessionID;
             type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
            if (string.IsNullOrEmpty(type))
            {
                var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
                type = rg.UserType;
            }
            if (type.ToLower() == "invigilator")
                MasterPageFile = AppDetails.getMasterPage(type);
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while initializing the page. Please try again later.");
        }

    }
    protected override void Render(HtmlTextWriter writer)
    {
        if (_isExcelExport)
            return;

        base.Render(writer);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["CSRFToken"] == null)
            {
                Session["CSRFToken"] = Guid.NewGuid().ToString();
            }
            if (!IsPostBack)
            {
                ViewState["CSRFToken"] = Session["CSRFToken"].ToString();
                Bindevent();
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
    public void Bindevent()
    {
        try
        {

            EventDatas = clsEvent.GetList;
            EventDatas = EventDatas.FindAll(c => c.EventType != "Tenders" && c.End < SystemDetails.IndiaNow).OrderByDescending(c => c.ID).ToList();
            

            ddlevent.DataSource = EventDatas.ToList();
            ddlevent.DataTextField = "EventName";
            ddlevent.DataValueField = "ID";
            ddlevent.DataBind();
            ddlevent.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading events. Please try again later.");
        }
    }

    protected void btnfind_Click(object sender, EventArgs e)
    {
        Bindgrid(Convert.ToInt64(ddlevent.SelectedValue));
        
    }

   
    public void Bindgrid(long EventID)
    {
        try
        {
            List<clsTncAccept> tncs = clsTncAccept.GetList;
            tncs = tncs.FindAll(c => c.EventID == EventID);
            List<clsBid> bidding = new List<clsBid>();
            bidding = bidding.FindAll(c => c.EventID == EventID);
            string ipaddress = "";
            if (EventDatas == null)
            {
                EventDatas = clsEvent.GetList;
            }
            clsEvent evt = EventDatas.Find(c => c.ID == EventID);
            lblend.Text = evt.End.ToString();
            lblstart.Text = evt.Start.ToString();
            lbleventid.Text = evt.EventNo.ToString();
            lblname.Text = evt.EventName.ToString();
            lbltype.Text = evt.EventType.ToString();
            lblonbehalf.Text = evt.Onbehalf.ToString()+", "+evt.Address.ToString();

            List<clsBid> bids = clsBid.GetBidsbyId(Convert.ToInt64(EventID));

            if (evt.EventType == "Reverse Auction")
                bids = bids.OrderBy(c => Convert.ToDouble(c.Amount)).ToList();
            else
                bids = bids.OrderByDescending(c => Convert.ToDouble(c.Amount)).ToList();
            List<H1rank> h1Ranks = new List<H1rank>();
            ranks rank = new ranks();
            clsRegister reg = new clsRegister();
            List<ranks> ranking = new List<ranks>();
            registers = clsRegister.GetList;
            List<clsSubEvent> sevts = clsSubEvent.GetList.FindAll(c => c.EventID == EventID);// && !bids.Select(ab => ab.SubEventID).Contains(c.ID));
            var ttlbids = clsEvent.GetList.Select(c => c.ID == EventID).Count();
            string type = (evt.EventType == "Tenders" ? "Tenders" : "Auctions");
            List<clsQuotation> quotations = clsQuotation.GetList.FindAll(c => c.EventID == evt.ID);

            var ttlbidders = clsEvent.GetList.Select(c => c.ID == EventID).Count();
            List<clsBid> bieds = clsBid.GetBidsbyId(Convert.ToInt64(EventID));
            List<clsEventPermission> bidsttl = clsEventPermission.GetPermissionbyId(Convert.ToInt64(EventID));
            List<clsSubEvent> subs = clsSubEvent.GetList;
            List<clsSDDetail> sddata = clsSDDetail.GetList;
            List<clsQuotation> quotes = clsQuotation.GetList.FindAll(c => c.EventID == EventID);
            List<clsEventTaxesAndEmd> taxes = clsEventTaxesAndEmd.GetList.FindAll(c => c.EventId == EventID);
            List<clsSDDetail> sddetail = clsSDDetail.GetList.FindAll(c => c.EventID == EventID);
            if (evt.EventType == "Forward Auction")
            {
                bieds = bieds.FindAll(c => c.Failed != 1).OrderByDescending(x => Convert.ToDouble(x.Amount)).ToList();
            }
            else
            {
                bieds = bieds.FindAll(c => c.Failed != 1).OrderBy(x => Convert.ToDouble(x.Amount)).ToList();
            }
            GridView1.DataSource = bieds.GroupBy(c => c.SubEventNo).OrderBy(g => g.Key)
        .SelectMany(g => g)
        .ToList();
            GridView1.DataBind();
            var dd= bieds
    .GroupBy(c => new { c.SubEventNo, c.UserId })
    .Select(g => g.OrderByDescending(c => c.BidDate).FirstOrDefault())
    .OrderBy(c => c.SubEventNo)
    .ToList();
            GridView5.DataSource = dd;
            GridView5.DataBind();
            var H1status = tblH1status.GetList;
            foreach (clsSubEvent se in sevts)
            {
                List<clsEvent> activebidder;
                rank = new ranks();
                H1rank h1rank = new H1rank();
                var ttbidd = bids.FindAll(c => c.SubEventID == se.ID && c.Failed != 1);
                rank.totalbids = ttbidd.Distinct().Where(x => Convert.ToDouble(x.Amount) != se.StartValue).Count();

                if (evt.EventType == "Tenders")
                {
                    quotes = quotes.FindAll(c => c.SubEventID == se.ID);
                    var activebidr = from b in quotes
                                     join u in registers on b.UserId.Value equals u.UserID.Value
                                     select new { Email = u.EmailId };
                    rank.totalbidders = activebidr.Distinct().Count();
                }
                else
                {
                    var beieds = bieds.FindAll(c => c.SubEventID == se.ID);
                    var activebidr = from b in beieds
                                     join u in registers on b.UserId.Value equals u.UserID.Value
                                     select new { Email = u.EmailId };
                    rank.totalbidders = activebidr.Distinct().Count();

                }
                var biedsttl = bidsttl.FindAll(c => c.SubEventID == se.ID);

                var dfss = from b in biedsttl
                           join u in registers on b.UserID.Value equals u.UserID.Value
                           select new { Email = u.EmailId, SubEventID = b.SubEventID, Status = getStatus(b.EventID, b.SubEventID, b.UserID, tncs, bidding, quotations, type, out ipaddress) };
                var pp = dfss.Where(n => n.Status == "Bided" || n.Status == "Joined but not bided" && n.SubEventID == se.ID);
                rank.loginusers = pp.Count();
                rank.activebidders = dfss.Distinct().Count();

                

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
                h1rank.SubEventNo = se.SubEventNo;
                h1rank.EventId = se.EventID.Value;
                h1rank.Quantity = se.Quantity;// + " " + se.Unit;
                h1rank.StartPrice = se.StartValuestr;
                h1rank.SubEventName = se.SubEventName;
                h1rank.SubEventId = se.ID;
                h1rank.unit = se.Unit;
                h1rank.WinningBid = "No Bid";
                h1rank.OrgName = "N/A";
                h1rank.UserName = "N/A";
                h1rank.MobileNo = "N/A";
                h1rank.sdstatus = "N";
                h1rank.SaleOrder = "N/A";
                h1rank.OrderDate = "N/A";
                
                


                if (se.SubEventType == "Forward Auction" || se.SubEventType == "Timed Auction" || se.SubEventType == "Multicurrency Auction")
                {
                    var dta = bids.FindAll(c => c.SubEventID == se.ID).GroupBy(c => c.UserId).Select(c => new { users = c.Key, IPAddress = c.Select(a => a.UserSystem).FirstOrDefault(), amount = c.Max(a => Convert.ToDouble(a.Amount)) }).ToList();
                    dta = dta.OrderByDescending(c => Convert.ToDouble(c.amount)).ToList();
                    if (dta.Count > 0)
                    {
                        h1rank.WinningBid = rank.WinningBid = dta[0].amount.ToString();
                        reg = registers.Find(c => c.UserID == dta[0].users);
                        rank.Rank1 = reg.OrganisationName + " (" + dta[0].amount + ")";
                        rank.BidderName=h1rank.OrgName = reg.OrganisationName;
                       rank.BidderMail= h1rank.UserName = reg.EmailId;
                        h1rank.MobileNo = reg.CellNumber;
                        h1rank.UserSystem = dta[0].IPAddress;
                        rank.FinalAmount= dta[0].amount*Convert.ToDouble(se.Quantity);
                        rank.TClosingPrice = "QTY:-" + se.Quantity + " " + se.Unit + " Price:-" + rank.WinningBid;
                        if (sddata.Any(x=>x.EventID==se.EventID&&x.SubEventID==se.ID&&x.UserID==reg.UserID))
                        {
                            h1rank.sdstatus = "Y";
                        }
                        if (H1status.Any(x => x.EventID == se.EventID && x.SubEventID == se.ID && x.Orderpath != null))
                        {
                            var h1 = H1status.Find(x =>x.EventID == se.EventID && x.SubEventID == se.ID &&!string.IsNullOrEmpty(x.Orderpath));
                            if (h1 != null)
                            {
                                h1rank.SaleOrder = h1.OrderNo;
                                h1rank.OrderDate = h1.OrderDate.ToString();
                            }
                        }
                        if (taxes != null)
                        {
                            var taxdata = taxes.Find(c => c.SubEventId == se.ID);
                            if (taxdata != null)
                            {
                                rank.CGST = taxdata.CGST;
                                rank.GST = taxdata.GST;
                                rank.CGSTAmount = (rank.FinalAmount*taxdata.CGST)/100;
                                rank.GSTAmount = (rank.FinalAmount*taxdata.GST)/100;
                                rank.HoldEMD = Convert.ToDouble(taxdata.EmdAmount);
                               
                            }
                        }
                        rank.TAmountWithT = rank.FinalAmount + rank.CGSTAmount + rank.GSTAmount;
                        rank.BalanceAmount = rank.TAmountWithT - rank.HoldEMD;
                        var sdpaymentdata = sddetail.Find(c => c.SubEventID == se.ID &&c.UserID==reg.UserID);
                        rank.Paymentstatus = sdpaymentdata==null||sdpaymentdata.status == 0 ? "Pending" : sdpaymentdata.status == 1 ? "Accepted" : "Rejected";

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
                    var dta = bids.FindAll(c => c.SubEventID == se.ID).GroupBy(c => c.UserId).Select(c => new { users = c.Key, IPAddress = c.Select(a => a.UserSystem).FirstOrDefault(), amount = c.Min(a => Convert.ToDouble(a.Amount)) }).ToList();
                    dta = dta.OrderBy(c => c.amount).ToList();
                    if (dta.Count > 0)
                    {
                        h1rank.WinningBid = rank.WinningBid = dta[0].amount.ToString();
                        reg = registers.Find(c => c.UserID == dta[0].users);
                        rank.Rank1 = reg.OrganisationName + " (" + dta[0].amount + ")";
                        rank.BidderName = h1rank.OrgName = reg.OrganisationName;
                        rank.BidderMail = h1rank.UserName = reg.EmailId;
                        h1rank.MobileNo = reg.CellNumber;
                        h1rank.UserSystem = dta[0].IPAddress;
                        rank.FinalAmount = dta[0].amount * Convert.ToDouble(se.Quantity);
                        rank.TClosingPrice = "QTY:-" + se.Quantity + " " + se.Unit + " Price:-" + rank.WinningBid;
                        if (sddata.Any(x => x.EventID == se.EventID && x.SubEventID == se.ID && x.UserID == reg.UserID))
                        {
                            h1rank.sdstatus = "Y";
                        }
                        if (H1status.Any(x => x.EventID == se.EventID && x.SubEventID == se.ID && x.Orderpath != null))
                        {
                            var h1 = H1status.Find(x => x.EventID == se.EventID && x.SubEventID == se.ID && x.Orderpath != null);
                            if(h1!=null)
                            {
                                h1rank.SaleOrder = h1.Orderpath.Replace("_", "/").Split('.').FirstOrDefault();
                                h1rank.OrderDate = h1.OrderDate.ToString();
                            }
                        }
                        if (taxes != null)
                        {
                            var taxdata = taxes.Find(c => c.SubEventId == se.ID);
                            if (taxdata != null)
                            {
                                rank.CGST = taxdata.CGST;
                                rank.GST = taxdata.GST;
                                rank.CGSTAmount = (rank.FinalAmount * taxdata.CGST) / 100;
                                rank.GSTAmount = (rank.FinalAmount * taxdata.GST) / 100;
                                rank.HoldEMD = Convert.ToDouble(taxdata.EmdAmount);

                            }
                        }
                        rank.TAmountWithT = rank.FinalAmount + rank.CGSTAmount + rank.GSTAmount;
                        rank.BalanceAmount = rank.TAmountWithT - rank.HoldEMD;
                        var sdpaymentdata = sddetail.Find(c => c.SubEventID == se.ID && c.UserID == reg.UserID);
                        rank.Paymentstatus = sdpaymentdata == null || sdpaymentdata.status == 0 ? "Pending" : sdpaymentdata.status == 1 ? "Accepted" : "Rejected";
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
                    var dta = bids.FindAll(c => c.SubEventID == se.ID && c.Failed != 1).GroupBy(c => c.UserId).Select(c => new { users = c.Key, amount = c.Min(a => a.Amount) }).ToList();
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
                    rank.ReservePrice = reservedata != null ? reservedata.reserve_price : 0;
                    rank.STAPrice = reservedata != null ? reservedata.sta_price : 0;
                     if (rank.WinningBid != "No Bid" && reservedata != null && reservedata.reserve_price <= Convert.ToDouble(rank.WinningBid))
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
                    h1rank.BidStatus = rank.status;
                    h1rank.status = H1status
        .Where(x => x.SubEventID == se.ID)
        .Select(x => (bool?)x.c_bidStatus)
        .FirstOrDefault();
                }
                ranking.Add(rank);
                h1Ranks.Add(h1rank);
            }


            var data = from bid in bids group bid by new { bid.SubEventID, bid.UserName } into newBid select newBid;
            foreach (var dats in data)
                bidding.Add(dats.ToList().First());

            gvdocument.Columns[11].Visible = true;
            gvdocument.Columns[12].Visible = true;
            gvdocument.DataSource = ranking;
            lblcount.Text = ranking.Count().ToString();
            gvdocument.DataBind();
            GridView4.DataSource = ranking;
            GridView4.DataBind();
            eventdetail.Visible = true;
            gvdocument.Columns[11].Visible = false;
            gvdocument.Columns[12].Visible = false;
            var data2 = from b in bidsttl
                        join s in subs on b.SubEventID equals s.ID
                        join u in registers on b.UserID.Value equals u.UserID.Value
                        select new { u.State, u.Address, u.GSTNo, Participant = u.Name, Email = u.EmailId, Organization = u.OrgName, Phone = u.CellNumber };

            GridView3.Columns[1].Visible = true;
            GridView3.DataSource = data2.Distinct().OrderBy(c => c.Participant).ToList();
            GridView3.DataBind();
           

            GridView2.DataSource = h1Ranks;
            GridView2.DataBind();
            Button2.Visible = true;
        }
        catch(Exception ex)
        {
            logger.Error("BindGrid Error:" + ex.ToString());
            
        }

    }
    protected void gvdocument_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                clsEvent evt = EventDatas.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));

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
    public string Status(string bidstatus)
    {
        return (bidstatus == "A") ? "AutoBid" : "Manual Bid";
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
        public string BidderMail { get; set; }
        public string BidderName { get; set; }
        public double BalanceAmount { get; set; }
        public double TAmountWithT { get; set; }
        public int CGST { get; set; }
        public int GST { get; set; }
        public double CGSTAmount { get; set; }
        public double GSTAmount { get; set; }
        public double HoldEMD { get; set; }
        public double ReservePrice { get; set; }
        public double STAPrice { get; set; }
        public string TClosingPrice { get; set; }
        public double FinalAmount { get; set; }
        public string Paymentstatus { get; set; }
    }
    class H1rank
    {
        public string SubEventNo { get; set; }
        public decimal EventId { get; set; }
        public decimal SubEventId { get; set; }
        public string SubEventName { get; set; }
        public string Quantity { get; set; }
        public string unit { get; set; }
        public string StartPrice { get; set; }
        public string WinningBid { get; set; }
        public string OrgName { get; set; }
        public string MobileNo { get; set; }
        public string UserName { get; set; }
        public string UserSystem { get; set; }
        public string BidStatus { get; set; }
        public bool? status { get; set; }
        public string sdstatus { get; set; }
        public string SaleOrder { get; set; }
        public string OrderDate { get; set; }

    }


    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (ddlevent.SelectedItem.Value != "0")
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
                    GridView1.Columns[2].HeaderText = "Items";
                    if (evt.AuctionSubType == "Transportation Auction")
                        GridView1.Columns[2].HeaderText = "Destination";
                }
                if (e.Row.RowIndex == -1)
                    return;
                //e.Row.Cells[1].Text = (e.Row.RowIndex + 1).ToString();
                e.Row.Cells[9].Text = Status(e.Row.Cells[9].Text);
                if(registers == null)
                    registers =clsRegister.GetList;
                if (EventDatas == null)
                    EventDatas = clsEvent.GetList;
                clsRegister reg = registers.Find(a => a.UserID == Convert.ToInt64(e.Row.Cells[10].Text));
                if (reg != null)
                {
                    e.Row.Cells[5].Text = reg.OrgName;
                    e.Row.Cells[6].Text = reg.EmailId;
                    e.Row.Cells[3].Text = "Rs." + e.Row.Cells[3].Text;
                }
                string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
                if (string.IsNullOrEmpty(type))
                {
                    var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
                    type = rg.UserType;
                }
                if (type.ToLower() == "invigilator")
                {
                    clsEvent evt = EventDatas.Find(c => c.ID == Convert.ToInt64(e.Row.Cells[11].Text));
                    if (evt.Encrypted == 1)
                    {
                        e.Row.Cells[5].Text = ((e.Row.RowIndex % 2 == 0) ? clsCrypto.Encrypt(GenralFunction.reverseString(e.Row.Cells[5].Text)) : clsCrypto.Encrypt(e.Row.Cells[5].Text)).Substring(0, 6);
                        e.Row.Cells[6].Text = ((e.Row.RowIndex % 2 == 0) ? clsCrypto.Encrypt(GenralFunction.reverseString(e.Row.Cells[6].Text)) : clsCrypto.Encrypt(e.Row.Cells[6].Text)).Substring(0, 6);
                    }
                    else
                    {
                        if (evt.End > DateTime.UtcNow.AddMinutes(330))
                        {
                            e.Row.Cells[5].Text = ((e.Row.RowIndex % 2 == 0) ? clsCrypto.Encrypt(GenralFunction.reverseString(e.Row.Cells[5].Text)) : clsCrypto.Encrypt(e.Row.Cells[5].Text)).Substring(0, 6);
                            e.Row.Cells[6].Text = ((e.Row.RowIndex % 2 == 0) ? clsCrypto.Encrypt(GenralFunction.reverseString(e.Row.Cells[6].Text)) : clsCrypto.Encrypt(e.Row.Cells[6].Text)).Substring(0, 6);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }




    protected void GridView2_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            
            if (e.Row.RowType == DataControlRowType.Header)
            {
                clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
                GridView2.Columns[2].HeaderText = "Item";
                GridView2.Columns[3].HeaderText = "Quantity";
                GridView2.Columns[6].HeaderText = "Highest Bid (Rs.)";
                if (evt.EventType == "Reverse Auction" || evt.EventType == "Dutch Auction")
                {
                    GridView2.Columns[6].HeaderText = "Lowest Bid (Rs.)";
                    GridView2.Columns[11].Visible = false;
                }
                if (evt.EventType == "Forward Auction")
                {
                    GridView2.Columns[6].HeaderText = "Highest Bid (Rs.)";
                    GridView2.Columns[11].Visible = true;
                }
                if (evt.AuctionSubType == "Transportation Auction")
                {
                    GridView2.Columns[2].HeaderText = "Destination";
                    GridView2.Columns[3].HeaderText = "Types of Truck";
                }
                if (type.ToLower() != "invigilator" || evt.EventType != "Forward Auction")
                {
                    gvdocument.Columns[12].Visible = false;
                }
            }
            if (e.Row.RowIndex == -1)
                return;
            e.Row.Cells[0].Text = (e.Row.RowIndex + 1).ToString();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }

    protected void GridView2_RowCommand(object sender, GridViewCommandEventArgs e)
    {
       
        try
        {
            
            if (e.CommandName == "Send" || e.CommandName == "Reject")
            {
                bool status = e.CommandName == "Reject" ? false : true;
                string subEventId = e.CommandArgument.ToString();
                var data = tblH1status.GetList.Find(x => x.SubEventID == Convert.ToInt32(subEventId));
                if (data == null)
                {
                    tblH1status dd = new tblH1status();
                    dd.c_bidStatus = status;
                    dd.SubEventID = Convert.ToInt32(subEventId);
                    dd.EventID = Convert.ToInt32(ddlevent.SelectedItem.Value);

                    dd.insert_Data();

                }

                ClientScripts.Alert("Updated Successfully.");
                Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding the grid. Please try again later.");
        }
    
}

    protected void GridView3_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                clsEvent et = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
                if (et != null)
                {
                    GridView3.Columns[2].HeaderText = "Items";
                    if (et.AuctionSubType == "Transportation Auction")
                        GridView3.Columns[2].HeaderText = "Destination";
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }


    protected void btnExportExcel_Click(object sender, EventArgs e)
    {
        bool oldPaging = gvdocument.AllowPaging;
        int oldPageIndex = gvdocument.PageIndex;

        try
        {
            if (ddlevent.SelectedValue == "0")
            {
                ClientScripts.Alert("Please select an auction first.");
                return;
            }

            long eventId = Convert.ToInt64(ddlevent.SelectedValue);

            var data = clsEvent.GetList.Find(x => x.ID == eventId);

            if (data == null)
            {
                ClientScripts.Alert("Auction not found.");
                return;
            }

            // Load all rows for the selected event.
            gvdocument.AllowPaging = false;
            gvdocument.PageIndex = 0;
            Bindgrid(eventId);

           

            using (ExcelPackage package = new ExcelPackage())
            {
                AddGridViewWorksheet(
                    package, GridView4, "H1 Summary Report");

                AddGridViewWorksheet(
                    package, gvdocument, "Rank Report");

                AddGridViewWorksheet(
                    package, GridView1, "Bid Report");


                AddGridViewWorksheet(
                    package, GridView3, "Participant Report");

                AddGridViewWorksheet(
                    package,
                    GridView2,
                    "H1 Report",
                    Convert.ToString(data.EventNo),
                    Convert.ToString(data.EventName));
                AddGridViewWorksheet(
                    package, GridView5, "Participant Last Bid Report");

                byte[] fileBytes = package.GetAsByteArray();
                _isExcelExport = true;
                // Send only the XLSX response.
                Response.Clear();
                Response.ClearHeaders();
                Response.Buffer = true;
                Response.Charset = "";
                Response.ContentType =
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                Response.AddHeader(
                    "Content-Disposition",
                    "attachment; filename=AuctionReport.xlsx");

                Response.AddHeader(
                    "Content-Length",
                    fileBytes.Length.ToString(
                        CultureInfo.InvariantCulture));

                Response.AddHeader(
                    "X-Content-Type-Options", "nosniff");

                Response.BinaryWrite(fileBytes);
                Response.Flush();

                // Prevent the normal WebForms page from being appended
                // to the Excel download.
                HttpContext.Current.ApplicationInstance.CompleteRequest();
                return;
            }
        }
        catch (System.Threading.ThreadAbortException)
        {
            // Response.End(), if used elsewhere, can raise this exception.
            throw;
        }
        catch (Exception ex)
        {
            logger.Error(ex.ToString());

            ClientScripts.Alert(
                "Unable to export Excel report. Please try again.");
        }
        finally
        {
            gvdocument.AllowPaging = oldPaging;
            gvdocument.PageIndex = oldPageIndex;
        }
    }


    private void AddGridViewWorksheet(
        ExcelPackage package,
        GridView grid,
        string sheetName,
        string eventNo = "",
        string eventName = "")
    {
        ExcelWorksheet sheet =
            package.Workbook.Worksheets.Add(sheetName);

        var header = grid.HeaderRow;

        // Hidden columns: zero-based GridView indexes.
        var hiddenColumns = new Dictionary<string, int[]>
    {
        { "gvdocument", new[] { 0, 12, 11 } },
        { "GridView1",  new[] { 0, 4, 11, 9, 10 } },
         { "GridView5",  new[] { 0, 4, 11, 9, 10 } },
        { "GridView3",  new[] { 0 } },
        { "GridView2",  new[] { 0 } },
        { "GridView4",  new[] { 0, 23, 24 } }
    };

        int[] hiddenIndexes;

        if (!hiddenColumns.TryGetValue(grid.ID, out hiddenIndexes))
            hiddenIndexes = new int[0];

        bool isH1Report = grid.ID == "GridView2";

        int excelColumn = 2;

        // First column is always S.No.
        sheet.Cells[1, 1].Value = "S.No.";

        if (isH1Report)
        {
            sheet.Cells[1, 2].Value = "Event No.";
            sheet.Cells[1, 3].Value = "Event Name";
            excelColumn = 4;
        }

        // Export headers.
        if (header != null)
        {
            for (int c = 0; c < header.Cells.Count; c++)
            {
                if (hiddenIndexes.Contains(c))
                    continue;

                TableCell headerCell = header.Cells[c];

                if (IsExportHiddenCell(headerCell))
                    continue;

                string heading = HttpUtility.HtmlDecode(
                    GetGridCellText(headerCell)).Trim();

                if (grid.ID == "GridView3" && c == 2)
                    heading = "Organization";

                if (string.IsNullOrWhiteSpace(heading))
                    heading = "Column " + excelColumn;

                sheet.Cells[1, excelColumn].Value = heading;
                excelColumn++;
            }
        }

        int lastColumn = Math.Max(1, excelColumn - 1);
        int excelRow = 2;
        int serialNo = 1;

        // Export GridView data.
        foreach (GridViewRow row in grid.Rows)
        {
            if (row.RowType != DataControlRowType.DataRow)
                continue;

            sheet.Cells[excelRow, 1].Value = serialNo;

            excelColumn = isH1Report ? 4 : 2;

            if (isH1Report)
            {
                sheet.Cells[excelRow, 2].Value = eventNo;
                sheet.Cells[excelRow, 3].Value = eventName;
            }

            for (int c = 0; c < row.Cells.Count; c++)
            {
                if (hiddenIndexes.Contains(c))
                    continue;

                TableCell cell = row.Cells[c];

                if (IsExportHiddenCell(cell))
                    continue;

                string value = HttpUtility.HtmlDecode(
                    GetGridCellText(cell)).Trim();

                if (string.IsNullOrWhiteSpace(value) &&
                    cell.Controls.OfType<Button>().Any())
                {
                    value = "Pending";
                }

                sheet.Cells[excelRow, excelColumn].Value = value;
                excelColumn++;
            }

            lastColumn = Math.Max(lastColumn, excelColumn - 1);

            serialNo++;
            excelRow++;
        }

        int lastRow = Math.Max(1, excelRow - 1);

        // Header formatting.
        using (var headerRange = sheet.Cells[1, 1, 1, lastColumn])
        {
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Font.Color.SetColor(
                System.Drawing.Color.White);

            headerRange.Style.Fill.PatternType =
                OfficeOpenXml.Style.ExcelFillStyle.Solid;

            headerRange.Style.Fill.BackgroundColor.SetColor(
                System.Drawing.ColorTranslator.FromHtml("#003366"));

            headerRange.Style.HorizontalAlignment =
                OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

            headerRange.Style.VerticalAlignment =
                OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

            headerRange.Style.WrapText = false;
        }

        // Center-align report data.
        using (var reportRange = sheet.Cells[1, 1, lastRow, lastColumn])
        {
            reportRange.Style.VerticalAlignment =
                OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

            reportRange.Style.HorizontalAlignment =
                OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
        }

        // Show sorting/filter dropdowns when headers exist.
        if (header != null && lastColumn > 0)
            sheet.Cells[1, 1, lastRow, lastColumn].AutoFilter = true;

        // Freeze the first row and size columns.
        sheet.View.FreezePanes(2, 1);
        sheet.Cells[1, 1, lastRow, lastColumn].AutoFitColumns();

        // Empty report message.
        if (grid.Rows.Count == 0)
        {
            sheet.Cells[2, 1].Value = "No data available";
        }
    }




  
    private bool IsExportHiddenCell(TableCell cell)
    {
        string cssClass = (cell.CssClass ?? string.Empty).ToLowerInvariant();
        return cssClass.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                       .Contains("hide");
    }

    private string GetGridCellText(TableCell cell)
    {
        if (cell == null)
            return string.Empty;

        var parts = new List<string>();
        foreach (Control control in cell.Controls)
        {
            var label = control as Label;
            if (label != null && label.Visible)
            {
                if (!string.IsNullOrWhiteSpace(label.Text))
                    parts.Add(label.Text);
                continue;
            }

            var literal = control as LiteralControl;
            if (literal != null)
            {
                if (!string.IsNullOrWhiteSpace(literal.Text))
                    parts.Add(literal.Text);
                continue;
            }

            var linkButton = control as LinkButton;
            if (linkButton != null && linkButton.Visible)
            {
                if (!string.IsNullOrWhiteSpace(linkButton.Text))
                    parts.Add(linkButton.Text);
                continue;
            }

            // Ignore Button controls so Approve/Reject captions are not exported.
            if (control is Button)
                continue;

            if (control.HasControls())
            {
                var nested = control as WebControl;
                if (nested == null || nested.Visible)
                {
                    var nestedText = GetControlsText(control);
                    if (!string.IsNullOrWhiteSpace(nestedText))
                        parts.Add(nestedText);
                }
            }
        }

        string controlText = string.Join(" ", parts);
        if (!string.IsNullOrWhiteSpace(controlText))
            return controlText;

        return HttpUtility.HtmlDecode(cell.Text == "&nbsp;" ? string.Empty : cell.Text);
    }

    private string GetControlsText(Control parent)
    {
        var values = new List<string>();
        foreach (Control child in parent.Controls)
        {
            var label = child as Label;
            if (label != null && label.Visible && !string.IsNullOrWhiteSpace(label.Text))
            {
                values.Add(label.Text);
                continue;
            }

            var literal = child as LiteralControl;
            if (literal != null && !string.IsNullOrWhiteSpace(literal.Text))
            {
                values.Add(literal.Text);
                continue;
            }

            if (child is Button)
                continue;

            if (child.HasControls())
            {
                string nested = GetControlsText(child);
                if (!string.IsNullOrWhiteSpace(nested))
                    values.Add(nested);
            }
        }
        return string.Join(" ", values);
    }

}