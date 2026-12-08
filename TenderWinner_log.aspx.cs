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


public partial class TenderWinner_log : System.Web.UI.Page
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
                lblmsg.Visible = false;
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
			string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
			if (string.IsNullOrEmpty(type))
			{
				var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
				type = rg.UserType;
			}
            List<clsEvent> Events = clsEvent.GetList;

            if (type.ToLower() != "administrator" && type.ToLower() != "client")
                Events = GetUserEvents(Events, user);
            if (type.ToLower() == "customer")
                Events = Events.FindAll(c => c.ResultStart <= SystemDetails.IndiaNow && c.ResultEnd >= SystemDetails.IndiaNow);
            if (Events.Count < 0)
            {
                ClientScripts.Alert("No Event is published yet. Please confirm timings of publishing result with Global e-Auction.");
                Response.Redirect("login.aspx",false);
            }
            ddlevent.DataSource = Events.FindAll(c => c.EventType == "Tenders").OrderByDescending(c => c.ID).ToList(); 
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
		string usertype = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
		if (string.IsNullOrEmpty(usertype))
		{
			var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
			usertype = rg.UserType;
		}
        List<clsQuotation> bids = new List<clsQuotation>();
        List<clsSubEvent> subevent = clsSubEvent.GetList.FindAll(c => c.EventID == EventID);
        int i = 0;

        clsEvent evt = clsEvent.GetList.Find(c => c.ID == EventID);
        if ((evt.End.CompareTo(SystemDetails.IndiaNow) > 0) && (usertype != "administrator"))
        {
            ClientScripts.Alert("Results have not been prepared yet. Please Wait until the event ends");
            return;
        }
        try
        {
            if (usertype != "administrator")
            {
                DateTime inspdt;
                if (DateTime.TryParse(evt.InspectionDate, out inspdt))
                {
                    if (inspdt.CompareTo(SystemDetails.IndiaNow) > 0)
                    {
                        ClientScripts.Alert("Results will not be revealed before inspection date");
                        return;
                    }
                }
                else
                {
                    ClientScripts.Alert("Unable to Get Inspection date. Please Contact to Administrator");
                    return;
                }
            }
        }
        catch (Exception ex) { logger.Error(ex.Message + ex.InnerException); }
        clsQuotation nb = new clsQuotation();
        long activeuser = Convert.ToInt64(AppDetails.GetActiveUser());
        List<clsQuotation> qts = clsQuotation.GetList;
        foreach (clsSubEvent cls in subevent)
        {
            List<clsQuotation> clbid = qts.FindAll(c => c.SubEventID == cls.ID).OrderByDescending(c => c.Amount).ToList();
            if (clbid.Count() > 0)
            {
                if (usertype == "invigilator")
                {
                    clbid[0].UserName = clsCrypto.Encrypt((i == 0) ? GenralFunction.reverseString(clbid[0].UserName) : clbid[0].UserName).Substring(1, 10);
                    i = (i + 1) % 2;
                }
                if (usertype == "customer" || usertype == "premiumuser")
                {
                    if (clbid[0].UserId == activeuser)
                        bids.Add(clbid[0]);
                }
                else
                    bids.Add(clbid[0]);
            }
            else
            {
                if (usertype == "customer" || usertype == "premiumuser")
                    continue;

                nb = new clsQuotation();
                nb.Amount = 0;
                nb.QuoteDate = cls.StartDate;
                nb.QuoteStatus = "";
                nb.QuoteTime = new TimeSpan(0);
                nb.EventID = cls.EventID;
                nb.EventName = cls.EventName;
                nb.Failed = 0;
                nb.Quantity = cls.Quantity;
                nb.Specifications = cls.Specifications;
                nb.SubEventID = cls.ID;
                nb.EventNo = "";
                nb.SubEventNo = "";
                nb.SubEventName = cls.SubLotName;
                nb.UserId = 0;
                nb.UserName = "No Quotes";
                bids.Add(nb);
            }
        }
        List<clsRegister> registers = clsRegister.GetList;
        var a = from b in bids
                select new {b.EventNo, b.SubEventNo, b.ActiveUser, b.Quantity, b.Amount, b.CreationDate, b.Delete, b.EventID, b.EventName, b.Specifications, b.Failed, b.ID, b.ModificationDate, b.QuoteDate, b.QuoteDateTime, b.QuoteStatus, b.QuoteTime, b.SubEventID, b.SubEventName, b.UserId, b.UserName, b.UserSystem, OrgName = getOrgName(registers, b.UserId) };
        lblmsg.Visible = (a.Count() == 0);
        gvdocument.DataSource = a.ToList();
        gvdocument.DataBind();
        printbtn.Visible = (a.Any()) ? true : false;
    }
    private string getOrgName(List<clsRegister> registers, decimal? userId)
    {
        clsRegister rs = clsRegister.GetList.Find(c => c.UserID == userId.Value);
        if (rs == null)
            return "No Quotes";
        else
            return rs.OrgName;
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
            string header = ClientScripts.getHeaderExcel().Replace("_imagepath", "https://globaleauction.com/resources/images/logo_small.png") + "<br />";
            header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>One Bid Auction Result</u></span></h1>";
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
            sb.Append(ClientScripts.getFooter()); Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "OnebidauctionResults_" + ddlevent.SelectedItem.Text + ".xls"));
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
            header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>One Bid Auction Result</u></span></h1>";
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
            Response.AddHeader("content-disposition", "attachment;filename=OnebidauctionResults_" + ddlevent.SelectedItem.Text + ".pdf");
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
    protected void gvdocument_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowIndex == -1)
                return;
            e.Row.Cells[0].Text = (e.Row.RowIndex + 1).ToString();
            e.Row.Cells[5].Text = "Rs." + e.Row.Cells[5].Text;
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
}