using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NLog;


public partial class evtdetails : System.Web.UI.Page
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_PreInit (object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Request.QueryString["ID"] == null)
                ClientScripts.Call("location.parent.href='Default.aspx';");

            lblid.Text = clsCrypto.Decrypt(Request.QueryString["ID"]);
            clsSubEvent se = clsSubEvent.GetList.Find(c => c.ID == Convert.ToInt64(lblid.Text));
            if (se == null)
            {
                ClientScripts.Alert("Invalid Access to event");
                return;
            }

            lblAuction1.Text = se.EventName;
            lblsubauction.Text = se.SubLotName;
            lbldescription.InnerHtml = se.Specifications;
            lblstrttime.Text = se.End.ToString("dd-MMM-yyyy hh:mm:ss");
            lblbehalf.Text = se.StartValuestr;
            lblat.Text = se.Incrementstr;
            lblRule.Text = se.Rule;
            lblDetails.Text = se.Details;
            lblinspectiondate.Text = se.SerialNo.Value.ToString();
            lbladdress.Text = se.Location;
            lbldate.Text = se.Start.ToString("dd-MMM-yyyy hh:mm:ss");
            List<clsSubEventImage> documents = clsSubEventImage.GetList.FindAll(c => c.SubEventID == se.ID);
            string str = "";
            foreach (clsSubEventImage s in documents)
            {
                str += "<div><img onclick='showthis(this);' src='" + s.ImagePath + "' style='cursor: zoom-in;max-height:450px; width:auto; margin:auto;'></div>";
            }
            imgCar.InnerHtml = str;
            if (lblsubauction.Text == "")
                lblsubauction.Text = "Nil";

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
                dwn.Name = usr.Name;
                dwn.PhoneNumber = usr.CellNumber;
                dwn.EmailId = usr.EmailId;
                dwn.ActiveUser = AppDetails.GetActiveUser();
                dwn.UserSystem = SystemDetails.GetUser_IP();
                dwn.insert_Data();
            }
            else
            {
                mask.Style[HtmlTextWriterStyle.Display] = "block";
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while inserting document. Please try again later.");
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
            dwn.Name = txtName.Value;
            dwn.PhoneNumber = txtNumber.Value;
            dwn.EmailId = txtEmail.Value;
            dwn.ActiveUser = "-1";
            dwn.UserSystem = SystemDetails.GetUser_IP();
            dwn.insert_Data();
            mask.Style[HtmlTextWriterStyle.Display] = "none";
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while submitting data. Please try again later.");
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
                str += "<div style='width:150px;'> <img src='" + l.ImagePath + "' /></div>";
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

    }
}