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


public partial class viewdocdownldr : System.Web.UI.Page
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
            if (!Page.IsPostBack)
            {
                List<clsEvent> events = clsEvent.GetList;
                ddlEvents.DataSource = events.OrderByDescending(c => c.ID).ToList();
                ddlEvents.DataTextField = "EventName";
                ddlEvents.DataValueField = "ID";
                ddlEvents.DataBind();
                ddlEvents.Items.Insert(0, new System.Web.UI.WebControls.ListItem("All", "0"));

                // gvdocdwnldr.DataSource = clsDocDownloader.GetList;
                // gvdocdwnldr.DataBind();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
    protected void btnexcel_Click(object sender, EventArgs e)
    {
        try
        {
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            gvdocdwnldr.AllowPaging = false;
            bindGrid();//, ddsortby.SelectedItem.Value, ddorderby.SelectedItem.Value);
            gvdocdwnldr.RenderControl(hw);
            string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            string header = ClientScripts.getHeaderExcel().Replace("_imagepath", Server.MapPath("resources/images/logo.png")); ;

            StringBuilder sb = new StringBuilder();
            sb.Append(header);
            sb.Append(gridHTML);
            sb.Append(ClientScripts.getFooter());
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "DocDownload_" + ddlEvents.SelectedItem.Text + ".xls"));
            Response.ContentType = "application/ms-excel";
            Response.Write(sb);
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while exporting excel files. Please try again later.");
        }

    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        /*Verifies that the control is rendered */
    } 
    protected void btnpdf_Click(object sender, EventArgs e)
    {
        try
        {
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            gvdocdwnldr.AllowPaging = false;
            bindGrid();
            gvdocdwnldr.RenderControl(hw);
            string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            string header = ClientScripts.getHeader().Replace("_imagepath", Server.MapPath("resources/images/logo.png"));
            StringBuilder sb = new StringBuilder();
            sb.Append(header + "<br/>");
            sb.Append(gridHTML);
            sb.Append(ClientScripts.getFooter());
            Response.ClearContent();
            Response.ContentType = "application.pdf";
            Response.AddHeader("content-disposition", "attachment;filename=DocDownload_" + ddlEvents.SelectedItem.Text + ".pdf");
            //Response.Cache.SetCacheability(HttpCacheability.NoCache);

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
            ClientScripts.Alert("An error occurred while exporting pdf files. Please try again later.");
        }
    }

    protected void gvdocdwnldr_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowIndex >= 0)
            {
                e.Row.Cells[4].Text = (e.Row.Cells[4].Text == "0") ? "No" : "Yes";
                e.Row.Cells[5].Text = Convert.ToDateTime(e.Row.Cells[5].Text).ToString("dd-MMM-yyyy");
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void ddlEvents_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            bindGrid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    public void bindGrid()
    {
        List<clsDocDownloader> lstDoc = new List<clsDocDownloader>();
        lstDoc = clsDocDownloader.GetList;
        if (ddlEvents.SelectedIndex != 0)
            gvdocdwnldr.DataSource = lstDoc.FindAll(c =>  c.EventId == Convert.ToInt64(ddlEvents.SelectedItem.Value));
        else
            gvdocdwnldr.DataSource = lstDoc;
        gvdocdwnldr.DataBind();
    }
}