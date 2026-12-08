using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using Microsoft.VisualBasic;
using System.IO;
using Org.BouncyCastle.Crypto.Tls;
using NLog;

public partial class CreatePremiumUser : System.Web.UI.Page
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
            if (Session["CSRFToken"] == null)
            {
                Session["CSRFToken"] = Guid.NewGuid().ToString();
            }
            if (!IsPostBack)
            {
                ViewState["CSRFToken"] = Session["CSRFToken"].ToString();
                txtStartDate.Value = DateTime.Now.ToString("dd-MMM-yyyy");
                txtEndDate.Value = DateTime.Now.ToString("dd-MMM-yyyy");
                tab2.Style[HtmlTextWriterStyle.Display] = "none";
                fill_Grid();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading page. Please try again later.");
        }
    }
    protected void gvDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        
    }
    protected void gvDetails_RowEditing(object sender, GridViewEditEventArgs e)
    {

    }
    protected void gvDetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

    }
    protected void ddlEvent_SelectedIndexChanged(object sender, EventArgs e)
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
    private void fill_Grid()
    {
        List<clsPremiumUser> users = clsPremiumUser.GetList;
        List<clsRegister> regis = clsRegister.GetList;
        var a = (from u in users
                 join r in regis on u.UserID equals r.UserID
                 select new { r.EmailId, StartDate = u.StartDate.Value.ToString("dd-MMM-yyyy"), EndDate = u.EndDate.Value.ToString("dd-MMM-yyyy"), Expired = u.Expired.Value, u.ID });
        gvData.DataSource = a.ToList();
        gvData.DataBind();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            if (lblid.Text != "")
            {


                clsPremiumUser pu = new clsPremiumUser();
                pu = clsPremiumUser.GetList.Find(c => c.UserID == Convert.ToInt64(lblid.Text) && !c.Expired.Value);
                SanitizeInput.SanitizeText_HtmlTextArea(txtRemark);
                Page.Validate();
                if (!Page.IsValid) { return; }
                if (pu != null && pu.EndDate >= Convert.ToDateTime(txtEndDate.Value))
                {
                    pu.EndDate = Convert.ToDateTime(txtEndDate.Value);
                    pu.Expired = false;
                    pu.Remark = txtRemark.InnerText;
                    pu.update_Data();
                }
                else
                {
                    pu = new clsPremiumUser();
                    pu.UserID = Convert.ToInt64(lblid.Text);
                    pu.EndDate = Convert.ToDateTime(txtEndDate.Value);
                    pu.Expired = false;
                    pu.Remark = txtRemark.InnerText;
                    pu.StartDate = Convert.ToDateTime(txtStartDate.Value);
                    pu.insert_Data();
                }

                clsLogin l = clsLogin.GetList.Find(c => c.UserId == pu.UserID);
                if (l != null)
                {
                    l.UserType = "PremiumUser";
                    l.update_Data();
                }
                ClientScripts.AlertandReload("Operation Successful");
                txtEmail.Text = "";
                txtStartDate.Value = DateTime.Now.ToString("dd-MMM-yyyy");
                txtEndDate.Value = DateTime.Now.ToString("dd-MMM-yyyy");
                lnkVerify_Click(sender, e);

                txtRemark.InnerText = "";
                fill_Grid();

            }
            else
            {
                ClientScripts.Alert("Invalid Details.please input correct email.");
                return;

            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while submitting data. Please try again later.");
        }
    }


    protected void Button1_Click(object sender, EventArgs e)
    {
       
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
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void gvDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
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
    protected void lnkVerify_Click(object sender, EventArgs e)
    {
        try
        {
            clsRegister r = clsRegister.GetList.Find(c => c.EmailId == txtEmail.Text);
            if (r == null)
            {
                ClientScripts.Alert("Invalid User ID. Please Try again.");
                return;
            }

            lblDesignation.Text = r.Designation;
            lblMobile.Text = r.CellNumber;
            lblOrganization.Text = r.OrgName;
            lblUsrName.Text = r.Name;
            lblAddress.Text = r.Address;
            lblid.Text = r.UserID.Value.ToString();
        }
        catch(Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while verify register. Please try again later.");
        }
    }
    protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
    {

    }
    protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Remove")
            {
                string id = gvData.Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text;
                clsPremiumUser u = clsPremiumUser.GetList.Find(c => c.ID == Convert.ToInt64(id));
                if (u != null)
                    u.delete_Data();
                tab2.Style[HtmlTextWriterStyle.Display] = "block";
                tab1.Style[HtmlTextWriterStyle.Display] = "none";
                ClientScripts.Alert("Data Deleted Successfully");
                fill_Grid();
            }
            else if (e.CommandName == "Select")
            {
                string id = gvData.Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text;
                clsPremiumUser u = clsPremiumUser.GetList.Find(c => c.ID == Convert.ToInt64(id));
                if (u != null)
                {
                    clsRegister r = clsRegister.GetList.Find(c => c.UserID == u.UserID);
                    if (r != null)
                    {
                        txtEmail.Text = r.EmailId;
                        lnkVerify_Click(sender, new EventArgs());
                        txtEndDate.Value = u.EndDate.Value.ToString("dd-MMM-yyyy");
                        txtStartDate.Value = u.StartDate.Value.ToString("dd-MMM-yyyy");
                        txtRemark.InnerText = "";
                    }
                }
                tab2.Style[HtmlTextWriterStyle.Display] = "none";
                tab1.Style[HtmlTextWriterStyle.Display] = "block";
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
}