using AjaxControlToolkit;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Win32;
using NLog;
using OfficeOpenXml;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CompletedAuction : System.Web.UI.Page
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    private bool _isExcelExport = false;
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {

                fill_CompleteData();
            }

        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }



    protected void fill_CompleteData()
    {
        int take = Convert.ToInt32(dpdmax.SelectedValue);
        List<clsEvent> MyEvents = clsEvent.GetList;
        List<clsEvent> Auctions = MyEvents.FindAll(c => c.EventType != "Tenders" && c.Start < SystemDetails.IndiaNow);
        Auctions = GetUserEvents(Auctions);
        List<tblH1status> tblh1status = tblH1status.GetList;
        if (!string.IsNullOrEmpty(txtitem.Value))
        {
            string searchText = txtitem.Value.Trim();

            var matchingEventIds = tblh1status
         .Where(h => !string.IsNullOrEmpty(h.OrderNo) &&
                     h.OrderNo.IndexOf(
                         searchText,
                         StringComparison.OrdinalIgnoreCase) >= 0)
         .Select(h => h.EventID)
         .ToList();

            Auctions = Auctions.FindAll(c =>
                (!string.IsNullOrEmpty(c.EventNo) &&
                 c.EventNo.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                ||
                (!string.IsNullOrEmpty(c.EventName) &&
                 c.EventName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                ||
                (!string.IsNullOrEmpty(c.Address) &&
                 c.Address.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                ||
                matchingEventIds.Contains(c.ID)
            )
            .OrderByDescending(c => c.Start)
            .ToList();
        }
        if (!string.IsNullOrEmpty(txtfrom.Value) && !string.IsNullOrEmpty(txtto.Value))
        {
            DateTime fromDate = Convert.ToDateTime(txtfrom.Value);
            DateTime toDate = Convert.ToDateTime(txtto.Value);

            Auctions = Auctions
                .FindAll(c => c.StartDate.HasValue &&
                              c.StartDate.Value >= fromDate &&
                              c.StartDate.Value <= toDate)
                .OrderByDescending(c => c.Start)
                .ToList();
        }

        List<clsEvent> AuctionCompleted = Auctions.OrderByDescending(c => c.Start).Take(take).ToList();
        

        GridView1.DataSource = AuctionCompleted;
        GridView1.DataBind();
    }
    protected static List<clsEvent> GetUserEvents(List<clsEvent> Events)
    {
        List<clsEvent> even = new List<clsEvent>();
        long user = Convert.ToInt64(AppDetails.GetActiveUser());
        var permitIDs = clsEventPermission.GetEventIdsForUser(user);
        even = Events.FindAll(d => permitIDs.Contains(d.ID));
        return even;
    }

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "SeeReport")
            {
                long EventID = Convert.ToInt64(e.CommandArgument);

                // Your existing report method
                List<clsEvent> events = clsEvent.GetList;
                eventid.Value = clsCrypto.Encrypt(EventID.ToString());
                clsEvent evt = events.Find(c => c.ID == EventID);

                if (evt == null)
                    return;
                List<clsSubEvent> subEvents = clsSubEvent.GetList.FindAll(c => c.EventID == EventID);
                List<tblH1status> h1status = tblH1status.GetList.FindAll(c => c.EventID == EventID);
                StringBuilder html = new StringBuilder();
                foreach (clsSubEvent item in subEvents)
                {
                    html.Append("<tr>");

                    html.Append("<td>" + Server.HtmlEncode(Convert.ToString(item.SubEventNo)) + "</td>");
                    html.Append("<td>" + Server.HtmlEncode(Convert.ToString(item.SubEventName)) + "</td>");
                    html.Append("<td>" + Server.HtmlEncode(Convert.ToString(item.Quantity)) + "</td>");
                    html.Append("<td>" + Server.HtmlEncode(Convert.ToString(item.StartValuestr)) + "</td>");

                   
                    if (h1status != null && h1status.Any(x => x.SubEventID == item.ID && x.Letterpath != null))
                    {
                        var dd = h1status.Find(x => x.SubEventID == item.ID);

                        html.Append(
    "<td>" +
    "<a href='javascript:void(0);' " +
    "onclick=\"window.open('" + dd.Letterpath + "', '_blank'); return false;\" " +
    "style='color:#007bff;font-weight:bold;cursor:pointer;'>" +
    "View" +
    "</a>" +
    "</td>"
);
                    }
                    else
                    {
                        html.Append(
                            "<td>" +
                            "<span style='color:red;font-weight:bold;'>" +
                            "Not Generated" +
                            "</span>" +
                            "</td>"
                        );
                    }


                    // =========================================================
                    // PDF 2 CHECK
                    // =========================================================

                    // Example:
                    // 123_WinnerReport_ABC.pdf
                    // 123_WinnerReport_20261006.pdf
                    

                    if (h1status != null && h1status.Any(x => x.SubEventID == item.ID && x.Orderpath != null))
                    {
                        var dd = h1status.Find(x => x.SubEventID == item.ID);


                        html.Append(
                                "<td>" +
                                "<a href='javascript:void(0);' " +
                                "onclick=\"window.open('" + dd.Orderpath + "', '_blank'); return false;\" " +
                                "style='color:#28a745;font-weight:bold;cursor:pointer;'>" +
                                "View" +
                                "</a>" +
                                "</td>"
);
                    }
                    else
                    {
                        html.Append(
                            "<td>" +
                            "<span style='color:red;font-weight:bold;'>" +
                            "Not Generated" +
                            "</span>" +
                            "</td>"
                        );
                    }
                    html.Append("</tr>");
                }
                subeventbody.InnerHtml = html.ToString();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "showsubeventmodal()", true);



            }

        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[1].Text = (e.Row.RowIndex + 1).ToString();
        }
    }




    protected void btnsearch_Click(object sender, EventArgs e)
    {
        fill_CompleteData();
    }

    protected void dpdmax_SelectedIndexChanged(object sender, EventArgs e)
    {
        fill_CompleteData();
    }
    protected void btnExportExcel_Click(object sender, EventArgs e)
    {
        int take = Convert.ToInt32(dpdmax.SelectedValue);
        List<clsEvent> MyEvents = clsEvent.GetList;

        List<clsEvent> Auctions = MyEvents.FindAll(c => c.EventType != "Tenders"&& c.Start < SystemDetails.IndiaNow);
        Auctions = GetUserEvents(Auctions);
        List<tblH1status> tblh1status = tblH1status.GetList;
       
        if (!string.IsNullOrEmpty(txtitem.Value))
        {
            string searchText = txtitem.Value.Trim();

            var matchingEventIds = tblh1status
         .Where(h => !string.IsNullOrEmpty(h.OrderNo) &&
                     h.OrderNo.IndexOf(
                         searchText,
                         StringComparison.OrdinalIgnoreCase) >= 0)
         .Select(h => h.EventID)
         .ToList();

            Auctions = Auctions.FindAll(c =>
                (!string.IsNullOrEmpty(c.EventNo) &&
                 c.EventNo.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                ||
                (!string.IsNullOrEmpty(c.EventName) &&
                 c.EventName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                ||
                (!string.IsNullOrEmpty(c.Address) &&
                 c.Address.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                ||
                matchingEventIds.Contains(c.ID)
            )
            .OrderByDescending(c => c.Start)
            .ToList();
        }
        if (!string.IsNullOrEmpty(txtfrom.Value) && !string.IsNullOrEmpty(txtto.Value))
        {
            DateTime fromDate = Convert.ToDateTime(txtfrom.Value);
            DateTime toDate = Convert.ToDateTime(txtto.Value);

            Auctions = Auctions
                .FindAll(c => c.StartDate.HasValue &&
                              c.StartDate.Value >= fromDate &&
                              c.StartDate.Value <= toDate)
                .OrderByDescending(c => c.Start)
                .ToList();
        }
        
        List<clsEvent> AuctionCompleted = Auctions.OrderByDescending(c => c.Start).Take(take).ToList();
       
        List<clsSubEvent> subevents = clsSubEvent.GetList;
        List<clsBid> allbids = clsBid.GetList;
        List<clsRegister> allusers = clsRegister.GetList;
        var subeventh1rank = new List<H1rank>();
        List<clsReservePrice> clsprice = clsReservePrice.GetList;
        List<clsSDDetail> sddata = clsSDDetail.GetList;
        var H1status = tblH1status.GetList;
        foreach (clsEvent data in AuctionCompleted)
        {

            List<clsSubEvent> subeventData = subevents.FindAll(x => x.EventID == data.ID);
            foreach (var se in subeventData)
            {
                var h1rank = new H1rank();
                h1rank.SubEventNo = se.SubEventNo;
                h1rank.EventNo = data.EventNo;
                h1rank.Quantity = se.Quantity;
                h1rank.DepartmentName = se.Location;
                h1rank.StartPrice = se.StartValuestr;
                h1rank.SubEventName = se.SubEventName;
                h1rank.EventName = data.EventName;
                h1rank.unit = se.Unit;
                h1rank.WinningBid = "No Bid";
                h1rank.OrgName = "N/A";
                h1rank.UserName = "N/A";
                h1rank.MobileNo = "N/A";
                h1rank.sdstatus = "N";
                h1rank.SaleOrder = "N/A";
                h1rank.OrderDate = "N/A";
                h1rank.ReservePrice ="N/A";
                if (se.SubEventType == "Forward Auction" || se.SubEventType == "Timed Auction" || se.SubEventType == "Multicurrency Auction")
                {
                    var dta = allbids.FindAll(c => c.SubEventID == se.ID).GroupBy(c => c.UserId).Select(c => new { users = c.Key, IPAddress = c.Select(a => a.UserSystem).FirstOrDefault(), amount = c.Max(a => Convert.ToDouble(a.Amount)) }).ToList();
                    dta = dta.OrderByDescending(c => Convert.ToDouble(c.amount)).ToList();
                    if (dta.Count > 0)
                    {
                        h1rank.WinningBid = dta[0].amount.ToString();
                        var reg = allusers.Find(c => c.UserID == dta[0].users);

                        h1rank.OrgName = reg.OrganisationName;
                        h1rank.UserName = reg.EmailId;
                        h1rank.MobileNo = reg.CellNumber;
                        h1rank.UserSystem = dta[0].IPAddress;
                        if (sddata.Any(x => x.EventID == se.EventID && x.SubEventID == se.ID && x.UserID == reg.UserID))
                        {
                            h1rank.sdstatus = "Y";
                        }
                        if (H1status.Any(x => x.EventID == se.EventID && x.SubEventID == se.ID && x.Orderpath != null))
                        {
                            var h1 = H1status.Find(x => x.EventID == se.EventID && x.SubEventID == se.ID && x.Orderpath != null);
                            if (h1 != null)
                            {
                                h1rank.SaleOrder = h1.OrderNo;
                                h1rank.OrderDate = h1.OrderDate.Value.ToString("dd/MM/yyyy");
                            }
                        }
                        h1rank.status = H1status
        .Where(x => x.SubEventID == se.ID)
        .Select(x => (bool?)x.c_bidStatus)
        .FirstOrDefault();

                    }

                }
                if (se.SubEventType == "Reverse Auction")
                {
                    var dta = allbids.FindAll(c => c.SubEventID == se.ID).GroupBy(c => c.UserId).Select(c => new { users = c.Key, IPAddress = c.Select(a => a.UserSystem).FirstOrDefault(), amount = c.Min(a => Convert.ToDouble(a.Amount)) }).ToList();
                    dta = dta.OrderBy(c => c.amount).ToList();
                    if (dta.Count > 0)
                    {
                        h1rank.WinningBid = dta[0].amount.ToString();
                        var reg = allusers.Find(c => c.UserID == dta[0].users);
                        h1rank.OrgName = reg.OrganisationName;
                        h1rank.UserName = reg.EmailId;
                        h1rank.MobileNo = reg.CellNumber;
                        h1rank.UserSystem = dta[0].IPAddress;
                    }

                }

                if (se.SubEventType == "Forward Auction")
                {
                    var reservedata = clsprice.Find(c => c.n_SubEventID == se.ID);
                    h1rank.ReservePrice = reservedata != null ? reservedata.reserve_price.ToString() : "N/A";
                    if (h1rank.WinningBid != "No Bid" && reservedata != null && reservedata.reserve_price <= Convert.ToDouble(h1rank.WinningBid))
                    {
                        h1rank.Bidstatus = "Auto Sold";
                    }
                    else if (h1rank.WinningBid != "No Bid" && reservedata != null && (reservedata.reserve_price - (reservedata.reserve_price * reservedata.sta_price / 100)) <= Convert.ToDouble(h1rank.WinningBid))
                    {

                        h1rank.Bidstatus = "Within STA";


                    }
                    else
                    {
                        h1rank.Bidstatus = "Not Sold";
                    }



                }
               
                subeventh1rank.Add(h1rank);
            }
        }



        StringBuilder sb = new StringBuilder();

        sb.Append("<table border='1'>");

        sb.Append("<tr style='background-color:#1F4E78;color:white;font-weight:bold;text-align:center;'>");

        string[] headers =
        {
    "Event No",
    "Event Name",
    "Sub Event No",
    "Sub Event Name",
    "Department Name",
    "Quantity",
    "Unit",
    "Reserve Price",
    "Start Price",
    "Winning Bid",
    "Organisation Name",
    "User Email",
    "Mobile No",
    "IP Address",
    "Status",
    "Lot Accepted / Rejected",
    "SD Submission Status (Y/N)",
    "Sale Order No.",
    "Sale Order Date"
};

        foreach (string header in headers)
        {
            sb.Append("<th>");
            sb.Append(HttpUtility.HtmlEncode(header));
            sb.Append("</th>");
        }

        sb.Append("</tr>");

        foreach (var item in subeventh1rank)
        {
            sb.Append("<tr>");

            object[] values =
            {
        item.EventNo,
        item.EventName,
        item.SubEventNo,
        item.SubEventName,
        item.DepartmentName,
        item.Quantity,
        item.unit,
        item.ReservePrice,
        item.StartPrice,
        item.WinningBid,
        item.OrgName,
        item.UserName,
        item.MobileNo,
        item.UserSystem,
        item.Bidstatus,
        item.status==true ? "Y" : "N",
        item.sdstatus,
        item.SaleOrder,
        item.OrderDate
    };

            foreach (object value in values)
            {
                sb.Append("<td>");
                sb.Append(HttpUtility.HtmlEncode(
                    value == null ? "" : Convert.ToString(value)));
                sb.Append("</td>");
            }

            sb.Append("</tr>");
        }

        sb.Append("</table>");

        _isExcelExport = true;




        Response.Clear();
        Response.ClearHeaders();
        Response.ClearContent();

        Response.Buffer = true;
        Response.Charset = "";
        Response.ContentEncoding = Encoding.UTF8;
        Response.ContentType = "application/vnd.ms-excel";

        Response.AddHeader(
            "Content-Disposition",
            "attachment; filename=\"AuctionReport.xls\"");

        Response.AddHeader("X-Content-Type-Options", "nosniff");

        Response.Write(sb.ToString());
        Response.Flush();

        HttpContext.Current.ApplicationInstance.CompleteRequest();
        return;

    }
    

    protected override void Render(HtmlTextWriter writer)
    {
        if (_isExcelExport)
            return;

        base.Render(writer);
    }

    class H1rank
    {
        public string SubEventNo { get; set; }
        public string EventNo { get; set; }
        public string DepartmentName { get; set; }
        public string EventName { get; set; }
        public string SubEventName { get; set; }
        public string Quantity { get; set; }
        public string unit { get; set; }
        public string StartPrice { get; set; }
        public string WinningBid { get; set; }
        public string OrgName { get; set; }
        public string MobileNo { get; set; }
        public string UserName { get; set; }
        public string UserSystem { get; set; }
        public string Bidstatus { get; set; }
        public bool? status { get; set; }
        public string sdstatus { get; set; }
        public string SaleOrder { get; set; }
        public string OrderDate { get; set; }
        public string ReservePrice { get; set; }

    }

}