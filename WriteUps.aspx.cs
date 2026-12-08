using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;

public partial class WriteUps : System.Web.UI.Page
{
    private const int maxFileSize = 2 * 1024 * 1024; // 2 MB

    private readonly string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".bmp" };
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
                clear_Control();
            }
         
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
    public void clear_Control()
    {
        txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
        txtAuthor.Text = "";
        txtDescription.Text = "";
        txtLink.Text = "";
        txtSearch.Text = "";
        txtSubTitle.Text = "";
        txtTitle.Text = "";
        lblid.Text = "0";
        btnSave.Text = "Submit";
        fill_Grid();
        MV1.ActiveViewIndex = 1;
        Session["UploadPath"] = null;
        lButToggle.Text = "New Write Ups";
    }
   
    
    protected void gvDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvData.PageIndex = e.NewPageIndex;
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
        List<clsArticle> hindu = clsArticle.GetList;
        if (hindu != null)
        {
            if (txtSearch.Text != "")
                hindu = hindu.FindAll (c => c.Title.ToLower().Contains(txtSearch.Text.ToLower()) || c.Subtitle.ToLower().Contains(txtSearch.Text.Trim().ToLower()));
            gvData.DataSource = hindu.OrderBy(c => c.Title).OrderByDescending(c => c.WriteUpDate).ToList();
            gvData.DataBind();
        }
    }
    protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
 
            int index = Convert.ToInt32(e.CommandArgument);
            int id = Convert.ToInt32(gvData.Rows[index].Cells[8].Text);
            lblid.Text = gvData.Rows[index].Cells[8].Text;
            clsArticle data = clsArticle.GetList.Where(x => x.Id == id).FirstOrDefault();
            if (e.CommandName == "Select")
            {
                if (data != null)
                {
                    txtTitle.Text = data.Title;
                    txtSubTitle.Text = data.Subtitle;
                    txtAuthor.Text = data.Author;
                    txtLink.Text = data.RefLink;
                    txtDate.Text = (data.WriteUpDate ?? DateTime.MinValue).ToString("dd-MMM-yyyy");
                    txtDescription.Text = data.Description;
                    ddlCategory.SelectedIndex = ddlCategory.Items.IndexOf(ddlCategory.Items.FindByText(data.Type));
                    btnSave.Text = "Modify";
                    MV1.ActiveViewIndex = 0;
                    Session["UploadPath"] = data.RefImages;
                }
            }
            if (e.CommandName == "Remove")
            {
                new clsArticle().Delete_Data(id);
                ClientScripts.AlertandReload("Data deleted successfully");
                clear_Control();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtDescription.Text.Length > 500)
            {
                ClientScripts.Alert("Max Description length is 500 characters.");
                return;
            }
            SanitizeInput.SanitizeText_TextBox(txtTitle, txtSubTitle, txtAuthor, txtDescription);
            SanitizeInput.SanitizeUrl_TextBox(txtLink);
            SanitizeInput.SanitizeDropdown(ddlContentType, ddlCategory);
            Page.Validate();
            if (!Page.IsValid) { return; }
            clsArticle obj = new clsArticle
            {
                Title = txtTitle.Text,
                Subtitle = txtSubTitle.Text,
                Author = txtAuthor.Text,
                WriteUpDate = Convert.ToDateTime(txtDate.Text),
                ContentType = ddlContentType.SelectedItem.Text,
                RefLink = txtLink.Text,
                Description = txtDescription.Text,
                Id = Convert.ToInt32(lblid.Text),
                Type = ddlCategory.SelectedItem.Text
            };
            string savedFilePath = "";

            if (obj.ContentType == "Image")
            {
                if (FileUploadControl.HasFile)
                {
                    string ext = Path.GetExtension(FileUploadControl.FileName).ToLowerInvariant();
                    int fileSize = FileUploadControl.PostedFile.ContentLength;

                    if (!allowedExtensions.Contains(ext))
                    {
                        ClientScripts.Alert("Only image files (JPG, PNG, BMP) are supported.");
                        return;
                    }

                    if (fileSize > maxFileSize)
                    {
                        ClientScripts.Alert("Only files 2 MB or smaller are supported.");
                        return;
                    }
                    // Try to read as an actual image
                    try
                    {
                        using (var img = System.Drawing.Image.FromStream(FileUploadControl.PostedFile.InputStream))
                        {
                            // Valid image, reset stream position to save later
                            FileUploadControl.PostedFile.InputStream.Position = 0;
                        }
                    }
                    catch
                    {
                        ClientScripts.Alert("Uploaded file is not a valid image.");
                        return;
                    }
                    // Optional: Check content type (MIME)
                    string mimeType = FileUploadControl.PostedFile.ContentType;
                    if (!mimeType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                    {
                        ClientScripts.Alert("Invalid image format.");
                        return;
                    }
                    string safeFileName = Guid.NewGuid().ToString() + ext;
                    string uploadDir = Server.MapPath("~/Upload/Litrature/");
                    string fullPath = Path.Combine(uploadDir, safeFileName);

                    FileUploadControl.SaveAs(fullPath);
                    savedFilePath = "/Upload/Litrature/" + safeFileName;

                    Session["UploadPath"] = savedFilePath;
                }

                obj.RefImages = Session["UploadPath"] != null ? Session["UploadPath"].ToString() : "";
            }
            else
            {
                obj.RefImages = txtVideoLink.Text.Trim();
            }


            if (btnSave.Text == "Submit")
                new clsArticle().Insert_Data(obj);
            else
                new clsArticle().Update_Data(obj);

            ClientScripts.Alert("Data Saved Successfully");
            clear_Control();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while saving data. Please try again later.");
        }
    }
    protected void lButToggle_Click(object sender, EventArgs e)
    {
        MV1.ActiveViewIndex = (MV1.ActiveViewIndex + 1) % 2;
        lButToggle.Text = "New Write Ups";
        if (MV1.ActiveViewIndex == 0)
            lButToggle.Text = "View Write Ups";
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
    protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string imgref = e.Row.Cells[11].Text;


                ((Image)e.Row.FindControl("Image1")).ImageUrl = imgref.Replace("Upoad", "Upload");
            }


        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }

    protected void ddlContentType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlContentType.SelectedIndex != 1)
        {
            pnlImage.Visible = true;
            pnlVideo.Visible = false;
        }
        else
        {
            pnlImage.Visible = false;
            pnlVideo.Visible = true;
        }
    }
}   