using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using NLog;

public partial class viewform : System.Web.UI.Page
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
        if (type.ToLower() == "client")
            MasterPageFile = AppDetails.getMasterPage(type);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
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
        List<clsRegister> reg = clsRegister.GetList;
        reg = (ddlOrder.SelectedItem.Value.ToLower() == "asc" ? reg.OrderBy(c => c.GetType().GetProperty(ddlSort.SelectedItem.Value).GetValue(c, null)) : reg.OrderByDescending(c => c.GetType().GetProperty(ddlSort.SelectedItem.Value).GetValue(c, null))).ToList();
        if (txtSearch.Text != "")
            reg = reg.FindAll(c => c.OrgName.ToLower().Contains(txtSearch.Text.ToLower()) || c.Name.ToLower().Contains(txtSearch.Text.ToLower()) || c.EmailId.ToLower().Contains(txtSearch.Text.ToLower()) || c.CreationDate.Value.ToString("dd-MMM-yyyy").ToLower().Contains(txtSearch.Text.ToLower()));
        gdeditform.DataSource = reg;
        gdeditform.DataBind();
    }
    protected void gdeditform_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Select")
            {
                clsRegister rs = clsRegister.GetList.Find(c => c.UserID == Convert.ToInt64(gdeditform.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text));

                link1.NavigateUrl = rs.AddressProof;
                link2.NavigateUrl = rs.PassportPhoto;
                link3.NavigateUrl = rs.Pan;
                lblOrgName.Text = rs.OrgName;
                lbltype.Text = rs.Type;
                if (rs.Product != null)
                {
                    string[] prod = rs.Product.Split(',');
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
                }

                lblcategory.Text = rs.Category;
                lblFirstName.Text = rs.FirstName;
                lblLastName.Text = rs.LastName;
                lblDesignation.Text = rs.Designation;
                lblCellNumber.Text = rs.CellNumber;
                lblLandlineNumber.Text = rs.LandlineNumber;
                lblFaxNumber.Text = rs.FaxNumber;
                lblEmailId.Text = rs.EmailId;
                MV1.ActiveViewIndex = 1;
                lblAddress1.Text = rs.Address1;
                lblAddress2.Text = rs.Address2;
                lblCity.Text = rs.City;
                lblCountry.Text = rs.Country;
                lblState.Text = rs.State;
                lblPin.Text = rs.Pin;
                fill_Grid(rs.UserID.Value.ToString());
            }
            if (e.CommandName == "KYC")
            {
                ClientScripts.Call("var pop = window.open('UserKYC.aspx?id=" + clsCrypto.Encrypt(gdeditform.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text) + "','_blank'); if(!pop) alert('Browser has blocked popup for this site. Please Allow pop up from browser settings.');");
            }
            if (e.CommandName == "Bank")
            {
                MV1.ActiveViewIndex = 2;
                clsRegister r = clsRegister.GetList.Find(c => c.UserID == Convert.ToInt64(gdeditform.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text));
                if (r != null)
                {
                    txtAccountName.Value = r.AccountHolder;
                    txtAccountNo.Value = r.AccountNo;
                    txtBankName.Value = r.BankName;
                    txtIFSC.Value = r.IFSCCode;
                    imgCheque.ImageUrl = r.ChequePic;
                }
                //Convert.ToInt64(gdeditform.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text)
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void btn_Back_Click(object sender, EventArgs e)
    { MV1.ActiveViewIndex = 0; }
    protected void gdeditform_RowCommand1(object sender, GridViewCommandEventArgs e)
    {

    }
    public void fill_Grid(string user)
    {
        DataTable dat = new DataTable();
        dat.Columns.Add("docType"); dat.Columns.Add("docFile"); dat.Columns.Add("docStatus"); dat.Columns.Add("ID");
        List<clsUserDoc> docs = clsUserDoc.GetList.FindAll(c => c.UserID == Convert.ToInt64(user));
        foreach (string d in DocumentUpload.GetList)
        {
            DataRow dr = dat.NewRow();
            dr["docType"] = d;
            clsUserDoc doc = docs.Find(c => c.DocType == d);
            if (doc != null)
            {
                dr["docFile"] = doc.DocFile;
                dr["docStatus"] = "Uploaded";
                dr["ID"] = doc.ID.ToString();
            }
            else
            {
                dr["docFile"] = "";
                dr["docStatus"] = "";
                dr["ID"] = "";
            }
            dat.Rows.Add(dr);
        }
        gvData.DataSource = dat;
        gvData.DataBind();
    }
    protected void gdeditform_PageIndexChanged(object sender, EventArgs e)
    {
        try
        {
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void gdeditform_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gdeditform.PageIndex = e.NewPageIndex;
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void btnSort_Click(object sender, EventArgs e)
    {
        try
        {
            SanitizeInput.SanitizeText_TextBox(txtSearch);
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        MV1.ActiveViewIndex = 0;
    }
}