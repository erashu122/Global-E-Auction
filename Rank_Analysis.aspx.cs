using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using System.IO;
using System.Text;
using AjaxControlToolkit;
using NLog;

public partial class Rank_Analysis : System.Web.UI.Page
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
		if (type.ToLower() != "subadmin")
            MasterPageFile = AppDetails.getMasterPage(type);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Bindevent();
                BindSubevent();
                //Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));            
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
        even = Events.FindAll(d => permitIDs.Contains(d.ID)&& d.ResultDateStart.HasValue &&
    d.ResultDateStart.Value.Date == DateTime.Today&& d.ResultDateEnd.HasValue &&
    d.ResultDateEnd.Value.Date == DateTime.Today);
        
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
    public class rankAnalysis
    {
        public string slNo { get; set; }
        public string AuctionNo { get; set; }
        public string Item { get; set; }
        public string Quantity { get; set; }
        public string BidderName { get; set; }
        public string Rank { get; set; }
        public string Price { get; set; }
        public string IPAddress { get; set; }
        public string UserID { get; set; }
        public string EventID { get; set; }
        

    }
    public void Bindgrid(long EventID)
    {

        string usertype = AppDetails.GetUserType();
        string userid = AppDetails.GetActiveUser();
        List<rankAnalysis> analysis = new List<rankAnalysis>();
        clsEvent evt = clsEvent.GetList.Find(c => c.ID == EventID);
        List<clsBid> bidding = new List<clsBid>();
        List<clsBid> bids = clsBid.GetBidsbyId(Convert.ToInt64(EventID));

        if (ddsubecent.SelectedIndex != 0)
            bids = bids.FindAll(c => c.SubEventID == Convert.ToInt64(ddsubecent.SelectedItem.Value));

        if (evt.EventType == "Reverse Auction")
            bids = bids.OrderBy(c => c.Amount).ToList();
        else
            bids = bids.OrderByDescending(c => c.Amount).ToList();
        List<clsRegister> regs = clsRegister.GetList;
        clsBid nb = new clsBid();
        List<clsSubEvent> sevts = clsSubEvent.GetList.FindAll(c => c.EventID == EventID);// && !bids.Select(ab => ab.SubEventID).Contains(c.ID));
        if (ddsubecent.SelectedIndex != 0)
            sevts = sevts.FindAll(c => c.ID == Convert.ToInt64(ddsubecent.SelectedItem.Value));
        foreach (clsSubEvent se in sevts)
        {
            List<clsBid> bidsss = bids.FindAll(c => c.SubEventID == se.ID);

            if (bidsss.Count > 0)
            {
                var dataRank = se.SubEventType == "Reverse Auction" ?
                   bidsss.GroupBy(c => new { c.UserId }).Select(c => new { c.Key.UserId, bidAmt = c.Min(a => Convert.ToDouble(a.Amount)), bidDate = c.Max(a => a.BidDateTime), IPAddress = c.Last().UserSystem }) :
                   bidsss.GroupBy(c => new { c.UserId }).Select(c => new { c.Key.UserId, bidAmt = c.Max(a => Convert.ToDouble(a.Amount)), bidDate = c.Max(a => a.BidDateTime), IPAddress = c.Last().UserSystem });

                foreach (var d in dataRank)
                {
                    clsRegister reg = regs.Find(c => c.UserID == d.UserId);
                    rankAnalysis ans = new rankAnalysis();
                    ans.AuctionNo = se.SubEventNo;
                    ans.slNo = se.SerialNo.ToString();
                    ans.Item = se.SubLotName;
                    ans.Quantity = se.Quantity;
                    if (reg != null)
                        ans.BidderName = reg.OrgName;
                    if (evt.Encrypted == 1)
                    {
                        if (analysis.Count % 2 == 0)
                            ans.BidderName = clsCrypto.Encrypt(ans.BidderName);
                        else
                            ans.BidderName = clsCrypto.Encrypt(GenralFunction.reverseString(ans.BidderName));
                    }
                    ans.Rank = (dataRank.ToList().IndexOf(d) + 1).ToString();
                    ans.Price = d.bidAmt.ToString();
                    ans.IPAddress = d.IPAddress;
                    ans.UserID = d.UserId.Value.ToString();
                    ans.EventID = evt.ID.ToString();
                    
                    analysis.Add(ans);
                }
                if (usertype.ToLower() != "administrator" && usertype.ToLower() != "invigilator")
                    analysis = analysis.FindAll(c => c.UserID == userid);
            }
            else
            {
                rankAnalysis ans = new rankAnalysis();
                ans.AuctionNo = se.SubEventNo;
                ans.slNo = se.SerialNo.ToString();
                ans.Item = se.SubEventName;
                ans.Quantity = se.Quantity;
                ans.BidderName = "No bid";
                ans.Rank = "0";
                ans.Price = "0.00";
                ans.IPAddress = "";
                ans.UserID = "0";
                ans.EventID = evt.ID.ToString();
                analysis.Add(ans);
            }

        }
        gvdocument.Columns[7].Visible = true;
        gvdocument.Columns[8].Visible = true;
        gvdocument.DataSource = analysis.OrderBy(c => Convert.ToInt64(c.slNo)).ToList();
        gvdocument.DataBind();
        printbtn.Visible = (analysis.Any()) ? true : false;
        gvdocument.Columns[7].Visible = false;
        gvdocument.Columns[8].Visible = false;
        //foreach (clsSubEvent se in sevts)
        //{
        //    nb = new clsBid();
        //    nb.Amount = 0;
        //    nb.BidDate = se.StartDate;
        //    nb.BidStatus = "";
        //    nb.BidTime = se.StartTime;
        //    nb.EventID = se.EventID;
        //    nb.EventName = se.EventName;
        //    nb.Failed = 0;
        //    nb.Specifications = se.Specifications;
        //    nb.SubEventID = se.ID;
        //    nb.SubEventName = se.SubLotName;
        //    nb.UserId = 0;
        //    nb.EventNo = se.EventNo;
        //    nb.SubEventNo = se.SubEventNo;
        //    nb.UserSystem = "";
        //    nb.UserName = "";
        //    bids.Add(nb);
        //}


        //var data = from bid in bids group bid by new { bid.SubEventID, bid.UserName } into newBid select newBid;
        //foreach (var dats in data)
        //    bidding.Add(dats.ToArray()[0]);

        //gvdocument.Columns[7].Visible = true;
        //gvdocument.Columns[8].Visible = true;
        //gvdocument.DataSource = bidding.OrderBy(c=>c.SubEventID).ToList();
        //gvdocument.DataBind();
        //gvdocument.Columns[7].Visible = false;
        //gvdocument.Columns[8].Visible = false;
        //if (bidding.Count > 0)
        //{

        //}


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
    protected void ddlevent_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            clsEvent even = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
            if (even != null && even.Start.CompareTo(DateTime.Now) < 0 && even.End.CompareTo(DateTime.Now) > 0)
            {
                ddlevent.SelectedIndex = 0;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not see Live event report');", true);


            }
            else if (even != null && even.Is_Active != true)
            {
                ddlevent.SelectedIndex = 0;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not see report because this event approval is not approved ');", true);

            }
            else
            {
                BindSubevent();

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
            gvdocument.AllowPaging = false;
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));
            gvdocument.RenderControl(hw);
            string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            string header = ClientScripts.getHeaderExcel().Replace("_imagepath", "https://globaleauction.com/resources/images/logo_small.png") + "<br />";
            header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>Rank Analysis</u></span></h1>";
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
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Bidlog_" + ddlevent.SelectedItem.Text + "_" + ddsubecent.SelectedItem.Text + ".xls"));
            Response.ContentType = "application/ms-excel";
            Response.Write(sb);
            HttpContext.Current.ApplicationInstance.CompleteRequest();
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
    //    string gridHTML = "<h3 style='text-align:center;'>Bidlogs Details</h3>" + sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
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
            gvdocument.RenderControl(hw);
            string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            string header = ClientScripts.getHeader().Replace("_imagepath", Server.MapPath("resources/images/logo.png")) + "<br />";
            header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>Rank Analysis</u></span></h1>";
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

    protected void gvdocument_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
                gvdocument.Columns[2].HeaderText = "Item";
                gvdocument.Columns[3].HeaderText = "Quantity";
                if (evt.AuctionSubType == "Transportation Auction")
                {
                    gvdocument.Columns[2].HeaderText = "Destination";
                    gvdocument.Columns[3].HeaderText = "Types of Truck";
                }
            }
            if (e.Row.RowIndex == -1)
                return;

            if (e.Row.Cells[1].Text == subeventName)
                k++;
            else
            {
                k = 1;
                subeventName = e.Row.Cells[1].Text;
            }
            if (events == null)
                events = clsEvent.GetList;
            //e.Row.Cells[0].Text = (e.Row.RowIndex + 1).ToString();
            //e.Row.Cells[5].Text = k.ToString();
            //clsRegister reg = clsRegister.GetList.Find(a => a.UserID == Convert.ToInt64(e.Row.Cells[8].Text));
            //if (reg == null)
            //    e.Row.Cells[4].Text = "No Bid";
            //else
            //    e.Row.Cells[4].Text = reg.OrgName;
            e.Row.Cells[6].Text = "Rs." + e.Row.Cells[6].Text;
            //if (Session["AA_Type"].ToString().ToLower() == "invigilator")
            //{
            //    clsEvent evt = events.Find(c => c.ID == Convert.ToInt64(e.Row.Cells[9].Text));
            //    if (evt.Encrypted == 1)
            //        e.Row.Cells[5].Text = ((e.Row.RowIndex % 2 == 0) ? clsCrypto.Encrypt(GenralFunction.reverseString(e.Row.Cells[5].Text)) : clsCrypto.Encrypt(e.Row.Cells[5].Text)).Substring(0, 6);
            //    else
            //    {
            //        if (evt.End > DateTime.UtcNow.AddMinutes(330))
            //        {
            //            e.Row.Cells[5].Text = ((e.Row.RowIndex % 2 == 0) ? clsCrypto.Encrypt(GenralFunction.reverseString(e.Row.Cells[5].Text)) : clsCrypto.Encrypt(e.Row.Cells[5].Text)).Substring(0, 6);
            //        }
            //    }
            //}
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
}
