using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using NLog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class TenderListDownload : System.Web.UI.Page
{
    public string key1 = "", key2 = "";
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    //static clsBid[] arraybid;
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
                List<clsEvent> evnt = clsEvent.GetList;
                string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
                if (string.IsNullOrEmpty(type))
                {
                    var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
                    type = rg.UserType;
                }
                if (type.ToLower() == "invigilator")
                {
                    List<clsEventPermission> permit = clsEventPermission.GetList.FindAll(c => (c.UserID == user));
                    evnt = evnt.FindAll(c => permit.Select(a => a.EventID).Contains(c.ID)).OrderByDescending(c => c.ID).ToList();
                }
                ddlEvent.DataSource = evnt.FindAll(c => c.EventType == "Tenders").OrderByDescending(c => c.ID).ToList();
                ddlEvent.DataTextField = "EventName";
                ddlEvent.DataValueField = "ID";
                ddlEvent.DataBind();
                ddlEvent.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));

                ddlUsers.Visible = (type.ToLower() == "invigilator") ? false : true;
                btnFind.Visible = (type.ToLower() == "invigilator") ? false : true;
                //ddlUsers.DataSource = clsLogin.Select(clsLogin.GetList, clsLogin.(c=>c.Usertype", Op.ContainsIgnoreCase, "customer", ));
                ddlUsers.DataSource = clsRegister.GetList;
                ddlUsers.DataTextField = "Name";
                ddlUsers.DataValueField = "UserID";
                ddlUsers.DataBind();
                ddlUsers.Items.Insert(0, new System.Web.UI.WebControls.ListItem("All", "0"));
            }
            key1 = "607490BE-18CA-43D7-B11A-57E2621B0137";
            key2 = "2D59831C-78AC-4227-B3F3-CE656636C23E";
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }

    public static List<clsSubEvent> GetUserEvents(List<clsSubEvent> SubEvents)
    {
        long user = Convert.ToInt64(AppDetails.GetActiveUser());
        List<clsEventPermission> permit = clsEventPermission.GetList;
        List<clsSubEvent> events = new List<clsSubEvent>();
        foreach (clsSubEvent se in SubEvents)
        {
            if (permit.FindAll(c=>c.SubEventID == se.ID && c.UserID == user).Count != 0)
                events.Add(se);
        }

        return events;
    }
    protected void btnfind_Click(object sender, EventArgs e)
    {
        try
        {
            Bindgrid(Convert.ToInt64(lblEventID.Text));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding data. Please try again later.");
        }
    }
    List<clsEventPermission> permits;
    public void Bindgrid(long EventID)
    {
        long user = Convert.ToInt64(AppDetails.GetActiveUser());
        clsEvent evt = clsEvent.GetList.Find(c => c.ID == EventID);
        string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
        if (string.IsNullOrEmpty(type))
        {
            var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
            type = rg.UserType;
        }
        if (type.ToLower() == "invigilator")
        {
            try
            {
                if (Convert.ToDateTime(evt.InspectionDate).CompareTo(SystemDetails.IndiaNow.Date) > -1)
                {
                    ClientScripts.Alert("Tender Cannot Be Opened Before Tender Opening Date");
                    return;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message + ex.InnerException);
            }
        }
        List<clsTenderDoc> docs = clsTenderDoc.GetList.FindAll(c => c.EventID == Convert.ToInt64(ddlEvent.SelectedItem.Value));

        if (ddlUsers.SelectedIndex != 0)
            docs = docs.FindAll(c => c.UserID == Convert.ToInt64(ddlUsers.SelectedItem.Value));
        permits = clsEventPermission.GetList.FindAll(c => c.EventID == Convert.ToInt64(ddlEvent.SelectedItem.Value) && c.UserID == user);
        docs = (ddlORder.SelectedItem.Value.ToLower() == "asc") ? docs.OrderBy(c => c.GetType().GetProperty(ddlSort.SelectedItem.Value).GetValue(c, null)).ToList() : docs.OrderByDescending(c => c.GetType().GetProperty(ddlSort.SelectedItem.Value).GetValue(c, null)).ToList();
        gvdocument.DataSource = docs;
        gvdocument.DataBind();
        
    }

    #region Sizes
    private string[] SizeSuffixes = { "bytes", "KB", "MB", "GB", "TB", "PB", "EB", "ZB", "YB" };

    private string GetDirectorySizeValue(string str)
    {
        //if (value < 0) { return "-" + SizeSuffix(-value); }
        long size = GetDirectorySize(str);
        int i = 0;
        decimal dValue = (decimal)size;
        while (Math.Round(dValue / 1024) >= 1)
        {
            dValue /= 1024;
            i++;
        }

        return string.Format("{0:n1} {1}", dValue, SizeSuffixes[i]);
    }

    private string GetFileSizeValue(string str)
    {
        //if (value < 0) { return "-" + SizeSuffix(-value); }
        long size = GetFileSize(str);
        int i = 0;
        decimal dValue = (decimal)size;

        while (Math.Round(dValue / 1024) >= 1)
        {
            dValue /= 1024;
            i++;
        }

        return string.Format("{0:n1} {1}", dValue, SizeSuffixes[i]);
    }

    private long GetFileSize(string filename)
    {
        try
        {
            FileInfo fi = new FileInfo(Server.MapPath(filename));
            return fi.Length;
        }
        catch (Exception ex) 
        {
            logger.Error(ex.Message + ex.InnerException);
            return 0; 
        }
    }
    private long GetDirectorySize(string directory)
    {

        long size = 0;
        try
        {
            foreach (string dir in Directory.GetDirectories(directory))
            {
                size += GetDirectorySize(dir);
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
        }
        try
        {
            foreach (string file in Directory.GetFiles(directory))
            {
                size += GetFileSize(file);
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
        }
        return size;
    }
    #endregion
    protected void gvdocument_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowIndex == -1)
                return;
            e.Row.Cells[0].Text = (e.Row.RowIndex + 1).ToString();
            clsRegister reg = clsRegister.GetList.Find(c => c.UserID == Convert.ToInt64(e.Row.Cells[8].Text));
            e.Row.Cells[5].Text = reg.OrgName; //(Session["AA_Type"].ToString().ToLower() == "invigilator") ? clsCrypto.Encrypt(reg.OrgName).Substring(0, 10) : reg.OrgName;
            e.Row.Cells[7].Text = GetFileSizeValue(e.Row.Cells[2].Text);
            string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
            if (string.IsNullOrEmpty(type))
            {
                var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
                type = rg.UserType;
            }
            if (type.ToLower() != "administrator" && type.ToLower() != "client")
            {
                long user = Convert.ToInt64(AppDetails.GetActiveUser());

                if (permits == null)
                    permits = clsEventPermission.GetList.FindAll(c => c.EventID == Convert.ToInt64(ddlEvent.SelectedItem.Value) && c.UserID == user);

                permits = permits.FindAll(c => c.SubEventID == Convert.ToInt64(e.Row.Cells[10].Text));
                if (permits.Count > 0)
                {
                    if (!permits[0].DocDownload)
                    {
                        HyperLink hl = (e.Row.Cells[6].FindControl("hlDownload") as HyperLink);
                        hl.NavigateUrl = "";
                        hl.Text = "<i class='fa fa-ban fa-2x'></i>";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding data. Please try again later.");
        }
    }
    protected void gvdocument_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvdocument.PageIndex = e.NewPageIndex;
            Bindgrid(Convert.ToInt64(lblEventID.Text));//, ddsortby.SelectedItem.Value, ddorderby.SelectedItem.Value);
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding data. Please try again later.");
        }
    }
    protected void lbutSAve_Click(object sender, EventArgs e)
    {
        try
        {
            clsInspectionBid inspectbid = new clsInspectionBid();
            inspectbid.ActiveUser = AppDetails.GetActiveUser();
            inspectbid.EventID = Convert.ToInt64(lblEventID.Text);
            inspectbid.UserId = Convert.ToInt64(AppDetails.GetActiveUser());
            inspectbid.UserSystem = SystemDetails.GetUser_IP();

            for (int i = 0; i < gvdocument.Rows.Count; i++)
            {
                if (Convert.ToDateTime(gvdocument.Rows[i].Cells[4].Text).CompareTo(SystemDetails.IndiaNow) < 0)
                    continue;
                inspectbid.SubEventID = Convert.ToInt64(gvdocument.Rows[i].Cells[1].Text);
                inspectbid.InspectionTime = SystemDetails.IndiaNow;
                inspectbid.Amount = Convert.ToDouble((gvdocument.Rows[i].Cells[1].FindControl("txtReserve") as TextBox).Text);
                inspectbid.insert_Data();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while saving data. Please try again later.");
        }
    }
    protected void gvdocument_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Upload")
            {
                Session["SubEventID"] = gvdocument.Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text;
                Response.Redirect("UploadTender.aspx", false);
            }
            else if (e.CommandName == "Remove")
            {

            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding data. Please try again later.");
        }
    }
    protected void btnFind_Click(object sender, EventArgs e)
    {
        Bindgrid(Convert.ToInt64(ddlEvent.SelectedItem.Value));
    }
    protected void ddlEvent_SelectedIndexChanged(object sender, EventArgs e)
    {
        string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
        if (string.IsNullOrEmpty(type))
        {
            var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
            type = rg.UserType;
        }
        if (type.ToLower() == "invigilator")
            mask.Style[HtmlTextWriterStyle.Display] = "block";
    }
    protected void lnkPassSubmit_Click(object sender, EventArgs e)
    {
        long user = Convert.ToInt64(AppDetails.GetActiveUser());
        clsLogin log = clsLogin.GetList.Find(c => c.UserId == user);
        if (log.Password == txtPassword.Value || log.DefaultPassword == txtPassword.Value)
        {
            Bindgrid(Convert.ToInt64(ddlEvent.SelectedItem.Value));
            mask.Style[HtmlTextWriterStyle.Display] = "none";
        }
        else
        {
            ClientScripts.Alert("Invalid Password");
        }
        
    }
}