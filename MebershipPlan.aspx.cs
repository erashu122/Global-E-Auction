using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using NLog;


public partial class MebershipPlan : System.Web.UI.Page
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
    protected void ddlUser_SelectedIndexChanged(object sender, EventArgs e)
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

    protected void gvDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName != "Page")
            {
                lblid.Text = gvDetails.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text;

                clsMembershipPlan seven = clsMembershipPlan.GetList.Find(c => c.ID == Convert.ToInt64(lblid.Text));

                if (e.CommandName == "Select")
                {
                    txtMembershipType.Text = seven.MembershipPlan;
                    txtMembershipTenure.Text = seven.Tenure;
                    txtAmount.Text = seven.Price;
                    btnSubmit.Text = "Modify";
                }
                else
                {
                    seven.delete_Data();
                    ClientScripts.Alert("Data Deleted Successfully");
                    fill_Grid();
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void gvDetails_RowEditing(object sender, GridViewEditEventArgs e)
    {

    }
    protected void gvDetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

    }
    private void fill_Grid()
    {
        List<clsMembershipPlan> sevens = clsMembershipPlan.GetList;//.FindAll(c => c.EventID == eventID);
        gvDetails.DataSource = sevens;
        gvDetails.DataBind();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            SanitizeInput.SanitizeText_TextBox(txtMembershipType);
            SanitizeInput.SanitizeNumber_TextBox(txtAmount, txtMembershipTenure);
            Page.Validate();
            if (!Page.IsValid) { return; }

            clsMembershipPlan sig = new clsMembershipPlan();
            sig.MembershipPlan = txtMembershipType.Text;
            sig.Price = txtAmount.Text;
            sig.Tenure = txtMembershipTenure.Text;

            if (btnSubmit.Text == "Submit")
                sig.insert_Data();
            else
            {
                sig.ID = Convert.ToInt64(lblid.Text);
                sig.update_Data();
            }
            ClientScripts.AlertandReload("Data Saved Successfully");
            txtMembershipTenure.Text = "";
            txtMembershipType.Text = "";
            txtAmount.Text = "";
            btnSubmit.Text = "Submit";
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while submitting data. Please try again later.");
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
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void gvDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvDetails.PageIndex = e.NewPageIndex;
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        txtMembershipTenure.Text = "";
        txtMembershipType.Text = "";
        txtAmount.Text = "";
    }
}