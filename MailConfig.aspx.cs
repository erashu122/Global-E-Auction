using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

using TechUtilities;
using NLog;
public partial class MailConfig : System.Web.UI.Page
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
            if (!Page.IsPostBack)
            {
                eMailConfig mail = new eMailConfig();
                DataTable dat = mail.Fill_Grid();
                if (dat.Rows.Count != 0)
                {
                    txtdcode.Value = dat.Rows[0]["C_Password"].ToString();
                    port.Value = dat.Rows[0]["D_Port"].ToString();
                    txtsender.Value = dat.Rows[0]["C_SenderEmailid"].ToString();
                    smtphost.Value = dat.Rows[0]["C_SMTPClient"].ToString();
                    inpcheck.Checked = (dat.Rows[0]["C_SSL"].ToString() == "1");
                    txtuname.Value = dat.Rows[0]["C_username"].ToString();
                    txtAccount.Value = dat.Rows[0]["C_AccName"].ToString();
                    lblid.Text = dat.Rows[0]["Id"].ToString();
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }

    protected void fillProvider()
    {
        //clstechdepartment ctd = new clstechdepartment();
        //ddlProviders.DataSource = ctd.fill_Department_combo();
        //ddlProviders.DataTextField = "record";
        //ddlProviders.DataValueField = "ID";
        //ddlProviders.DataBind();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            SanitizeInput.SanitizePassword_HtmlInputText(txtdcode);
            SanitizeInput.SanitizeText_HtmlInputText(txtsender, txtuname, txtAccount);
            SanitizeInput.SanitizeEmail_HtmlInputText(txtsender);
            Page.Validate();
            if (!Page.IsValid) { return; }

            eMailConfig emc = new eMailConfig();
            emc.Password = txtdcode.Value;
            emc.Port = Convert.ToInt32(port.Value);
            emc.Sender = txtsender.Value;
            emc.SMTP = smtphost.Value;
            emc.SSLSecurity = inpcheck.Checked;
            emc.Username = txtuname.Value;
            emc.AccountName = txtAccount.Value;
            emc.Provider = "techstreet";
            bool val1 = emc.CheckifExistProvider();
            bool val2 = emc.CheckifExistsAccount();
            if (!val1 && !val2)
            {
                if (btnSubmit.Text == "Save")
                {
                    emc.SetMailCredential();
                    ClientScripts.AlertandReload("Data Saved Successfully");
                }
                else
                {
                    emc.UpdateMailCredential();
                    ClientScripts.AlertandReload("Data Updated Successfully");
                    btnSubmit.Text = "Save";
                }
            }
            else
            {
                if (val1)
                    ClientScripts.AlertandReload("Provider Details Already Exists!");
                else if (val2)
                    ClientScripts.AlertandReload("Account Name Should be Unique!");
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while submitting data. Please try again later.");
        }
    }

    protected void gvDetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

    }
}