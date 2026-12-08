using NLog;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class viewTNCAccept : System.Web.UI.Page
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
                Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));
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
            List<clsEvent> Events = clsEvent.GetList;
            string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
            if (string.IsNullOrEmpty(type))
            {
                var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
                type = rg.UserType;
            }
            if (type.ToLower() != "administrator" && type.ToLower() != "client")
                Events = GetUserEvents(Events);
            ddlevent.DataSource = Events./*FindAll(c => c.EventType != "Tenders").*/OrderByDescending(c => c.ID).ToList();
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

    public void Bindgrid(long EventID)
    { if (EventID != 0)
        {
            List<clsTncAccept> ts = clsTncAccept.GetList.FindAll(c => c.EventID == EventID);
            List<clsRegister> res = clsRegister.GetList;
            var a = from t in ts
                    join r in res on t.UserID equals r.UserID
                    select new { EventName = ddlevent.SelectedItem.Text, DSC_Name=t.DSC_Name, DSC_Snumber=t.DSC_Snumber, UserName = r.OrgName, Email = r.EmailId, Userid = t.UserID, UserSystem = t.UserSystem, CreationDate = t.CreationDate.Value.ToString("dd-MMM-yyyy HH:mm:ss") };

            gvdocument.DataSource = a.ToList();
            gvdocument.DataBind();
            printbtn.Visible = (a.Any()) ? true : false;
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

            // Hide columns not needed in Excel
            gvdocument.Columns[4].Visible = false;
            gvdocument.Columns[5].Visible = false;

            // Apply inline styles
            gvdocument.HeaderStyle.BackColor = System.Drawing.ColorTranslator.FromHtml("#012b02");
            gvdocument.HeaderStyle.ForeColor = System.Drawing.Color.White;
            gvdocument.HeaderStyle.Font.Bold = true;
            gvdocument.RowStyle.BackColor = System.Drawing.Color.White;
            gvdocument.RowStyle.ForeColor = System.Drawing.Color.Black;
            gvdocument.BorderStyle = BorderStyle.Solid;

            // Render GridView
            gvdocument.RenderControl(hw);

            // Keep full HTML intact
            string gridHTML = sw.ToString();

            // Prepare header
            string header = ClientScripts.getHeaderExcel();
            header = System.Text.RegularExpressions.Regex.Replace(header, "<link.*?>", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            header = header.Replace("_imagepath", "https://globaleauction.com/resources/images/logo_small.png");
            header += "<h1 style='text-align:center;font-family:serif;font-size:25px;color:black;'><u>T&C Accept Report</u></h1>";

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

            // Excel-safe table styles
            sb.Append("<style>");
            sb.Append("table {border-collapse:collapse; width:100%;}");
            sb.Append("th {background-color:#012b02; color:white; border:1px solid black; padding:5px;}");
            sb.Append("td {border:1px solid black; padding:5px;}");
            sb.Append("</style>");
            sb.Append("</head><body>");

            sb.Append(header);
            sb.Append(hdr);

            // Apply table styling
            gridHTML = gridHTML.Replace("<table", "<table border='1' style='border-collapse:collapse;width:100%;'");
            sb.Append(gridHTML);

            // Clean footer
            string footer = ClientScripts.getFooter();
            footer = System.Text.RegularExpressions.Regex.Replace(footer, "<link.*?>", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            sb.Append(footer);

            sb.Append("</body></html>");

            // Response to client
            Response.Clear();
            Response.Buffer = true;
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("content-disposition",
    "attachment; filename=" +
    "Bidresults_" +
    System.Text.RegularExpressions.Regex.Replace(ddlevent.SelectedItem.Text, @"[^\w]", "_").Substring(0, Math.Min(30, System.Text.RegularExpressions.Regex.Replace(ddlevent.SelectedItem.Text, @"[^\w]", "_").Length)) + ".xls");

            
            Response.AddHeader("X-Content-Type-Options", "nosniff");

            // Write and flush
            Response.Write(sb.ToString());
            Response.Flush();
            Response.End();
            //StringWriter sw = new StringWriter();
            //HtmlTextWriter hw = new HtmlTextWriter(sw);
            //gvdocument.AllowPaging = false;
            //Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));//, ddsortby.SelectedItem.Value, ddorderby.SelectedItem.Value);
            //gvdocument.Columns[4].Visible = false;
            //gvdocument.Columns[5].Visible = false;
            //gvdocument.RenderControl(hw);
            //string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            //string header = ClientScripts.getHeaderExcel().Replace("_imagepath", "https://globaleauction.com/resources/images/logo_small.png") + "<br />";
            //header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>T&C Accept Report</u></span></h1>";
            //StringBuilder sb = new StringBuilder();
            //clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));

            //sb.Append(header + "<br/>");
            //sb.Append("<style>table {width:750px;} th,td{padding:3px;} th{color:white; border: 1px solid white; background-color:#012b02;;}</style>");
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
            //Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Bidresults_" + ddlevent.SelectedItem.Text + ".xls"));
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
    protected void btnpdf_Click(object sender, EventArgs e)
    {
        try
        {
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            gvdocument.AllowPaging = false;
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));
            gvdocument.Columns[4].Visible = false;
            gvdocument.Columns[5].Visible = false;
            gvdocument.RenderControl(hw);
            string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            string header = ClientScripts.getHeader().Replace("_imagepath", Server.MapPath("resources/images/logo.png")) + "<br />";
            header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>T&C Accept Report</u></span></h1>";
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
            Response.AddHeader("content-disposition", "attachment;filename=tncAccept_" + ddlevent.SelectedItem.Text + ".pdf");
            //Response.Cache.SetCacheability(HttpCacheability.NoCache);

            StringReader sr = new StringReader(sb.ToString());

            iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 10f, 10f, 100f, 0f);
            pdfDoc.SetPageSize(iTextSharp.text.PageSize.A4.Rotate());
            //iTextSharp.text.html.simpleparser.HTMLWorker htmlparser = new iTextSharp.text.html.simpleparser.HTMLWorker(pdfDoc);
            iTextSharp.text.pdf.PdfWriter writer = iTextSharp.text.pdf.PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
            pdfDoc.Open();
            iTextSharp.tool.xml.XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);
            //htmlparser.Parse(sr);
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
    static List<clsInspectionBid> inspectionBid;
    static List<clsLogin> logs;
    public override void VerifyRenderingInServerForm(Control control)
    {
        /*Verifies that the control is rendered */
    }
    protected void gvdocument_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (inspectionBid == null)
                inspectionBid = clsInspectionBid.GetList;
            if (e.Row.RowIndex == -1)
                return;
            e.Row.Cells[0].Text = (e.Row.RowIndex + 1).ToString();
            e.Row.Cells[4].Text = "1";
            clsInspectionBid iB = inspectionBid.Find(a => (a.EventID == Convert.ToInt64(e.Row.Cells[8].Text)) && (a.SubEventID == Convert.ToInt64(e.Row.Cells[9].Text)));
            double amt = 0;
            if (iB != null)
                amt = iB.Amount.Value;
            e.Row.Cells[5].Text = amt.ToString();
            e.Row.Cells[7].Text = Math.Abs(Convert.ToDouble(e.Row.Cells[6].Text) - amt).ToString();
            if (logs == null) logs = clsLogin.GetList;
            clsLogin log = logs.Find(a => a.UserId == Convert.ToInt64(e.Row.Cells[10].Text));
            e.Row.Cells[3].Text = log.PersonName;
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void gvdocument_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvdocument.PageIndex = e.NewPageIndex;
        Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));//, ddsortby.SelectedItem.Value, ddorderby.SelectedItem.Value);
    }

    protected void gvdocument_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Show")
            {
                StringWriter sw = new StringWriter();
                long userid = Convert.ToInt64(gvdocument.Rows[Convert.ToInt32(e.CommandArgument)].Cells[5].Text);
                HtmlTextWriter hw = new HtmlTextWriter(sw);
                clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
                string st = evt.TnC;
                clsUserDoc letterhead = clsUserDoc.GetList.Find(c => c.DocType == DocumentUpload.Letter_Head && c.UserID == userid);
                clsUserDoc stamp = clsUserDoc.GetList.Find(c => c.DocType == DocumentUpload.Stamp && c.UserID == userid);
                clsUserDoc sign = clsUserDoc.GetList.Find(c => c.DocType == DocumentUpload.Sign && c.UserID == userid);
                string lh = "", stm = "", sgn = "";
                if (letterhead != null) lh = letterhead.DocFile;
                if (stamp != null) stm = stamp.DocFile;
                if (sign != null) sgn = sign.DocFile;
                string str = "<img src='" + Server.MapPath(lh) + "' style='width:775px;' /><br/><br/>";
                str += st;
                clsRegister r = clsRegister.GetList.Find(c => c.UserID == userid);
                str += "<p><b>Name of the Company: </b>" + r.OrgName + "<br/>" +
                        "<b>Contact Person(s): </b>" + r.Name + "<br/>" +
                        "<b>Designation: </b> " + r.Designation + "<br/>" +
                        "<b>Address: </b> " + r.Address + "<br/>" +
                        "<b>GST No.: </b> " + r.GSTNo + "   <b>PAN NO.: </b>" + r.PANNo + "<br/>" +
                        "<b>Mobile No.: </b>" + r.CellNumber + "<br/>" +
                        "<b>E-Mail: </b> " + r.EmailId + "<br/><br/><br/><b>SIGNATURE AND STAMP</b></p>";
                str += "<br />" + (sgn == "" ? "" : "<br /><p style='text-align: left;'><img src='" + Server.MapPath(sgn) + "' style='width:150px;' /></p>") + "<br /><p style='text-align: left;'><img src='" + Server.MapPath(stm) + "' style='width:150px;' /></p>";

                string gridHTML = str;
                StringBuilder sb = new StringBuilder();
                sb.Append(gridHTML);
                sb.Append(ClientScripts.getFooter());
                Response.ClearContent();
                Response.ContentType = "application.pdf";
                Response.AddHeader("content-disposition", "attachment;filename=TNC_" + ddlevent.SelectedItem.Text + "_" + gvdocument.Rows[Convert.ToInt32(e.CommandArgument)].Cells[3].Text.Replace("@", "_").Replace(".", "_") + ".pdf");
                //Response.Cache.SetCacheability(HttpCacheability.NoCache);
                StringReader sr = new StringReader(sb.ToString());

                iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 2f, 2f, 3f, 0f);
                //pdfDoc.SetPageSize(iTextSharp.text.PageSize.A4.Rotate());
                //iTextSharp.text.html.simpleparser.HTMLWorker htmlparser = new iTextSharp.text.html.simpleparser.HTMLWorker(pdfDoc);
                iTextSharp.text.pdf.PdfWriter writer = iTextSharp.text.pdf.PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
                pdfDoc.Open();
                //htmlparser.Open();
                iTextSharp.tool.xml.XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);
                pdfDoc.Close();
                Response.Write(pdfDoc);
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
}