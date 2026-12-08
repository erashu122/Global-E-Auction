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


public partial class UnregisteredUsers : System.Web.UI.Page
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
                fill_Grid();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }

    protected void fill_Grid()
    {
                
        List<clsRegister> regs = new List<clsRegister>();
        regs = clsRegister.GetList;
        
        if (DropDownList1.SelectedItem.Value != "")
            regs = regs.FindAll(c => c.Type == DropDownList1.SelectedItem.Value);

        regs = (ddlOrder.SelectedItem.Value.ToLower() == "asc" ? regs.OrderBy(c => c.GetType().GetProperty(ddlSort.SelectedItem.Value).GetValue(c, null)).ToList() : regs.OrderByDescending(c => c.GetType().GetProperty(ddlSort.SelectedItem.Value).GetValue(c, null)).ToList());
        List<clsLogin> logs = clsLogin.GetList.ToList();
        if (txtSearch.Value != "")
            regs = regs.FindAll(c => (c.EmailId.ToLower().Contains(txtSearch.Value.ToLower())) || (c.OrgName.ToLower().Contains(txtSearch.Value.ToLower())) || (c.Name.ToLower().Contains(txtSearch.Value.ToLower())));
        var at = regs.FindAll(c => !logs.Select(a => a.UserId).Contains(c.UserID)); 
        
        gdeditform.DataSource = at.ToList();
        gdeditform.DataBind();
        if (at.Count > 0)
        {
            printbtn.Visible = false;
        }
        else
        {
            printbtn.Visible = false;
        }
    }

    protected void gdeditform_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Remove")
            {
                string id = gdeditform.Rows[Convert.ToInt32(e.CommandArgument)].Cells[9].Text;
                string userid = gdeditform.Rows[Convert.ToInt32(e.CommandArgument)].Cells[8].Text;
                clsLogin login = clsLogin.GetList.Find(c => c.UserId == Convert.ToInt64(userid));
                clsRegister reg = clsRegister.GetList.Find(c => c.ID == Convert.ToInt64(id));

                if (login != null)
                    login.delete_Data();
                if (reg != null)
                    reg.delete_Data();
                ClientScripts.Alert("Data Deleted Successfully");
                fill_Grid();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }

    }
    protected void btn_Back_Click(object sender, EventArgs e)
    {
        
    }
    protected void gdeditform_RowCommand1(object sender, GridViewCommandEventArgs e)
    {

    }
    protected void gdeditform_RowDataBound(object sender, GridViewRowEventArgs e)
    {        
        return;
    }
    protected void btnSort_Click(object sender, EventArgs e)
    {
        try
        {
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        try
        {
            string userid = ((GridViewRow)((LinkButton)sender).Parent.Parent).Cells[8].Text;
            clsLogin login = clsLogin.GetList.Find(c => c.UserId == Convert.ToInt64(userid));
            login.Inactive = (short)((login.Inactive + 1) % 2);
            if (login.Inactive == 0)
            {

            }
            login.update_Data();
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void gdeditform_PageIndexChanged(object sender, EventArgs e)
    {
        try
        {
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void gdeditform_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gdeditform.PageIndex = e.NewPageIndex;
            fill_Grid();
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
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            gdeditform.AllowPaging = false;
            fill_Grid();
            gdeditform.RenderControl(hw);
            string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            string header = ClientScripts.getHeaderExcel().Replace("_imagepath", Server.MapPath("resources/images/logo.png"));
            StringBuilder sb = new StringBuilder();
            sb.Append(header);
            sb.Append(gridHTML);
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "userinfo.xls"));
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
            gdeditform.AllowPaging = false;
            fill_Grid();//Convert.ToInt64(gdeditform.SelectedItem.Value));
            GridView gv = gdeditform;
            gv.Columns[0].Visible = false;
            gv.Columns[1].Visible = false;
            gv.Columns[2].Visible = false;
            gv.Columns[10].Visible = false;
            gv.RenderControl(hw);
            string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            gridHTML = gridHTML.Replace("class='hide'", "style='display:none'");
            string header = ClientScripts.getHeader().Replace("_imagepath", Server.MapPath("resources/images/logo.png"));
            StringBuilder sb = new StringBuilder();
            sb.Append(header);
            sb.Append(gridHTML);
            sb.Append(ClientScripts.getFooter());
            Response.ClearContent();
            Response.ContentType = "application.pdf";
            Response.AddHeader("content-disposition", "attachment;filename=userinfo.pdf");
            //Response.Cache.SetCacheability(HttpCacheability.NoCache);

            StringReader sr = new StringReader(sb.ToString());

            iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(PageSize.A4.Rotate(), 10f, 10f, 10f, 0f);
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
    public override void VerifyRenderingInServerForm(Control control)
    {
        /*Verifies that the control is rendered */
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
}