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
using System.Text.RegularExpressions;
using NLog;

public partial class Bid_Sequence : System.Web.UI.Page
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
            if (Session["CSRFToken"] == null)
            {
                Session["CSRFToken"] = Guid.NewGuid().ToString();
            }
            if (!IsPostBack)
            {
                ViewState["CSRFToken"] = Session["CSRFToken"].ToString();
                Bindevent();
                BindSubevent();
                string queryEventId = Request.QueryString["eventid"];
                if (!string.IsNullOrEmpty(queryEventId))
                {
                    var id = clsCrypto.Decrypt(queryEventId);

                    ddlevent.SelectedValue = id;
                    ddlevent.Enabled = false;
                    btnfind.Enabled = false;
                    Bindgrid(Convert.ToInt64(id), ddsortby.SelectedItem.Value, ddorderby.SelectedItem.Value);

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
                events = GetUserEvents(events);

            ddlevent.DataSource = events.FindAll(c => c.EventType != "Tenders").OrderByDescending(c => c.ID).ToList();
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
            if (ddlevent.SelectedIndex == 0)
            {
                ClientScripts.Alert("Please select Event");
                return;
            }
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value), ddsortby.SelectedItem.Value, ddorderby.SelectedItem.Value);
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding the data. Please try again later.");
        }
    }

    public void Bindgrid(long EventID, string SortBy, string OrderBy)
    {
        clsEvent evt = clsEvent.GeteventsbyId(EventID);
        List<clsBid> bids = clsBid.GetList.FindAll(c => c.Failed != 1);
        if (ddlevent.SelectedIndex != 0)
            bids = bids.FindAll(c => c.EventID == EventID);
        if (ddsubecent.SelectedIndex > 0)
        {
            bids = bids.FindAll(c => c.SubEventID == Convert.ToInt64(ddsubecent.SelectedItem.Value));
        }
        if (chkDate.Checked&& txtDate.Text!="")
        {
            bids = bids.FindAll(c => c.BidDateTime.Date.Equals(Convert.ToDateTime(txtDate.Text).Date));
        }
        if(OrderBy== "0")
            OrderBy = evt.EventType == "Forward Auction" ? "Desc" : "asc";
        switch(SortBy)
        {
            case "Amount": 
                bids = (OrderBy.ToLower() == "asc" ? bids.OrderBy(c => Convert.ToDouble(c.Amount)) : bids.OrderByDescending(c => Convert.ToDouble(c.Amount))).ToList();
                break;
            case "SubEventName": 
                bids = (OrderBy.ToLower() == "asc" ? bids.OrderBy(c => c.SubEventName) : bids.OrderByDescending(c => c.SubEventName)).ToList();
                break;
            case "UserName": 
                bids = (OrderBy.ToLower() == "asc" ? bids.OrderBy(c => c.UserName) : bids.OrderByDescending(c => c.UserName)).ToList();
                break;
            case "BidDate": 
                bids = (OrderBy.ToLower() == "asc" ? bids.OrderBy(c => c.BidDate) : bids.OrderByDescending(c => c.BidDate)).ToList();
                break;
            
        }
       
        gvdocument.Columns[9].Visible = true;
        gvdocument.Columns[8].Visible = true;
        gvdocument.DataSource = bids.GroupBy(c => c.SubEventNo).OrderBy(g => g.Key)
    .SelectMany(g => g)
    .ToList();
        gvdocument.DataBind();
        registers = clsRegister.GetList;
        gvdocument.Columns[7].Visible = true;
        if (chkType.Checked)
            gvdocument.Columns[9].Visible = false;
        printbtn.Visible = (bids.Any()) ? true : false;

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
            ddsubecent.Items.Insert(0, (new System.Web.UI.WebControls.ListItem("Sub Event", "0")));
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
            //clsEvent even = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
            //if (even != null && even.Start.CompareTo(DateTime.Now) < 0 && even.End.CompareTo(DateTime.Now) > 0)
            //{
            //    ddlevent.SelectedIndex = 0;
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not see Live event bid report');", true);


            //}
            //else if (even != null && even.Is_Active != true)
            //{
            //    ddlevent.SelectedIndex = 0;
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not see report because this event approval is not approved ');", true);

            //}
            //else
            //{
                BindSubevent();

            //}
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid Please try again later.");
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
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value), ddsortby.SelectedItem.Value, ddorderby.SelectedItem.Value);

            // Hide unnecessary columns
            gvdocument.Columns[10].Visible = false;
            gvdocument.Columns[11].Visible = false;
            gvdocument.Columns[12].Visible = false;

            // Apply inline styles to GridView
            gvdocument.HeaderStyle.BackColor = System.Drawing.ColorTranslator.FromHtml("#012b02");
            gvdocument.HeaderStyle.ForeColor = System.Drawing.Color.White;
            gvdocument.HeaderStyle.Font.Bold = true;
            gvdocument.RowStyle.BackColor = System.Drawing.Color.White;
            gvdocument.RowStyle.ForeColor = System.Drawing.Color.Black;
            gvdocument.BorderStyle = BorderStyle.Solid;

            // Render Grid
            gvdocument.RenderControl(hw);

            // Keep full HTML intact
            string gridHTML = sw.ToString();

            // Prepare header
            string header = ClientScripts.getHeaderExcel();
            header = System.Text.RegularExpressions.Regex.Replace(header, "<link.*?>", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            header = header.Replace("_imagepath", "https://globaleauction.com/resources/images/logo_small.png");
            header += "<h1 style='text-align:center;font-family:serif;font-size:25px;color:black;'><u>Bid Sequence Report</u></h1>";

            // Event details
            clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
            string hdr = "<p style='text-align:left;font-family:serif;font-size:14px;color:black'>" +
                         "<b>Organization : </b><span style='color:blue'>" + evt.Onbehalf + "</span><br/>" +
                         "<b>Event Name : </b><span style='color:blue'>" + ddlevent.SelectedItem.Text + "</span><br/>" +
                         "<b>Event Type : </b><span style='color:blue'>" + evt.EventType + "</span><br/>" +
                         "<b>Bid Started At : </b><span style='color:blue'>" + evt.Start.ToString("dd-MMM-yyyy hh:mm:ss tt") + "</span><br/>" +
                         "<b>Bid Ended At : </b><span style='color:blue'>" + evt.End.ToString("dd-MMM-yyyy hh:mm:ss tt") + "</span>" +
                         "</p>";

            // Build final HTML for Excel
            StringBuilder sb = new StringBuilder();
            sb.Append("<html xmlns:x='urn:schemas-microsoft-com:office:excel'>");
            sb.Append("<head>");
            sb.Append("<meta http-equiv='Content-Type' content='text/html; charset=utf-8'/>");

            // Excel-safe styles
            sb.Append("<style>");
            sb.Append("table {border-collapse:collapse; width:100%;}");
            sb.Append("th {background-color:#012b02; color:white; border:1px solid black; padding:5px;}");
            sb.Append("td {border:1px solid black; padding:5px;}");
            sb.Append("</style>");
            sb.Append("</head><body>");

            sb.Append(header);
            sb.Append(hdr);

            // Ensure table styling applies
            gridHTML = gridHTML.Replace("<table", "<table border='1' style='border-collapse:collapse;width:100%;'");
            sb.Append(gridHTML);

            // Clean footer
            string footer = ClientScripts.getFooter();
            footer = System.Text.RegularExpressions.Regex.Replace(footer, "<link.*?>", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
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
    System.Text.RegularExpressions.Regex.Replace(ddlevent.SelectedItem.Text, @"[^\w]", "_").Substring(0, Math.Min(30, System.Text.RegularExpressions.Regex.Replace(ddlevent.SelectedItem.Text, @"[^\w]", "_").Length)) + ".xls");

            // Safe filename
           
            Response.AddHeader("X-Content-Type-Options", "nosniff");

            // Write content
            Response.Write(sb.ToString());
            Response.Flush();
            Response.End();
            //StringWriter sw = new StringWriter();
            //HtmlTextWriter hw = new HtmlTextWriter(sw);
            //gvdocument.AllowPaging = false;
            //Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value), ddsortby.SelectedItem.Value, ddorderby.SelectedItem.Value);
            //gvdocument.Columns[10].Visible = false;
            //gvdocument.Columns[11].Visible = false;
            //gvdocument.Columns[12].Visible = false;
            //gvdocument.RenderControl(hw);
            //string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            //string header = ClientScripts.getHeaderExcel().Replace("_imagepath", "https://globaleauction.com/resources/images/logo_small.png") + "<br />";
            //header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>Bid Sequence Report</u></span></h1>";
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
            //string filename = MakeValidFileName("Bidlog_" + ddlevent.SelectedItem.Text + "_" + ddsubecent.SelectedItem.Text + ".xls");
            //Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", filename));
            //Response.ContentType = "application/ms-excel";
            //Response.Write(sb);
            //HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while exporting the excel file. Please try again later.");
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
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value), ddsortby.SelectedItem.Value, ddorderby.SelectedItem.Value);
            gvdocument.Columns[10].Visible = false;
            gvdocument.Columns[11].Visible = false;
            gvdocument.Columns[12].Visible = false;
            gvdocument.RenderControl(hw);
            string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            string header = ClientScripts.getHeader().Replace("_imagepath", Server.MapPath("resources/images/logo.png")) + "<br />";
            header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>Bid Sequence Report</u></span></h1>";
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
            Response.ClearContent();
            Response.ContentType = "application.pdf";
            string filename = MakeValidFileName("Bidlogs_" + ddlevent.SelectedItem.Text + "_" + ddsubecent.SelectedItem.Text + ".pdf");
            Response.AddHeader("content-disposition", "attachment;filename=" + filename);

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
            ClientScripts.Alert("An error occurred while exporting the pdf file. Please try again later.");
        }
    }
    public static string MakeValidFileName(string name)
    {
        string invalidChars = Regex.Escape(new string(System.IO.Path.GetInvalidFileNameChars()));
        string invalidReStr = string.Format(@"[{0}]+", invalidChars);
        string replace = Regex.Replace(name, invalidReStr, "_").Replace(";", "").Replace(",", "");
        return replace;
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Confirms that an HtmlForm control is rendered for the specified ASP.NET
           server control at run time. */
    }
    protected void gvdocument_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvdocument.PageIndex = e.NewPageIndex;
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value), ddsortby.SelectedItem.Value, ddorderby.SelectedItem.Value);
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid Please try again later.");
        }
    }
    List<clsRegister> registers;
    List<clsEvent> events;
    protected void gvdocument_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (ddlevent.SelectedItem.Value != "0")
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
                    gvdocument.Columns[2].HeaderText = "Items";
                    if (evt.AuctionSubType == "Transportation Auction")
                        gvdocument.Columns[2].HeaderText = "Destination";
                }
                if (e.Row.RowIndex == -1)
                    return;
                //e.Row.Cells[1].Text = (e.Row.RowIndex + 1).ToString();
                e.Row.Cells[9].Text = Status(e.Row.Cells[9].Text);
                if (registers == null)
                    registers = clsRegister.GetList;
                if (events == null)
                    events = clsEvent.GetList;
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
                    clsEvent evt = events.Find(c => c.ID == Convert.ToInt64(e.Row.Cells[11].Text));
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


    protected void gvdocument_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Remove")
            {
                long Id = Convert.ToInt64(e.CommandArgument);
                clsBid bid = clsBid.GetList.Find(c => c.ID == Id);
                if (bid != null)
                {
                    bid.delete_Data();
                    ClientScripts.Alert("Bid Deleted Successfully");
                    Bindgrid(Convert.ToInt64(bid.EventID.Value), ddsortby.SelectedItem.Text, ddorderby.SelectedItem.Text);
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
