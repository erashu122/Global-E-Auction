using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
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


public partial class ReservedBidDIff : System.Web.UI.Page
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
            ddlevent.DataSource = Events.FindAll(c => c.EventType != "Tenders").OrderByDescending(c => c.ID).ToList();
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
        List<clsBid> bids = new List<clsBid>();
        List<clsSubEvent> subevent = clsSubEvent.GetList.FindAll(c => c.EventID == EventID);
        int i = 0;
        List<clsBid> clbids = clsBid.GetList;//.FindAll(c => c.SubEventID == cls.ID);
        foreach (clsSubEvent cls in subevent)
        {
            string order = "";

            List<clsBid> clbid = clbids.FindAll(c => c.SubEventID == cls.ID);
            if (cls.SubEventType == "Reverse Auction")
                clbid = clbid.OrderBy(c=>c.Amount).ToList();
            else
                clbid = clbid.OrderByDescending(c => c.Amount).ToList();
                
            if (clbid.Count() > 0)
            {
				string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
				if (string.IsNullOrEmpty(type))
				{
					var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
					type = rg.UserType;
				}
				if (type.ToLower() == "invigilator")
                {
                    if (i % 2 == 0)
                        clbid[0].UserName = clsCrypto.Encrypt(GenralFunction.reverseString(clbid[0].UserName));
                    else
                        clbid[0].UserName = clsCrypto.Encrypt(clbid[0].UserName);
                    i = (i + 1) % 2;
                }
                if (type.ToLower() == "customer")
                {
                    if (clbid[0].UserId == Convert.ToInt64(AppDetails.GetActiveUser()))
                        bids.Add(clbid[0]);
                }
                else
                    bids.Add(clbid[0]);
            }
        }
        gvdocument.Columns[8].Visible = true;
        gvdocument.Columns[9].Visible = true;
        gvdocument.Columns[10].Visible = true;
        gvdocument.DataSource = bids;
        printbtn.Visible = (bids.Any()) ? true : false; 
        gvdocument.DataBind();
        gvdocument.Columns[8].Visible = false;
        gvdocument.Columns[9].Visible = false;
        gvdocument.Columns[10].Visible = false;
    }

    protected void btnexcel_Click(object sender, EventArgs e)
    {
        try
        {
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            gvdocument.AllowPaging = false;
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));//, ddsortby.SelectedItem.Value, ddorderby.SelectedItem.Value);
            gvdocument.RenderControl(hw);
            string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            string header = ClientScripts.getHeaderExcel().Replace("_imagepath", Server.MapPath("resources/images/logo.png"));
            header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>Reserve Bid Price Comparison</u></span></h1>";
            StringBuilder sb = new StringBuilder();
            sb.Append(header);
            sb.Append(gridHTML);
            sb.Append(ClientScripts.getFooter());

            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Bidresults_" + ddlevent.SelectedItem.Text + ".xls"));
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
            header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>Reserve Bid Price Comparison</u></span></h1>";
            StringBuilder sb = new StringBuilder();
            sb.Append(header + "<br/>");
            sb.Append("<style>table {width:750px;} th,td{padding:3px;} th{color:white; border: 1px solid white; background-color:#012b02;;}</style>");
            clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
            /* string hdr = "<p style='text-align:left;font-family:serif;font-size: 20px;color:black'> " +
                                 "<b>Organization&nbsp;&nbsp; : </b><span style='color:blue'>" + evt.Onbehalf + "</span>" +
                                 "<br/><b>Event Name&nbsp;&nbsp;&nbsp; : </b><span style='color:blue'>" + ddlevent.SelectedItem.Text + "</span>" +
                                 "<br/><b>Event Type &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;: </b><span style='color:blue'>" + evt.EventType + "</span>" +
                                 "<br/><b>Bid Started At : </b><span style='color:blue'>" + evt.Start.ToString("dd-MMM-yyyy hh:mm:ss tt") + "</span>" +
                                 "<br/><b>Bid Ended At&nbsp;&nbsp; : </b><span style='color:blue'>" + evt.End.ToString("dd-MMM-yyyy hh:mm:ss tt") + "</span>" +
                             "</p>";*/
            //sb.Append(hdr);
            sb.Append(gridHTML);
            sb.Append(ClientScripts.getFooter());

            Response.ClearContent();
            Response.ContentType = "application.pdf";
            Response.AddHeader("content-disposition", "attachment;filename=BidResults_" + ddlevent.SelectedItem.Text + ".pdf");
            //Response.Cache.SetCacheability(HttpCacheability.NoCache);

            StringReader sr = new StringReader(sb.ToString());

            iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(PageSize.A4, 10f, 10f, 100f, 0f);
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
            if (log != null)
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
}