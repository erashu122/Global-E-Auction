using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using NLog;
public partial class UserKYC : System.Web.UI.Page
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
        if (type.ToLower() == "subadmin")
            Response.Redirect(AppDetails.getIndexPage(type), false);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            string userID = Request.QueryString["id"];
            if (userID != null)
                userID = clsCrypto.Decrypt(userID);
            else
                userID = AppDetails.GetActiveUser();


            clsRegister r = clsRegister.GetList.Find(c => c.UserID == Convert.ToInt64(userID));
            lblAccountNo.Text = r.AccountNo;
            lblAccType.Text = r.AccountHolder;
            lbladdress.Text = r.Address;
            lblBank.Text = r.BankName;
            lblCompany.Text = r.OrgName;
            lblDesignation.Text = r.Designation;
            lblEmail.Text = r.EmailId;
            lblGST.Text = r.GSTNo;
            lblIFSC.Text = r.IFSCCode;
            lblMaterials.Text = r.Products;
            lblMobile.Text = r.CellNumber;
            lblNature.Text = r.Type;
            lblPAN.Text = r.PANNo;
            lblPerson.Text = r.Name;
            lblPrintDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            lblType.Text = r.Type;
            string tbl = "<table cellspacing='0' style='width:100%;'><tr><th>Document Type</th><th>Document Status</th></tr>";
            List<clsUserDoc> docs = clsUserDoc.GetList.FindAll(c => c.UserID == Convert.ToInt64(userID));
            foreach (string d in DocumentUpload.GetList)
            {
                tbl += "<tr>";
                tbl += "<td>" + d + "</td>";
                clsUserDoc doc = docs.Find(c => c.DocType == d);
                if (doc != null)
                {
                    //tbl += "<td>" + doc.DocFile + "</td>";
                    tbl += "<td>Uploaded</td>";
                    //              dr["ID"] = doc.ID.ToString();
                }
                else
                {
                    tbl += "<td>Not Uploaded</td>";
                    //tbl+= "<td></td>";
                    //                dr["ID"] = "";
                }
                tbl += "</tr>";
            }
            tbl += "</table><br/>";
            documents.InnerHtml = tbl;
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while uploading doc. Please try again later.");
            Response.Redirect(AppDetails.getIndexPage(Session["AA_Type"].ToString()), false);
        }
    }
}