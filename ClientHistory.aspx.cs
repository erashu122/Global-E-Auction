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
using System.Data;
using NLog;

public partial class ClientHistory : System.Web.UI.Page
{
    //static clsBid[] arraybid;
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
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
                //Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value),ddsortby.SelectedItem.Value,ddorderby.SelectedItem.Value);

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
            //if (Session["AA_Type"].ToString().ToLower() != "administrator1")
            //events = GetUserEvents(events);
             List<string> Companies = events.FindAll(c => c.EventType != "Tenders").Select(c => c.Onbehalf).Distinct().OrderBy(c => c).ToList();
            ddlCompany.DataSource = Companies;
            //ddlevent.DataTextField = "EventName";
            //ddlevent.DataValueField = "ID";
            ddlCompany.DataBind();
            ddlCompany.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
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
        clsEvent evt = clsEvent.GetList.Find(c => c.ID == EventID);
        List<clsBid> bids = clsBid.GetBidsbyId(Convert.ToInt64(EventID));
        if (ddlevent.SelectedIndex != 0)
            bids = bids.FindAll(c => c.EventID == EventID);

        
        List<clsSubEvent> ses = clsSubEvent.GetList.FindAll(c => c.EventID == Convert.ToInt64(ddlevent.SelectedItem.Value));
        
        var a = (from se in ses
                                 join b in bids on se.ID equals b.SubEventID
                                 select new { SL = (ses.FindIndex(c => c.ID == se.ID) + 1), se.SubEventNo, se.SubEventName, Price = se.StartValue, se.Quantity, bidAmt = b.Amount, bidDate = b.BidDateTime.ToString("dd-MMM-yyyy hh:mm:ss") }).OrderBy(c => c.SL).ThenBy(c => Convert.ToDateTime(c.bidDate)).ToList();
        //bids.OrderBy(c => c.SubEventName).ThenBy(c => c.BidDateTime).ToList();
        gvdocument.DataSource = a.ToList();
        gvdocument.DataBind();
        printbtn.Visible = (a.Any()) ? true : false;
    }
    public void BindSubevent()
    {
        try
        {
            List<clsEvent> _subevent = clsEvent.GetList.FindAll(c => c.Onbehalf == ddlCompany.SelectedItem.Text);

            ddlevent.DataSource = _subevent;
            ddlevent.DataTextField = "EventName";
            ddlevent.DataValueField = "ID";
            ddlevent.DataBind();
            ddlevent.Items.Insert(0, (new System.Web.UI.WebControls.ListItem("Event", "0")));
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
        BindSubevent();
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
            header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>Client Wise History</u></span></h1>";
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
            string filename = MakeValidFileName("Bidlog_" + ddlCompany.SelectedItem.Text + "_" + ddlevent.SelectedItem.Text + ".xls");
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", filename));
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
            header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>Client Wise History</u></span></h1>";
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
            string filename = MakeValidFileName("Bidlogs_" + ddlCompany.SelectedItem.Text + "_" + ddlevent.SelectedItem.Text + ".pdf");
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
            ClientScripts.Alert("An error occurred while exporting pdf file. Please try again later.");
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
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }

    }
    List<clsRegister> registers;
    List<clsEvent> events;
    protected void gvdocument_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.Header)
        //{
        //    clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
        //    gvdocument.Columns[2].HeaderText = "Items";
        //    if (evt.AuctionSubType == "Transportation Auction")
        //        gvdocument.Columns[2].HeaderText = "Destination";
        //}
        //if (e.Row.RowIndex == -1)
        //    return;
        ////e.Row.Cells[1].Text = (e.Row.RowIndex + 1).ToString();
        //e.Row.Cells[9].Text = Status(e.Row.Cells[9].Text);
        //if (registers == null)
        //    registers = clsRegister.GetList;
        //if (events == null)
        //    events = clsEvent.GetList;
        //clsRegister reg = registers.Find(a => a.UserID == Convert.ToInt64(e.Row.Cells[10].Text));
        //if (reg != null)
        //{
        //    e.Row.Cells[5].Text = reg.OrgName;
        //    e.Row.Cells[6].Text = reg.EmailId;
        //    e.Row.Cells[3].Text = "Rs." + e.Row.Cells[3].Text;
        //}
        //if (Session["AA_Type"].ToString().ToLower() == "invigilator")
        //{
        //    clsEvent evt = events.Find(c => c.ID == Convert.ToInt64(e.Row.Cells[10].Text));
        //    if (evt.Encrypted == 1)
        //    {
        //        e.Row.Cells[5].Text = ((e.Row.RowIndex % 2 == 0) ? clsCrypto.Encrypt(GenralFunction.reverseString(e.Row.Cells[5].Text)) : clsCrypto.Encrypt(e.Row.Cells[5].Text)).Substring(0, 6);
        //        e.Row.Cells[6].Text = ((e.Row.RowIndex % 2 == 0) ? clsCrypto.Encrypt(GenralFunction.reverseString(e.Row.Cells[6].Text)) : clsCrypto.Encrypt(e.Row.Cells[6].Text)).Substring(0, 6);
        //    }
        //    else
        //    {
        //        if (evt.End > DateTime.UtcNow.AddMinutes(330))
        //        {
        //            e.Row.Cells[5].Text = ((e.Row.RowIndex % 2 == 0) ? clsCrypto.Encrypt(GenralFunction.reverseString(e.Row.Cells[5].Text)) : clsCrypto.Encrypt(e.Row.Cells[5].Text)).Substring(0, 6);
        //            e.Row.Cells[6].Text = ((e.Row.RowIndex % 2 == 0) ? clsCrypto.Encrypt(GenralFunction.reverseString(e.Row.Cells[6].Text)) : clsCrypto.Encrypt(e.Row.Cells[6].Text)).Substring(0, 6);
        //        }
        //    }
        //}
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
                    Bindgrid(Convert.ToInt64(bid.EventID.Value));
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
