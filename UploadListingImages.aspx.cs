using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using System.IO;
using System.Text;
using NLog;

public partial class UploadListingImages : System.Web.UI.Page
{
    //static clsBid[] arraybid;
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_PreInit(object sender, EventArgs e)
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
            MasterPageFile = AppDetails.getMasterPage(type);
        else
            ClientScripts.Call("alert('This feature is available for E-Market Place User only. Please Subscribe premium services from Global E-Auction.'); location.href='login.aspx';");

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Bindevent();
                if (Session["ListingID"] != null)
                {
                    ddlevent.SelectedIndex = ddlevent.Items.IndexOf(ddlevent.Items.FindByValue(Session["ListingID"].ToString()));
                    btnfind_Click(sender, e);
                }
                //Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));            
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
    
    public void Bindevent()
    {
        try
        {
            List<clsListing> events = clsListing.GetList;
            events.Remove(events.Find(a => a.ID == 0));
            string userId = AppDetails.GetActiveUser();
            if (AppDetails.GetUserType() != "Administrator")
                events = events.FindAll(c => c.UserID == Convert.ToInt64(userId)).OrderByDescending(c => c.ID).ToList();
            ddlevent.DataSource = events;
            ddlevent.DataTextField = "SaleName";
            ddlevent.DataValueField = "ID";
            ddlevent.DataBind();
            ddlevent.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading events. Please try again later.");
        }
    }
    protected void btnfind_Click(object sender, EventArgs e)
    {
        try
        {
            Bindgrid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }

    public void Bindgrid()
    {
        //if (ddsubecent.SelectedIndex < 1)
        //{
        //    ClientScripts.Alert("Please Select SubEvent First");
        //    return;
        //}
        List<clsListingImage> imgs = null;
        if (ddlevent.SelectedIndex != 0)
        {
            imgs=clsListingImage.GetList;
            imgs = imgs.FindAll(c => c.ListingID == Convert.ToInt64(ddlevent.SelectedItem.Value));
        }
            
        
        dlSlider.DataSource = imgs;
        dlSlider.DataBind();
    }
    protected void btnUpload_Click(object sender, EventArgs e)
    {
        try
        {
            List<clsListingImage> imgs = new List<clsListingImage>();
            clsListingImage csi = new clsListingImage();
            HttpFileCollection _HttpFileCollection = Request.Files;
            int maxFileSize = 2 * 1024 * 1024;
            for (int i = 0; i < _HttpFileCollection.Count; i++)
            {
                csi = new clsListingImage();
                csi.ListingID = Convert.ToInt64(ddlevent.SelectedItem.Value);
                string tick = DateTime.Now.Ticks.ToString();
                HttpPostedFile _HttpPostedFile = _HttpFileCollection[i];
                string strpath = System.IO.Path.GetExtension(flUpload.FileName);
                int fileSize = _HttpPostedFile.ContentLength;

                if (fileSize > maxFileSize || (strpath.ToLower() != ".jpg" && strpath.ToLower() != ".jpeg" && strpath.ToLower() != ".png" && strpath.ToLower() != ".bmp"))
                {
                    continue;
                }
                csi.ImagePath = "list_image/" + tick + strpath;
                if (_HttpPostedFile.ContentLength > 0) _HttpPostedFile.SaveAs(Server.MapPath("list_image/" + tick + strpath));
                imgs.Add(csi);
            }
            if (imgs.Any())
            {
                clsListingImage.insert_BulkData(imgs);
                ClientScripts.Alert("Image(s) Uploaded Successfully");
                Bindgrid();
            }
            else
            {
                ClientScripts.Alert("Only image files and max size 2 MB are supported .");
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while uploading image. Please try again later.");
        }
    }

    

    protected void lnkRemove_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton btn = sender as LinkButton;
            Label lbid = btn.Parent.FindControl("lblid") as Label;
            clsListingImage csi = clsListingImage.GetList.Find(c => c.ID == Convert.ToInt64(lbid.Text));
            if (csi != null)
            {
                if (System.IO.File.Exists(Server.MapPath(csi.ImagePath)))
                    System.IO.File.Delete(Server.MapPath(csi.ImagePath));
                csi.delete_Data();
            }
            Bindgrid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while removing data. Please try again later.");
        }
    }
    protected void ddsubecent_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Bindgrid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
}
