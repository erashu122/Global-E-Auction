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


public partial class tenderCompare : System.Web.UI.Page
{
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
                //Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
    /*protected List<clsEvent> GetUserEvents(List<clsEvent> Events, string user)
    {
        
        List<clsEvent> even = new List<clsEvent>();
        List<clsEventPermission> eventPermission = clsEventPermission.GetList;
        Events = Events.FindAll(c => eventPermission.FindAll(a => a.UserID == Convert.ToInt64(user)).Select(a => a.EventID).Contains(c.ID));
        return Events;
    }*/
    public void Bindevent()
    {
        try
        {
            string user = AppDetails.GetActiveUser();
            List<clsEvent> Events = clsEvent.GetList;

            ddlevent.DataSource = Events.FindAll(c => c.EventType != "Tenders").OrderByDescending(c => c.ID).ToList();
            ddlevent.DataTextField = "EventName";
            ddlevent.DataValueField = "ID";
            ddlevent.DataBind(); 
            
            ddlTender.DataSource = Events.FindAll(c => c.EventType == "Tenders").OrderByDescending(c => c.ID).ToList();
            ddlTender.DataTextField = "EventName";
            ddlTender.DataValueField = "ID";
            ddlTender.DataBind();
            ddlTender.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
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
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value), Convert.ToInt64(ddlTender.SelectedItem.Value));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    public void Bindgrid(long EventID, long TenderID)
    {
        List<clsBid> bids = new List<clsBid>();
        List<clsQuotation> quotes = new List<clsQuotation>();
        List<clsSubEvent> subevents = clsSubEvent.GetList;
        List<clsSubEvent> auction = subevents.FindAll(c => c.EventID == EventID);
        List<clsSubEvent> tender = subevents.FindAll(c => c.EventID == TenderID);

        int i = 0;
        clsEvent evt = clsEvent.GetList.Find(c => c.ID == EventID);
        clsEvent tndr = clsEvent.GetList.Find(c => c.ID == TenderID);
		string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
		if (string.IsNullOrEmpty(type))
		{
			var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
			type = rg.UserType;
		}
		string usertype = type.ToLower();
        string userid = AppDetails.GetActiveUser();
        List<clsBid> allBids = clsBid.GetList;
        List<clsQuotation> allQuotes = clsQuotation.GetList;
        List<clsRegister> registers = clsRegister.GetList;
        foreach (clsSubEvent cls in auction)
        {
            List<clsBid> clbid = allBids;
            clbid = clbid.FindAll(c => c.SubEventID == cls.ID);
            clbid = ((cls.SubEventType == "Reverse Auction") ? clbid.OrderBy(c => c.Amount) : clbid.OrderByDescending(c => c.Amount)).ToList();

            if (clbid.Count() > 0)
                bids.Add(clbid[0]);
        }
        foreach (clsSubEvent cls in tender)
        {
            List<clsQuotation> clbid = allQuotes;
            clbid = clbid.FindAll(c => c.SubEventID == cls.ID);
            clbid = clbid.OrderByDescending(c => c.Amount).ToList();

            if (clbid.Count() > 0)
                quotes.Add(clbid[0]);
        }
        List<compareClass> a = (from b in bids
                                join t in auction on b.SubEventID.Value equals t.ID
                                join r in registers on b.UserId equals r.UserID
                                select new compareClass { SerialNo = t.SerialNo.Value, EventNo = b.EventNo, SubEventNo =  b.SubEventNo, UserSystem = b.UserSystem, Specification = t.Specifications, ActiveUser = b.ActiveUser, UserName = b.UserName, Amount = (b.Amount.ToString()), BidTime = (b.BidDateTime).ToString("dd-MMM-yyyy hh:mm:ss"), SubEventID = b.SubEventID.Value, SubEventName = t.SubLotName, OrgName = r.OrgName }).ToList();

        List<compareClass> z = (from q in quotes
                                join t in tender on q.SubEventID.Value equals t.ID
                                join r in registers on q.UserId equals r.UserID
                                select new compareClass { SerialNo = t.SerialNo.Value, EventNo = q.EventNo, SubEventNo = q.SubEventNo, UserSystem = q.UserSystem, Specification = t.Specifications, ActiveUser = q.ActiveUser, UserName = q.UserName, Amount = (q.Amount.ToString()), BidTime = (q.QuoteDateTime).ToString("dd-MMM-yyyy hh:mm:ss"), SubEventID = q.SubEventID.Value, SubEventName = t.SubLotName, OrgName = r.OrgName }).ToList();
        System.Data.DataTable dat = new System.Data.DataTable();
        dat.Columns.Add("lot");
        dat.Columns.Add("LotNo");
        dat.Columns.Add("SubEventNo");
        dat.Columns.Add("SubEventName");
        dat.Columns.Add("SubLotNo");
        dat.Columns.Add("SubLotName");
        dat.Columns.Add("AUserName");
        dat.Columns.Add("AOrganisationName");
        dat.Columns.Add("AAmount");
        dat.Columns.Add("ALastBidTime");
        dat.Columns.Add("TUserName");
        dat.Columns.Add("TOrganisationName");
        dat.Columns.Add("TAmount");
        dat.Columns.Add("TLastBidTime");
        dat.Columns.Add("wAmount");
        dat.Columns.Add("wUserName");
        int cnt = 1;
        foreach (compareClass c in a)
        {
            compareClass dd = z.Find(d => d.SerialNo == c.SerialNo);

            if (dd != null)
            {
                System.Data.DataRow dr = dat.NewRow();
                dr["lot"] = c.SubEventName;
                dr["LotNo"] = c.EventNo;
                dr["SubEventNo"] = c.SubEventNo;
                dr["SubEventName"] = c.Specification;
                dr["SubLotNo"] = dd.SubEventNo;
                dr["SubLotName"] = dd.SubEventName;
                dr["AUserName"] = c.UserName;
                dr["AOrganisationName"] = c.OrgName;
                dr["AAmount"] = "Rs. " + c.Amount;
                dr["ALastBidTime"] = c.BidTime;
                dr["TUserName"] = dd.UserName;
                dr["TOrganisationName"] = dd.OrgName;
                dr["TAmount"] = "Rs. " + dd.Amount;
                dr["TLastBidTime"] = dd.BidTime;
                dr["wUserName"] = (Convert.ToDouble(dd.Amount) > Convert.ToDouble(c.Amount) ? dd.OrgName : c.OrgName);
                dr["wAmount"] = "Rs. " + (Convert.ToDouble(dd.Amount) > Convert.ToDouble(c.Amount) ? dd.Amount : c.Amount);
                dat.Rows.Add(dr);
                cnt++;
            }
            else
            {
                System.Data.DataRow dr = dat.NewRow();
                dr["lot"] = c.SubEventName;
                dr["LotNo"] = c.EventNo;
                dr["SubEventNo"] = c.SubEventNo;
                dr["SubLotNo"] = "";
                dr["SubEventName"] = c.Specification;
                dr["SubLotName"] = "N/A";
                dr["AUserName"] = c.UserName;
                dr["AOrganisationName"] = c.OrgName;
                dr["AAmount"] = "Rs. " + c.Amount;
                dr["ALastBidTime"] = c.BidTime;
                dr["TUserName"] = "N/A";
                dr["TOrganisationName"] = "N/A";
                dr["TAmount"] = "N/A";
                dr["TLastBidTime"] = "N/A";
                dr["wUserName"] = c.OrgName;
                dr["wAmount"] = "Rs. " + c.Amount.ToString();
                dat.Rows.Add(dr);
            }
        }

        List<compareClass> rem = z.FindAll(c => !a.Select(d => d.SerialNo).Contains(c.SerialNo));
        foreach(compareClass r in rem)
        {
            System.Data.DataRow dr = dat.NewRow();
            dr["lot"] = r.SubEventName;
            dr["LotNo"] = r.EventNo;
            dr["SubEventNo"] = r.SubEventNo;
            dr["SubLotNo"] = "";
            dr["SubEventName"] = r.Specification;
            dr["SubLotName"] = r.Specification;
            dr["AUserName"] = "N/A";
            dr["AOrganisationName"] = "N/A";
            dr["AAmount"] =  "N/A";
            dr["ALastBidTime"] = "N/A";
            dr["TUserName"] = r.UserName;
            dr["TOrganisationName"] = r.OrgName;
            dr["TAmount"] = "Rs. " + r.Amount;
            dr["TLastBidTime"] = r.BidTime;
            dr["wUserName"] = r.OrgName;
            dr["wAmount"] = "Rs. " + r.Amount.ToString();
            dat.Rows.Add(dr);
        }
        dat.DefaultView.Sort = "lot ASC";
        gvdocument.DataSource = dat;
        gvdocument.DataBind();
    }

    protected void btnexcel_Click(object sender, EventArgs e)
    {
        try
        {
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            gvdocument.AllowPaging = false;
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value), Convert.ToInt64(ddlTender.SelectedItem.Value));//, ddsortby.SelectedItem.Value, ddorderby.SelectedItem.Value);
            gvdocument.RenderControl(hw);
            string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            string header = ClientScripts.getHeaderExcel().Replace("_imagepath", Server.MapPath("resources/images/logo.png")); ;
            clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
            StringBuilder sb = new StringBuilder();
            sb.Append(header + "<br/>");
            sb.Append("<p><b>Organisation</b> : " + evt.Onbehalf + "</p><br />");
            sb.Append("<p><b>Bid Started At</b> : " + evt.Start.ToString("dd-MMM-yyyy hh:mm") + "       <b>Bid Ended At</b> : " + evt.End.ToString("dd-MMM-yyyy hh:mm") + "</p><br/><br/>");
            sb.Append(gridHTML);
            sb.Append(ClientScripts.getFooter());
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "ComparisonResults_" + ddlevent.SelectedItem.Text + ".xls"));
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
            clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            gvdocument.Columns[5].Visible = false;
            gvdocument.Columns[6].Visible = false;
            gvdocument.Columns[9].Visible = false;
            gvdocument.Columns[10].Visible = false;
            gvdocument.AllowPaging = false;
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value), Convert.ToInt64(ddlTender.SelectedItem.Value));//, ddsortby.SelectedItem.Value, ddorderby.SelectedItem.Value);
            gvdocument.RenderControl(hw);

            string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            string header = ClientScripts.getHeader().Replace("_imagepath", Server.MapPath("resources/images/logo.png"));
            StringBuilder sb = new StringBuilder();
            sb.Append(header + "<br/>");
            sb.Append("<p><b>Organisation</b> : " + evt.Onbehalf + "</p><br />");
            sb.Append("<p><b>Bid Started At</b> : " + evt.Start.ToString("dd-MMM-yyyy hh:mm") + "       <b>Bid Ended At</b> : " + evt.End.ToString("dd-MMM-yyyy hh:mm") + "</p><br/><br/>");

            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value), Convert.ToInt64(ddlTender.SelectedItem.Value));
            sb.Append(ClientScripts.getFooter());
            Response.ClearContent();
            Response.ContentType = "application.pdf";
            Response.AddHeader("content-disposition", "attachment;filename=ComparisonResults_" + ddlevent.SelectedItem.Text + ".pdf");
            //Response.Cache.SetCacheability(HttpCacheability.NoCache);
            gvdocument.Columns[5].Visible = true;
            gvdocument.Columns[6].Visible = true;
            gvdocument.Columns[9].Visible = true;
            gvdocument.Columns[10].Visible = true;

            StringReader sr = new StringReader(sb.ToString());

            iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(PageSize.A4, 10f, 10f, 100f, 0f);

            pdfDoc.SetPageSize(iTextSharp.text.PageSize.A4.Rotate());
            HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
            PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
            pdfDoc.Open();
            htmlparser.Parse(sr);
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
    protected void gvdocument_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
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
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value), Convert.ToInt64(ddlTender.SelectedItem.Value));//, ddsortby.SelectedItem.Value, ddorderby.SelectedItem.Value);
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
}
public class compareClass
{
    public int SerialNo { get; set; }
    public string ActiveUser { get; set; }
    public string UserName { get; set; }
    public string Amount { get; set; }
    public string BidTime { get; set; }
    public decimal SubEventID { get; set; }
    public string SubEventName { get; set; }
    public string OrgName { get; set; }
    public string EventNo { get; set; }
    public string SubEventNo { get; set; }
    public string UserSystem { get; set; }
    public string Specification { get; set; }
}