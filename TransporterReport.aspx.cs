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

public partial class TransporterReport : System.Web.UI.Page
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
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Bindevent();
                BindBidders();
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
    internal class userWiseEvent
    {
        public string AuctionNo{ get; set; }
        public string SlNo { get; set; }
        public string Destinations { get; set; }
        public string Type_Unit { get; set; }
        public string Ranking { get; set; }
        public string username { get; set; }
    }
    public void Bindgrid(long EventID)
    {
        if (ddsubecent.SelectedIndex < 1)
        {
            ClientScripts.Alert("Please Select SubEvent First");
            return;
        }
        List<userWiseEvent> userEvents = new List<userWiseEvent>();
        userWiseEvent ue = new userWiseEvent();
        clsEvent evt = clsEvent.GetList.Find(c => c.ID == EventID);
        List<clsBid> bidding = new List<clsBid>();
        List<clsBid> bids = clsBid.GetBidsbyId(Convert.ToInt64(EventID));

        //if (ddsubecent.SelectedIndex != 0)
        //    bids = bids.FindAll(c => c.UserId == Convert.ToInt64(ddsubecent.SelectedItem.Value));
        List<clsSubEvent> sevts = clsSubEvent.GetList.FindAll(c => c.EventID == EventID);
        if (evt.EventType == "Reverse Auction")
            bids = bids.OrderBy(c => c.Amount).ToList();
        else
            bids = bids.OrderByDescending(c => c.Amount).ToList();
        var data = bids.GroupBy(c => new { c.SubEventID, c.UserId }).Select(c => new { c.Key.SubEventID, c.Key.UserId, amount = ((evt.EventType == "Reverse Auction") ? c.Min(a => a.Amount) : c.Max(a => a.Amount)) });
        bids = bids.FindAll(c => c.UserId == Convert.ToInt64(ddsubecent.SelectedItem.Value));
        foreach (clsSubEvent se in sevts)
        {
            ue = new userWiseEvent();
            clsBid b = bids.Find(c => c.SubEventID == se.ID);
            if (b == null)
                continue;
            var dt = data.Where(C => C.SubEventID == b.SubEventID);

            ue.AuctionNo = se.SubEventNo;
            ue.Destinations = se.SubLotName;
            ue.Type_Unit = se.Quantity;
            ue.Ranking = "L" + (dt.ToList().FindIndex(c => c.UserId == Convert.ToInt64(ddsubecent.SelectedItem.Value)) + 1);
            ue.Ranking += " (" + dt.ToList().Find(c => c.SubEventID == se.ID && c.UserId == Convert.ToInt64(ddsubecent.SelectedItem.Value)).amount.ToString() + ")";
            ue.SlNo = se.SerialNo.Value.ToString();
            ue.username = ddsubecent.SelectedItem.Text;
            userEvents.Add(ue);
        }
        //clsBid nb = new clsBid();
        //List<clsSubEvent> sevts = clsSubEvent.GetList.FindAll(c => c.EventID == EventID && !bids.Select(ab => ab.SubEventID).Contains(c.ID));
        //if (ddsubecent.SelectedIndex != 0)
        //    sevts = sevts.FindAll(c => c.ID == Convert.ToInt64(ddsubecent.SelectedItem.Value));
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
        //gvdocument.Columns[6].Visible = true;
        gvdocument.DataSource = userEvents.OrderBy(c => Convert.ToInt32(c.SlNo)).ToList();
        gvdocument.DataBind();
        printbtn.Visible = (userEvents.Any()) ? true : false;
        //gvdocument.Columns[7].Visible = false;
        //gvdocument.Columns[6].Visible = false;
        //if (bidding.Count > 0)
        //{

        //}


    }
    public void BindBidders()
    {
        try
        {
            List<clsEventPermission> permissions = clsEventPermission.GetList;
            permissions = permissions.FindAll(c => c.EventID == Convert.ToInt64(ddlevent.SelectedItem.Value));
            List<decimal> userids = permissions.Select(c => c.UserID.Value).Distinct().ToList();
            List<clsRegister> _subevent = clsRegister.GetList.FindAll(c => userids.Contains(c.UserID.Value));
            //clsSubEvent sub = new clsSubEvent();
            ddsubecent.DataSource = _subevent;
            ddsubecent.DataTextField = "OrgName";
            ddsubecent.DataValueField = "UserID";
            ddsubecent.DataBind();
            ddsubecent.Items.Insert(0, (new System.Web.UI.WebControls.ListItem("Select Organisation", "0")));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding bidder. Please try again later.");
        }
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
                BindBidders();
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
            header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>Transporter Wise Result</u></span></h1>";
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
            header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>Transporter Wise Result</u></span></h1>";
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
            ClientScripts.Alert("An error occurred while exporting excel file. Please try again later.");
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
            clsEvent evts = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
            if (e.Row.RowType == DataControlRowType.Header)
            {

                gvdocument.Columns[2].HeaderText = "Item";
                gvdocument.Columns[3].HeaderText = "Quantity";
                if (evts.AuctionSubType == "Transportation Auction")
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
            e.Row.Cells[0].Text = (e.Row.RowIndex + 1).ToString();
            e.Row.Cells[5].Text = ((evts.EventType == "Forward Auction") ? "H" : "L") + k.ToString() + "(" + e.Row.Cells[6].Text + ")";
            clsRegister reg = clsRegister.GetList.Find(a => a.UserID == Convert.ToInt64(e.Row.Cells[7].Text));

            e.Row.Cells[4].Text = (reg == null) ? "No Bid" : reg.OrgName;

            e.Row.Cells[6].Text = "Rs." + e.Row.Cells[6].Text;
			string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
			if (string.IsNullOrEmpty(type))
			{
				var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
				type = rg.UserType;
			}
			if (type.ToLower() == "invigilator")
            {
                clsEvent evt = events.Find(c => c.ID == Convert.ToInt64(e.Row.Cells[9].Text));
                if (evt.Encrypted == 1)
                    e.Row.Cells[5].Text = ((e.Row.RowIndex % 2 == 0) ? clsCrypto.Encrypt(GenralFunction.reverseString(e.Row.Cells[5].Text)) : clsCrypto.Encrypt(e.Row.Cells[5].Text)).Substring(0, 6);
                else
                {
                    if (evt.End > DateTime.UtcNow.AddMinutes(330))
                    {
                        e.Row.Cells[5].Text = ((e.Row.RowIndex % 2 == 0) ? clsCrypto.Encrypt(GenralFunction.reverseString(e.Row.Cells[5].Text)) : clsCrypto.Encrypt(e.Row.Cells[5].Text)).Substring(0, 6);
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
}
