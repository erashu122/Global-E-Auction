

using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using NLog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ManageUser : System.Web.UI.Page
{
    public static List<clsEvent> eventlist;
    public static List<clsSubEvent> Subeventlist;
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        try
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
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while initailizing the page. Please try again later.");
        }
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
        if (DropDownList1.SelectedItem.Value == "1" || DropDownList1.SelectedItem.Value == "2")
            regs = clsRegister.GetList.FindAll(c => c.Type.Contains(DropDownList1.SelectedItem.Text));
        if (DropDownList1.SelectedItem.Value == "0")
            regs = clsRegister.GetList;
        if (memberselect.SelectedItem.Value != "0")
            regs = regs.FindAll(c => c.RegStatus != null && c.RegStatus.ToLower().Contains(memberselect.SelectedItem.Value.ToLower()));
        if (txtcity.Value != "")
            regs = regs.FindAll(c => c.City.ToLower().Contains(txtcity.Value.ToLower()));
        if (txtuser.Value != "")
            regs = regs.FindAll(c => c.Name.ToLower().Contains(txtuser.Value.ToLower()) || c.EmailId.ToLower().Contains(txtuser.Value.ToLower()) || c.CellNumber.Contains(txtuser.Value));
        if (txtstate.Value != "")
            regs = regs.FindAll(c => c.State.ToLower().Contains(txtstate.Value.ToLower()));
        if (txtfrom.Value != "")
            regs = regs.FindAll(c => c.RegistrationDate >= Convert.ToDateTime(txtfrom.Value));
        if (txtto.Value != "")
            regs = regs.FindAll(c => c.RegistrationDate <= Convert.ToDateTime(txtto.Value));
        if (txtclient.Value != "")
        {
            eventlist = clsEvent.GetList.FindAll(c => c.Onbehalf.ToLower().Contains(txtclient.Value.ToLower()));
            var permissionlist = clsEventPermission.GetList.FindAll(x => eventlist.Any(y => y.ID == x.EventID));
            // regs = from l in regs join e in permissionlist on new { Userid = l.UserID} equals new { Userid = e.UserID } select l;
            regs = regs.FindAll(x => permissionlist.Any(y => y.UserID == x.UserID));
        }
        if (txtitem.Value != "")
        {
            Subeventlist = clsSubEvent.GetList.FindAll(c => c.SubEventName.ToLower().Contains(txtitem.Value.ToLower()));
            var subpermissionlist = clsEventPermission.GetList.FindAll(x => Subeventlist.Any(y => y.ID == x.SubEventID));
            regs = regs.FindAll(x => subpermissionlist.Any(y => y.UserID == x.UserID)).ToList();
        }



        List<clsLogin> logs = clsLogin.GetList;

        //regs = (ddlOrder.SelectedItem.Value.ToLower() == "asc" ? regs.OrderBy(c => c.GetType().GetProperty(ddlSort.SelectedItem.Value)) : regs.OrderByDescending(c => c.GetType().GetProperty(ddlSort.SelectedItem.Value))).ToList();

        var a = from r in regs
                join u in logs
                on r.UserID equals u.UserId
                select new { r.RegistrationNo, r.CreationDate, r.City, r.RegStatus, r.MembershipAmount, r.Type, r.RegistrationDate, r.ExpiryDate, r.EmailId, r.OrgName, r.Name, r.CellNumber, r.Designation, r.Address, r.UserID, r.ID, Status = ((u.Inactive == 1) ? "Active" : "Inactive") };
        if (a.Any()) {
            showprint.Visible = true;
            if (ddlSort.SelectedIndex != 0)
                gdeditform.DataSource = (
                    ddlOrder.SelectedItem.Value.ToLower() != "desc" ?
                    a.OrderBy(c => c.GetType().GetProperty(ddlSort.SelectedItem.Value).GetValue(c, null)) :
                    a.OrderByDescending(c => c.GetType().GetProperty(ddlSort.SelectedItem.Value).GetValue(c, null))).ToList();
            else
                gdeditform.DataSource = a.ToList();
            gdeditform.DataBind();
        }
        else
        {
            showprint.Visible = false;
            gdeditform.DataSource = a.ToList();
            gdeditform.DataBind();
        }
    }
    protected void gdeditform_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Page")
                return;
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
                filterbox.Visible = false;
            }
            else if (e.CommandName == "Receipt")
            {
                ClientScripts.Window.Open("rptMembershipReceipt.aspx?ID=" + clsCrypto.Encrypt(id.ToString()));
            }
            else if (e.CommandName == "Download")
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12; // Ensure TLS 1.2 is used

                var request = ConfigurationManager.AppSettings["BaseURL"];
                string data = GetHtmlFromPage(request + "rptMembershipReceipt.aspx?ID=" + clsCrypto.Encrypt(id.ToString()));
                data = data.Replace("window.print()", "");

                StringBuilder sb = new StringBuilder();
                sb.Append(data);
                Response.ClearContent();
                Response.AppendHeader("Content-Type", "application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml");
                Response.AppendHeader("Content-disposition", "attachment;filename=userinvoice.doc");
                Response.Write(sb.ToString());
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
                filterbox.Visible = false;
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
            ClientScripts.Alert("An error occurred while processing the request.");
        }
    }
    protected void btn_Back_Click(object sender, EventArgs e)
    {
        MV1.ActiveViewIndex = 0;
        filterbox.Visible = true;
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
            gv.Columns[10].Visible = false;
            gv.Columns[11].Visible = false;
            gv.Columns[12].Visible = false;
            gv.Columns[15].Visible = false;
            gv.Columns[16].Visible = false;
            gv.Columns[17].Visible = false;
            gv.Columns[18].Visible = false;
            gv.Columns[19].Visible = false;
            gv.Columns[20].Visible = false;
            gv.Columns[13].Visible = false;
            gv.Columns[14].Visible = false;
            gv.Attributes.Add("style", "width:100%");
            gv.CellPadding = 5;

            gv.RenderControl(hw);
            string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            gridHTML = gridHTML.Replace("class='hide'", "style='display:none'");
            string header = ClientScripts.getHeader().Replace("_imagepath", Server.MapPath("resources/images/logo.png"));
            StringBuilder sb = new StringBuilder();
            sb.Append(header);
            sb.Append(gridHTML);
            Response.ClearContent();
            Response.ContentType = "application.pdf";
            Response.AddHeader("content-disposition", "attachment;filename=userinfo.pdf");
            //Response.Cache.SetCacheability(HttpCacheability.NoCache);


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
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            SanitizeInput.SanitizeText_HtmlInputText(txtstate, txtcity, txtitem, txtuser, txtclient);
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        /*Verifies that the control is rendered */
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
                ClientScripts.Alert("Updated Successfully.");
                filterbox.Visible = true;
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("Please select the new expiry date");
        }
    }
    protected static string GetHtmlFromPage(string url)
    {
        using (WebClient client = new WebClient())
        {
            return client.DownloadString(url);
        }
    }

}