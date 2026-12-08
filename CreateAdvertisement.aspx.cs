using iTextSharp.text.pdf.parser;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CreateAdvertisement : System.Web.UI.Page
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
                lblid.Text = "0";
                txtDateEnd.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                txtDatestart.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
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
            if (!flImage.HasFile && img.ImageUrl == "")
            {
                ClientScripts.Alert("Please Select an Image to Upload.");
                flImage.Focus();
                return;
            }
            if (txtDescription.Text.Trim().Length > 500)
            {
                ClientScripts.Alert("Description max length is 500 characters ");
                txtDescription.Focus();
                return;
            }
            string filename = img.ImageUrl;
            int maxFileSize = 2 * 1024 * 1024;
            int fileSize = flImage.PostedFile.ContentLength;
            if (flImage.HasFile)
            {
                string ext = System.IO.Path.GetExtension(flImage.FileName);
                if (ext.ToLower() != ".jpg" && ext.ToLower() != ".jpeg" && ext.ToLower() != ".png")
                {
                    ClientScripts.Alert("Please Upload (.jpg, .png, .jpeg) file Only.");
                    return;
                }

                if (fileSize > maxFileSize)
                {
                    ClientScripts.Alert("Image upload max size 2MB.");
                    return;
                }
                if (!System.IO.Directory.Exists(Server.MapPath("Ads")))
                {
                    System.IO.Directory.CreateDirectory(Server.MapPath("Ads"));
                    return;
                }
                filename = "Ads/" + DateTime.Now.Ticks + ext;
                flImage.SaveAs(Server.MapPath(filename));
            }
            SanitizeInput.SanitizeText_TextBox(txtDescription);
            SanitizeInput.SanitizeText_HtmlInputText(txtContactDetails, txtPerson, txtTitle);
            Page.Validate();
            if (!Page.IsValid) { return; }
            clsAdvertisement ads = new clsAdvertisement();
            ads.AdDescription = txtDescription.Text;
            ads.AdImage = SanitizeInput.SanitizeText(filename);
            ads.AdLink = txtLink.Value;
            ads.AdPosition = "TOP";
            ads.ContactDetails = txtContactDetails.Value;
            ads.ContactPerson = txtPerson.Value;
            ads.EndDate = Convert.ToDateTime(txtDateEnd.Value);
            ads.StartDate = Convert.ToDateTime(txtDatestart.Value);
            ads.Title = txtTitle.Value;
            if (btnSubmit.Text != "Modify")
                ads.insert_Data();
            else
            {
                ads.ID = Convert.ToInt64(lblid.Text);
                ads.update_Data();
                txtDateEnd.Attributes["class"] = "date";
            }
            ClientScripts.AlertandReload("Data Saved Successfully");
            txtContactDetails.Value = "";
            txtDescription.Text = "";
            txtLink.Value = "";
            txtPerson.Value = "";
            txtTitle.Value = "";
            txtDateEnd.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
            txtDatestart.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMMM-yyyy");
            lblid.Text = "0";
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while saving data. Please try again later.");
        }
    }
    protected void gvDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            lblid.Text = gvDetails.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text;

            clsAdvertisement evnt = clsAdvertisement.GetList.Find(c => c.ID == Convert.ToInt32(lblid.Text));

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
                Session["EventID"] = lblid.Text;
                Response.Redirect("CreateSubEvent.aspx", false);
            }
            else if (e.CommandName == "Modify")
            {
                img.ImageUrl = evnt.AdImage;
                txtDescription.Text = evnt.AdDescription;
                txtDateEnd.Value = evnt.EndDate.Value.ToString("dd-MMM-yyyy");
                txtDateEnd.Attributes["class"] = "text";
                txtContactDetails.Value = evnt.ContactDetails;
                txtLink.Value = evnt.AdLink;
                txtPerson.Value = evnt.ContactPerson;
                txtTitle.Value = evnt.Title;
                lblid.Text = evnt.ID.ToString();
                txtDatestart.Value = evnt.StartDate.Value.ToString("dd-MMM-yyyy");
                btnSubmit.Text = "Modify";
                tab2.Style[HtmlTextWriterStyle.Display] = "none";
                tab1.Style[HtmlTextWriterStyle.Display] = "block";
            }

            else if (e.CommandName == "Document")
            {
                Response.Redirect("Document.aspx?id=" + clsCrypto.Encrypt(lblid.Text));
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
        txtDescription.Text = "";
        txtDateEnd.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
        txtDatestart.Value = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
        txtDateEnd.Attributes["class"] = "date";
        txtContactDetails.Value = "";
        txtLink.Value = "";
        txtPerson.Value = "";
        txtTitle.Value = "";
        img.ImageUrl = "";
        btnSubmit.Text = "Submit";
        lblid.Text = "0";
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

    private void fill_Grid()
    {
        List<clsAdvertisement> evnt = clsAdvertisement.GetList;
        string txt=txtSearch.Text.Trim();
        if (txt != "")
            evnt = evnt.FindAll(c => c.Title.ToLower().Contains(txt.ToLower()) || c.AdDescription.ToLower().Contains(txt.ToLower()) || c.AdLink.ToLower().Contains(txt.ToLower()) || c.ContactPerson.ToLower().Contains(txt.ToLower()) || c.ContactDetails.ToLower().Contains(txt.ToLower()));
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
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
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
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }

    protected void gvDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DateTime stdt = Convert.ToDateTime(e.Row.Cells[4].Text);
                DateTime endt = Convert.ToDateTime(e.Row.Cells[5].Text);
                if (endt.Date.Subtract(DateTime.Now.Date).Days < 1)
                    e.Row.CssClass = "red";
                else if (stdt.Date <= DateTime.Now.Date && endt.Date >= DateTime.Now.Date)
                {
                    e.Row.CssClass = "green";
                    if (endt.Date.Subtract(DateTime.Now.Date).Days <= 5)
                        e.Row.CssClass = "yellow";
                }
                else if (stdt.Date.Subtract(DateTime.Now.Date).Days <= 5)
                    e.Row.CssClass = "blue";
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
}