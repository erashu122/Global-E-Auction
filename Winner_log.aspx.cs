using AjaxControlToolkit;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using NLog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TechUtilities;


public partial class Winner_log : System.Web.UI.Page
{
    //static clsBid[] arraybid;
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    private static string type;
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
		 type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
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
                lblmsg.Visible = false;
                //Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));
            }
            
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
    protected List<clsEvent> GetUserEvents(List<clsEvent> Events, string user)
    {
        List<clsEvent> even = new List<clsEvent>();
        long User = Convert.ToInt64(user);
        List<clsEventPermission> permissions = clsEventPermission.GetList;
        List<decimal> permitIDs = permissions.FindAll(c => c.UserID == User).Select(c => c.EventID.Value).ToList();
        even = Events.FindAll(d => permitIDs.Contains(d.ID));
        return even;
    }
    public void Bindevent()
    {
        try
        {
            string user = AppDetails.GetActiveUser();
			string usertype = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
			if (string.IsNullOrEmpty(usertype))
			{
				var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
				usertype = rg.UserType;
			}
            List<clsEvent> Events = clsEvent.GetList;

            if (usertype.ToLower() != "administrator" && usertype.ToLower() != "client")
                Events = GetUserEvents(Events, user);
            if (usertype.ToLower() == "customer")
                Events = Events.FindAll(c => c.ResultStart <= SystemDetails.IndiaNow && c.ResultEnd >= SystemDetails.IndiaNow);
            if (Events.Count < 0)
            {
                ClientScripts.Alert("No Event is published yet. Please confirm timings of publishing result with Global e-Auction.");
                Response.Redirect("login.aspx",false);
            }
            ddlevent.DataSource = Events.FindAll(c => c.EventType != "Tenders" && c.Start< SystemDetails.IndiaNow).OrderByDescending(c => c.ID).ToList();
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
    protected void gvdocument_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (hfConfirm.Value != "1")
                return;

            hfConfirm.Value = "0";
            if (e.CommandName == "Send"|| e.CommandName == "Reject")
            {
                bool status = e.CommandName == "Reject" ? false : true;
                string subEventId = e.CommandArgument.ToString();
                var data = tblH1status.GetList.Find(x=>x.SubEventID==Convert.ToInt32(subEventId));
                if(data==null)
                {
                    tblH1status dd = new tblH1status();
                    dd.c_bidStatus = status;
                    dd.SubEventID = Convert.ToInt32(subEventId);
                    dd.EventID = Convert.ToInt32(ddlevent.SelectedItem.Value);

                    dd.insert_Data();
                    var subevt = clsSubEvent.GetList.Find(x => x.ID == Convert.ToInt32(subEventId));
                    var body = GenerateSecurityDepositEmail(dd, subevt);
                    logger.Info("Sending email for Lot Approval Confirmation for " + subevt.SubEventName);
                    clsMail.SendMail("operation@global-eauction.com", "Lot Approval Confirmation for " + subevt.SubEventName, body, "care@global-eauction.com");
                    logger.Info("Email sent for Lot Approval Confirmation for " + subevt.SubEventName);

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
        List<clsBid> bids = new List<clsBid>();
        List<clsSubEvent> subevent = clsSubEvent.GetList;
        subevent = subevent.FindAll(c => c.EventID == EventID);

        int i = 0;
        clsEvent evt = clsEvent.GetList.Find(c => c.ID == EventID);

        //if ((evt.End.CompareTo(SystemDetails.IndiaNow) > 0) && (Session["AA_Type"].ToString().ToLower() == "invigilator"))
        //{
        //    ClientScripts.Alert("Results have not been prepared yet. Please Wait until the event ends");
        //    return;
        //}
        clsBid nb = new clsBid();
		string usertype = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
		if (string.IsNullOrEmpty(usertype))
		{
			var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
			usertype = rg.UserType;
		}
        string userid = AppDetails.GetActiveUser();
        List<clsBid> allBids = clsBid.GetList;
        List<clsRegister> registers = clsRegister.GetList;
        var H1status = tblH1status.GetList;
        foreach (clsSubEvent cls in subevent)
        {
            List<clsBid> clbid = allBids;
            clbid = clbid.FindAll(c => c.SubEventID == cls.ID && c.Failed!=1);
            clbid = ((cls.SubEventType == "Reverse Auction" || cls.SubEventType == "Dutch Auction") ? clbid.OrderBy(c => Convert.ToDouble(c.Amount)) : clbid.OrderByDescending(c => Convert.ToDouble(c.Amount))).ToList();

            if (clbid.Count() > 0)
            {
                if (cls.SubEventType == "Forward Auction")
                {
                    var reservedata = clsReservePrice.GetList.Find(c => c.n_SubEventID == cls.ID);
                    if (reservedata != null && reservedata.reserve_price <= Convert.ToDouble(clbid[0].Amount))
                    {
                        
                            clbid[0].BidStatus = "Auto Sold";
                        
                    }
                    else if (reservedata != null && (reservedata.reserve_price - (reservedata.reserve_price * reservedata.sta_price / 100)) <= Convert.ToDouble(clbid[0].Amount))
                    {
                        
                            clbid[0].BidStatus = "Within STA";
                        
                         
                    }
                    else
                    {
                        clbid[0].BidStatus = "Not Sold";
                    }
                }
                if (usertype.ToLower() == "invigilator")
                    clbid[0].UserName = clsCrypto.Encrypt((i % 2 == 0) ? GenralFunction.reverseString(clbid[0].UserName) : clbid[0].UserName).Substring(1, 10);

                if (usertype.ToLower() == "customer" || usertype.ToLower() == "premiumuser")
                {
                    if (clbid[0].UserId == Convert.ToInt64(userid))
                        bids.Add(clbid[0]);
                }
                else
                    bids.Add(clbid[0]);
            }
            else
            {
                if (usertype.ToLower() == "customer" || usertype.ToLower() == "premiumuser")
                    continue;

                nb = new clsBid();
                nb.Amount = clsCrypto.Encrypt("0"); 
                nb.BidDate = cls.StartDate;
                nb.BidStatus = "";
                nb.BidTime = cls.StartTime;
                nb.EventID = cls.EventID;
                nb.EventName = cls.EventName;
                nb.Failed = 0;
                nb.Specifications = cls.Specifications;
                nb.SubEventID = cls.ID;
                nb.SubEventNo = "";
                nb.EventNo = "";
                nb.ID = 0;
                nb.SubEventName = cls.SubLotName;
                nb.UserId = 0;
                nb.UserName = "No Bid";
                nb.MobileNo = "N/A";
                bids.Add(nb);
            }
        }
        
            var a = from b in bids
                    select new { b.ActiveUser, status = H1status
    .Where(x => x.SubEventID == b.SubEventID)
    .Select(x => (bool?)x.c_bidStatus)
    .FirstOrDefault(), b.Quantity, subevent.FirstOrDefault(x => x.ID == b.SubEventID).Unit, Amount = (b.UserName == "" ? "No Bid" : ("Rs." + b.Amount.ToString())), MobileNo = (b.UserName == "" ? "N/A" : (b.MobileNo)), b.CreationDate, b.Specifications, b.StartAmt, b.Delete, b.EventID, b.EventName, b.EventNo, b.SubEventNo, b.Failed, b.ID, b.ModificationDate, b.BidDate, b.BidDateTime, b.BidStatus, BidTime = (b.BidDateTime).ToString("dd-MMM-yyyy hh:mm:ss"), b.SubEventID, b.SubEventName, b.UserId, b.UserName, b.UserSystem, OrgName = getOrgName(registers, b.UserId) };
            lblmsg.Visible = (a.Count() == 0);
            gvdocument.DataSource = a.ToList();
            gvdocument.DataBind();

            printbtn.Visible = (a.Any()) ? true : false;
        
        
    }

    private string getOrgName(List<clsRegister> registers, decimal? userId)
    {
        clsRegister rs = registers.Find(c => c.UserID == userId.Value);
        if (userId == 0)
            return "N/A";
        else
            return rs.OrgName;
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
            if (type.ToLower() != "invigilator" && type.ToLower() != "administrator")
            {
                gvdocument.Columns[11].Visible = false;

            }

            // Apply inline styles to GridView
            gvdocument.HeaderStyle.BackColor = System.Drawing.ColorTranslator.FromHtml("#012b02");
            gvdocument.HeaderStyle.ForeColor = System.Drawing.Color.White;
            gvdocument.HeaderStyle.Font.Bold = true;
            gvdocument.RowStyle.BackColor = System.Drawing.Color.White;
            gvdocument.RowStyle.ForeColor = System.Drawing.Color.Black;
            gvdocument.BorderStyle = BorderStyle.Solid;
            ConvertControlsToText(gvdocument);
            // Render Grid
            gvdocument.RenderControl(hw);

            // Keep full HTML intact (do NOT replace quotes or newlines)
            string gridHTML = sw.ToString();

            // Prepare header
            string header = ClientScripts.getHeaderExcel();
            header = System.Text.RegularExpressions.Regex.Replace(header, "<link.*?>", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            header = header.Replace("_imagepath", "https://globaleauction.com/resources/images/logo_small.png");
            header += "<h1 style='text-align:center;font-family:serif;font-size:25px;color:black;'><u>Bid Result</u></h1>";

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

            // Send to client
            Response.Clear();
            Response.Buffer = true;
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Bidresults_" + System.Text.RegularExpressions.Regex.Replace(ddlevent.SelectedItem.Text, @"[^\w]", "_").Substring(0, Math.Min(30, System.Text.RegularExpressions.Regex.Replace(ddlevent.SelectedItem.Text, @"[^\w]", "_").Length)) + ".xls"));
   
            // Optional: reduce Excel warning
            Response.AddHeader("X-Content-Type-Options", "nosniff");

            // Write and flush
            Response.Write(sb.ToString());
            Response.Flush();
            Response.End();
            //StringWriter sw = new StringWriter();
            //HtmlTextWriter hw = new HtmlTextWriter(sw);
            //gvdocument.AllowPaging = false;
            //Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));
            //gvdocument.RenderControl(hw);
            //string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            //string header = ClientScripts.getHeaderExcel().Replace("_imagepath", "https://globaleauction.com/resources/images/logo_small.png") + "<br />";
            //header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>Bid Result</u></span></h1>";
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
            //Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Bidresults_" + ddlevent.SelectedItem.Text + ".xls"));
            //Response.ContentType = "application/ms-excel";
            //Response.Write(sb);
            //HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while exporting excel file. Please try again later."+ex.InnerException);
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
            gvdocument.Columns[12].Visible = false;
            if (type.ToLower() != "invigilator" && type.ToLower() != "administrator")
            {
                gvdocument.Columns[11].Visible = false;

            }
            ConvertControlsToText(gvdocument);
            gvdocument.RenderControl(hw);
            string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            string header = ClientScripts.getHeader().Replace("_imagepath", Server.MapPath("resources/images/logo.png"));
            header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 18px;color: #df1212;'><u> H1 Report </u></span></h1>";
            StringBuilder sb = new StringBuilder();
            sb.Append(header + "<br/>");
            sb.Append("<style>table {width:750px;} th,td{padding:3px;} th{color:white; border: 1px solid white; background-color:#012b02;;}</style>");
            clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
            string hdr = "<p style='text-align:left;font-family:serif;font-size: 17px;color: black;line-height: 1.5;padding: 0 0 0 100px; '> " +
                                "<b>Organization&nbsp;&nbsp; : </b><span>" + evt.Onbehalf + "</span>" +
                                "<br/><b>Event Name&nbsp;&nbsp;&nbsp; : </b><span>" + ddlevent.SelectedItem.Text + "</span>" +
                                "<br/><b>Event Type &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;: </b><span>" + evt.EventType + "</span>" +
                                "<br/><b>Bid Started At : </b><span>" + evt.Start.ToString("dd-MMM-yyyy hh:mm:ss tt") + "</span>" +
                                "<br/><b>Bid Ended At&nbsp;&nbsp; : </b><span>" + evt.End.ToString("dd-MMM-yyyy hh:mm:ss tt") + "</span>" +
                            "</p>";
            sb.Append(hdr);
            sb.Append(gridHTML);
            //string sg = clsSignature.DefaultSign;
            sb.Append(ClientScripts.getFooter());
            Response.ClearContent();
            Response.ContentType = "application.pdf";
            string eventName = System.Text.RegularExpressions.Regex.Replace(
    ddlevent.SelectedItem.Text,
    @"[^\w\-]",
    "_"
);

            Response.AddHeader(
                "Content-Disposition",
                "attachment; filename=BidResults_" + eventName + ".pdf"
            );
           // Response.AddHeader("content-disposition", "attachment;filename=BidResults_" + ddlevent.SelectedItem.Text + ".pdf");
            //Response.Cache.SetCacheability(HttpCacheability.NoCache);

            StringReader sr = new StringReader(sb.ToString());
            Document pdfDoc = new Document(iTextSharp.text.PageSize.A4, 10f, 10f, 20f, 0f);
            if (chkLandscape.Checked) pdfDoc.SetPageSize(iTextSharp.text.PageSize.A4.Rotate());
            iTextSharp.text.pdf.PdfWriter writer = iTextSharp.text.pdf.PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
            pdfDoc.Open();
            //htmlparser.Parse(sr);
            iTextSharp.tool.xml.XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);
            pdfDoc.Close();
            Response.Write(pdfDoc);
            HttpContext.Current.ApplicationInstance.CompleteRequest();
            Response.Flush();
            Response.End();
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
    protected void gvdocument_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            //if(type.ToLower() != "administrator"&& type.ToLower() != "invigilator")
            //{
            //    gvdocument.Columns[11].Visible = false;
            //}
            if (e.Row.RowType == DataControlRowType.Header)
            {
                clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
                gvdocument.Columns[2].HeaderText = "Item";
                gvdocument.Columns[3].HeaderText = "Quantity";
                gvdocument.Columns[6].HeaderText = "Highest Bid (Rs.)";
                //gvdocument.Columns[7].HeaderText = "Highest Bid (Rs.)";
                if (evt.EventType == "Reverse Auction" || evt.EventType == "Dutch Auction")
                {
                    gvdocument.Columns[6].HeaderText = "Lowest Bid (Rs.)";
                    gvdocument.Columns[11].Visible = false;
                    gvdocument.Columns[12].Visible = false;
                }
                if(evt.EventType == "Forward Auction")
                {
                    gvdocument.Columns[6].HeaderText = "Highest Bid (Rs.)";
                    gvdocument.Columns[11].Visible = true;
                    gvdocument.Columns[12].Visible = true;
                }
                if (evt.AuctionSubType == "Transportation Auction")
                {
                    gvdocument.Columns[2].HeaderText = "Destination";
                    gvdocument.Columns[3].HeaderText = "Types of Truck";
                }
                if (type.ToLower() != "invigilator")
                {
                    gvdocument.Columns[12].Visible = false;
                    
                }
                if (type.ToLower() != "invigilator" && type.ToLower() != "administrator")
                {
                    gvdocument.Columns[11].Visible = false;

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
    protected void gvdocument_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvdocument.PageIndex = e.NewPageIndex;
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));//, ddsortby.SelectedItem.Value, ddorderby.SelectedItem.Value);
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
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
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    private void ConvertControlsToText(Control control)
    {
        for (int i = control.Controls.Count - 1; i >= 0; i--)
        {
            Control child = control.Controls[i];

            if (child is LinkButton)
            {
                LinkButton link = (LinkButton)child;

                Literal literal = new Literal();
                literal.Text = Server.HtmlEncode(link.Text);

                control.Controls.Remove(child);
                control.Controls.AddAt(i, literal);
            }
            else if (child.HasControls())
            {
                ConvertControlsToText(child);
            }
        }
    }

    private string GenerateSecurityDepositEmail(tblH1status emd, clsSubEvent data)
    {
        StringBuilder sb = new StringBuilder();
        
        var sts = emd.c_bidStatus == true ? "Approved" : "Rejected";
        sb.Append(@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {
            font-family: Arial, Helvetica, sans-serif;
            background-color: #f4f6f8;
            margin: 0;
            padding: 20px;
        }

        .container {
            max-width: 700px;
            margin: auto;
            background: #ffffff;
            border: 1px solid #ddd;
        }

        .header {
            background-color: #1f4e78;
            color: #ffffff;
            padding: 18px;
            text-align: center;
            font-size: 20px;
            font-weight: bold;
        }

        .content {
            padding: 25px;
            color: #333333;
            font-size: 14px;
            line-height: 1.6;
        }

        .success {
            background-color: #e8f5e9;
            border: 1px solid #81c784;
            color: #2e7d32;
            padding: 12px;
            margin: 15px 0;
            font-weight: bold;
        }

        table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 15px;
        }

        th {
            background-color: #f1f3f5;
            text-align: left;
            width: 40%;
        }

        th, td {
            border: 1px solid #ddd;
            padding: 10px;
        }
 .approved {
            background-color: #e8f5e9;
            border: 1px solid #66bb6a;
            color: #2e7d32;
            padding: 14px;
            text-align: center;
            font-weight: bold;
            font-size: 16px;
            margin-bottom: 20px;
        }
        .amount {
            font-size: 18px;
            font-weight: bold;
            color: #2e7d32;
        }

        .footer {
            background-color: #f8f9fa;
            padding: 15px;
            text-align: center;
            font-size: 12px;
            color: #777;
        }
    </style>
</head>

<body>

<div class='container'>

    <div class='header'>
        Lot Approval Confirmation
    </div>

    <div class='content'>

        <p>Dear <strong>Sir</strong>,</p>

        <div class='approved'>
            "+HttpUtility.HtmlEncode(data.SubEventName) + @"✓ LOT" + HttpUtility.HtmlEncode(sts) + @" BY CLIENT
        </div>

        <p>
            This is to inform you that the lot "+HttpUtility.HtmlEncode(data.SubEventName) + @" has been <strong>" + HttpUtility.HtmlEncode(sts) + @" by the client</strong>.
            Please find the complete details below.
        </p>


       

        <p style='margin-top:20px;'>
            Kindly verify the above details and take the necessary action
            as per the applicable auction terms and conditions.
        </p>

        <p>
            Regards,<br/>
            <strong>e-Auction Team</strong>
        </p>

    </div>

    <div class='footer'>
        This is an automatically generated email. Please do not reply to this email.
    </div>

</div>

</body>
</html>");

        return sb.ToString();
    }

}