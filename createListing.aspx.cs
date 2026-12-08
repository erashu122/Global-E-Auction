using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;

public partial class createListing : System.Web.UI.Page
{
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
            if (type.ToLower() == "administrator" ||
                 type.ToLower() == "premiumuser")
                MasterPageFile = AppDetails.getMasterPage(type.ToLower());
            else
                ClientScripts.Call("alert('This feature is available for E-Market Place User only. Please Subscribe premium services from Global E-Auction.'); location.href='login.aspx';");
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while initailzing page. Please try again later.");
        }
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
                txtDateEnd.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                txtDatestart.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                txtListingDate.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                tab2.Style[HtmlTextWriterStyle.Display] = "none";
                fill_Grid();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            SanitizeInput.SanitizeText_TextBox(txtCategory, txtCondition, txtConDetails, txtDescription, txtNotes, txtSpecification);
            SanitizeInput.SanitizeEmail_HtmlInputText(txtExpectedPrice, txtListedBy, txtLocation, txtListingName);
            Page.Validate();
            if (!Page.IsValid) { return; }
            clsListing evnt = new clsListing();
            evnt.ActiveUser = AppDetails.GetActiveUser();
            evnt.UserID = Convert.ToInt64(AppDetails.GetActiveUser());
            evnt.ApproxWeight = txtApproxWeight.Value;
            evnt.Category = txtCategory.Text;
            evnt.Condition = txtCondition.Text;
            evnt.Contactdetails = txtConDetails.Text;
            evnt.Description = txtDescription.Text;
            evnt.EndDate = Convert.ToDateTime(txtDateEnd.Value);
            evnt.ExpectedPrice = txtExpectedPrice.Value;
            evnt.ListedBy = txtListedBy.Value;
            evnt.ListingDate = Convert.ToDateTime(txtListingDate.Value);
            evnt.ListingID = evnt.getNewID();
            evnt.ListingNo = "AASL-" + evnt.ListingID.Value.ToString("00000");
            evnt.Location = txtLocation.Value;
            evnt.Notes = txtNotes.Text;
            evnt.Qty = txtQty.Value;
            evnt.SaleName = txtListingName.Value;
            evnt.Specifications = txtSpecification.Text;
            evnt.StartDate = Convert.ToDateTime(txtDatestart.Value);
            evnt.UserSystem = SystemDetails.GetUser_IP();
            evnt.ID = Convert.ToInt32(lblid.Text);
            evnt.FormLink = "";
            evnt.Approved = false;
            evnt.Remarks = "";
            if (btnSubmit.Text != "Modify")
                evnt.insert_Data();
            else
                evnt.update_Data();

            ClientScripts.AlertandReload("Data Saved Successfully");

            txtApproxWeight.Value = "";
            txtCategory.Text = "";
            txtConDetails.Text = "";
            txtCondition.Text = "";
            txtDateEnd.Value = DateTime.Now.ToString("dd-MMM-yyyy");
            txtDatestart.Value = DateTime.Now.ToString("dd-MMM-yyyy");
            txtDescription.Text = "";
            txtExpectedPrice.Value = "";
            txtListedBy.Value = "";
            txtListingDate.Value = DateTime.Now.ToString("dd-MMM-yyyy");
            txtListingName.Value = "";
            txtLocation.Value = "";
            txtNotes.Text = "";
            txtQty.Value = "";
            txtSpecification.Text = "";
            btnSubmit.Text = "Submit";

            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while submitting data. Please try again later.");
        }
    }
     
    protected void gvDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            lblid.Text = gvDetails.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text;

            clsListing evnt = clsListing.GetList.Find(c => c.ID == Convert.ToInt32(lblid.Text));

            if (e.CommandName == "Remove")
            {
                evnt.delete_Data();

                List<clsDocument> doc = clsDocument.GetList.FindAll(c => c.EventId == evnt.ID);
                foreach (clsDocument dc in doc)
                {
                    System.IO.File.Delete(Server.MapPath(dc.Link));
                    dc.delete_Data();
                }
                tab2.Style[HtmlTextWriterStyle.Display] = "block";
                tab1.Style[HtmlTextWriterStyle.Display] = "none";
                ClientScripts.Alert("Data Deleted Successfully");
                fill_Grid();
            }
            else if (e.CommandName == "Select")
            {
                Session["ListingID"] = lblid.Text;
                Response.Redirect("UploadListingImages.aspx", false);
            }
            else if (e.CommandName == "Modify")
            {
                txtApproxWeight.Value = evnt.ApproxWeight;
                txtCategory.Text = evnt.Category;
                txtConDetails.Text = evnt.Contactdetails;
                txtCondition.Text = evnt.Condition;
                txtDescription.Text = evnt.Description;
                txtExpectedPrice.Value = evnt.ExpectedPrice;
                txtListedBy.Value = evnt.ListedBy;
                txtListingDate.Value = evnt.ListingDate.Value.ToString("dd-MMM-yyyy");
                txtListingName.Value = evnt.SaleName;
                txtLocation.Value = evnt.Location;
                txtNotes.Text = evnt.Notes;
                txtQty.Value = evnt.Qty;
                txtSpecification.Text = evnt.Specifications;
                txtDateEnd.Value = evnt.EndDate.Value.ToString("dd-MMM-yyyy");
                txtDatestart.Value = evnt.StartDate.Value.ToString("dd-MMM-yyyy");
                btnSubmit.Text = "Modify";
                tab2.Style[HtmlTextWriterStyle.Display] = "none";
                tab1.Style[HtmlTextWriterStyle.Display] = "block";
            }

            else if (e.CommandName == "Document")
            {
                Response.Redirect("Document.aspx?id=" + clsCrypto.Encrypt(lblid.Text), false);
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
    protected void btnReset_Click(object sender, EventArgs e)
    {
        try
        {
            txtApproxWeight.Value = "";
            txtCategory.Text = "";
            txtConDetails.Text = "";
            txtCondition.Text = "";
            txtDateEnd.Value = DateTime.Now.ToString("dd-MMM-yyyy");
            txtDatestart.Value = DateTime.Now.ToString("dd-MMM-yyyy");
            txtDescription.Text = "";
            txtExpectedPrice.Value = "";
            txtListedBy.Value = "";
            txtListingDate.Value = DateTime.Now.ToString("dd-MMM-yyyy");
            txtListingName.Value = "";
            txtLocation.Value = "";
            txtNotes.Text = "";
            txtQty.Value = "";
            txtSpecification.Text = "";
            btnSubmit.Text = "Submit";
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while reset data. Please try again later.");
        }
    }

    protected void gvDetails_PageIndexChanged(object sender, EventArgs e)
    {
        try
        {
            fill_Grid();
        }
        catch(Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding data. Please try again later.");
        }
    }

    private void fill_Grid()
    {
        string userId = AppDetails.GetActiveUser();
        List<clsListing> evnt = clsListing.GetList;
        if (AppDetails.GetUserType() != "Administrator")
            evnt = evnt.FindAll(c => c.UserID == Convert.ToInt64(userId));
        string txt = txtSearch.Text.Trim();
        if (txt != "")
            evnt = evnt.FindAll(c => c.SaleName.ToLower().Contains(txt.ToLower()) || c.Category.ToLower().Contains(txt.ToLower()) || c.Location.ToLower().Contains(txt.ToLower()) || c.Description.ToLower().Contains(txt.ToLower()));
        gvDetails.DataSource = evnt.OrderByDescending(c => c.ID).ToList();
        gvDetails.DataBind();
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
    protected void btnSearch_Click(object sender, EventArgs e)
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