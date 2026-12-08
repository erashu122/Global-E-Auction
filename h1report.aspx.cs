using HtmlAgilityPack;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using NLog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class h1report : System.Web.UI.Page
{
    static List<clsSubEvent> sevts;
    static List<clsReservePrice> rsprice;
    
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_Load(object sender, EventArgs e)
    {
        DateTime now = DateTime.Now;
        DateTime oneHourAgo = now.AddMinutes(-20);
        var events = clsEvent.GetList.FindAll(c =>
    c.Delete != 1 &&
    c.EventType == "Forward Auction" && c.Is_Active == true &&
    c.End >= oneHourAgo &&
    c.End <= now
); SendEmail(events);
    }

    public void SendEmail(List<clsEvent> clsEvent)
    {
        try {
            logger.Info("Starting email sending process for H1 Report.");
            foreach (var evt in clsEvent)
        {
            List<ranks> ranking = Bindgrid(evt.ID);
                List<clsLogin> loginusers=clsLogin.GetList;
                var userids = rsprice.FindAll(c => sevts.Select(x=>x.ID).Contains(c.n_SubEventID)).Select(c => c.Reserved_by).Distinct().ToList();
            var regs = loginusers.FindAll(x => userids.Contains(x.UserId.Value) && x.Delete != 1);
            if (regs.Count > 0)
            {
                string to=regs[0].EmailID.ToString();
                    logger.Info("send mail for h1 report to: " + to);
                    string cc=(regs.Count>1) ? string.Join(";", regs.Skip(1).Select(x => x.EmailID.ToString())) : null;
                if (!string.IsNullOrEmpty(cc))
                    cc += ";" + "operation@global-eauction.com";
                else
                    cc = "operation@global-eauction.com";
                string body = System.IO.File.ReadAllText(Server.MapPath("~/h1_report.html"));
                body = body.Replace("{{organization}}", evt.Onbehalf);
                body = body.Replace("{{eventname}}", evt.EventName);
                body = body.Replace("{{eventtype}}", evt.EventType);
                body = body.Replace("{{start}}", evt.Start.ToString());
                body = body.Replace("{{end}}", evt.End.ToString());
                body = body.Replace("{{itemcount}}", ranking.Count().ToString());
                var h1resultbody = "";

                int resultno = 1;
                foreach (var item in ranking)
                {
                    h1resultbody += "<tr> <td  style='border: 1px solid #123b63; width: 4%;  color: #000; font-size: 8px; font-weight: bold; padding-top: 8px; padding-right: 5px; padding-bottom: 8px; padding-left: 5px; text-align: left;'>" + resultno + "</td> <td  style='border: 1px solid #123b63; width: 4%;  color: #000; font-size: 8px; font-weight: bold; padding-top: 8px; padding-right: 5px; padding-bottom: 8px; padding-left: 5px; text-align: left;'><b>" + item.SubEventNo + "</b></td> <td class='desc'  style='border: 1px solid #123b63; width: 17%;  color: #000; font-size: 8px; font-weight: bold; padding-top: 8px; padding-right: 5px; padding-bottom: 8px; padding-left: 5px; text-align: left;'> " + item.SubEventName + "</td> <td  style='border: 1px solid #123b63; width: 4%;  color: #000; font-size: 8px; font-weight: bold; padding-top: 8px; padding-right: 5px; padding-bottom: 8px; padding-left: 5px; text-align: left;'>" + item.Quantity + "</td> <td  style='border: 1px solid #123b63; width: 4%;  color: #000; font-size: 8px; font-weight: bold; padding-top: 8px; padding-right: 5px; padding-bottom: 8px; padding-left: 5px; text-align: left;'>" + item.unit + "</td> <td  style='border: 1px solid #123b63; width: 4%;  color: #000; font-size: 8px; font-weight: bold; padding-top: 8px; padding-right: 5px; padding-bottom: 8px; padding-left: 5px; text-align: left;'> " + item.StartPrice + "</td> <td  style='border: 1px solid #123b63; width: 4%;  color: #000; font-size: 8px; font-weight: bold; padding-top: 8px; padding-right: 5px; padding-bottom: 8px; padding-left: 5px; text-align: left;'><b> " + item.WinningBid + "</b></td> <td  style='border: 1px solid #123b63; width: 4%;  color: #000; font-size: 8px; font-weight: bold; padding-top: 8px; padding-right: 5px; padding-bottom: 8px; padding-left: 5px; text-align: left;'><b>" + item.Company + "</b></td> <td  style='border: 1px solid #123b63; width: 4%;  color: #000; font-size: 8px; font-weight: bold; padding-top: 8px; padding-right: 5px; padding-bottom: 8px; padding-left: 5px; text-align: left;'><b>" + item.Mobile + "</b></td> <td style='border: 1px solid #123b63; width: 4%;  color: #000; font-size: 8px; font-weight: bold; padding-top: 8px; padding-right: 5px; padding-bottom: 8px; padding-left: 5px; text-align: left;'><b>" + item.Email + "</b></td><td  style='border: 1px solid #123b63; width: 4%;  color: #000; font-size: 8px; font-weight: bold; padding-top: 8px; padding-right: 5px; padding-bottom: 8px; padding-left: 5px; text-align: left;'><b>" + item.status + "</b></td> </tr>";
                    resultno++;
                }
                body = body.Replace("{{H1Reportbody}}", h1resultbody);
                string pdfFilePath = GeneratePdfFromHtml(
                 body,
                 "Auction_Result_Report_EventNo_" + evt.EventNo + "_" + evt.EventName + ".pdf"
             );
                var data = GetEmailBody(evt);
                clsMail.SendMail(to, "Auction Report EventNo|" + evt.EventName + "| Auction Date |" + evt.StartDate.Value.ToString("dd/MM/yyyy"), data, "care@global-eauction.com", pdfFilePath, cc);
            }
        }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while initializing the page. Please try again later.");
        }
    }
    public List<ranks> Bindgrid(decimal EventID)
    {

        List<clsTncAccept> tncs = clsTncAccept.GetList;
        rsprice=clsReservePrice.GetList;
        tncs = tncs.FindAll(c => c.EventID == EventID);
        List<clsBid> bidding = new List<clsBid>();
        bidding = bidding.FindAll(c => c.EventID == EventID);
        clsEvent evt = clsEvent.GetList.Find(c => c.ID == EventID);

        List<clsBid> bids = clsBid.GetBidsbyId(Convert.ToInt64(EventID));
        if (evt.EventType == "Reverse Auction")
            bids = bids.OrderBy(c => Convert.ToDouble(c.Amount)).ToList();
        else
            bids = bids.OrderByDescending(c => Convert.ToDouble(c.Amount)).ToList();

        ranks rank = new ranks();
        clsRegister reg = new clsRegister();
        List<ranks> ranking = new List<ranks>();
        List<clsRegister> registers = clsRegister.GetList;
         sevts = clsSubEvent.GetList.FindAll(c => c.EventID == EventID);// && !bids.Select(ab => ab.SubEventID).Contains(c.ID));
        var ttlbids = clsEvent.GetList.Select(c => c.ID == EventID).Count();
        string type = (evt.EventType == "Tenders" ? "Tenders" : "Auctions");
        List<clsQuotation> quotations = clsQuotation.GetList.FindAll(c => c.EventID == evt.ID);

        var ttlbidders = clsEvent.GetList.Select(c => c.ID == EventID).Count();
        List<clsBid> bieds = clsBid.GetBidsbyId(Convert.ToInt64(EventID));
        List<clsEventPermission> bidsttl = clsEventPermission.GetPermissionbyId(Convert.ToInt64(EventID));
        List<clsSubEvent> subs = clsSubEvent.GetList;
        List<clsQuotation> quotes = clsQuotation.GetList.FindAll(c => c.EventID == EventID);



        foreach (clsSubEvent se in sevts)
        {

            rank = new ranks();

            rank.EventID = se.EventID.Value;
            rank.Quantity = se.Quantity;// + " " + se.Unit;
            rank.StartPrice = se.StartValuestr;
            rank.SubEventName = se.SubLotName;
            rank.SubEventNo = se.SubEventNo;
            rank.UserID = 0;
            rank.unit = se.Unit;
            rank.WinningBid = "No Bid";
            rank.Rank1 = "N/A";
            rank.Rank2 = "N/A";
            rank.Rank3 = "N/A";
            rank.Rank4 = "N/A";



            if (se.SubEventType == "Forward Auction" || se.SubEventType == "Timed Auction" || se.SubEventType == "Multicurrency Auction")
            {
                var dta = bids.FindAll(c => c.SubEventID == se.ID).GroupBy(c => c.UserId).Select(c => new { users = c.Key, amount = c.Max(a => Convert.ToDouble(a.Amount)) }).ToList();
                dta = dta.OrderByDescending(c => Convert.ToDouble(c.amount)).ToList();
                if (dta.Count > 0)
                {
                    rank.WinningBid = dta[0].amount.ToString();
                    reg = registers.Find(c => c.UserID == dta[0].users);
                    rank.Email = reg.EmailId;
                    rank.Company = reg.OrganisationName;
                    rank.Mobile = reg.CellNumber;
                    rank.Rank1 = reg.OrganisationName + " (" + dta[0].amount + ")";
                }

            }
            if (se.SubEventType == "Reverse Auction")
            {
                var dta = bids.FindAll(c => c.SubEventID == se.ID).GroupBy(c => c.UserId).Select(c => new { users = c.Key, amount = c.Min(a => Convert.ToDouble(a.Amount)) }).ToList();
                dta = dta.OrderBy(c => c.amount).ToList();
                if (dta.Count > 0)
                {
                    rank.WinningBid = dta[0].amount.ToString();
                    reg = registers.Find(c => c.UserID == dta[0].users);
                    rank.Email = reg.EmailId;
                    rank.Company = reg.OrganisationName;
                    rank.Mobile = reg.CellNumber;
                    rank.Rank1 = reg.OrganisationName + " (" + dta[0].amount + ")";
                }

            }
            if (se.SubEventType == "Dutch Auction")
            {
                var dta = bids.FindAll(c => c.SubEventID == se.ID && c.Failed != 1).GroupBy(c => c.UserId).Select(c => new { users = c.Key, amount = c.Min(a => a.Amount) }).ToList();
                dta = dta.OrderBy(c => c.amount).ToList();
                if (dta.Count > 0)
                {
                    if (dta.Count > 1)
                    {
                        rank.WinningBid = dta[1].amount.ToString();
                        reg = registers.Find(c => c.UserID == dta[1].users);
                        rank.Email = reg.EmailId;
                        rank.Company = reg.OrganisationName;
                        rank.Mobile = reg.CellNumber;
                        rank.Rank1 = reg.OrganisationName + " (" + dta[1].amount + ")";

                    }
                    else
                    {
                        rank.WinningBid = dta[0].amount.ToString();
                        reg = registers.Find(c => c.UserID == dta[0].users);
                        rank.Email = reg.EmailId;
                        rank.Company = reg.OrganisationName;
                        rank.Mobile = reg.CellNumber;
                        rank.Rank1 = reg.OrganisationName + " (" + dta[0].amount + ")";

                    }

                }
            }
            if (se.SubEventType == "Forward Auction")
            {
                var reservedata = rsprice.Find(c => c.n_SubEventID == se.ID);
                if (rank.WinningBid != "No Bid" && reservedata != null && reservedata.reserve_price <= Convert.ToDouble(rank.WinningBid))
                {
                    rank.status = "Auto Sold";
                }
                else if (rank.WinningBid != "No Bid" && reservedata != null && (reservedata.reserve_price - (reservedata.reserve_price * reservedata.sta_price / 100)) <= Convert.ToDouble(rank.WinningBid))
                {
                    if (tblH1status.GetList.Any(x => x.SubEventID == se.ID & x.c_bidStatus))
                    {
                        rank.status = "Approved";
                    }
                    else
                    {
                        rank.status = "Within STA";
                    }

                }
                else
                {
                    rank.status = "Not Sold";
                }
            }
            ranking.Add(rank);

        }


        return ranking;



    }
    public string Status(string bidstatus)
    {
        return (bidstatus == "A") ? "Auto" : "Manual";
    }


    public class ranks
    {
        public string SubEventNo { get; set; }
        public string SubEventName { get; set; }
        public string Quantity { get; set; }
        public string unit { get; set; }
        public string StartPrice { get; set; }
        public string WinningBid { get; set; }
        public string Rank1 { get; set; }
        public string Rank2 { get; set; }
        public string Rank3 { get; set; }
        public string Rank4 { get; set; }
        public long UserID { get; set; }
        public decimal EventID { get; set; }
        public int totalbidders { get; set; }
        public int totalbids { get; set; }
        public int loginusers { get; set; }
        public int activebidders { get; set; }
        public string status { get; set; }
        public string Company { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
    }
    private string GetEmailBody(
    clsEvent clsEvent)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append("<div style='font-family:Arial, sans-serif; font-size:13px; color:#111;'>");

        sb.Append("<p>Dear Sir,</p>");

        sb.Append("<p>Greetings from Global E-Auction Pvt. Ltd.</p>");

        sb.Append("<p>");
        sb.Append("Please find attached herewith the Auction Report for the recently completed e-Auction event, for your kind reference and further necessary action.");
        sb.Append("</p>");

        sb.Append("<p><b>Auction Details:</b></p>");

        sb.Append("<ul>");
        sb.Append("<li><b>Organization:</b> Bharat Heavy Electricals Limited (BHEL)</li>");
        sb.Append("<li><b>Unit:</b> " + clsEvent.Onbehalf + "-" + clsEvent.Address + "</li>");
        sb.Append("<li><b>Event No:</b> " + clsEvent.EventNo + "</li>");
        sb.Append("<li><b>Event Name:</b> " + clsEvent.EventName + "</li>");
        sb.Append("<li><b>Auction Date:</b> " + clsEvent.StartDate.Value.ToString("dd/MM/yyyy") + "</li>");
        sb.Append("<li><b>Auction Start Time:</b> " + clsEvent.StartTime + " Hrs.</li>");
        sb.Append("<li><b>Auction End Time:</b> " + clsEvent.EndTime + " Hrs.</li>");

        sb.Append("</ul>");

        sb.Append("<p>");
        sb.Append("You are requested to kindly have a look the attached Auction Result Report and proceed with the necessary action.");
        sb.Append("</p>");



        sb.Append("<p>Thank you for your continued support and cooperation.</p>");

        sb.Append("<p>");
        sb.Append("Best Regards,<br/>");
        sb.Append("TEAM, Global E-Auction Pvt. Ltd.");
        sb.Append("</p>");

        sb.Append("</div>");



        return sb.ToString();
    }
    private string GeneratePdfFromHtml(string htmlBody, string fileName)
    {
        string folderPath = Server.MapPath("~/TempPDF");

        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        string filePath = Path.Combine(folderPath, fileName);

        string xhtml = ConvertToXhtml(htmlBody);

        string logoPath = Server.MapPath("~/resources/images/logo.png");
        string bhelPath = Server.MapPath("~/img/bhel.png");

        xhtml = xhtml.Replace(
            "~/resources/images/logo.png",
            logoPath
        );

        xhtml = xhtml.Replace(
            "~/img/bhel.png",
            bhelPath
        );

        xhtml = xhtml
            .Replace(
                "<meta charset=\"UTF-8\">",
                "<meta charset=\"UTF-8\" />"
            )
            .Replace(
                "<meta charset=\"utf-8\">",
                "<meta charset=\"utf-8\" />"
            )
            .Replace(
                "<meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">",
                "<meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\" />"
            );

        // -------------------------------------------------------
        // IMPORTANT:
        // Same filename is maintained.
        // If previous execution has already released the file,
        // delete it before creating the new PDF.
        // -------------------------------------------------------

        if (System.IO.File.Exists(filePath))
        {
            try
            {
                System.IO.File.Delete(filePath);
            }
            catch (IOException)
            {
                // Existing process is still holding the file.
                // Wait and retry.
                bool deleted = false;

                for (int i = 0; i < 5; i++)
                {
                    Thread.Sleep(500);

                    try
                    {
                        if (System.IO.File.Exists(filePath))
                        {
                            System.IO.File.Delete(filePath);
                        }

                        deleted = true;
                        break;
                    }
                    catch (IOException)
                    {
                        // Continue retry
                    }
                }

                if (!deleted && System.IO.File.Exists(filePath))
                {
                    throw;
                }
            }
        }

        // -------------------------------------------------------
        // Generate PDF
        // -------------------------------------------------------

        using (FileStream fs = new FileStream(
            filePath,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None))
        {
            using (Document document = new Document(
                PageSize.A4,
                40,
                40,
                40,
                40))
            {
                PdfWriter writer = PdfWriter.GetInstance(
                    document,
                    fs
                );

                document.Open();

                using (StringReader sr = new StringReader(xhtml))
                {
                    XMLWorkerHelper.GetInstance().ParseXHtml(
                        writer,
                        document,
                        sr
                    );
                }

                // Explicitly close writer/document
                document.Close();
            }
        }

        return filePath;
    }

    private string ConvertToXhtml(string html)
    {
        if (string.IsNullOrEmpty(html))
            return string.Empty;

        HtmlAgilityPack.HtmlDocument doc =
            new HtmlAgilityPack.HtmlDocument();

        doc.OptionFixNestedTags = true;
        doc.OptionAutoCloseOnEnd = true;

        doc.LoadHtml(html);



        // Fix BR
        HtmlNodeCollection brNodes =
            doc.DocumentNode.SelectNodes("//br");

        if (brNodes != null)
        {
            foreach (HtmlNode node in brNodes)
            {
                node.Name = "br";
            }
        }

        // Fix image
        HtmlNodeCollection imgNodes =
            doc.DocumentNode.SelectNodes("//img");

        if (imgNodes != null)
        {
            foreach (HtmlNode img in imgNodes)
            {
                string src =
                    img.GetAttributeValue("src", "");

                if (!string.IsNullOrEmpty(src))
                {
                    img.SetAttributeValue("src", src);
                }
            }
        }

        // Fix nested P tags
        FixNestedP(doc.DocumentNode);

        string result =
            doc.DocumentNode.InnerHtml;

        // XMLWorker requires XHTML-style BR
        result = Regex.Replace(
            result,
            @"<br\s*/?>",
            "<br />",
            RegexOptions.IgnoreCase);

        // XHTML img
        result = Regex.Replace(
            result,
            @"<img([^>]*?)(?<!/)>",
            "<img$1 />",
            RegexOptions.IgnoreCase);

        // XHTML hr
        result = Regex.Replace(
            result,
            @"<hr\s*/?>",
            "<hr />",
            RegexOptions.IgnoreCase);

        return result;
    }
    private void FixNestedP(HtmlNode parent)
    {
        if (parent == null)
            return;

        HtmlNodeCollection pNodes =
            parent.SelectNodes(".//p");

        if (pNodes == null)
            return;

        foreach (HtmlNode p in pNodes)
        {
            HtmlNode nestedP =
                p.SelectSingleNode(".//p");

            if (nestedP == null)
                continue;

            HtmlNode pParent = p.ParentNode;

            if (pParent == null)
                continue;

            // Move nested P content outside
            HtmlNode[] children =
                nestedP.ChildNodes.ToArray();

            foreach (HtmlNode child in children)
            {
                pParent.InsertBefore(child, nestedP);
            }

            nestedP.Remove();
        }
    }
}