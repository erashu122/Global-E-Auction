using NLog;
using Org.BouncyCastle.Asn1.IsisMtt.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

public partial class Registration : System.Web.UI.Page
{
    public string key1 = "", key2 = "";
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_PreInit(object sender, EventArgs e)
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
            key1 = "607490BE-18CA-43D7-B11A-57E2621B";
            key2 = "2D59831C-78AC-42";
            if (!Page.IsPostBack)
            {
                ViewState["CSRFToken"] = Session["CSRFToken"].ToString();
                Response.Cookies["Captcha"].Value = ClientScripts.SetCaptchaText();
                fill_membership();
                bind_country();
                bind_currency();
            }

        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }

    private void fill_membership()
    {
        try
        {
            List<clsMembershipPlan> mem = clsMembershipPlan.GetList;
            ddlMembership.DataSource = mem.OrderBy(c => Convert.ToInt32(c.Tenure));
            ddlMembership.DataTextField = "MembershipPlan";
            ddlMembership.DataValueField = "ID";
            ddlMembership.DataBind();
            ddlMembership.Items.Insert(0, new ListItem("Select", "0"));
        }
        catch (Exception ex) { logger.Error(ex); }
    }

    [WebMethod]
    public static string GetIP(string data)
    {
        return SystemDetails.GetUser_IP();
    }
    
    protected void btnrefresh_Click(object sender, EventArgs e)
    {
        Response.Cookies["Captcha"].Value = ClientScripts.SetCaptchaText();

    }
    protected void btnsubmit_Click(object sender, EventArgs e)
    {
        logger.Info("Registration Start");
        try
        {
            if (!chkresponsible.Checked)
            {
                ClientScripts.Alert("kindly Please accept Term and Conditions.");
                Response.Cookies["Captcha"].Value = ClientScripts.SetCaptchaText();
                return;
            }

            if (Request.Cookies["Captcha"].Value != txtCaptcha.Value)
            {
                ClientScripts.Alert("Please Enter A Valid Captcha.");
                return;
            }
            //StringAndInt valid = DscImplementation.VerifyDSC(HiddenField2.Value);
            //if (valid.MyInt > 2)
            //{

                SanitizeInput.SanitizeText_HtmlInputText(txtcategory, txtFirstName, txtLastName, txtDesignation, txtAddLine1, txtAddLine2);
                SanitizeInput.SanitizeNumber_HtmlInputText(txtCellNumber);
                SanitizeInput.SanitizeFax_HtmlInputText(txtFax);
                SanitizeInput.SanitizeEmail_HtmlInputText(txtEmail);
                SanitizeInput.SanitizeDropdown(ddlMembership);
                if (txtPassword.Value.Trim().Length < 64)
                {
                    txtPassword.Value = clsCrypto.ComputeSHA256(txtPassword.Value.Trim());
                }
                Page.Validate();
                if (!Page.IsValid) { return; }

                clsLogin login = new clsLogin();
                clsRegister cr = new clsRegister();
                cr.UserID = clsLogin.getNewUserId();
                cr.OrgName = txtOrganization.Value.Trim();
                cr.Category = txtcategory.Value.Trim();
                cr.Type = ddltype.SelectedValue;
                cr.FirstName = txtFirstName.Value.Trim();
                cr.LastName = txtLastName.Value.Trim();
                cr.Designation = txtDesignation.Value;
                cr.CellNumber = txtCellNumber.Value.Trim();
                cr.LandlineNumber = txtLandline.Value;
                cr.FaxNumber = txtFax.Value;
                cr.EmailId = txtEmail.Value.Trim();
                cr.Password = txtPassword.Value.Trim();
                cr.Address1 = txtAddLine1.Value;
                cr.Address2 = txtAddLine2.Value;
                cr.City = txtCity.Value;
                cr.Country = txtCountry.SelectedItem.Text;
                cr.State = txtState.Value;
                cr.Pin = txtPin.Value;
                cr.currency_type = DropDownList1.SelectedItem.Value;
                cr.UserSystem = SystemDetails.GetUser_IP();
                cr.ActiveUser = "-1";
                cr.Provider = txtprovider.Value;
                cr.PANNo = txtPAN.Value;
                cr.GSTNo = txtGST.Value;
                cr.BankName = "";
                cr.ChequePic = "";
                cr.IFSCCode = "";
                cr.AccountNo = "";
                cr.AccountHolder = "";
                cr.MembershipAmount = txtAmount.Value;
                cr.RegStatus =  ddlMembership.SelectedItem.Text;
                cr.RegistrationDate = DateTime.Now;
                cr.ExpiryDate = (cr.RegStatus == "Silver" ? cr.RegistrationDate.AddYears(1).AddDays(-1) : cr.RegistrationDate.AddYears(20).AddDays(-1));
                clsMembershipPlan m = clsMembershipPlan.GetList.Find(c => c.ID == Convert.ToInt64(ddlMembership.SelectedItem.Value));
                if (m != null)
                    cr.ExpiryDate = cr.RegistrationDate.AddMonths(Convert.ToInt32(m.Tenure)).AddDays(-1);


                cr.RenewalDate = DateTime.Now;

                for (int i = 0; i < CheckBoxList1.Items.Count; i++)
                {
                    if (CheckBoxList1.Items[i].Selected == true)
                        cr.Product = cr.Product + CheckBoxList1.Items[i].Text + ", ";
                }

                login.UserName = cr.EmailId;
                login.PersonName = cr.FirstName;
                login.EmailID = cr.EmailId;
                login.UserType = "customer";
                login.Password = cr.Password;
                login.DefaultPassword = GenralFunction.reverseString(cr.Password);
                login.UserSystem = SystemDetails.GetUser_IP();
                login.ActiveUser = cr.ActiveUser;
                login.Inactive = 0;
                if (clsRegister.GetList.Exists(c => c.EmailId.ToLower() == cr.EmailId.ToLower()))
                {
                    ClientScripts.Alert("Email ID Already Exists! Please Try Again...");
                    Response.Cookies["Captcha"].Value = ClientScripts.SetCaptchaText();
                    return;
                }
                //if (clsCertificate.GetList.Exists(c => c.CertificatePath == valid.certificate))
                //{
                //    ClientScripts.Alert("This certificate is used with other account.");
                //    Response.Cookies["Captcha"].Value = ClientScripts.SetCaptchaText();
                //    return;
                //}
                if (!clsLogin.GetList.Exists(c => c.UserName == login.UserName))
                {
                    if (cr.insert_Data())
                    {
                        login.insert_Data();
                        ClientScripts.sendregistermailbody(txtFirstName.Value + " " + txtLastName.Value, txtCellNumber.Value, txtEmail.Value);

                        //clsCertificate cert = new clsCertificate();
                        //cert.ActiveUser = cr.UserID.ToString();
                        //cert.UserSystem = SystemDetails.GetUser_IP();
                        //cert.Alias = valid.MyString;
                        //cert.CertificatePath = valid.certificate;
                        //cert.Expiry = Convert.ToDateTime(valid.expiredate);
                        //cert.Type = "Token";
                        //cert.UserId = cr.UserID;

                        //cert.insert_Data();

                        ClientScripts.AlertandReload("Registration Successfull. Please wait for activation mail");
                    }
                    else
                    {
                        ClientScripts.Alert("Some error occured while registration!!! Please Try Again...");
                        Response.Cookies["Captcha"].Value = ClientScripts.SetCaptchaText();
                        return;
                    }
                }
                else
                {
                    ClientScripts.Alert("Seems, Like you already registered. Please try login.");
                    Response.Cookies["Captcha"].Value = ClientScripts.SetCaptchaText();
                    return;
                }
            //}
            //else
            //{
            //    string message = (valid.MyInt > 1) ? "DSC Invalid" : (valid.MyInt > 0 ? "Please try Again" : "No certificate Found");
            //    ClientScripts.Alert(message);
            //    Response.Cookies["Captcha"].Value = ClientScripts.SetCaptchaText();
            //    return;

            //}
        }
        catch(Exception ex)
        {
            logger.Error(ex, "registration process");
        }

        txtOrganization.Value = "";
        txtcategory.Value = "";
        ddltype.SelectedValue = "";
        txtFirstName.Value = "";
        txtLastName.Value = "";
        txtDesignation.Value = "";
        txtCellNumber.Value = "";
        txtLandline.Value = "";
        txtFax.Value = "";
        txtEmail.Value = "";
        txtPassword.Value = "";
        txtAddLine1.Value = "";
        txtAddLine2.Value = "";
        txtCity.Value = "";
        txtCountry.SelectedItem.Value = "0";
        txtState.Value = "";
        txtPin.Value = "";
        lblid.Text = "0";
        txtconfirmPwd.Value = "";
        //doc1.Text = "";
        //doc2.Text = "";
        txtCaptcha.Value = "";

    }

    //protected void uploaddoc1_Click(object sender, EventArgs e)
    //{
    //    if (Math.Round(flAddress.PostedFile.ContentLength / 1024.0) > 500)
    //    {
    //        ClientScripts.Alert("File Size Should be less than 100 kb");
    //        flAddress.Attributes.Clear();
    //        return;
    //    }
    //    if (flAddress.HasFile)
    //    {
    //        string ext = System.IO.Path.GetExtension(flAddress.FileName);
    //        if (ext.ToLower() == ".zip" || ext.ToLower() == ".rar")
    //        {
    //            ClientScripts.Alert("Zip or Rar Files are supported.");
    //            return;
    //        }
    //        string addproof = "upload/" + Math.Abs(SystemDetails.IndiaNow.Ticks).ToString() + ext;
    //        flAddress.SaveAs(Server.MapPath(addproof));
    //        doc1.Text = addproof;
    //    }
    //}
    //protected void uploaddoc2_Click(object sender, EventArgs e)
    //{
    //    if (Math.Round(flPhoto.PostedFile.ContentLength / 1024.0) > 500)
    //    {
    //        ClientScripts.Alert("File Size Should be less than 100 kb");
    //        flPhoto.Attributes.Clear();
    //        return;
    //    }
    //    if (flPhoto.HasFile)
    //    {
    //        string ext1 = System.IO.Path.GetExtension(flPhoto.FileName);
    //        if (ext1.ToLower() == ".zip" || ext1.ToLower() == ".rar")
    //        {
    //            ClientScripts.Alert("Zip or Rar Files are supported.");
    //            return;
    //        }
    //        string photo = "upload/" + Math.Abs(SystemDetails.IndiaNow.Ticks).ToString() + ext1;
    //        flPhoto.SaveAs(Server.MapPath(photo));
    //        doc2.Text = photo;
    //    }
    //}
    //protected void uploaddoc3_Click(object sender, EventArgs e)
    //{
    //    if (Math.Round(flPAN.PostedFile.ContentLength / 1024.0) > 500)
    //    {
    //        ClientScripts.Alert("File Size Should be less than 100 kb");
    //        flPAN.Attributes.Clear();
    //        return;
    //    }
    //    if (flPAN.HasFile)
    //    {
    //        string ext2 = System.IO.Path.GetExtension(flPAN.FileName);
    //        if (ext2.ToLower() == ".zip" || ext2.ToLower() == ".rar")
    //        {
    //            ClientScripts.Alert("Zip or Rar Files are supported.");
    //            return;
    //        }
    //        string pan = "upload/" + Math.Abs(SystemDetails.IndiaNow.Ticks).ToString() + ext2;
    //        flPAN.SaveAs(Server.MapPath(pan));
    //        doc3.Text = pan;
    //    }
    //}
    public void bind_currency()
    {
        try
        {
            List<Currency_amount> mem = Currency_amount.GetList;
            DropDownList1.DataSource = mem;
            DropDownList1.DataTextField = "currency_name";
            DropDownList1.DataValueField = "id";
            DropDownList1.DataBind();
            DropDownList1.Items.Insert(0, new ListItem("Select", "0"));
        }
        catch (Exception ex) 
        { 
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    public void bind_country()
    {
        try
        {
            List<TblCountry> mem = TblCountry.GetList;
            txtCountry.DataSource = mem.Where(x => x.ISDELETED == false).OrderBy(c => c.COUNTRY);
            txtCountry.DataTextField = "COUNTRY";
            txtCountry.DataValueField = "COUNTRYID";
            txtCountry.DataBind();
            txtCountry.Items.Insert(0, new ListItem("Select", "0"));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void ddlMembership_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtAmount.Value = "";
            clsMembershipPlan m = clsMembershipPlan.GetList.Find(c => c.ID == Convert.ToInt64(ddlMembership.SelectedItem.Value));
            if (m != null)
            {
                txtAmount.Value = m.Price;
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while retrieving the membership price.");
        }
    }

    protected void txtCountry_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            int selectindex = Convert.ToInt32(txtCountry.SelectedValue);
            List<Currency_amount> mem = Currency_amount.GetList;
            DropDownList1.DataSource = mem.Where(A => A.countryid.ToString() == selectindex.ToString());
            DropDownList1.DataTextField = "CURRENCY_NAME";
            DropDownList1.DataValueField = "ID";
            DropDownList1.DataBind();
        }
        catch (Exception ex) 
        { 
            logger.Error(ex); 
             ClientScripts.Alert("An error occurred while loading currencies.");
        }

    }

}