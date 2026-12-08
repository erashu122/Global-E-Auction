using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NLog;


public partial class viewevt : System.Web.UI.Page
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
            if (Request.QueryString["EventID"] == null)
                ClientScripts.Call("location.parent.href='Default.aspx';");

            lblid.Text = clsCrypto.Decrypt(Request.QueryString["EventID"]);
            clsEvent evn = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(lblid.Text));
            if (evn.EventType == "Tenders")
                lblinspection.Text = "Opening Date";
            lblAuction1.Text = evn.AuctionName;
            lblauction.Text = evn.EventNo + "-" + evn.AuctionName;
            lbldescription.InnerHtml = evn.Details;
            lbldate.Text = evn.StartDate.Value.ToString("dd/MMM/yyyy");
            lblEndDate.Text = evn.EndDate.Value.ToString("dd/MMM/yyyy");

            lblbehalf.Text = evn.Onbehalf;
            lblType.Text = evn.EventType + "(" + evn.AuctionSubType + ")";
            lblinspectiondate.Text = evn.InspectionDate;
            lbladdress.Text = evn.Address;
            lblstrttime.Text = evn.StartTime.ToString();
            lblEndTime.Text = evn.EndTime.ToString();
            List<clsSubEvent> subEvents = clsSubEvent.GetList;
            gvSubEvent.DataSource = subEvents.FindAll(c => c.EventID == Convert.ToInt64(lblid.Text));
            gvSubEvent.DataBind();
            List<clsDocument> documents = clsDocument.GetList;
            rptdocument.DataSource = documents.FindAll(c => c.EventId == evn.ID);
            rptdocument.DataBind();
            if (lblauction.Text == "")
                lblauction.Text = "Nil";

            if (lbldescription.InnerText == "")
                lbldescription.InnerText = "Nil";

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
                dwn.EventId = Convert.ToInt64(clsCrypto.Decrypt(Request.QueryString["EventID"]));
                dwn.UserId = Convert.ToInt64(AppDetails.GetActiveUser());
                clsRegister usr = clsRegister.GetList.Find(c => c.UserID == dwn.UserId);
                if (usr != null)
                {
                    dwn.Name = (usr.Name.Length > 200) ? usr.Name.Substring(0, 200) : usr.Name;
                    dwn.PhoneNumber = usr.CellNumber;
                    dwn.EmailId = usr.EmailId;
                    dwn.ActiveUser = AppDetails.GetActiveUser();
                    dwn.UserSystem = SystemDetails.GetUser_IP();
                    dwn.insert_Data();
                }
                rptdocument.Visible = true;
                showdoc.Visible = false;
            }
            else
            {
                mask.Style[HtmlTextWriterStyle.Display] = "block";
            }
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
            clsDocDownloader dwn = clsDocDownloader.GetList.Find(c => c.EmailId == txtEmail.Value && c.EventId == evtID && c.CreationDate.Value.Date == DateTime.Now.Date);
            if (dwn != null)
            {
                rptdocument.Visible = true;
                showdoc.Visible = false;
                mask.Style[HtmlTextWriterStyle.Display] = "none";
                return;
            }
            SanitizeInput.SanitizeText_HtmlInputText(txtName, txtloginType, txtresponse);
            SanitizeInput.SanitizeFax_HtmlInputText(txtNumber);
            SanitizeInput.SanitizeEmail_HtmlInputText(txtEmail);
            Page.Validate();
            if (!Page.IsValid) { return; }

            dwn = new clsDocDownloader();
            dwn.EventId = evtID;
            dwn.UserId = 0;
            dwn.Name = txtName.Value;
            dwn.PhoneNumber = txtNumber.Value;
            dwn.EmailId = txtEmail.Value;
            dwn.LoginType = txtloginType.Value;
            dwn.WebResponse = txtresponse.Value;
            dwn.ActiveUser = "-1";
            dwn.UserSystem = SystemDetails.GetUser_IP();
            dwn.insert_Data();
            rptdocument.Visible = true;
            showdoc.Visible = false;
            mask.Style[HtmlTextWriterStyle.Display] = "none";
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while tracking the download.");
        }

    }
    protected void gvSubEvent_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Header || e.Row.RowType == DataControlRowType.Footer)
                return;
            e.Row.Cells[1].Text = (e.Row.RowIndex + 1).ToString();
            string str = "";
            var img = clsSubEvent.GetList.FindAll(c => c.ID == Convert.ToInt64(e.Row.Cells[0].Text)).Select(y => y.ImagePath).FirstOrDefault();
            if (img != null)
            {
                str += "<div style='width:230px;'> <img onclick='showthis(this);' src='" + img + "' style='cursor: zoom-in;max-height:100px;max-width:100px' /></div>";
            }
            List<clsSubEventImage> lst = clsSubEventImage.GetList.FindAll(c => c.SubEventID == Convert.ToInt64(e.Row.Cells[0].Text));
            foreach (clsSubEventImage l in lst)
            {
                str += "<div style='width:230px;'> <img onclick='showthis(this);' src='" + l.ImagePath + "' style='cursor: zoom-in;' /></div>";
            }

        ((HtmlContainerControl)e.Row.Cells[8].FindControl("imgCar")).InnerHtml = str;
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void lnkDetails_Click(object sender, EventArgs e)
    {
        LinkButton btn = sender as LinkButton;
        GridViewRow gvr = btn.Parent.Parent as GridViewRow;
        Response.Redirect("evtdetails.aspx?id=" + clsCrypto.Encrypt(gvr.Cells[0].Text));
    }
}