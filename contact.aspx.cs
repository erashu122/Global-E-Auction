using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;

public partial class contact : System.Web.UI.Page
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            string userIp = SystemDetails.GetUser_IP();
            string cacheKey = string.Format("RateLimit_{0}", userIp);
            if (RateLimiter.IsRateLimited(cacheKey))
            {
                ClientScripts.AlertandReload("You have submitted too many requests. Please try again after a minute.");
                return;
            }
            SanitizeInput.SanitizeText_TextBox(txtEmailID);
            SanitizeInput.SanitizeText_HtmlInputText(txtfullname, txtSubject);
            SanitizeInput.SanitizeText_HtmlTextArea(txtMessage);
            Page.Validate();
            if (!Page.IsValid) { return; }
            tblcontact contact = new tblcontact();
            contact.name = txtfullname.Value;
            contact.subject = txtSubject.Value;
            contact.email = txtEmailID.Text;
            contact.description = txtMessage.Value;
            contact.insert_Data();
            string Message = "";
            Message = "Dear Global E-Auction Team, <br/>";
            Message += "You have a new Enquiry from the Website: globaleauction.com<br/>";
            Message += "<b>Details</b><br/>";
            Message += "<b>Full Name : </b>" + txtfullname.Value     + "<br/>";
            Message += "<b>Email ID: </b>" + txtEmailID.Text + "<br/>";
            Message += "<b>Subject: </b>" + txtSubject.Value + "<br/>";
            Message += "<b>Message: </b>" + txtMessage.Value + "<br/>";
            Message += "Thanks<br/>Global E-Auction.";
            clsMail.SendMail("support@global-eauction.com", "New Enquiry!!!", Message, "care@global-eauction.com");
            ClientScripts.AlertandReload("We have Received you query. Our Representative will contact you soon.");
            txtMessage.Value = "";
            txtEmailID.Text = "";
            txtfullname.Value = "";
            txtSubject.Value = "";
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while submiting query. Please try again later.");
        }
    }
}