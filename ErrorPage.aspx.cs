using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ErrorPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Context.Items["ErrorMessage"] != null)
        {
            string message = Context.Items["ErrorMessage"].ToString();
            
            // Display or log the error
            errlb.InnerText = message;
        }
    }
}