using System;
using System.Activities.Statements;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using NLog;

public partial class editform : System.Web.UI.Page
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
        if (type.ToLower() == "administrator" || type.ToLower() == "client")
            MasterPageFile = AppDetails.getMasterPage(type);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try {
            if (!IsPostBack)
            {
                long user = Convert.ToInt64(AppDetails.GetActiveUser());
                if (Session["EditUser"] != null)
                {
                    string userid = Session["EditUser"].ToString();
                    user = Convert.ToInt64(userid);
                }
                bind_country();
                bind_currency();
                clsRegister cr = clsRegister.GetList.Find(c => c.UserID == user);
                txtOrganization.Value = cr.OrgName;
                ddltype.SelectedValue = cr.Type;
                if (cr.Product == null)
                    cr.Product = "";
                string[] prod = cr.Product.Split(',');
                for (int i = 0; i < ChkService.Items.Count; i++)
                {
                    ChkService.Items[i].Selected = false;
                    foreach (string str in prod)
                    {
                        if (str.Trim() == ChkService.Items[i].Text)
                        {
                            ChkService.Items[i].Selected = true;
                            break;
                        }
                    }
                }
                lblid.Text = cr.ID.ToString();
                txtcategory.Value = cr.Category;
                txtFirstName.Value = cr.FirstName;
                txtLastName.Value = cr.LastName;
                txtDesignation.Value = cr.Designation;
                txtCellNumber.Value = cr.CellNumber;
                txtLandline.Value = cr.LandlineNumber;
                txtProvider.Value = cr.Provider;
                txtFax.Value = cr.FaxNumber;
                txtEmail.Value = cr.EmailId;
                txtAddLine1.Value = cr.Address1;
                txtAddLine2.Value = cr.Address2;
                txtCity.Value = cr.City;
                txtPin.Value = cr.Pin;
                txtState.Value = cr.State;
                txtpan.Value = cr.PANNo;
                txtgst.Value = cr.GSTNo;
                txtCountry.SelectedIndex = txtCountry.Items.IndexOf(txtCountry.Items.FindByText(cr.Country));
                DropDownList1.SelectedValue = cr.currency_type;
                string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
                if (string.IsNullOrEmpty(type))
                {
                    var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
                    type = rg.UserType;
                }
                if (type.ToLower() == "customer")
                { 
                    ddltype.Enabled = false;
                    txtEmail.Disabled = true;
                }
                
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while initializing the page. Please try again later.");
            Response.Redirect(AppDetails.getIndexPage(Session["AA_Type"].ToString()), false);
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
        catch (Exception ex) { logger.Error(ex); }
    }
    public void bind_currency()
    {
        List<Currency_amount> mem = Currency_amount.GetList;
        DropDownList1.DataSource = mem;
        DropDownList1.DataTextField = "currency_name";
        DropDownList1.DataValueField = "id";
        DropDownList1.DataBind();
        DropDownList1.Items.Insert(0, new ListItem("Select", "0"));
    }

    protected void btnsubmit_Click(object sender, EventArgs e)
    {
        try
        {
            bool ischecked = false;

            clsRegister cr = new clsRegister();
            cr = clsRegister.GetList.Find(c => c.ID == Convert.ToInt64(lblid.Text));
            if (cr == null)
                cr = new clsRegister();
            cr.ID = Convert.ToInt64(lblid.Text);

            SanitizeInput.SanitizeText_HtmlInputText(txtOrganization, txtFirstName, txtLastName, txtDesignation, txtAddLine1, txtAddLine2,
                                            txtCity, txtState, txtProvider, txtcategory, txtpan, txtgst);
            SanitizeInput.SanitizeEmail_HtmlInputText(txtEmail);
            SanitizeInput.SanitizeFax_HtmlInputText(txtCellNumber, txtLandline, txtFax);
            SanitizeInput.SanitizeDropdown(txtCountry);
            Page.Validate();
            if (!Page.IsValid) { return; }

            cr.OrgName = txtOrganization.Value;
            cr.FirstName = txtFirstName.Value;
            cr.LastName = txtLastName.Value;
            cr.Designation = txtDesignation.Value;
            cr.CellNumber = txtCellNumber.Value;
            cr.LandlineNumber = txtLandline.Value;
            cr.FaxNumber = txtFax.Value;
            cr.EmailId = txtEmail.Value;
            cr.Address1 = txtAddLine1.Value;
            cr.Address2 = txtAddLine2.Value;
            cr.City = txtCity.Value;
            cr.Country = txtCountry.SelectedItem.Text;
            cr.State = txtState.Value;
            cr.Provider = txtProvider.Value;
            cr.Category = txtcategory.Value;
            cr.PANNo = (cr.PANNo == null ? "" : cr.PANNo);
            cr.GSTNo = (cr.GSTNo == null ? "" : cr.GSTNo);
            cr.BankName = (cr.BankName == null ? "" : cr.BankName);
            cr.IFSCCode = (cr.IFSCCode == null ? "" : cr.IFSCCode);
            cr.AccountHolder = (cr.AccountHolder == null ? "" : cr.AccountHolder);
            cr.AccountNo = (cr.AccountNo == null ? "" : cr.AccountNo);
            cr.ChequePic = (cr.ChequePic == null ? "" : cr.ChequePic);
            cr.Password = (cr.Password == null ? "" : cr.Password);
            cr.Product = "";
            cr.PANNo= txtpan.Value;
            cr.GSTNo= txtgst.Value;
            cr.currency_type = DropDownList1.SelectedItem.Value;
            cr.Type = ddltype.SelectedItem.Text;
            for (int i = 0; i < ChkService.Items.Count; i++)
            {
                if (ChkService.Items[i].Selected == true)
                {
                    cr.Product = cr.Product + ChkService.Items[i].Text + ", ";
                    ischecked = true;
                }
            }
            if (!ischecked)
            {
                ClientScripts.Alert("please select atleast one product supply/purchase.");
                return;
            }
            cr.Pin = txtPin.Value;
            cr.UserSystem = SystemDetails.GetUser_IP();
            cr.ActiveUser = AppDetails.GetActiveUser();
            cr.update_Data();
            //string script = "<script type='text/javascript'>alert('Data Update Successfully.'); window.location = window.location.href;</script>";
            //ClientScript.RegisterStartupScript(this.GetType(), "alertReload", script);
            ClientScripts.AlertandReload("Data Update Successfully.");
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while updating data. Please try again later.");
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
            ClientScripts.Alert("An error occurred while selecting country. Please try again later.");
        }

    }
}