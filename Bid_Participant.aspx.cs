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
using NLog;

public partial class Bid_Participant : System.Web.UI.Page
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
        long user = Convert.ToInt64(AppDetails.GetActiveUser());
        List<clsEvent> even = new List<clsEvent>();
        var permitIDs = clsEventPermission.GetEventIdsForUser(user);
        Events = Events.FindAll(c => permitIDs.Contains(c.ID));
        return Events;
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
            ddlevent.DataSource = events/*.FindAll(c => c.EventType != "Tenders")*/.OrderByDescending(c => c.ID);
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
            ClientScripts.Alert("An error occurred while binding the data. Please try again later.");
        }
    }

    public void Bindgrid(long EventID)
    {
        //if (ddsubecent.SelectedIndex < 1)
        //{
        //    ClientScripts.Alert("Please Select SubEvent First");
        //    return;
        //}
        clsEvent evt = clsEvent.GetList.Find(c => c.ID == EventID);
        List<clsBid> bidding = new List<clsBid>();
        List<clsBid> bids = clsBid.GetBidsbyId(Convert.ToInt64(EventID));
        List<clsQuotation> quotes = clsQuotation.GetList.FindAll(c => c.EventID == EventID);
        List<clsRegister> registers = clsRegister.GetList;
        if (evt.EventType == "Tenders")
        {
            if (ddsubecent.SelectedIndex != 0)
                quotes = quotes.FindAll(c => c.SubEventID == Convert.ToInt64(ddsubecent.SelectedItem.Value));

            List<decimal> users = new List<decimal>();
            var data = from b in quotes
                       join u in registers on b.UserId.Value equals u.UserID.Value
                       select new { b.EventName, b.EventNo, SubEventNo = "", SubEventName = "", Participant = u.Name, Email = u.EmailId, Organization = u.OrgName, Phone = u.CellNumber };
            if (ddlUsers.SelectedIndex == 0)
                data = from b in quotes
                       join u in registers on b.UserId.Value equals u.UserID.Value
                       select new { b.EventName, b.EventNo, b.SubEventNo, b.SubEventName, Participant = u.Name, Email = u.EmailId, Organization = u.OrgName, Phone = u.CellNumber };

            gvdocument.Columns[1].Visible = true;
            gvdocument.DataSource = data.Distinct().OrderBy(c => c.Participant).OrderBy(c => c.SubEventNo).ToList();
            gvdocument.DataBind();
            printbtn.Visible = (data.Any()) ? true : false;
        }
        else
        { 
            if (ddsubecent.SelectedIndex != 0)
                bids = bids.FindAll(c => c.SubEventID == Convert.ToInt64(ddsubecent.SelectedItem.Value));

            List<decimal> users = new List<decimal>();
            var data = from b in bids
                       join u in registers on b.UserId.Value equals u.UserID.Value
                       select new { b.EventName, b.EventNo, SubEventNo = "", SubEventName = "", Participant = u.Name, Email = u.EmailId, Organization = u.OrgName, Phone = u.CellNumber };
            if (ddlUsers.SelectedIndex == 0)
                data = from b in bids
                       join u in registers on b.UserId.Value equals u.UserID.Value
                       select new { b.EventName, b.EventNo, b.SubEventNo, b.SubEventName, Participant = u.Name, Email = u.EmailId, Organization = u.OrgName, Phone = u.CellNumber };

            gvdocument.Columns[1].Visible = true;
            gvdocument.DataSource = data.Distinct().OrderBy(c => c.Participant).OrderBy(c => c.SubEventNo).ToList();
            gvdocument.DataBind();
            printbtn.Visible = (data.Any()) ? true : false;
        }
        gvdocument.Columns[2].Visible = true;
        gvdocument.Columns[1].Visible = true;
        
        if (ddlUsers.SelectedIndex != 0)
        {
            gvdocument.Columns[2].Visible = false;
            gvdocument.Columns[1].Visible = false;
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
            BindSubevent();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading sub events. Please try again later.");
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
            header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>Bid Participant Report</u></span></h1>";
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
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "BidParticipant_" + ddlevent.SelectedItem.Text + "_" + ddsubecent.SelectedItem.Text + ".xls"));
            Response.ContentType = "application/ms-excel";
            Response.Write(sb);
            HttpContext.Current.ApplicationInstance.CompleteRequest();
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
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));
            gvdocument.RenderControl(hw);
            string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            string header = ClientScripts.getHeader().Replace("_imagepath", Server.MapPath("resources/images/logo.png")) + "<br />";
            header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>Bid Participant Report</u></span></h1>";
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
            Response.AddHeader("content-disposition", "attachment;filename=BidParticipant" + ddlevent.SelectedItem.Text + "_" + ddsubecent.SelectedItem.Text + ".pdf");
            //Response.Cache.SetCacheability(HttpCacheability.NoCache);
            StringReader sr = new StringReader(sb.ToString());
            iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 10f, 10f, 20f, 0f);
            //if (chkLandscape.Checked) pdfDoc.SetPageSize(iTextSharp.text.PageSize.A4.Rotate());
            pdfDoc.SetPageSize(iTextSharp.text.PageSize.A4.Rotate());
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
                clsEvent et = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
                if (et != null)
                {
                    gvdocument.Columns[2].HeaderText = "Items";
                    if (et.AuctionSubType == "Transportation Request")
                        gvdocument.Columns[2].HeaderText = "Destination";
                }
            }
            if (e.Row.RowIndex == -1)
                return;

            if (e.Row.Cells[2].Text == subeventName)
                k++;
            else
            {
                k = 1;
                subeventName = e.Row.Cells[2].Text;
            }
            if (events == null)
                events = clsEvent.GetList;
            e.Row.Cells[0].Text = (e.Row.RowIndex + 1).ToString();
            e.Row.Cells[4].Text = k.ToString();
            clsRegister reg = clsRegister.GetList.Find(a => a.UserID == Convert.ToInt64(e.Row.Cells[6].Text));
            e.Row.Cells[3].Text = reg.OrgName;
            string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
            if (string.IsNullOrEmpty(type))
            {
                var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
                type = rg.UserType;
            }
            if (type.ToLower() == "invigilator")
            {
                clsEvent evt = events.Find(c => c.ID == Convert.ToInt64(e.Row.Cells[7].Text));
                if (evt.Encrypted == 1)
                    e.Row.Cells[3].Text = ((e.Row.RowIndex % 2 == 0) ? clsCrypto.Encrypt(GenralFunction.reverseString(e.Row.Cells[3].Text)) : clsCrypto.Encrypt(e.Row.Cells[3].Text)).Substring(0, 6);
                else
                {
                    if (evt.End > DateTime.UtcNow.AddMinutes(330))
                    {
                        e.Row.Cells[3].Text = ((e.Row.RowIndex % 2 == 0) ? clsCrypto.Encrypt(GenralFunction.reverseString(e.Row.Cells[3].Text)) : clsCrypto.Encrypt(e.Row.Cells[3].Text)).Substring(0, 6);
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

    protected void gvdocument_RowDataBound1(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                clsEvent et = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
                if (et != null)
                {
                    gvdocument.Columns[2].HeaderText = "Items";
                    if (et.AuctionSubType == "Transportation Auction")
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
