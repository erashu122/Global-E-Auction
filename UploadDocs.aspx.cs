using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;

public partial class UploadDocs : System.Web.UI.Page
{
    int maxFileSize = 2 * 1024 * 1024;

    string[] allowedImageExts = { ".jpg", ".jpeg", ".png", ".gif" };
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
                long user = Convert.ToInt64(AppDetails.GetActiveUser());
                clsRegister cr = clsRegister.GetList.Find(c => c.UserID == user);
                ddltype.DataSource = DocumentUpload.GetList;
                ddltype.DataBind();
                ddltype.Items.Insert(0, new ListItem("Select"));
                lblid.Text = cr.ID.ToString();
                fill_Grid();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }

    
    protected void btnsubmit_Click(object sender, EventArgs e)
    {
        try
        {
            clsRegister cr = new clsRegister();
            cr.ID = Convert.ToInt64(lblid.Text);
            cr.UserID = Convert.ToInt64(AppDetails.GetActiveUser());

            cr.UserSystem = SystemDetails.GetUser_IP();
            cr.ActiveUser = AppDetails.GetActiveUser();
            cr.update_Data();
            ClientScripts.Alert("Data Update Successfully.");
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while updating data. Please try again later.");
        }
    }
    public void fill_Grid()
    {
        DataTable dat = new DataTable();
        dat.Columns.Add("docType"); dat.Columns.Add("docFile"); dat.Columns.Add("docStatus"); dat.Columns.Add("ID");
        
        string user = AppDetails.GetActiveUser();
        List<clsUserDoc> docs = clsUserDoc.GetList.FindAll(c => c.UserID == Convert.ToInt64(user));
        foreach (string d in DocumentUpload.GetList)
        {
            DataRow dr = dat.NewRow();
            dr["docType"]=d;
            clsUserDoc doc = docs.Find(c => c.DocType == d);
            if (doc != null)
            {
                dr["docFile"] = doc.DocFile;
                dr["docStatus"] = "Uploaded";
                dr["ID"] = doc.ID.ToString();
            }
            else
            {
                dr["docFile"] = "";
                dr["docStatus"] = "";
                dr["ID"] = "";
            }
            dat.Rows.Add(dr);
        }
        gvData.DataSource = dat;
        gvData.DataBind();
    }
    protected void uploaddoc1_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.HttpMethod.ToUpper() != "POST")
            {
                logger.Warn("Blocked non-POST upload attempt via: " + Request.HttpMethod);
                Response.StatusCode = 405; // Method Not Allowed
                Response.End();
                return;
            }
            if (ddltype.SelectedIndex == 0)
            {
                ClientScripts.Alert("Please select Document Type first.");
                ddltype.Focus();
                return;
            }
            
                if (!flAddress.HasFile)
            {
                ClientScripts.Alert("Please upload a file first.");
                return;
            }

            string ext = Path.GetExtension(flAddress.FileName).ToLowerInvariant();
            int fileSize = flAddress.PostedFile.ContentLength;

            string[] allowedAllExts = allowedImageExts.Concat(new[] { ".pdf" }).ToArray();
            if (ddltype.SelectedIndex != 1)
            {
                if (!allowedAllExts.Contains(ext))
                {
                    ClientScripts.Alert("Only PDF or image files (JPG, PNG, GIF) are allowed.");
                    return;
                }
            }

            string docType = ddltype.SelectedItem.Text;

            if ((docType == DocumentUpload.Letter_Head || docType == DocumentUpload.Stamp) && !allowedImageExts.Contains(ext))
            {
                ClientScripts.Alert("Please upload an image file only. PDF is not acceptable for Letter Head or Stamp.");
                return;
            }

            long userId = Convert.ToInt64(AppDetails.GetActiveUser());
            clsRegister user = clsRegister.GetList.Find(c => c.UserID == userId);
            string folderName = user.EmailId.Replace("@", "_").Replace(".", "_");
            string folderPath = Path.Combine(Server.MapPath("~/userdocs/"), folderName);

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string fileName = DateTime.Now.Ticks.ToString() + ext;
            string relativeFilePath = "userdocs/" + folderName + "/" + fileName;
            string fullPath = Path.Combine(folderPath, fileName);

            flAddress.SaveAs(fullPath);

            clsUserDoc cud = new clsUserDoc
            {
                DocFile = relativeFilePath,
                DocType = docType,
                UserID = userId
            };
            cud.ID = cud.Exists();

            if (cud.ID == 0)
                cud.insert_Data();
            else
                cud.update_Data();

            ClientScripts.Alert("File uploaded successfully.");
            fill_Grid();
            ddltype.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while uploading doc. Please try again later.");
        }
    }

    protected void removedoc1_Click(object sender, EventArgs e)
    {
        
    }
    protected void removedoc2_Click(object sender, EventArgs e)
    {
        
    }
    protected void removedoc3_Click(object sender, EventArgs e)
    {

    }

    protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Select")
            {
                string id = gvData.Rows[Convert.ToInt32(e.CommandArgument)].Cells[4].Text;
                clsUserDoc u = clsUserDoc.GetList.Find(c => c.ID == Convert.ToInt64(id));
                if (System.IO.File.Exists(Server.MapPath(u.DocFile)))
                    System.IO.File.Delete(Server.MapPath(u.DocFile));
                u.delete_Data();
                ClientScripts.Alert("Document Removed Successfully");
                fill_Grid();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while uploading doc. Please try again later.");
        }
    }
}