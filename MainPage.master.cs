using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class MainPage : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["AA_Type"] == null)
        {
            Session["AA_Type"] = AppDetails.GetUserType();
        }
        lbluser.Text = AppDetails.GetUserName();
        
    }
}
