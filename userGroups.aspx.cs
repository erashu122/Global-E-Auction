using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using NLog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class userGroups : System.Web.UI.Page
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
                logger.Info("usergroup start");

                fill_Grid();
                fill_Groups();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }

    private void fill_Groups()
    {
        try
        {
            gvGroups.DataSource = clsCompanyGroup.GetList;
            gvGroups.DataBind();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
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
        if (txtSearch.Value != "")
            regs = regs.FindAll(c => (c.EmailId.ToLower().Contains(txtSearch.Value.ToLower())) || (c.OrgName.ToLower().Contains(txtSearch.Value.ToLower())) || (c.Name.ToLower().Contains(txtSearch.Value.ToLower())));

       
        List<user> a = (from r in regs
                        join u in logs
                        on r.UserID equals u.UserId
                        select new user { City = r.City, Type = r.Type, RegistrationDate = r.RegistrationDate, ExpiryDate = r.ExpiryDate, EmailID = r.EmailId, OrgName = r.OrgName, Name = r.Name, CellNumber = r.CellNumber, Designation = r.Designation, UserId = r.UserID.Value, Id = r.ID }).ToList();
        if (ddlSort.SelectedIndex != 0)
        {
            if(ddlOrder.SelectedItem.Value.ToLower() != "desc")
            {
                a = a.OrderBy(c => GetPropertyValue(c, ddlSort.SelectedItem.Value)).ToList();
            }
            else
            {
                a = a.OrderByDescending(c => GetPropertyValue(c, ddlSort.SelectedItem.Value)).ToList();
            }
            
            gdeditform.DataSource = a.ToList();
        }
        else
        {
            gdeditform.DataSource = a.ToList();
        }
        gdeditform.DataBind();
    }
    protected void gdeditform_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string id = gdeditform.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text;
            string userid = gdeditform.Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text;
            clsLogin login = clsLogin.GetList.Find(c => c.UserId == Convert.ToInt64(userid));
            clsRegister reg = clsRegister.GetList.Find(c => c.ID == Convert.ToInt64(id));
            if (e.CommandName == "Add")
            {
                user u = new user();
                List<user> users = new List<user>();
                foreach (GridViewRow gvr in gvAddUser.Rows)
                {
                    u = new user();
                    u.UserId = Convert.ToInt64(gvr.Cells[0].Text);
                    u.Id = Convert.ToDecimal(gvr.Cells[1].Text);
                    u.Type = gvr.Cells[2].Text;
                    u.EmailID = gvr.Cells[3].Text;
                    u.OrgName = gvr.Cells[4].Text;
                    u.Name = gvr.Cells[5].Text;
                    u.CellNumber = gvr.Cells[6].Text;
                    u.Designation = gvr.Cells[7].Text;
                    u.City = gvr.Cells[8].Text;
                    u.RegistrationDate = Convert.ToDateTime(gvr.Cells[9].Text);
                    u.ExpiryDate = Convert.ToDateTime(gvr.Cells[10].Text);
                    users.Add(u);

                }
                GridViewRow gv = gdeditform.Rows[Convert.ToInt32(e.CommandArgument)];
                u = users.Find(c => c.Id == Convert.ToDecimal(gv.Cells[1].Text));
                if (u != null)
                    return;
                u = new user();
                u.UserId = Convert.ToInt64(gv.Cells[0].Text);
                u.Id = Convert.ToDecimal(gv.Cells[1].Text);
                u.Type = gv.Cells[3].Text;
                u.EmailID = gv.Cells[4].Text;
                u.OrgName = gv.Cells[5].Text;
                u.Name = gv.Cells[6].Text;
                u.CellNumber = gv.Cells[7].Text;
                u.Designation = gv.Cells[8].Text;
                u.City = gv.Cells[9].Text;
                u.RegistrationDate = Convert.ToDateTime(gv.Cells[10].Text);
                u.ExpiryDate = Convert.ToDateTime(gv.Cells[11].Text);
                users.Add(u);
                gvAddUser.DataSource = users;
                gvAddUser.DataBind();
            }

        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
        //fill_Grid();    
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
            string userid = ((GridViewRow)((LinkButton)sender).Parent.Parent).Cells[0].Text;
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
            sb.Append(ClientScripts.getFooter());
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
            gv.Columns[12].Visible = false;
            gv.Attributes.Add("style", "width:100%");
            gv.CellPadding = 5;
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
            clsRegister reg = clsRegister.GetList.Find(c => c.ID == Convert.ToInt64(lblid.Text));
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

    protected void gvAddUser_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Remove")
            {
                user u = new user();
                List<user> users = new List<user>();
                foreach (GridViewRow gvr in gvAddUser.Rows)
                {
                    if (gvr.RowIndex != Convert.ToInt32(e.CommandArgument))
                    {
                        u = new user();
                        u.UserId = Convert.ToInt64(gvr.Cells[0].Text);
                        u.Id = Convert.ToDecimal(gvr.Cells[1].Text);
                        u.Type = gvr.Cells[2].Text;
                        u.EmailID = gvr.Cells[3].Text;
                        u.OrgName = gvr.Cells[4].Text;
                        u.Name = gvr.Cells[5].Text;
                        u.CellNumber = gvr.Cells[6].Text;
                        u.Designation = gvr.Cells[7].Text;
                        u.City = gvr.Cells[8].Text;
                        u.RegistrationDate = Convert.ToDateTime(gvr.Cells[9].Text);
                        u.ExpiryDate = Convert.ToDateTime(gvr.Cells[10].Text);
                        users.Add(u);
                    }
                }
                gvAddUser.DataSource = users;
                gvAddUser.DataBind();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }

    protected void btnAddUser_Click(object sender, EventArgs e)
    {
        try
        {
            List<user> users = new List<user>();
            user u = new user();
            foreach (GridViewRow gvr in gvAddUser.Rows)
            {
                u = new user();
                u.UserId = Convert.ToInt64(gvr.Cells[0].Text);
                u.Id = Convert.ToDecimal(gvr.Cells[1].Text);
                u.Type = gvr.Cells[2].Text;
                u.EmailID = gvr.Cells[3].Text;
                u.OrgName = gvr.Cells[4].Text;
                u.Name = gvr.Cells[5].Text;
                u.CellNumber = gvr.Cells[6].Text;
                u.Designation = gvr.Cells[7].Text;
                u.City = gvr.Cells[8].Text;
                u.RegistrationDate = Convert.ToDateTime(gvr.Cells[9].Text);
                u.ExpiryDate = Convert.ToDateTime(gvr.Cells[10].Text);
                users.Add(u);
            }
            foreach (GridViewRow gv in gdeditform.Rows)
            {
                CheckBox chk = gv.Cells[2].FindControl("chkSelect") as CheckBox;
                if (chk.Checked)
                {
                    u = users.Find(c => c.Id == Convert.ToDecimal(gv.Cells[1].Text));
                    if (u != null)
                        continue;
                    u = new user();
                    u.UserId = Convert.ToInt64(gv.Cells[0].Text);
                    u.Id = Convert.ToDecimal(gv.Cells[1].Text);
                    u.Type = gv.Cells[3].Text;
                    u.EmailID = gv.Cells[4].Text;
                    u.OrgName = gv.Cells[5].Text;
                    u.Name = gv.Cells[6].Text;
                    u.CellNumber = gv.Cells[7].Text;
                    u.Designation = gv.Cells[8].Text;
                    u.City = gv.Cells[9].Text;
                    u.RegistrationDate = Convert.ToDateTime(gv.Cells[10].Text);
                    u.ExpiryDate = Convert.ToDateTime(gv.Cells[11].Text);
                    users.Add(u);
                }
            }
            gvAddUser.DataSource = users;
            gvAddUser.DataBind();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while adding user. Please try again later.");
        }

    }

    protected void btnSaveGroup_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtGroupName.Text == "")
            {
                ClientScripts.Alert("Please Enter Group Name.");
                return;
            }
            SanitizeInput.SanitizeText_TextBox(txtGroupName, txtDescription);
            Page.Validate();
            if (!Page.IsValid) { return; }
            clsCompanyGroup gr = new clsCompanyGroup();
            gr.Descriptions = txtDescription.Text;
            gr.GroupName = txtGroupName.Text;
            gr.insert_Data();
            List<clsGroupUser> users = new List<clsGroupUser>();
            clsGroupUser u = new clsGroupUser();
            foreach (GridViewRow gvr in gvAddUser.Rows)
            {
                u = new clsGroupUser();
                u.CompanyGroupID = gr.ID;
                u.UserID = Convert.ToInt64(gvr.Cells[0].Text);
                users.Add(u);
            }
            clsGroupUser.insert_BulkData(users);
            ClientScripts.AlertandReload("Groups Created Succefully");
            fill_Grid();
            fill_Groups();
            users.Clear();
            gvAddUser.DataSource = users;
            gvAddUser.DataBind();
            txtGroupName.Text = "";
            txtDescription.Text = "";
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while saving group. Please try again later.");
        }
    }

    protected void btnToggle_Click(object sender, EventArgs e)
    {
        try
        {
            MV1.ActiveViewIndex = (MV1.ActiveViewIndex + 1) % 2;
            btnToggle.Text = (btnToggle.Text == "View Groups" ? "Create Group" : "View Groups");
            if (btnToggle.Text == "View Groups")
                fill_Groups();
            gdeditform.Visible = true;
            txtDescription.Enabled = true;
            txtGroupName.Enabled = true;
            pnl1.Visible = true;
            btnSaveGroup.Visible = true;
            printdiv.Visible = true;
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while saving group. Please try again later.");
        }
    }

    class user {
        public decimal Id { get; set; }
        public long UserId { get; set; }
        public string Type { get; set; }
        public string EmailID { get; set; }
        public string OrgName { get; set; }
        public string Name { get; set; }
        public string CellNumber { get; set; }
        public string Designation { get; set; }
        public string City { get; set; }
        public DateTime RegistrationDate { get; set; }
        public DateTime ExpiryDate { get; set; }

    }

    protected void gvGroups_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            int rowindex = Convert.ToInt32(e.CommandArgument);
            long ID = Convert.ToInt64(gvGroups.Rows[rowindex].Cells[1].Text);
            clsCompanyGroup cg = clsCompanyGroup.GetList.Find(c => c.ID == ID);
            txtDescription.Enabled = true;
            txtGroupName.Enabled = true;
            gvAddUser.Enabled = true;
            SanitizeInput.SanitizeText_TextBox(txtGroupName, txtDescription);
            Page.Validate();
            if (!Page.IsValid) { return; }
            if (e.CommandName == "Select")
            {
                if (cg != null)
                {
                    txtDescription.Text = cg.Descriptions;
                    txtGroupName.Text = cg.GroupName;
                    lblid.Text = cg.ID.ToString();
                    List<clsGroupUser> users = clsGroupUser.GetList.FindAll(c => c.CompanyGroupID == ID);
                    List<long> userIds = users.Select(c => c.UserID.Value).ToList();
                    List<clsRegister> regs = clsRegister.GetList;
                    regs = regs.FindAll(c => userIds.Contains(c.UserID.Value));
                    gvAddUser.DataSource = regs;
                    gvAddUser.DataBind();
                    btnToggle_Click("", new EventArgs());
                }
            }
            else if (e.CommandName == "View")
            {
                if (cg != null)
                {
                    txtDescription.Text = cg.Descriptions;
                    txtGroupName.Text = cg.GroupName;
                    lblid.Text = cg.ID.ToString();
                    List<clsGroupUser> users = clsGroupUser.GetList.FindAll(c => c.CompanyGroupID == ID);
                    List<long> userIds = users.Select(c => c.UserID.Value).ToList();
                    List<clsRegister> regs = clsRegister.GetList;
                    regs = regs.FindAll(c => userIds.Contains(c.UserID.Value));
                    gvAddUser.DataSource = regs;
                    gvAddUser.DataBind();
                    btnToggle_Click("", new EventArgs());
                    txtDescription.Enabled = false;
                    txtGroupName.Enabled = false;
                    gvAddUser.Enabled = false;

                    btnSaveGroup.Visible = false;
                    pnl1.Visible = false;
                }
            }
            else if (e.CommandName == "Remove")
            {
                if (cg != null)
                {
                    cg.delete_Data();
                    clsGroupUser.delete_ListingData(ID);
                    ClientScripts.AlertandReload("Data Deleted Successfully");
                    fill_Groups();
                    MV1.ActiveViewIndex = 1;
                }
            }
            else if (e.CommandName == "Download")
            {
                txtDescription.Text = cg.Descriptions;
                txtGroupName.Text = cg.GroupName;
                lblid.Text = cg.ID.ToString();
                List<clsGroupUser> users = clsGroupUser.GetList.FindAll(c => c.CompanyGroupID == ID);
                List<long> userIds = users.Select(c => c.UserID.Value).ToList();
                List<clsRegister> regs = clsRegister.GetList;
                regs = regs.FindAll(c => userIds.Contains(c.UserID.Value));
                gvAddUser.DataSource = regs;
                gvAddUser.DataBind();


                StringWriter sw = new StringWriter();
                HtmlTextWriter hw = new HtmlTextWriter(sw);
                gvAddUser.AllowPaging = false;
                gvAddUser.RenderControl(hw);
                string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
                string header = ClientScripts.getHeader().Replace("_imagepath", Server.MapPath("resources/images/logo.png"));
                StringBuilder sb = new StringBuilder();
                sb.Append(header);
                sb.Append("<h3><b>Group Name: </b> " + txtGroupName.Text + "</h3>");
                sb.Append("<br/><p><b>Description: </b> " + txtDescription.Text + "</h3>");
                sb.Append(gridHTML);
                sb.Append(ClientScripts.getFooter());
                Response.ClearContent();
                Response.Buffer = true;
                string filename = MakeValidFileName("UserGroup_" + txtGroupName.Text + ".xls");
                Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", filename));
                Response.ContentType = "application/ms-excel";
                Response.Write(sb);
                HttpContext.Current.ApplicationInstance.CompleteRequest();
                fill_Grid();
                users.Clear();
                gvAddUser.DataSource = users;
                gvAddUser.DataBind();
                txtGroupName.Text = "";
                txtDescription.Text = "";
                ClientScripts.AlertandReload("File Download is staretd.");
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    public static string MakeValidFileName(string name)
    {
        string invalidChars = Regex.Escape(new string(System.IO.Path.GetInvalidFileNameChars()));
        string invalidReStr = string.Format(@"[{0}]+", invalidChars);
        string replace = Regex.Replace(name, invalidReStr, "_").Replace(";", "").Replace(",", "");
        return replace;
    }
    private object GetPropertyValue(object obj, string propertyName)
    {
        // Ensure the property exists and retrieve the value
        var property = obj.GetType().GetProperty(propertyName);
        if (property == null)
            return null; // or handle accordingly (throw exception, etc.)

        return property.GetValue(obj, null);
    }
}