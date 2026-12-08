using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Input;

public partial class CreateUser : System.Web.UI.Page
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    private static readonly string key1 = "607490BE-18CA-43D7-B11A-57E2621B";
    private static readonly string key2 = "2D59831C-78AC-42";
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
                lblid.Text = "0";
                fill_Grid();

            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading page. Please try again later.");
        }
    }

    protected void fill_Grid()
    {
        string sort = ddsortby.SelectedItem.Value + " " + ddorderby.SelectedItem.Value;
        List<clsLogin> logs = clsLogin.GetList.FindAll(c => c.UserType.ToLower() != "customer");
        if (txtSearch.Value.Trim() != "")
            logs = logs.FindAll(c => c.EmailID.ToLower().Contains(txtSearch.Value.ToLower()) || c.PersonName.ToLower().Contains(txtSearch.Value.ToLower()) || c.UserName.ToLower().Contains(txtSearch.Value.ToLower()));
        logs = (ddorderby.SelectedItem.Value.ToLower() == "asc") ? logs.OrderBy(c => c.GetType().GetProperty(ddsortby.SelectedItem.Value).GetValue(c, null)).ToList() : logs.OrderByDescending(c => c.GetType().GetProperty(ddsortby.SelectedItem.Value).GetValue(c, null)).ToList();
        
        gvDetails.DataSource = logs;
        gvDetails.DataBind();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            SanitizeInput.SanitizeText_HtmlInputText(txtUserName, txtEventName);
            SanitizeInput.SanitizeEmail_HtmlInputText(txtEmail);
            SanitizeInput.SanitizeDropdown(ddlEventType);
            Page.Validate();
            if (!Page.IsValid) { return; }

            clsLogin evnt = new clsLogin();
            if (lblid.Text != "0")
            {
                evnt = clsLogin.GetList.Where(x => x.ID == Convert.ToInt32(lblid.Text)).FirstOrDefault();
                if (evnt == null) { ClientScripts.Alert("Data not found"); return; }
                evnt.EmailID = txtEmail.Value;
                evnt.PersonName = txtUserName.Value;
                evnt.UserName = txtEventName.Value;
                evnt.UserType = ddlEventType.SelectedItem.Value;
                evnt.UserSystem = SystemDetails.GetUser_IP();
                evnt.ID = Convert.ToInt32(lblid.Text);
            }
            else
            {
                evnt.ActiveUser = AppDetails.GetActiveUser();
                evnt.Block = 0;
               

                evnt.DefaultPassword = clsCrypto.ComputeSHA256(Guid.NewGuid().GetHashCode().ToString().Replace('-', ' ').Trim());
                evnt.EmailID = txtEmail.Value;
                evnt.Inactive = 1;
                evnt.LoginOnce = 0;
                evnt.Password = clsCrypto.ComputeSHA256(evnt.DefaultPassword);
                evnt.PersonName = txtUserName.Value;
                evnt.UserName = txtEventName.Value;
                evnt.UserType = ddlEventType.SelectedItem.Value;
                evnt.UserSystem = SystemDetails.GetUser_IP();
                evnt.ID = Convert.ToInt32(lblid.Text);
                evnt.UserId = clsLogin.getNewUserId();
            }

            if (btnSubmit.Text != "Modify" && !clsLogin.GetList.Exists(c => (c.UserName == evnt.UserName || c.EmailID==evnt.EmailID) && c.ID != evnt.ID))
            {
                evnt.insert_Data();

                ClientScripts.AlertandReload("Data Saved Successfully");
            }
            else if (btnSubmit.Text == "Modify" && !clsLogin.GetList.Exists(c => (c.UserName == evnt.UserName || c.EmailID == evnt.EmailID) && c.ID != evnt.ID))
            {

                evnt.update_Data();
                ClientScripts.AlertandReload("Data Saved Successfully");
            }
            else
            {
                ClientScripts.Alert("This User Name or EmailId is Already Exists! Please Specify with Some other Name");
                return;
            }
            ddlEventType.SelectedIndex = 0;
            txtEmail.Value = "";
            txtUserName.Value = "";
            txtEventName.Value = "";
            lblid.Text = "";
            btnSubmit.Text = "Save";
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading page. Please try again later.");
        }
    }
    protected void gvDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Page")
                return;
            lblid.Text = gvDetails.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text;

            clsLogin evnt = clsLogin.GetList.Find(c => c.ID == Convert.ToInt32(lblid.Text));

            if (e.CommandName == "Remove")
            {
                evnt.delete_Data();
                tab2.Style[HtmlTextWriterStyle.Display] = "block";
                tab1.Style[HtmlTextWriterStyle.Display] = "none";
                ClientScripts.Alert("Data Deleted Successfully");
                fill_Grid();
            }
            else if (e.CommandName == "Select")
            {
                Session["EventID"] = lblid.Text;
                Response.Redirect("CreateSubEvent.aspx", false);
            }
            else if (e.CommandName == "Modify")
            {
                evnt = clsLogin.GetList.Find(c => c.UserName == gvDetails.Rows[Convert.ToInt32(e.CommandArgument)].Cells[3].Text);
                txtEventName.Value = evnt.UserName;
                ddlEventType.SelectedIndex = (evnt.UserType == "invigilator") ? 2 : (evnt.UserType == "administrator") ? 1 : (evnt.UserType == "client") ? 3 : 0;
                txtUserName.Value = evnt.PersonName;
                txtEmail.Value = evnt.EmailID;
                btnSubmit.Text = "Modify";
                tab1.Style[HtmlTextWriterStyle.Display] = "block";
                tab2.Style[HtmlTextWriterStyle.Display] = "none";
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding data. Please try again later.");
        }
    }
    
    protected void btnReset_Click(object sender, EventArgs e)
    {
        try
        {
            txtEventName.Value = "";
            ddlEventType.SelectedIndex = 0;
            txtEmail.Value = "";
            txtUserName.Value = "";
            btnSubmit.Text = "Submit";
            lblid.Text = "0";
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while reset data. Please try again later.");
        }
    }
    protected void gvDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowIndex < 0)
                return;
            if (e.Row.Cells[7].Text == "True" && e.Row.Cells[2].Text != "invigilator")
                e.Row.Cells[6].Text = "";
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding data. Please try again later.");
        }
    }
    protected void gvDetails_PageIndexChanged(object sender, EventArgs e)
    {
        try
        {
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding data. Please try again later.");
        }
    }
    protected void gvDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvDetails.PageIndex = e.NewPageIndex;
            fill_Grid();
            tab2.Style[HtmlTextWriterStyle.Display] = "block";
            tab1.Style[HtmlTextWriterStyle.Display] = "none";
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding data. Please try again later.");
        }
    }
    protected void btnfind_Click(object sender, EventArgs e)
    {
        try
        {
            fill_Grid();
            tab1.Style[HtmlTextWriterStyle.Display] = "none";
            tab2.Style[HtmlTextWriterStyle.Display] = "block";
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding data. Please try again later.");
        }
    }
}