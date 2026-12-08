using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class rptMembershipReceipt : System.Web.UI.Page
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
            string ID = Request.QueryString["ID"];
            if (ID == null)
            {
                ClientScripts.Call("alert('Invalid Access!!'); location.href='globaleauction.com';");
                return;
            }
            ID = clsCrypto.Decrypt(ID);
            clsRegister reg = clsRegister.GetList.Find(c => c.ID == Convert.ToInt64(ID));
            if (reg == null)
            {
                ClientScripts.Call("alert('Invalid Access!!'); location.href='globaleauction.com';");
                return;
            }
            else
            {
                lblAddress.Text = reg.Address;
                lblAmount.Text = reg.MembershipAmount;
                lblAmtWords.Text = GenralFunction.NumToWords(Convert.ToDouble(reg.MembershipAmount) * 1.18);
                lblGSTNo.Text = reg.GSTNo;
                lblOrgName.Text = reg.OrgName;
                lblregDate.Text = reg.RegistrationDate.ToString("dd-MMM-yyyy");
                lblRegNo.Text = reg.RegistrationNo;
                lblTax.Text = (Convert.ToDouble(reg.MembershipAmount) * 0.18).ToString("f2");
                lblTotal.Text= (Convert.ToDouble(reg.MembershipAmount) * 1.18).ToString("f2");
               
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Call("alert('Invalid Access!!'); location.href='globaleauction.com';");
            return;
        }
    }
}