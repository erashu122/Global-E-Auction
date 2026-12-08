using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using NLog;


public partial class viewevent : System.Web.UI.Page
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
		if (AppDetails.GetActiveUser() == "")
        {
            this.MasterPageFile = "FrontPage.master";
        }
        else if (type.ToLower() != "administrator")
        {
            MasterPageFile = AppDetails.getMasterPage(type);
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["EventID"] == null)
                 Response.Redirect("default.aspx",false);

            lblid.Text = Session["EventID"].ToString();
            clsEvent evn = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(lblid.Text));
            lblauction.Text = evn.AuctionName;
            lbldescription.Text = evn.Details;
            lbldate.Text = evn.StartDate.Value.ToString("dd/MMM/yyyy");
            lblstrttime.Text = evn.StartTime.Value.ToString();
            lblbehalf.Text = evn.Onbehalf;
            lblinspectiondate.Text = evn.InspectionDate;
            lbladdress.Text = evn.Address;
            List<clsDocument> documents = clsDocument.GetList;
            rptdocument.DataSource = documents.FindAll(c => c.EventId == evn.ID);
            rptdocument.DataBind();
            if (lblauction.Text == "")
                lblauction.Text = "Nil";

            if (lbldescription.Text == "")
                lbldescription.Text = "Nil";

            if (lbldate.Text == "")
                lbldate.Text = "Not Available";

            if (lblstrttime.Text == "")
                lblstrttime.Text = "Not Available";

            if (lblbehalf.Text == "")
                lblbehalf.Text = "Nil";

            if (lblinspectiondate.Text == "")
                lblinspectiondate.Text = "Not Available";

            if (lbladdress.Text == "")
                lbladdress.Text = "Nil";
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        mask.Style[HtmlTextWriterStyle.Display] = "none";
    }
    protected void document_Click(object sender, EventArgs e)
    {
        try
        {
            if (AppDetails.GetActiveUser() != "")
            {
                clsDocDownloader dwn = new clsDocDownloader();
                dwn.EventId = Convert.ToInt64(lblid.Text);
                dwn.UserId = Convert.ToInt64(AppDetails.GetActiveUser());
                clsLogin usr = clsLogin.GetList.Find(c => c.UserId == dwn.UserId.Value);
                dwn.Name = (usr != null) ? ((usr.PersonName.Length > 200) ? usr.PersonName.Substring(0, 200) : usr.PersonName) : "";
                dwn.EmailId = usr.EmailID;
                dwn.ActiveUser = AppDetails.GetActiveUser();
                dwn.UserSystem = SystemDetails.GetUser_IP();
                dwn.insert_Data();
                rptdocument.Visible = true;
                showdoc.Visible = false;
            }
            else
                mask.Style[HtmlTextWriterStyle.Display] = "block";
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while tracking the download.");
        }
    }



    protected void btnsubmit_Click(object sender, EventArgs e)
    {
        try
        {
            long evtID = Convert.ToInt64(clsCrypto.Decrypt(Request.QueryString["EventID"]));
            clsDocDownloader dwn = clsDocDownloader.GetList.Find(c => c.PhoneNumber == txtNumber.Value && c.EventId == evtID && c.CreationDate.Value.Date == DateTime.Now.Date);
            if (dwn != null)
            {
                rptdocument.Visible = true;
                showdoc.Visible = false;
                mask.Style[HtmlTextWriterStyle.Display] = "none";
                return;
            }
            SanitizeInput.SanitizeText_HtmlInputText(txtName);
            SanitizeInput.SanitizeFax_HtmlInputText(txtNumber);
            SanitizeInput.SanitizeEmail_HtmlInputText(txtEmail);
            Page.Validate();
            if (!Page.IsValid) { return; }
            dwn = new clsDocDownloader();
            dwn.EventId = evtID;
            dwn.UserId = 0;
            dwn.Name = (txtName.Value.Length > 200) ? txtName.Value.Substring(0, 200) : txtName.Value;
            dwn.PhoneNumber = txtNumber.Value;
            dwn.EmailId = txtEmail.Value;
            dwn.ActiveUser = AppDetails.GetActiveUser();
            dwn.UserSystem = SystemDetails.GetUser_IP();
            dwn.insert_Data();
            rptdocument.Visible = true;
            showdoc.Visible = false;
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while tracking the download.");
        }
    }
}