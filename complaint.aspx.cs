using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;

public partial class complaint : System.Web.UI.Page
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
            SanitizeInput.SanitizeText_HtmlInputText(txtfullname, txtEMail, txtCompany, txtDesig, txtsuggestion, txtRemark);
            Page.Validate();
            if (!Page.IsValid) { return; }
            string Message = "";
            Message = "Dear Global E-Auction Team, <br/>";
            Message += "You have a new Feedback from the Website: globaleauction.com<br/>";
            Message += "<b>Details</b><br/>";
            Message += "<b>Full Name : </b>" + txtfullname.Value + "<br/>";
            Message += "<b>Email ID: </b>" + txtEMail.Value + "<br/>";
            Message += "<b>Mobile: </b>" + txtMob.Value + "<br/>";
            Message += "<b>Company: </b>" + txtCompany.Value + "<br/>";
            Message += "<b>Designation: </b>" + txtDesig.Value + "<br/>";
            Message += "<b>Suggestion: </b>" + txtsuggestion.Value + "<br/>";
            Message += "<b>Remark: </b>" + txtRemark.Value + "<br/>";
            Message += "Thanks<br/>Global E-Auction.";
            clsMail.SendMail("admin@global-eauction.com", "New Feedback!!!", Message, "globaleauctionteam@gmail.com");
            ClientScripts.AlertandReload("Thank you for sharing you feedback. We will contact you soon.");
            txtfullname.Value = "";
            txtCompany.Value = "";
            txtEMail.Value = "";
            txtsuggestion.Value = "";
            txtRemark.Value = "";
            txtMob.Value = "";
            txtDesig.Value = "";
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while submiting feedback. Please try again later.");
        }
    }
}