using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;

public partial class Seminars_Conference : System.Web.UI.Page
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
            string indx = Request.QueryString["indx"];
            if (indx == null)
                indx = "1";
            string arch = Request.QueryString["arch"];
            if (arch == null)
                arch = "";
            string search = Request.QueryString["search"];
            if (search == null)
                search = "";
            List<clsArticle> articles = clsArticle.GetList;
            fillNews(articles);
            fillArticles(articles);
            fillSeminars(articles, Convert.ToInt32(indx), arch, search);
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }

    private void fillArchives(List<clsArticle> articles)
    {
        string strmonths = "";
        List<clsArticle> data = articles.FindAll(c => c.Type == "Seminar/Conference");
        data = data.FindAll(c => c.WriteUpDate.Value.ToString("MMM-yyyy") != DateTime.Now.ToString("MMM-yyyy"));
        foreach (string monthData in data.Select(c => c.WriteUpDate.Value.ToString("MMMM-yyyy")).Distinct())
        {
            List<clsArticle> arts = data.FindAll(c => c.WriteUpDate.Value.ToString("MMMM-yyyy") == monthData);
            strmonths += @"<li class='nav-item'><a class='nav-link' href='Seminars_Conference.aspx'?arch=" + monthData.Replace("-", "_") + ">" + monthData + "(" + arts.Count.ToString() + ")" + "</a></li>";
        }
        lstArchive.InnerHtml = strmonths;
    }

    private void fillArticles(List<clsArticle> articles)
    {
        List<clsArticle> data = articles.OrderByDescending(c => c.Id).ToList().FindAll(c => c.Type == "Article");
        if (data.Count > 5)
            data = data.Take(5).ToList();
        rptArticles.DataSource = data.Select(c => new { newslink = "EventDetail.aspx?id=" + clsCrypto.Encrypt(c.Id.ToString()), RefImages = (c.ContentType == "Image" ? c.RefImages : "resources/images/play.png"), c.Title, NewsDate = c.WriteUpDate.Value.ToString("MMM dd, yyyy"), c.WriteUpDate, c.Id }).OrderByDescending(c => c.Id).ToList();
        rptArticles.DataBind();
    }

    private void fillSeminars(List<clsArticle> articles, int currPage, string arch, string search)
    {
        List<clsArticle> data = articles.OrderByDescending(c => c.Id).ToList().FindAll(c => c.Type == "Seminar/Conference");
        pg.InnerHtml = Pagging.CreatePaging(currPage, data.Count(), "Seminars_Conference.aspx");
        if (arch != "")
            data = data.FindAll(c => c.WriteUpDate.Value.ToString("MMMM_yyyy") == arch);
        if (search != "")
            data = data.FindAll(c => c.Title.ToLower().Contains(search.ToLower()) || c.Description.ToLower().Contains(search.ToLower()) || c.Author.ToLower().Contains(search.ToLower()));
        int pagesize = 5;
        int skiprecord = (currPage - 1) * pagesize;
        if (data.Count > 5)
            data = data.Skip(skiprecord).Take(5).ToList();

        rptConference.DataSource = data.Select(c => new { newsLink = "EventDetail.aspx?id=" + clsCrypto.Encrypt(c.Id.ToString()), ContentElem = ((c.ContentType == "Video") ? "<iframe style='width:100%; height:430px;' src='https://www.youtube.com/embed/" + c.RefImages + "' title='" + c.Title + "' frameborder='0' allow='accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture' allowfullscreen></iframe>" : " <a href='EventDetail.aspx?id=" + clsCrypto.Encrypt(c.Id.ToString()) + "'><img src='" + c.RefImages + "' class='img-fluid img-thumbnail img-thumbnail-no-borders rounded-0' alt='" + c.Title + "' /></a>"), c.RefImages, c.Title, NewsDay = c.WriteUpDate.Value.ToString("dd"), NewsMonth = c.WriteUpDate.Value.ToString("MMM"), Description = (GenralFunction.GetMinifiedContent(c.Description).Length > 250 ? GenralFunction.GetMinifiedContent(c.Description).Substring(0, 250) + "..." : GenralFunction.GetMinifiedContent(c.Description)), c.Author, c.WriteUpDate, c.Id }).OrderByDescending(c => c.Id).ToList();
        rptConference.DataBind();
    }

    private void fillNews(List<clsArticle> articles)
    {
        List<clsArticle> data = articles.OrderByDescending(c => c.Id).ToList().FindAll(c => c.Type == "News");
        if (data.Count > 5)
            data = data.Take(5).ToList();
        rpt_News.DataSource = data.Select(c => new { newslink = "EventDetail.aspx?id=" + clsCrypto.Encrypt(c.Id.ToString()), RefImages = (c.ContentType == "Image" ? c.RefImages : "resources/images/play.png"), c.WriteUpDate, c.Title, NewsDate = c.WriteUpDate.Value.ToString("MMM dd, yyyy"), c.Id}).OrderByDescending(c => c.Id).ToList();
        rpt_News.DataBind();
    }
    protected void lnkSearch_Click(object sender, EventArgs e)
    {
        int length = txtSearch.Value.Length;

        if (length < 3)
        {
            ClientScripts.Alert("Please enter at least 3 characters.");
            return;
        }

        if (length > 50)
        {
            ClientScripts.Alert("Search text cannot exceed 50 characters.");
            return;
        }
        Response.Redirect("Seminars_Conference.aspx?search=" + txtSearch.Value);
    }
}