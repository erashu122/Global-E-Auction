using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class index_Cust : System.Web.UI.Page
{
    protected void Page_PreInit(object sender, EventArgs e)
    {
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        string referer = Request.Headers["Referer"];
        string origin = Request.Headers["Origin"];
        Uri baseUri;
        Uri.TryCreate(ConfigurationManager.AppSettings["BaseURL"], UriKind.Absolute, out baseUri);

        if (!MatchesConfiguredOrigin(referer, baseUri) || !MatchesConfiguredOrigin(origin, baseUri))
        {
            Response.StatusCode = 403;
            Response.End();
        }
    }

    private static bool MatchesConfiguredOrigin(string headerValue, Uri baseUri)
    {
        if (string.IsNullOrEmpty(headerValue))
            return true;

        Uri headerUri;
        return baseUri != null &&
            Uri.TryCreate(headerValue, UriKind.Absolute, out headerUri) &&
            string.Equals(headerUri.Scheme, baseUri.Scheme, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(headerUri.Host, baseUri.Host, StringComparison.OrdinalIgnoreCase) &&
            headerUri.Port == baseUri.Port;
    }
}
