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
using System.Security.Cryptography.X509Certificates;
using iTextSharp.tool.xml;
using NLog;

public partial class EventParticipantStatua : System.Web.UI.Page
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
		if (type.ToLower() == "client"
            || type.ToLower() == "invigilator")
            MasterPageFile = AppDetails.getMasterPage(type);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["CSRFToken"]==null)
            {
                Session["CSRFToken"] = Guid.NewGuid().ToString();
            }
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
            ClientScripts.Alert("An error occurred while loading page. Please try again later.");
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
            ddlevent.DataSource = events./*FindAll(c => c.EventType != "Tenders")*/OrderByDescending(c => c.ID);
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
    {
        //if (ddsubecent.SelectedIndex < 1)
        //{
        //    ClientScripts.Alert("Please Select SubEvent First");
        //    return;
        //}
        List<clsTncAccept> tncs = clsTncAccept.GetList.FindAll(c => c.EventID == EventID);

        clsEvent evt = clsEvent.GetList.Find(c => c.ID == EventID);
        List<clsBid> bidding = clsBid.GetBidsbyId(Convert.ToInt64(EventID));
        List<clsEventPermission> bids = clsEventPermission.GetPermissionbyId(Convert.ToInt64(EventID));
        List<clsRegister> registers = clsRegister.GetList.FindAll(c => c.Delete == 0);
        if (ddsubecent.SelectedIndex != 0)
            bids = bids.FindAll(c => c.SubEventID == Convert.ToInt64(ddsubecent.SelectedItem.Value));
        string ipaddress = "";
        string type = (evt.EventType == "Tenders" ? "Tenders" : "Auctions");
        List<clsQuotation> quotations = clsQuotation.GetList.FindAll(c => c.EventID == evt.ID);
        List<decimal> users = new List<decimal>();
        var data = from b in bids
                   join u in registers on b.UserID.Value equals u.UserID.Value
                   select new { b.EventName, SubEventName = "", SubEventNo = "", Participant = u.Name, Email = u.EmailId, Organization = u.OrgName, Phone = u.CellNumber, Status = getStatus(b.EventID, b.SubEventID, b.UserID, tncs, bidding, quotations, type, out ipaddress), UserSystem = ipaddress };

        if (ddlUsers.SelectedIndex == 0)
            data = from b in bids
                   join u in registers on b.UserID.Value equals u.UserID.Value
                   select new { b.EventName, b.SubEventName, b.SubEventNo, Participant = u.Name, Email = u.EmailId, Organization = u.OrgName, Phone = u.CellNumber, Status = getStatus(b.EventID, b.SubEventID, b.UserID, tncs, bidding, quotations, type, out ipaddress), UserSystem = ipaddress };
        if (ddlStatus.SelectedIndex != 0)
        {
            if (ddlStatus.SelectedIndex == 2)
                data = data.Where(c => c.Status != "Not Joined");
            else
                data = data.Where(c => c.Status == ddlStatus.SelectedItem.Text);
        }
        gvdocument.Columns[1].Visible = true;
        gvdocument.Columns[2].Visible = true;
        gvdocument.Columns[3].Visible = true;

        gvdocument.DataSource = data.Distinct().OrderBy(c => c.SubEventName).OrderBy(c => c.Participant).ToList();
        gvdocument.DataBind();
        if (ddlUsers.SelectedIndex != 0)
        {
            gvdocument.Columns[1].Visible = false;
            gvdocument.Columns[2].Visible = false;
        }
        gvdocument.Columns[3].Visible = false;
        if (evt != null)
        {
            gvdocument.Columns[6].Visible = true;
            string usertype = AppDetails.GetUserType();
            if (usertype != "Administrator")
                gvdocument.Columns[6].Visible = evt.ShowStatus;
        }
        printbtn.Visible = (data.Any()) ? true : false;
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
            BindSubevent();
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
            StringAndInt valid = DscImplementation.VerifyDSC(HiddenField2.Value);
            if (valid.MyInt > 2)
            {
                clsCertificate cc = clsCertificate.GetList.Where(x => x.UserId == Convert.ToInt32(AppDetails.GetActiveUser())).FirstOrDefault();
                if (cc != null && valid.MyString == cc.Alias && valid.certificate == cc.CertificatePath)
                {
                    StringWriter sw = new StringWriter();
                    HtmlTextWriter hw = new HtmlTextWriter(sw);
                    gvdocument.AllowPaging = false;
                    Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));
                    gvdocument.RenderControl(hw);
                    string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
                    string header = ClientScripts.getHeaderExcel().Replace("_imagepath", "https://globaleauction.com/resources/images/logo_small.png") + "<br />";
                    header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>Event Participant Status List</u></span></h1>";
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
                    Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "EventParticipant_" + ddlevent.SelectedItem.Text + "_" + ddsubecent.SelectedItem.Text + ".xls"));
                    Response.ContentType = "application/ms-excel";
                    Response.Write(sb);
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
                else
                {
                    ClientScripts.Alert("DSC not matched");
                    return;
                }
            }
            else
            {
                string message = (valid.MyInt > 1) ? "DSC Invalid" : (valid.MyInt > 0 ? "Please try Again" : "No certificate Found");
                ClientScripts.Alert(message);
                return;
            }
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
        try {
            //StringAndInt valid = DscImplementation.VerifyDSC(HiddenField2.Value);
            //if (valid.MyInt > 2)
            //{
            //    clsCertificate cc = clsCertificate.GetList.Where(x => x.UserId == Convert.ToInt32(AppDetails.GetActiveUser())).FirstOrDefault();
            //    if (cc != null && valid.MyString == cc.Alias && valid.certificate == cc.CertificatePath)
            //    {
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            gvdocument.AllowPaging = false;
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));
            gvdocument.RenderControl(hw);
            string gridHTML = sw.ToString().Replace("\"", "'").Replace(Environment.NewLine, "");

            // Create the PDF content
            string header = ClientScripts.getHeader().Replace("_imagepath", Server.MapPath("resources/images/logo.png")) + "<br />";
            header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>Event Participant Status List</u></span></h1>";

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
            sb.Append(ClientScripts.getFooter());

            // Convert HTML to PDF and store as byte[]
            byte[] pdfBytes;
            using (MemoryStream ms = new MemoryStream())
            {
                Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 20f, 0f);
                pdfDoc.SetPageSize(PageSize.A4.Rotate());
                PdfWriter writer = PdfWriter.GetInstance(pdfDoc, ms);
                pdfDoc.Open();

                using (StringReader sr = new StringReader(sb.ToString()))
                {
                    XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);
                }

                pdfDoc.Close();
                pdfBytes = ms.ToArray();  // Save PDF bytes
            }

            // Convert certificate from Base64 string to X509Certificate2
            //byte[] data = Convert.FromBase64String(HiddenField2.Value);
            //X509Certificate2 cert = new X509Certificate2(data);


            // Sign the generated PDF
            // byte[] signedPdf= DscImplementation.SignPdfFile(cert, pdfBytes);
            Response.ClearContent();
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "attachment;filename=RankAnalysis_" + ddlevent.SelectedItem.Text + "_" + ddsubecent.SelectedItem.Text + ".pdf");
            Response.BinaryWrite(pdfBytes);
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while exporting pdf file. Please try again later.");
        }
    }
        //    else
        //    {
        //        ClientScripts.Alert("DSC not matched");
        //        return;
        //    }
        //}
        //else
        //{
        //    string message = (valid.MyInt > 1) ? "DSC Invalid" : (valid.MyInt > 0 ? "Please try Again" : "No certificate Found");
        //    ClientScripts.Alert(message);
        //    return;
        //}
    //}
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
                gvdocument.Columns[2].HeaderText = "Items";
                if (evt.AuctionSubType == "Transportation Auction")
                {
                    gvdocument.Columns[2].HeaderText = "Destination";
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
        //if (e.Row.RowIndex == -1)
        //    return;

        //if (e.Row.Cells[2].Text == subeventName)
        //    k++;
        //else
        //{
        //    k = 1;
        //    subeventName = e.Row.Cells[2].Text;
        //}
        //if (events == null)
        //    events = clsEvent.GetList;
        //e.Row.Cells[0].Text = (e.Row.RowIndex + 1).ToString();
        //e.Row.Cells[4].Text = k.ToString();
        //clsRegister reg = clsRegister.GetList.Find(a => a.UserID == Convert.ToInt64(e.Row.Cells[6].Text));
        //e.Row.Cells[3].Text = reg.OrgName;
        //if (Session["AA_Type"].ToString().ToLower() == "invigilator")
        //{
        //    clsEvent evt = events.Find(c => c.ID == Convert.ToInt64(e.Row.Cells[7].Text));
        //    if (evt.Encrypted == 1)
        //        e.Row.Cells[3].Text = ((e.Row.RowIndex % 2 == 0) ? clsCrypto.Encrypt(GenralFunction.reverseString(e.Row.Cells[3].Text)) : clsCrypto.Encrypt(e.Row.Cells[3].Text)).Substring(0, 6);
        //    else
        //    {
        //        if (evt.End > DateTime.UtcNow.AddMinutes(330))
        //        {
        //            e.Row.Cells[3].Text = ((e.Row.RowIndex % 2 == 0) ? clsCrypto.Encrypt(GenralFunction.reverseString(e.Row.Cells[3].Text)) : clsCrypto.Encrypt(e.Row.Cells[3].Text)).Substring(0, 6);
        //        }
        //    }
        //}

    }

    protected void gvdocument_RowCreated(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
                gvdocument.Columns[2].HeaderText = "Items";
                if (evt.AuctionSubType == "Transportation Auction")
                {
                    gvdocument.Columns[2].HeaderText = "Destination";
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
