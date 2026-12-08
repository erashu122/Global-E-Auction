using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;

public partial class NewFrontPage : System.Web.UI.MasterPage
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            int cnt = 0;
            if (Application["app"] != null)
                int.TryParse(Application["app"].ToString(), out cnt);
            cnt++;
            Application["app"] = cnt.ToString();
            lblApp.Text = Application["app"].ToString();
            lblUserId.Text = AppDetails.GetActiveUser();

            
        }
        catch (Exception ex)
        {
            logger.Error(ex);
        }
    }
}
