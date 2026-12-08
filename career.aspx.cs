using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class career : System.Web.UI.Page
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["CSRFToken"] == null)
        {
            Session["CSRFToken"] = Guid.NewGuid().ToString();
        }
        if (!IsPostBack)
        {
            ViewState["CSRFToken"] = Session["CSRFToken"].ToString();
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        logger.Info("Add career details");
        try
        {
            tblcareer data = tblcareer.GetList.Where(x => x.email == txtEmailID.Text).FirstOrDefault();
            if (data == null)
            {
                if (FileUpload1.HasFile)
                {
                    SanitizeInput.SanitizeText_HtmlInputText(txtfullname);
                    SanitizeInput.SanitizeText_TextBox(txtEmailID);
                    Page.Validate();
                    if (!Page.IsValid) { return; }
                    string ext2 = System.IO.Path.GetExtension(FileUpload1.FileName);
                    int fileSize = FileUpload1.PostedFile.ContentLength;
                    int maxFileSize = 2 * 1024 * 1024;
                    if (ext2.ToLower() != ".docx" && ext2.ToLower() != ".doc" && ext2.ToLower() != ".bmp" && ext2.ToLower() != ".pdf")
                    {
                        ClientScripts.Alert("Only word or .pdf files are supported.");
                        return;
                    }
                    if (fileSize > maxFileSize)
                    {
                        ClientScripts.Alert("Only 2 MB or smaller files are supported.");
                        return;
                    }
                    string resumeimg = "upload/" + Math.Abs(SystemDetails.IndiaNow.Ticks).ToString() + ext2;
                    FileUpload1.SaveAs(Server.MapPath(resumeimg));
                    tblcareer contact = new tblcareer();
                    contact.name = txtfullname.Value;
                    contact.mobile = txtmobile.Value;
                    contact.email = txtEmailID.Text;
                    contact.resume = resumeimg;
                    contact.insert_Data();
                    ClientScripts.AlertandReload("Data Submitted Successfully.");
                    txtfullname.Value = string.Empty;
                    txtmobile.Value = string.Empty;
                    txtEmailID.Text = string.Empty;
                }
                else
                {
                    ClientScripts.Alert("please upload resume first.");
                }
            }
            else
            {
                ClientScripts.Alert("Emailid already exists");
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex, "Error in career detail ");
            ClientScripts.Alert("An unexpected error occurred. Please try again later.");
        }

    }
}