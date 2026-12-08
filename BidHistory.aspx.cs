using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;

public partial class BidHistory : System.Web.UI.Page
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
                Bindgrid(0, "", "");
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
    public void Bindgrid(long EventID, string SortBy, string OrderBy)
    {

        List<clsBid> bids = clsBid.GetListAll;
        //bids = bids.FindAll(c => c.SubEventID == Convert.ToInt64(ddsubecent.SelectedItem.Value));
        if (chkDate.Checked && txtFromDate.Value!="" && txtToDate.Value!="")
            bids = bids.FindAll(c => c.BidDate.Value.Date >= Convert.ToDateTime(txtFromDate.Value) && c.BidDate.Value.Date <= Convert.ToDateTime(txtToDate.Value));

        switch (SortBy)
        {
            case "Amount": 
                bids = (OrderBy.ToLower() == "asc" ? bids.OrderBy(c => c.Amount) : bids.OrderByDescending(c => c.Amount)).ToList();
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

        gvdocument.DataSource = bids.OrderBy(c => c.EventID).ThenBy(c => c.SubEventID).ThenBy(c => c.BidDateTime).ToList();
        gvdocument.DataBind();
        printbtn.Visible = (bids.Any()) ? true : false;
        registers = clsRegister.GetList;
    }

   
    public string Status(string bidstatus)
    {
        return (bidstatus == "A") ? "Auto" : "Manual";
    }


    protected void ddlevent_SelectedIndexChanged(object sender, EventArgs e)
    {
       
    }

    protected void btnexcel_Click(object sender, EventArgs e)
    {
        try
        {
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            gvdocument.AllowPaging = false;
            Bindgrid(0, "", "");
            gvdocument.Columns[5].Visible = false;
            gvdocument.Columns[12].Visible = false;
            gvdocument.Columns[13].Visible = false;

            gvdocument.RenderControl(hw);
            string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            string header = ClientScripts.getHeaderExcel().Replace("_imagepath", Server.MapPath("resources/images/logo.png"));
            StringBuilder sb = new StringBuilder();
            sb.Append(header);
            sb.Append(gridHTML);
            sb.Append(ClientScripts.getFooter());

            Response.ClearContent();
            Response.Buffer = true;
            string filename = MakeValidFileName("BidSequence.xls");
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", filename));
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
            Bindgrid(0, "", "");
            gvdocument.Columns[5].Visible = false;
            gvdocument.Columns[12].Visible = false;
            gvdocument.Columns[13].Visible = false;

            gvdocument.RenderControl(hw);
            string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            string header = ClientScripts.getHeader().Replace("_imagepath", Server.MapPath("resources/images/logo.png")) + "<br /><h3 style='text-align:center;'> Bid History</h3>";
            StringBuilder sb = new StringBuilder();
            sb.Append(header + "<br/>");
            sb.Append("<style>table {width:750px;} th,td{padding:3px;}</style>");
            if (chkDate.Checked)
                sb.Append("<p><b>From Date: </b> : " + txtFromDate.Value + " <b>To : </b> " + txtToDate.Value + "</p>");

            sb.Append(gridHTML);
            sb.Append(ClientScripts.getFooter());
            Response.ClearContent();
            Response.ContentType = "application.pdf";
            string filename = MakeValidFileName("BidHistory" + (chkDate.Checked ? "_" + txtFromDate.Value + "_" + txtToDate.Value : DateTime.Now.ToString("ddMMyyyhhmmss")) + ".pdf");
            Response.AddHeader("content-disposition", "attachment;filename=" + filename);

            StringReader sr = new StringReader(sb.ToString());
            iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 10f, 10f, 20f, 0f);
            pdfDoc.SetPageSize(iTextSharp.text.PageSize.A4.Rotate());
            iTextSharp.text.pdf.PdfWriter writer = iTextSharp.text.pdf.PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
            pdfDoc.Open();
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
        /*Verifies that the control is rendered */
    }
    protected void gvdocument_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvdocument.PageIndex = e.NewPageIndex;
            Bindgrid(0, "", "");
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
        try
        {
            if (e.Row.RowIndex == -1)
                return;
            //e.Row.Cells[0].Text = (e.Row.RowIndex + 1).ToString();
            e.Row.Cells[11].Text = Status(e.Row.Cells[11].Text);
            if (registers == null)
                registers = clsRegister.GetListAll;
            if (events == null)
                events = clsEvent.GetList;
            clsRegister reg = registers.Find(a => a.UserID == Convert.ToInt64(e.Row.Cells[12].Text));
            if (reg != null)
            {
                e.Row.Cells[6].Text = reg.EmailId;
                e.Row.Cells[7].Text = reg.OrgName;
                e.Row.Cells[8].Text = "Rs." + e.Row.Cells[8].Text;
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
                    e.Row.Cells[4].Text = ((e.Row.RowIndex % 2 == 0) ? clsCrypto.Encrypt(GenralFunction.reverseString(e.Row.Cells[6].Text)) : clsCrypto.Encrypt(e.Row.Cells[6].Text)).Substring(0, 6);
                else
                {
                    if (evt.End > DateTime.UtcNow.AddMinutes(330))
                    {
                        e.Row.Cells[4].Text = ((e.Row.RowIndex % 2 == 0) ? clsCrypto.Encrypt(GenralFunction.reverseString(e.Row.Cells[6].Text)) : clsCrypto.Encrypt(e.Row.Cells[6].Text)).Substring(0, 6);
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


    protected void btnfind_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtFromDate.Value != "" && txtToDate.Value != "" && Convert.ToDateTime(txtFromDate.Value) > Convert.ToDateTime(txtToDate.Value))
            {
                ClientScripts.Alert("End Date should be greater than start date.");
                return;
            }
            else
            {
                Bindgrid(0, "", "");
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
}
