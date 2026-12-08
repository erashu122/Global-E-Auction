using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class EventDetail : System.Web.UI.Page
{private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        string id = Request.QueryString["id"];
        if (id == null)
        {
            ClientScripts.Call("alert('Invalid Access! Please Try Again'); location.href='default.aspx';");
            return;
        }
        try {
            List<clsArticle> articles = clsArticle.GetList;
            clsArticle a = articles.Find(c => c.Id == Convert.ToInt64(clsCrypto.Decrypt(id)));
            if (a == null)
            {
                ClientScripts.Call("alert('Invalid Access! Please Try Again'); location.href='default.aspx';");
                return;
            }
            pnlVideo.Visible = false;
            pnlImage.Visible = true;

            lblAuthor.Text = a.Author;
            lblDay.Text = a.WriteUpDate.Value.ToString("dd");
            lblMonth.Text = a.WriteUpDate.Value.ToString("MMM");
            lblPosttype.Text = a.Type;
            lblSubtitle.Text = a.Subtitle;
            lblheadTitle.Text = a.Title;
            imgPost.Src = (a.ContentType == "Image" ? a.RefImages : "resources/images/play.png");
            lblTitle.Text = a.Title;
            lblType.Text = a.Type;
            if (a.ContentType == "Video")
            {
                pnlVideo.Visible = true;
                pnlImage.Visible = false;
                HiddenField1.Value = "https://www.youtube.com/embed/" + a.RefImages;
            }
            dvHeader.Style.Add(HtmlTextWriterStyle.BackgroundImage, (a.ContentType == "Image" ? a.RefImages : "resources/images/play.png"));
            dvDescription.InnerHtml = a.Description;
            if (a.RefLink != "" && a.RefLink != null)
            {
                lblRelLink.Text = "Related Link";
                hplRelLink.NavigateUrl = a.RefLink;
                hplRelLink.Text = a.RefLink;
            }
            List<clsArticle> data = articles.OrderByDescending(c => c.Id).ToList().FindAll(c => c.Type == a.Type);
            if (data.Count > 5)
                data = data.Take(5).ToList();
            rptArticles.DataSource = data.Select(c => new { newslink = "EventDetail.aspx?id=" + clsCrypto.Encrypt(c.Id.ToString()), RefImages = (c.ContentType == "Image" ? c.RefImages : "resources/images/play.png"), c.Title, NewsDate = c.WriteUpDate.Value.ToString("MMM dd, yyyy") }).ToList();
            rptArticles.DataBind();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Call("alert('Invalid Access! Please Try Again'); location.href='default.aspx';");
            return;
        }
    }
}