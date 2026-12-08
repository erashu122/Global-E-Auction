using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;


public partial class _Document : System.Web.UI.Page
{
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
        if (type.ToLower() == "client" || type.ToLower() == "premiumuser")
            MasterPageFile = AppDetails.getMasterPage(type);
    }
    
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {

                LabelDatestart.Text = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                LabelDateEnd.Text = SystemDetails.IndiaNow.Date.ToString("dd-MMM-yyyy");
                LabelTimeStart.Text = SystemDetails.IndiaNow.TimeOfDay.ToString();
                LabelTimeEnd.Text = SystemDetails.IndiaNow.TimeOfDay.ToString();
                string id = Request.QueryString["ID"];

                if (id == null)
                    Response.Redirect("createEvent.aspx", false);

                long ID = Convert.ToInt64(clsCrypto.Decrypt(id));
                clsEvent cle = clsEvent.GetList.Find(c => c.ID == ID);

                lbleventtype.Text = cle.EventType;
                lbleventname.Text = cle.AuctionName;
                LabelDatestart.Text = cle.StartDate.Value.ToString("dd-MMM-yyyy");
                LabelTimeStart.Text = cle.StartTime.Value.ToString();
                LabelTimeEnd.Text = cle.EndTime.ToString();
                LabelDateEnd.Text = cle.EndDate.Value.ToString("dd-MMM-yyyy");
                lblAddress.Text = cle.Address;
                lblevent.Text = cle.ID.ToString();
                fill_Grid();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading page. Please try again later.");
        }
    }

    protected void fill_Grid()
    {
        try
        {
            gvdocument.DataSource = clsDocument.GetList.FindAll(c => c.EventId == Convert.ToInt64(lblevent.Text));
            gvdocument.DataBind();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }

    protected void uploaddoc_Click(object sender, EventArgs e)
    {
        try
        {
            clsDocument document = new clsDocument();
            var data=clsEvent.GetList.Where(c => c.ID == Convert.ToInt64(lblevent.Text)).Select(x=>x.EventType).FirstOrDefault();
            document.NameOfDocument = SanitizeInput.SanitizeText(txtdocument.Value);
            string ext = System.IO.Path.GetExtension(fldocument.FileName);
            if (ext.ToLower() == ".zip" || ext.ToLower() == ".rar")
            {
                ClientScripts.Alert("Zip or Rar Files are supported.");
                return;
            }
            string addproof = "upload/" + Math.Abs(SystemDetails.IndiaNow.Ticks).ToString() + ext;
            fldocument.SaveAs(Server.MapPath(addproof));
            doc.Text = addproof;
            document.Link = addproof;
            document.ActiveUser = "techuser";
            document.UserSystem = SystemDetails.GetUser_IP();
            document.EventId = Convert.ToInt64(lblevent.Text);
            document.ID = Convert.ToInt64(lblid.Text);
            if(data!=null &&data=="Forward Auction")
            {
                document.status = 0;
            }
            else
            {
                document.status = 2;
            }
            if (!clsDocument.GetList.Exists(c => c.EventId == document.EventId && c.NameOfDocument == document.NameOfDocument && c.ID == document.ID))
            {
                document.insert_Data();
                ClientScripts.Alert("Document Saved Successfully!!");
            }
            else
                ClientScripts.Alert("Document Already Exist!");

            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while uploading doc. Please try again later.");
        }
    }

    protected void gvdocument_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            clsDocument doc = new clsDocument();
            long id = Convert.ToInt64(gvdocument.Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text);
            lblid.Text = id.ToString();
            doc = clsDocument.GetList.ToList().Find(a => a.ID == id);
            if (e.CommandName == "Remove")
            {
                System.IO.File.Delete(Server.MapPath(doc.Link));
                doc.delete_Data();

                ClientScripts.Alert("Data Deleted Successfully");
                fill_Grid();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void gvdocument_PageIndexChanged(object sender, EventArgs e)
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
    protected void gvdocument_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvdocument.PageIndex = e.NewPageIndex;
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
}