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


public partial class InactiveUser : System.Web.UI.Page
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
        string sort = "";
        sort = ddlSort.SelectedItem.Value + " " + ddlOrder.SelectedItem.Value;

        List<clsRegister> regs = clsRegister.GetList;
        if (DropDownList1.SelectedItem.Value != "")
            regs = clsRegister.GetList.FindAll(c => c.Type == DropDownList1.SelectedItem.Value);


        List<clsLogin> logs = clsLogin.GetList;
        logs = logs.FindAll(C => C.Inactive != 1);
        //regs = regs.FindAll(c => c.ExpiryDate.Date < DateTime.Now.Date);
        if (txtSearch.Value != "")
            regs = regs.FindAll(c => (c.EmailId.ToLower().Contains(txtSearch.Value.ToLower())) || (c.OrgName.ToLower().Contains(txtSearch.Value.ToLower())) || (c.Name.ToLower().Contains(txtSearch.Value.ToLower())));

        //regs = (ddlOrder.SelectedItem.Value.ToLower() == "asc" ? regs.OrderBy(c => c.GetType().GetProperty(ddlSort.SelectedItem.Value)) : regs.OrderByDescending(c => c.GetType().GetProperty(ddlSort.SelectedItem.Value))).ToList();

        var a = from r in regs
                join u in logs
                on r.UserID equals u.UserId
                where u.Inactive != 1
                select new { r.CreationDate, r.City, r.Type, r.RegistrationDate, r.RegStatus, r.MembershipAmount, r.ExpiryDate, r.EmailId, r.OrgName, r.Name, r.CellNumber, r.Designation, r.Address, r.UserID, r.ID, Status = ((u.Inactive == 1) ? "Active" : "Inactive")};

        var b = from r in regs
                join u in logs
                on r.UserID equals u.UserId
                where r.ExpiryDate.Date < DateTime.Now.Date
                select new { r.CreationDate, r.City, r.Type, r.RegistrationDate, r.RegStatus, r.MembershipAmount, r.ExpiryDate, r.EmailId, r.OrgName, r.Name, r.CellNumber, r.Designation, r.Address, r.UserID, r.ID, Status = ((u.Inactive == 1) ? "Active" : "Inactive") };
        a = a.Union(b);
        if (ddlSort.SelectedItem.Value != "0")
            gdeditform.DataSource = (
                ddlOrder.SelectedItem.Value.ToLower() != "desc" ?
                a.OrderBy(c => c.GetType().GetProperty(ddlSort.SelectedItem.Value).GetValue(c, null)) :
                a.OrderByDescending(c => c.GetType().GetProperty(ddlSort.SelectedItem.Value).GetValue(c, null))).ToList();
        else
            gdeditform.DataSource = a.ToList();
        gdeditform.DataBind();
        printbtn.Visible = (a.Any()) ? true : false;
    }
    protected void gdeditform_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string id = gdeditform.Rows[Convert.ToInt32(e.CommandArgument)].Cells[11].Text;
            string userid = gdeditform.Rows[Convert.ToInt32(e.CommandArgument)].Cells[10].Text;
            clsLogin login = clsLogin.GetList.Find(c => c.UserId == Convert.ToInt64(userid));
            clsRegister reg = clsRegister.GetList.Find(c => c.ID == Convert.ToInt64(id));
            if (e.CommandName == "Select")
            {
                Session["EditUser"] = userid;
                Response.Redirect("editform.aspx", false);
            }
            if (e.CommandName == "Remove")
            {
                login.delete_Data();
                reg.delete_Data();
                ClientScripts.Alert("Data Deleted Successfully");

            }
            else if (e.CommandName == "Renew")
            {
                MV1.ActiveViewIndex = 2;
                lblID.Text = id.ToString();
                txtNewExpiry.Value = "";
                txtOldExpiry.Value = reg.ExpiryDate.ToString("dd-MMM-yyyy");
                txtRegDate.Value = reg.RegistrationDate.ToString("dd-MMM-yyyy");
                ddlMembership.SelectedIndex = ddlMembership.Items.IndexOf(ddlMembership.Items.FindByText(reg.RegStatus));
                if (ddlMembership.SelectedIndex == -1)
                    ddlMembership.SelectedIndex = 0;
            }
            else if (e.CommandName == "Reset")
            {
                MV1.ActiveViewIndex = 1;
                login.DefaultPassword = Guid.NewGuid().GetHashCode().ToString().Replace('-', ' ').Trim();
                txtPwd.Value = login.DefaultPassword;
                login.update_Data();

                clsPwdReset reset = clsPwdReset.GetList.Find(c => c.UserId == login.UserId);
                if (reset != null)
                    reset.delete_Data();
            }
            else if (e.CommandName == "Inactive")
            {
                login.Inactive = (short)((login.Inactive + 1) % 2);
                login.update_Data();
                GenralFunction.SendActiveMail(login.Inactive.Value, login.EmailID, login.UserName);
            }

            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void btn_Back_Click(object sender, EventArgs e)
    {
        MV1.ActiveViewIndex = 0;
    }
    protected void gdeditform_RowCommand1(object sender, GridViewCommandEventArgs e)
    {

    }
    protected void gdeditform_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowIndex == -1)
        //    return;

        //clsLogin[] log = clsLogin.GetList;
        //long id = Convert.ToInt64(e.Row.Cells[10].Text);
        //((LinkButton)e.Row.Cells[1].FindControl("LinkButton1")).Text = (log.First(c => c.userid == id).Inactive) ? "Active" : "Inactive";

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
            string userid = ((GridViewRow)((LinkButton)sender).Parent.Parent).Cells[10].Text;
            clsLogin login = clsLogin.GetList.Find(c => c.UserId == Convert.ToInt64(userid));
            login.Inactive = (short)((login.Inactive + 1) % 2);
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
            string header = ClientScripts.getHeaderExcel().Replace("_imagepath", "https://globaleauction.com/resources/images/logo_small.png") + "<br />";
            header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>Inactive User List</u></span></h1>";
            StringBuilder sb = new StringBuilder();
            sb.Append(header + "<br/>");
            sb.Append("<style>table {width:750px;} th,td{padding:3px;} th{color:white; border: 1px solid white; background-color:#012b02;;}</style>");
            sb.Append(gridHTML);
            //string sg = clsSignature.DefaultSign;
            sb.Append(ClientScripts.getFooter());
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "userinfo.xls"));
            Response.ContentType = "application/ms-excel";
            Response.Write(sb);
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
        catch(Exception ex)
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
            gdeditform.AllowPaging = false;
            fill_Grid();//Convert.ToInt64(gdeditform.SelectedItem.Value));
            GridView gv = gdeditform;
            gv.Columns[0].Visible = false;
            gv.Columns[1].Visible = false;
            gv.Columns[2].Visible = false;
            gv.Columns[10].Visible = false;
            gv.Columns[11].Visible = false;
            gv.Columns[12].Visible = false;
            gv.Columns[13].Visible = false;
            gv.Columns[14].Visible = false;
            gv.Columns[15].Visible = false;
            gv.Columns[16].Visible = false;
            gv.Columns[17].Visible = false;
            gv.Attributes.Add("style", "width:100%");
            gv.CellPadding = 5;
            gv.RenderControl(hw);
            string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            string header = ClientScripts.getHeader().Replace("_imagepath", Server.MapPath("resources/images/logo.png")) + "<br />";
            header += "<h1 style='text-align:center; padding:0px;'><span style='font-family:serif;font-size: 25px;color:black'><u>Inactive User List</u></span></h1>";
            StringBuilder sb = new StringBuilder();
            sb.Append(header + "<br/>");
            sb.Append("<style>table {width:750px;} th,td{padding:3px;} th{color:white; border: 1px solid white; background-color:#012b02;;}</style>");
            sb.Append(gridHTML);
            //string sg = clsSignature.DefaultSign;
            sb.Append(ClientScripts.getFooter());
            Response.ClearContent();
            Response.ContentType = "application.pdf";
            Response.AddHeader("content-disposition", "attachment;filename=userinfo.pdf");
            // Response.Cache.SetCacheability(HttpCacheability.NoCache);
            using (StringReader sr = new StringReader(sb.ToString()))
            {
                Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 10f);
                pdfDoc.SetPageSize(PageSize.A4.Rotate());
                PdfWriter writer = PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
                pdfDoc.Open();

                // Parse the HTML and add it to the PDF
                iTextSharp.tool.xml.XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);
                pdfDoc.Close();
            }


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

    protected void lnkMembership_Click(object sender, EventArgs e)
    {
        try
        {
            clsRegister reg = clsRegister.GetList.Find(c => c.ID == Convert.ToInt64(lblID.Text));
            if (reg != null)
            {
                reg.RegStatus = ddlMembership.SelectedItem.Text;
                reg.RenewalDate = DateTime.Now;
                reg.ExpiryDate = Convert.ToDateTime(txtNewExpiry.Value);
                reg.update_Data();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while renew membership. Please try again later.");
        }

    }
}