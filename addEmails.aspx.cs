using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;


public partial class addEmails : System.Web.UI.Page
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
                fill_Grid();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
    protected void gvDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName != "Page")
            {
                lblid.Text = gvDetails.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text;

                clsMailID seven = clsMailID.GetList.Find(c => c.ID == Convert.ToInt64(lblid.Text));

                if (e.CommandName == "Select")
                {
                    txtPersonName.Value = seven.PersonName;
                    txtemaildID.Value = seven.EmailID;
                    chkDefault.Checked = seven.Default.Value;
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
            ClientScripts.Alert("An error occurred while bind grid details. Please try again later.");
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
        List<clsMailID> sevens = clsMailID.GetList;
        gvDetails.DataSource = sevens;
        gvDetails.DataBind();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            SanitizeInput.SanitizeText_HtmlInputText(txtPersonName, txtemaildID);
            Page.Validate();
            if (!Page.IsValid) { return; }
            clsMailID sig = new clsMailID();
            sig.PersonName = txtPersonName.Value;
            sig.EmailID = txtemaildID.Value;
            sig.Default = chkDefault.Checked;

            if (!sig.Exists())
            {
                if (btnSubmit.Text == "Submit")
                    sig.insert_Data();
                else
                    sig.update_Data();
            }

            ClientScripts.AlertandReload("Data Saved Successfully");
            txtPersonName.Value = "";
            chkDefault.Checked = false;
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
            ClientScripts.Alert("An error occurred while bind grid details. Please try again later.");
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
            ClientScripts.Alert("An error occurred while bind grid details. Please try again later.");
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {

    }
}