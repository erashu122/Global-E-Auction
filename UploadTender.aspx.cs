using iTextSharp.text.pdf;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class UploadTender : System.Web.UI.Page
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
                if (Session["SubEventID"] != null)
                    lblid.Text = Session["SubEventID"].ToString();

                if (lblid.Text == "0")
                    Response.Redirect("login.aspx",false);

                clsSubEvent sub = clsSubEvent.GetList.Find(c => c.ID == Convert.ToInt64(lblid.Text));
                lblEvent.Text = sub.EventName;
                lblSubEvent.Text = sub.SubEventName;
                clsEvent evt = clsEvent.GetList.Find(c => c.ID == sub.EventID);
                lblDSType.Text = (evt.TimeExtension == 1 ? "With" : "Without");
                if (lblDSType.Text == "Without")
                    asd.Visible = false;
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
            string uploadPath = "";
            string downloadPath = "";

            if (flUploadFile.HasFile)
            {
                if (lblDSType.Text == "With")
                {
                    mask.Style[HtmlTextWriterStyle.Display] = "block";
                    return;
                }
                string ext = System.IO.Path.GetExtension(flUploadFile.FileName);
                if (ext.ToLower() == ".zip" || ext.ToLower() == ".rar")
                {
                    ClientScripts.Alert("Zip or Rar Files are supported.");
                    return;
                }
                downloadPath = "download/" + Guid.NewGuid().GetHashCode().ToString() + ".pdf";
                uploadPath = "Upload/" + flUploadFile.FileName;
                flUploadFile.SaveAs(Server.MapPath(downloadPath));
                lblDownloadPath.Text = downloadPath;
                lbluploadPath.Text = uploadPath;
            }
            else
            {
                ClientScripts.Alert("Please Upload a File to Sign");
                return;
            }

            clsSubEvent sub = clsSubEvent.GetList.Find(c => c.ID == Convert.ToInt64(lblid.Text));

            clsTenderDoc doc = new clsTenderDoc();
            doc.ActiveUser = AppDetails.GetActiveUser();
            doc.EventID = Convert.ToInt64(sub.EventID);
            doc.KeyFilePath = lblCertPath.Text;
            doc.NewFilePath = lblDownloadPath.Text;
            doc.OldFilePath = lbluploadPath.Text;
            doc.SubEventID = Convert.ToInt64(sub.ID);
            doc.UserID = Convert.ToInt64(AppDetails.GetActiveUser());
            doc.UserSystem = SystemDetails.GetUser_IP();
            List<clsTenderDoc> tenderDocs = clsTenderDoc.GetList;
            if (!tenderDocs.Exists(c => c.UserID == doc.UserID && c.SubEventID == doc.SubEventID))
            {
                doc.insert_Data();
                ClientScripts.Call("alert('Auction Document Uploaded Successfully'); location.href='Tenders.aspx';");
            }
            else
            {
                ClientScripts.Alert("Document Already Exists! Please Remove Old Document First.");
                return;
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while uploading zip/rar. Please try again later.");
        }
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {

    }
    protected void lnkPassSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            string uploadPath = "";
            string downloadPath = "";
            string certPath = "";
            mask.Style[HtmlTextWriterStyle.Display] = "none";
            if (flUploadFile.HasFile)
            {
                string ext = System.IO.Path.GetExtension(flUploadFile.FileName);
                uploadPath = "Upload/" + flUploadFile.FileName;
                flUploadFile.SaveAs(Server.MapPath(uploadPath));
            }
            else
            {
                ClientScripts.Alert("Please Upload a File to Sign");
                return;
            }
            if (txtPassword.Value == "")
            {
                ClientScripts.Alert("Please Enter Password");
                mask.Style[HtmlTextWriterStyle.Display] = "block";
                return;
            }
            long user = Convert.ToInt64(AppDetails.GetActiveUser());
            clsCertificate cert = clsCertificate.GetList.Find(c => c.UserId == user);
            certPath = cert.CertificatePath;
            if (certPath == "")
            {
                ClientScripts.Call("alert('Please upload Your Private Key File First');location.href='UploadDS.aspx';");
                return;
            }
            downloadPath = "download/";
            downloadPath += Guid.NewGuid().GetHashCode().ToString() + ".pdf";
            Cert myCert = new Cert();
            PdfReader reader = new PdfReader(Server.MapPath(uploadPath));
            MetaData MyMD = new MetaData();
            if (!myCert.checkFile(Server.MapPath(certPath), txtPassword.Value))
            {
                ClientScripts.Alert("Unable to read file. Please Check File and Password Again");
                return;
            }
            myCert = new Cert(Server.MapPath(certPath), txtPassword.Value);
            PDFSigner pdfs = new PDFSigner(Server.MapPath(uploadPath), Server.MapPath(downloadPath), myCert, MyMD);
            pdfs.Sign("Auction Uploading", "", "globaleauction.com", true);
            ClientScripts.Alert("File Signed Successfully");
            lblCertPath.Text = certPath;
            lblDownloadPath.Text = downloadPath;
            lbluploadPath.Text = uploadPath;
            clsSubEvent sub = clsSubEvent.GetList.Find(c => c.ID == Convert.ToInt64(lblid.Text));
            clsTenderDoc doc = new clsTenderDoc();
            doc.ActiveUser = AppDetails.GetActiveUser();
            doc.EventID = Convert.ToInt64(sub.EventID);
            doc.KeyFilePath = lblCertPath.Text;
            doc.NewFilePath = lblDownloadPath.Text;
            doc.OldFilePath = lbluploadPath.Text;
            doc.SubEventID = Convert.ToInt64(sub.ID);
            doc.UserID = Convert.ToInt64(AppDetails.GetActiveUser());
            doc.UserSystem = SystemDetails.GetUser_IP();
            List<clsTenderDoc> tenderDocs = clsTenderDoc.GetList;
            if (!tenderDocs.Exists(c => c.UserID == doc.UserID && c.SubEventID == doc.SubEventID))
            {
                doc.insert_Data();
                ClientScripts.Call("alert('Auction Document Uploaded Successfully'); location.href='Tenders.aspx';");
            }
            else
            {
                ClientScripts.Alert("Document Already Exists! Please Remove Old Document First.");
                return;
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while uploading auction data. Please try again later.");
        }
    }
}