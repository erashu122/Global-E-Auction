using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class addEmails : System.Web.UI.Page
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
            if (Session["CSRFToken"] == null)
            {
                Session["CSRFToken"] = Guid.NewGuid().ToString();
            }
            if (!IsPostBack)
            {
                ViewState["CSRFToken"] = Session["CSRFToken"].ToString();
                fill_Grid();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
  
    private void fill_Grid()
    {
        string user = AppDetails.GetActiveUser();
        clsRegister r = clsRegister.GetList.Find(c => c.UserID == Convert.ToInt64(user));
        if (r != null) 
        {
            txtAccountName.Value = r.AccountHolder;
            txtAccountNo.Value = r.AccountNo;
            txtBankName.Value = r.BankName;
            txtIFSC.Value = r.IFSCCode;
            imgCheque.ImageUrl = r.ChequePic;
            lblcheque.Text = r.ChequePic;
        }
    }
    protected void LinkButton2_Click(object sender, EventArgs e)
    {
        string ext2 = System.IO.Path.GetExtension(flCheque.FileName);
        int fileSize = flCheque.PostedFile.ContentLength;
        int maxFileSize = 2 * 1024 * 1024;
        if (ext2.ToLower() != ".jpg" && ext2.ToLower() != ".jpeg" && ext2.ToLower() != ".png" && ext2.ToLower() != ".bmp")
        {
            ClientScripts.Alert("Only image files are supported.");
            return;
        }
        if (fileSize> maxFileSize)
        {
            ClientScripts.Alert("Only 2 MB or smaller files are supported.");
            return;
        }
        string pan = "upload/" + Math.Abs(SystemDetails.IndiaNow.Ticks).ToString() + ext2;
        flCheque.SaveAs(Server.MapPath(pan));
        lblcheque.Text = pan;
        imgCheque.ImageUrl = pan;
    }
    protected void lnkCheque_Click(object sender, EventArgs e)
    {if (lblcheque.Text != "")
        {
            System.IO.File.Delete(Server.MapPath(lblcheque.Text));
            string user = AppDetails.GetActiveUser();
            clsRegister r = clsRegister.GetList.Find(c => c.UserID == Convert.ToInt64(user));
            r.ChequePic = "";
            r.update_Data();
            imgCheque.ImageUrl = "";
            lblcheque.Text = "";
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        logger.Info("Add bank details");
        try
        {
            SanitizeInput.SanitizeText_HtmlInputText(txtIFSC, txtAccountNo, txtAccountName, txtBankName);
            Page.Validate();
            if (!Page.IsValid) { return; }
            string user = AppDetails.GetActiveUser();
            clsRegister r = clsRegister.GetList.Find(c => c.UserID == Convert.ToInt64(user));
            if (r != null)
            {
                r.IFSCCode = txtIFSC.Value;
                r.AccountNo = txtAccountNo.Value;
                r.AccountHolder = txtAccountName.Value;
                r.BankName = txtBankName.Value;
                r.ChequePic = lblcheque.Text;
                r.update_Data();

                ClientScripts.AlertandReload("Data Saved Successfully");
                btnSubmit.Text = "Submit";
                fill_Grid();
            }
            else
                ClientScripts.Alert("Invalid user:" + user);
        }
        catch(Exception ex)
        {
            logger.Error(ex,"Error in bank detail update");
        }
    }
    protected void gvDetails_PageIndexChanged(object sender, EventArgs e)
    {
        fill_Grid();
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        fill_Grid();
    }
}