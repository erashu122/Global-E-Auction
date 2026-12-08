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

public partial class UploadSubEventImages : System.Web.UI.Page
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
        if (type.ToLower() == "client")
            MasterPageFile = AppDetails.getMasterPage(type);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Bindevent();
                BindSubevent();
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
            List<clsEvent> events = clsEvent.GetList;
            events.Remove(events.Find(a => a.ID == 0));
            ddlevent.DataSource = events.FindAll(c => c.EventType != "Tenders").OrderByDescending(c => c.ID);
            ddlevent.DataTextField = "EventName";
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
        List<clsSubEventImage> imgs = clsSubEventImage.GetList;
        if (ddlevent.SelectedIndex != 0)
            imgs = imgs.FindAll(c => c.EventID == Convert.ToInt64(ddlevent.SelectedItem.Value));
        if (ddsubecent.SelectedIndex != 0)
            imgs = imgs.FindAll(c => c.SubEventID == Convert.ToInt64(ddsubecent.SelectedItem.Value));
        dlSlider.DataSource = imgs;
        dlSlider.DataBind();
    }
    protected void btnUpload_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddsubecent.SelectedIndex == 0)
            {
                ClientScripts.Alert("Please Select SubEvent First");
                return;
            }
            List<clsSubEventImage> imgs = new List<clsSubEventImage>();
            clsSubEventImage csi = new clsSubEventImage();
            HttpFileCollection _HttpFileCollection = Request.Files;
            int maxFileSize = 2 * 1024 * 1024;
            for (int i = 0; i < _HttpFileCollection.Count; i++)
            {
                csi = new clsSubEventImage();
                csi.EventID = Convert.ToInt64(ddlevent.SelectedItem.Value);
                csi.SubEventID = Convert.ToInt64(ddsubecent.SelectedItem.Value);
                string tick = DateTime.Now.Ticks.ToString();
                tick += i.ToString();
                HttpPostedFile _HttpPostedFile = _HttpFileCollection[i];
                string strpath = System.IO.Path.GetExtension(_HttpPostedFile.FileName);
                int fileSize = _HttpPostedFile.ContentLength;

                if (fileSize > maxFileSize || (strpath.ToLower() != ".jpg" && strpath.ToLower() != ".jpeg" && strpath.ToLower() != ".png" && strpath.ToLower() != ".bmp"))
                {
                    continue;
                }
                csi.ImagePath = "sublot_image/" + tick + strpath;
                if (_HttpPostedFile.ContentLength > 0) _HttpPostedFile.SaveAs(Server.MapPath("sublot_image/" + tick + strpath));
                imgs.Add(csi);
            }
            if (imgs.Any())
            {
                clsSubEventImage.insert_BulkData(imgs);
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
    public void BindSubevent()
    {
        try
        {
            List<clsSubEvent> _subevent = clsSubEvent.GetList.FindAll(c => c.EventID == Convert.ToInt64(ddlevent.SelectedItem.Value));
            clsSubEvent sub = new clsSubEvent();
            ddsubecent.DataSource = _subevent;
            ddsubecent.DataTextField = "SubEventName";
            ddsubecent.DataValueField = "ID";
            ddsubecent.DataBind();
            ddsubecent.Items.Insert(0, (new System.Web.UI.WebControls.ListItem("All Sub Event", "0")));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading sub events. Please try again later.");
        }
    }
    

    protected void ddlevent_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            clsEvent even = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
            if (even != null && even.End.CompareTo(DateTime.Now) < 0)
            {
                ddlevent.SelectedIndex = 0;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not add subevent in  Expired event');", true);

            }
            else if (even != null && even.Start.CompareTo(DateTime.Now) < 0)
            {
                ddlevent.SelectedIndex = 0;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not add subevent in Live event');", true);


            }
            else
            {
                BindSubevent();
                Bindgrid();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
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
    protected void lnkRemove_Click(object sender, EventArgs e)
    {
        try {
            LinkButton btn = sender as LinkButton;
            Label lbid = btn.Parent.FindControl("lblid") as Label;
            string sql = "Select * From tblnews where ID='" + lbid.Text + "'";
            clsSubEventImage csi = clsSubEventImage.GetList.Find(c => c.ID == Convert.ToInt64(lbid.Text));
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
}
