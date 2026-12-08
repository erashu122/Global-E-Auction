using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;

public partial class uploaddsc : System.Web.UI.Page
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
        if (type.ToLower() != "customer"
            && type.ToLower() != "premiumuser")
        {
            MasterPageFile = AppDetails.getMasterPage(type);
        }
            
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["CSRFToken"]==null)
            {
                Session["CSRFToken"] = Guid.NewGuid().ToString();
            }
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
        //if (!Page.IsPostBack)
        // getDSList();
    }

    //public void getDSList()
    //{
    //    var store = new X509Store(StoreLocation.CurrentUser); //StoreLocation.LocalMachine fails too
    //    store.Open(OpenFlags.ReadOnly);
    //    var certificates = store.Certificates;
    //    ddlCertificate.Items.Clear();
    //    ddlCertificate.Items.Add(new ListItem("Select", "0"));
    //    foreach (var certificate in certificates)
    //    {
    //        var friendlyName = certificate.FriendlyName;
    //        Console.WriteLine(friendlyName);
    //        ddlCertificate.Items.Add(new ListItem(certificate.Subject.Replace("CN=",""), certificate.SerialNumber.ToString()));
    //    }
    //    store.Close();
    //    //original problem: fetch a single certificate by its subject name
    //    //X509Certificate2 clientCertificate = CertificateUtility.GetCertificate(StoreName.My, StoreLocation.CurrentUser, "CN=mypc.domainname"); //returns null :(
    //}

    private void fill_Grid()
    {
        long user = Convert.ToInt64(AppDetails.GetActiveUser());
        var d = clsCertificate.GetList.FindAll(c => c.UserId == user);
        gvDigitalSignature.DataSource = d.ToList();
        gvDigitalSignature.DataBind();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            string certPath = "";

            StringAndInt valid = DscImplementation.VerifyDSC(HiddenField2.Value);
            if (valid.MyInt > 2)
            {
                clsCertificate cert = new clsCertificate();
                cert.ActiveUser = AppDetails.GetActiveUser();
                cert.UserSystem = SystemDetails.GetUser_IP();
                cert.Alias = valid.MyString;
                cert.CertificatePath = valid.certificate;
                cert.Expiry = Convert.ToDateTime(valid.expiredate);
                cert.Type = "Token";
                cert.UserId = Convert.ToInt64(AppDetails.GetActiveUser());
                if (clsCertificate.GetList.Exists(c => c.CertificatePath == cert.CertificatePath && c.UserId != cert.UserId))
                {
                    ClientScripts.Alert("This certificate is used with other account.");
                    return;
                }
                if (clsCertificate.GetList.Exists(c => c.UserId == cert.UserId))
                {
                    cert.update_Data();

                }
                else
                {
                    cert.insert_Data();
                }
                fill_Grid();

                txtalias.Text = "";
                txtExpiry.Value = SystemDetails.IndiaNow.Date.ToString("dd-MM-yyyy");
                ClientScripts.Alert("Data Saved Successfully");
            }
            else
            {
                string message = (valid.MyInt > 1) ? "DSC Invalid" : (valid.MyInt > 0 ? "Please try Again" : "No certificate Found");
                ClientScripts.Alert(message);
                return;

            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while submitting data. Please try again later.");
        }
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {

    }
    protected void gvDigitalSignature_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Remove")
            {
                clsCertificate cert = new clsCertificate();
                cert.ID = Convert.ToInt64(gvDigitalSignature.Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text);
                cert.ActiveUser = AppDetails.GetActiveUser();
                cert.UserSystem = SystemDetails.GetUser_IP();
                cert.delete_Data();
                fill_Grid();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    //protected void ddlCertificate_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    X509Store my = new X509Store(StoreName.My, StoreLocation.CurrentUser);
    //    my.Open(OpenFlags.ReadOnly);

    //    // Find the certificate we'll use to sign            
    //    RSACryptoServiceProvider csp = null;
    //    foreach (X509Certificate2 cert in my.Certificates)
    //    {
    //        if (cert.SerialNumber.Contains(ddlCertificate.SelectedItem.Value))
    //        {
    //            // We found it. 
    //            // Get its associated CSP and private key
    //            csp = (RSACryptoServiceProvider)cert.PrivateKey;
    //        }
    //    }
    //}
}