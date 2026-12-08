using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;

public partial class e_marketplace : System.Web.UI.Page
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

            SanitizeInput.SanitizeText_HtmlInputText(txtfullname, txtcompany, country, txtrequir);
            SanitizeInput.SanitizeText_HtmlTextArea(txtdetail);
            SanitizeInput.SanitizeEmail_HtmlInputText(txtEMail);
            SanitizeInput.SanitizeFax_HtmlInputText(txtMob);
            Page.Validate();
            if (!Page.IsValid) { return; }

            string Message = "";
            Message = "Dear Global E-Auction Team, <br/>";
            Message += "You have a new Requirment from the Website: globaleauction.com<br/>";
            Message += "<b>Details</b><br/>";
            Message += "<b>Full Name : </b>" + txtfullname.Value + "<br/>";
            Message += "<b>Email ID: </b>" + txtEMail.Value + "<br/>";
            Message += "<b>Mobile: </b>" + txtMob.Value + "<br/>";
            Message += "<b>Company: </b>" + txtcompany.Value + "<br/>";
            Message += "<b>Country: </b>" + country.Value + "<br/>";
            Message += "<b>Requirements: </b>" + txtrequir.Value + "<br/>";
            Message += "<b>Details: </b>" + txtdetail.Value + "<br/>";
            Message += "Thanks<br/>Global E-Auction.";
            clsMail.SendMail("admin@global-eauction.com", "New Feedback!!!", Message, "globaleauctionteam@gmail.com");
            ClientScripts.AlertandReload("Thank you for sharing you Requirment. We will contact you soon.");
            txtfullname.Value = "";
            txtcompany.Value = "";
            txtEMail.Value = "";
            txtrequir.Value = "";
            txtdetail.Value = "";
            txtMob.Value = "";
            country.Value = "";
        }
        catch(Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while sharing requirment. Please try again later.");
        }
    }
}