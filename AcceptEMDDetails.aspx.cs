using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;


public partial class AcceptEMDDetails : System.Web.UI.Page
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["CSRFToken"]==null)
            {
                Session["CSRFToken"] = Guid.NewGuid().ToString();
            }
            HiddenField1.Value = DscImplementation.GetdscToken();
            if (!IsPostBack)
            {
                ViewState["CSRFToken"] = Session["CSRFToken"].ToString();
                long user = Convert.ToInt64(AppDetails.GetActiveUser());
                string id = Request.QueryString["ID"];
                if (id != null)
                    id = clsCrypto.Decrypt(id);
                List<clsEvent> Auctions = clsEvent.GetList.FindAll(c => c.EventType == "Tenders");
                if (AppDetails.GetActiveUser() != "")
                {
                    Auctions = GetUserEvents(Auctions);
                    //AuctionComing = GetUserEvents(AuctionComing);
                }
                Bindevent();
                if (id != null)
                {
                    ddlEvent.SelectedIndex = ddlEvent.Items.IndexOf(ddlEvent.Items.FindByValue(id));
                    ddlEvent.Enabled = false;
                    //btnnShow_Click(sender, e);
                }
                fill_Grid();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while initializing the page. Please try again later.");
        }
    }
    protected List<clsEvent> GetUserEvents(List<clsEvent> Events)
    {
        long user = Convert.ToInt64(AppDetails.GetActiveUser());
        List<clsEvent> even = new List<clsEvent>();
        var evtIDs = clsEventPermission.GetEventIdsForUser(user);
        Events = Events.FindAll(c => evtIDs.Contains(c.ID));
        return Events;
    }
    public void Bindevent()
    {
        try
        {
            List<clsEvent> events = clsEvent.GetList;
            string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
            if (string.IsNullOrEmpty(type))
            {
                var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
                type = rg.UserType;
            }
            if (type.ToLower() != "administrator" && type.ToLower() != "client")
                events = GetUserEvents(clsEvent.GetList);

            events.Remove(events.Find(a => a.ID == 0));
            ddlEvent.DataSource = events.FindAll(c => c.End > DateTime.Now).OrderByDescending(c => c.ID);
            ddlEvent.DataTextField = "EventName";
            ddlEvent.DataValueField = "ID";
            ddlEvent.DataBind();
            ddlEvent.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading events. Please try again later.");
        }
    }

    private void fill_Grid()
    {
        try
        {
            string user = AppDetails.GetActiveUser();
            List<clsEMDDetail> emds = clsEMDDetail.GetList.FindAll(c => c.ActiveUser == user);
            gvDetails.DataSource = emds;
            gvDetails.DataBind();
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("");
        }
    }
    protected void LinkButton2_Click(object sender, EventArgs e)
    {
        try
        {
            string ext2 = System.IO.Path.GetExtension(flCheque.FileName);
            int fileSize = flCheque.PostedFile.ContentLength;
            int maxFileSize = 2 * 1024 * 1024;
            if (ext2.ToLower() != ".jpg" && ext2.ToLower() != ".jpeg" && ext2.ToLower() != ".png" && ext2.ToLower() != ".bmp")
            {
                ClientScripts.Alert("Only image files are supported.");
                HiddenField1.Value = DscImplementation.GetdscToken();
                return;
            }
            if (fileSize > maxFileSize)
            {
                ClientScripts.Alert("Only 2 MB or smaller files are supported.");
                HiddenField1.Value = DscImplementation.GetdscToken();
                return;
            }
            string pan = "upload/" + Math.Abs(SystemDetails.IndiaNow.Ticks).ToString() + ext2;
            flCheque.SaveAs(Server.MapPath(pan));
            lblcheque.Text = pan;
            imgCheque.ImageUrl = pan;
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("An unexpected error occurred while uploading the file. Please try again.");
            HiddenField1.Value = DscImplementation.GetdscToken(); // maintain DSC flow
        }
    }
    protected void lnkCheque_Click(object sender, EventArgs e)
    {
        try
        {
            if (lblcheque.Text != "")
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
        catch (Exception ex) 
        { 
            logger.Error(ex);
            ClientScripts.Alert("Unable to link Cheque");
        }
    }
  
    protected void gvDetails_PageIndexChanged(object sender, EventArgs e)
    {
        fill_Grid();
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            ddlEvent.SelectedIndex = 0;
            txtAccountName.Value = "";
            txtBankName.Value = "";
            txtDepositedAmt.Value = "";
            txtRemarks.Value = "";
            txtSearch.Text = "";
            txtTransactionID.Value = "";
            txtTxtDate.Value = "";
            lblcheque.Text = "";
            lblEventID.Text = "";
            lblid.Text = "0";
        }
        catch (Exception ex) { logger.Error(ex); }

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            StringAndInt valid = DscImplementation.VerifyDSC(HiddenField2.Value);
            if (valid.MyInt > 2)
            {
                try
                {
                    clsCertificate cc = clsCertificate.GetList.Where(x => x.UserId == Convert.ToInt32(AppDetails.GetActiveUser())).FirstOrDefault();
                    if (cc != null && valid.MyString == cc.Alias && valid.certificate == cc.CertificatePath)
                    {
                        if (ddlEvent.SelectedIndex == 0)
                        {
                            ClientScripts.Alert("Please Select Auction to fill EMD Details.");
                            return;
                        }
                        SanitizeInput.SanitizeText_HtmlInputText(txtAccountName, txtBankName, txtRemarks, txtTransactionID);
                        SanitizeInput.SanitizeDropdown(ddlPayMethod);
                        Page.Validate();
                        if (!Page.IsValid){ return; }
                        if (btnSubmit.Text == "Submit EMD")
                        {
                            clsEMDDetail emd = new clsEMDDetail();
                            emd.AccountHolderName = txtAccountName.Value;
                            emd.AmountDeposit = txtDepositedAmt.Value;
                            emd.BankName = txtBankName.Value;
                            emd.DepositMethod = ddlPayMethod.SelectedItem.Text;
                            emd.EventID = Convert.ToInt64(ddlEvent.SelectedItem.Value);
                            emd.Remarks = txtRemarks.Value;
                            emd.Screenshot = imgCheque.ImageUrl;
                            emd.TransactionDate = txtTxtDate.Value;
                            emd.TransactionID = txtTransactionID.Value;
                            emd.UserID = Convert.ToInt64(AppDetails.GetActiveUser());
                            emd.insert_Data();
                            ClientScripts.Alert("EMD Successfully Submitted");
                        }
                        else
                        {
                            clsEMDDetail emd = clsEMDDetail.GetList.Find(c => c.ID == Convert.ToInt64(lblid.Text));
                            emd.AccountHolderName = txtAccountName.Value;
                            emd.AmountDeposit = txtDepositedAmt.Value;
                            emd.BankName = txtBankName.Value;
                            emd.DepositMethod = ddlPayMethod.SelectedItem.Text;
                            emd.EventID = Convert.ToInt64(ddlEvent.SelectedItem.Value);
                            emd.Remarks = txtRemarks.Value;
                            emd.Screenshot = imgCheque.ImageUrl;
                            emd.TransactionDate = txtTxtDate.Value;
                            emd.TransactionID = txtTransactionID.Value;
                            emd.UserID = Convert.ToInt64(AppDetails.GetActiveUser());

                            emd.update_Data();
                        }
                        ddlEvent.SelectedIndex = 0;
                        txtAccountName.Value = "";
                        txtBankName.Value = "";
                        txtDepositedAmt.Value = "";
                        txtRemarks.Value = "";
                        txtSearch.Text = "";
                        txtTransactionID.Value = "";
                        txtTxtDate.Value = "";
                        lblcheque.Text = "";
                        lblEventID.Text = "";
                        lblid.Text = "0";
                        string id = Request.QueryString["ID"];
                        if (id != null)
                        {
                            id = clsCrypto.Decrypt(id);

                            clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(id));
                            if (evt != null)
                            {
                                if (evt.TimeExtension == 3)
                                    Response.Redirect("TenderDetails.aspx? id = " + clsCrypto.Encrypt(evt.ID.ToString()), false);
                                else
                                    Response.Redirect("TenderList.aspx", false);
                            }
                        }
                        fill_Grid();
                    }
                    else
                    {
                        ClientScripts.Alert("DSC not matched");
                        HiddenField1.Value = DscImplementation.GetdscToken();
                        return;
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                    ClientScripts.Alert("Unable to save");
                }
            }
            else
            {
                string message = (valid.MyInt > 1) ? "DSC Invalid" : (valid.MyInt > 0 ? "Please try Again" : "No certificate Found");
                ClientScripts.Alert(message);
                HiddenField1.Value = DscImplementation.GetdscToken();
                return;

            }
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("Unable to save");
        }
    }
    protected void gvDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            int rowindex = Convert.ToInt32(e.CommandArgument);
            long id = Convert.ToInt64(gvDetails.Rows[rowindex].Cells[1].Text);
            clsEMDDetail emd = clsEMDDetail.GetList.Find(c => c.ID == id);
            if (emd != null)
            {
                if (emd.CreationDate.Value.AddHours(24) < DateTime.Now)
                {
                    ClientScripts.Alert("This Action is forbidden as EMD can be updated or Delete within 24 hours of submission.");
                    return;
                }
                if (e.CommandName == "Modify")
                {
                    ddlEvent.SelectedIndex = ddlEvent.Items.IndexOf(ddlEvent.Items.FindByValue(emd.EventID.Value.ToString()));
                    txtAccountName.Value = emd.AccountHolderName;
                    txtBankName.Value = emd.BankName;
                    txtDepositedAmt.Value = emd.AmountDeposit;
                    txtRemarks.Value = emd.Remarks;
                    txtTransactionID.Value = emd.TransactionID;
                    txtTxtDate.Value = emd.TransactionDate;
                    imgCheque.ImageUrl = emd.Screenshot;
                    lblcheque.Text = emd.Screenshot;
                    lblid.Text = emd.ID.ToString();
                }
                else if (e.CommandName == "Remove")
                {
                    emd.delete_Data();
                    fill_Grid();
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("An error occurred while processing your request. Please try again later.");
        }

    }
    protected void gvDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            fill_Grid();
            gvDetails.PageIndex = e.NewPageIndex;
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("An error occurred while processing your request. Please try again later.");
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {

    }

    protected void ddlEvent_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlEvent.SelectedItem.Value));
            if (evt != null)
            {
                long user = Convert.ToInt64(AppDetails.GetActiveUser());
                clsEMDDetail emd = clsEMDDetail.GetList.Find(c => c.EventID == evt.ID && c.UserID == user);
                if (emd != null)
                {
                    ClientScripts.Alert("You have already submitted EMD for this Event.");
                    return;
                }
                else if (evt.End.CompareTo(DateTime.Now) < 0)
                {
                    ddlEvent.SelectedIndex = 0;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not submit EMD in  Expired event');", true);

                }
                else if (evt.Start.CompareTo(DateTime.Now) < 0)
                {
                    ddlEvent.SelectedIndex = 0;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not submit EMD  in Live event');", true);


                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("An error occurred while processing your request. Please try again later.");
        }
    }
}