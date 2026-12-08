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


public partial class viewEMDSubmit : System.Web.UI.Page
{
    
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
            ddlevent.DataSource = Events.OrderByDescending(c => c.ID).ToList();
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
        List<clsEMDDetail> ts = clsEMDDetail.GetList.FindAll(c => c.EventID == EventID);
        List<clsRegister> res = clsRegister.GetList;
        var a = from t in ts
                join r in res on t.UserID equals r.UserID
                select new { t.ID, EventName = ddlevent.SelectedItem.Text, UserName = r.OrgName, Email = r.EmailId, Userid = r.UserID, t.TransactionDate, t.TransactionID, t.AmountDeposit, t.DepositMethod,t.BankName };

        gvdocument.DataSource = a.ToList();
        gvdocument.DataBind();
        
        printbtn.Visible = (a.Any()) ? true : false;
    }

    protected void btnexcel_Click(object sender, EventArgs e)
    {
        try
        {
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            gvdocument.AllowPaging = false;
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));//, ddsortby.SelectedItem.Value, ddorderby.SelectedItem.Value);
            gvdocument.Columns[4].Visible = false;
            gvdocument.Columns[5].Visible = false;
            gvdocument.Columns[6].Visible = false;
            gvdocument.RenderControl(hw);
            string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            string header = ClientScripts.getHeaderExcel().Replace("_imagepath", Server.MapPath("resources/images/logo.png"));
            //gvdocument.Columns[4].Visible = true;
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
            ClientScripts.Alert("An error occurred while exporting excel files. Please try again later.");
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
            gvdocument.RenderControl(hw);
            string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            string header = ClientScripts.getHeader().Replace("_imagepath", Server.MapPath("resources/images/logo.png"));
            StringBuilder sb = new StringBuilder();
            sb.Append(header);
            sb.Append(gridHTML);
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
            ClientScripts.Alert("An error occurred while exporting pdf files. Please try again later.");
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

    protected void gvdocument_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Show")
            {
                long userid = Convert.ToInt64(gvdocument.Rows[Convert.ToInt32(e.CommandArgument)].Cells[5].Text);
                long id = Convert.ToInt64(gvdocument.Rows[Convert.ToInt32(e.CommandArgument)].Cells[6].Text);
                clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
                string st = evt.TnC;

                clsRegister r = clsRegister.GetList.Find(c => c.UserID == userid);
                clsEMDDetail emd = clsEMDDetail.GetList.Find(c => c.ID == id);
                if (emd != null)
                {
                    txtAccountName.Value = emd.AccountHolderName;
                    txtBankName.Value = emd.BankName;
                    txtDepositedAmt.Value = emd.AmountDeposit;
                    txtRemarks.Value = emd.Remarks;
                    txtTransactionID.Value = emd.TransactionID;
                    txtTxtDate.Value = emd.TransactionDate;
                    ddlPayMethod.SelectedIndex = ddlPayMethod.Items.IndexOf(ddlPayMethod.Items.FindByText(emd.DepositMethod));
                    lblcheque.ImageUrl = emd.Screenshot;

                }
                MV1.ActiveViewIndex = 1;
                //8979144130-shambhu string gridHTML = str;
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        MV1.ActiveViewIndex = 0;
    }
}