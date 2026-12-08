using DocumentFormat.OpenXml.Office2010.Excel;
using HtmlAgilityPack;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using iTextSharp.tool.xml.html;
using iTextSharp.tool.xml.parser;
using iTextSharp.tool.xml.pipeline.css;
using iTextSharp.tool.xml.pipeline.end;
using iTextSharp.tool.xml.pipeline.html;
using NLog;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class intimationletter : System.Web.UI.Page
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
                Bindevent();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
    protected List<clsEvent> GetUserEvents(List<clsEvent> Events)
    {
        long user = Convert.ToInt64(AppDetails.GetActiveUser());
        List<clsEvent> even = new List<clsEvent>();
        var permitIDs = clsEventPermission.GetEventIdsForUser(user);
        Events = Events.FindAll(c => permitIDs.Contains(c.ID));
        return Events;
    }

    //ShowData method for Displaying Data in Gridview
    public void Bindevent()
    {
        try
        {
            List<clsEvent> events = clsEvent.GetList;
            string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
            if (string.IsNullOrEmpty(type))
            {
                var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
                type = rg.UserType;
            }
            if (type.ToLower() != "administrator" && type.ToLower() != "client")
                events = GetUserEvents(clsEvent.GetList);

            events.Remove(events.Find(a => a.ID == 0));
            ddlevent.DataSource = events.FindAll(c => c.EventType != "Tenders" & c.End < DateTime.Now).OrderByDescending(c => c.ID);
            ddlevent.DataTextField = "EventName";
            ddlevent.DataValueField = "ID";
            ddlevent.DataBind();
            ddlevent.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading events. Please try again later.");
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            string cc = null;
            if (!string.IsNullOrEmpty(ccmail.Value))
            {
                cc = ccmail.Value;
            }
            if (ddlevent.SelectedItem.Value != "0")
            {
                var evtdata = clsEvent.GetList.FirstOrDefault(x => x.ID == Convert.ToInt32(ddlevent.SelectedItem.Value));
                var regdata = clsRegister.GetList.FirstOrDefault(x => x.EmailId == email.Value && x.Delete != 1);
                var eventdata = clsSubEvent.GetList.FirstOrDefault(x => x.ID == Convert.ToInt32(ddsubecent.SelectedItem.Value));
                if (txtmessage.Text != "")
                {
                    string pdfFilePath = GeneratePdfFromHtml(
                txtmessage.Text,
                "Intimation_Letter_EventNo_" + evtdata.EventNo + "_" + eventdata.SubEventNo + ".pdf"
            );
                    string body = GetEmailBody(regdata.OrgName, eventdata.Start.ToString("dd/MM/yyyy"), eventdata.SubEventName);
                    var h1status = tblH1status.GetList.Find(x => x.EventID == Convert.ToInt32(ddlevent.SelectedItem.Value) && x.SubEventID == Convert.ToInt32(ddsubecent.SelectedItem.Value));

                    if (h1status != null)
                    {
                        h1status.isLetter = true;
                        h1status.Letterpath = "TempPDF/" + System.IO.Path.GetFileName(pdfFilePath);
                        h1status.LetterDate = DateTime.Now;
                        //h1status.update_Data();
                        using (AuctionDataClassesDataContext sdb =
    new AuctionDataClassesDataContext(
        SystemDetails.GetConnectionString))
                        {
                            int rows = sdb.ExecuteCommand(
    @"UPDATE dbo.tblH1status
      SET Letterpath = {0},
          LetterDate = {1},isletter={3}
      WHERE ID = {2}",
    h1status.Letterpath,
    h1status.LetterDate,
    h1status.ID,true
);


                            if (rows != 1)
                            {
                                throw new Exception(
                                    "tblH1status update failed. ID=" + h1status.ID +
                                    ", Rows affected=" + rows);
                            }
                        }
                    }
                    else
                    {
                        tblH1status newH1Status = new tblH1status
                        {
                            EventID = Convert.ToInt32(ddlevent.SelectedItem.Value),
                            SubEventID = Convert.ToInt32(ddsubecent.SelectedItem.Value),
                            isLetter = true,
                            Letterpath = "TempPDF/" + System.IO.Path.GetFileName(pdfFilePath),
                            LetterDate = DateTime.Now
                        };
                        newH1Status.insert_Data();
                    }

                    clsMail.SendMail(email.Value, "Intimetion Letter -Event No" + evtdata.EventNo + "|" + eventdata.SubEventName + "| Auction Date- " + eventdata.Start.ToString("dd/MM/yyyy"), body, "care@global-eauction.com", pdfFilePath, cc);


                    ClientScripts.Alert("Email Send Successfully");
                    txtmessage.Text = string.Empty;
                    email.Value = string.Empty;
                   
                }
                else
                {
                    ClientScripts.Alert("please input Message");
                }

            }
            else
            {
                ClientScripts.Alert("please select event");
            }
        }


        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An unexpected error occurred while sending emails. Please try again later.");
        }

    }
    public void BindSubevent()
    {
        try
        {
            List<clsSubEvent> _subevent = clsSubEvent.GetList.FindAll(c => c.EventID == Convert.ToInt64(ddlevent.SelectedItem.Value));
            clsSubEvent sub = new clsSubEvent();
            ddsubecent.DataSource = _subevent;
            ddsubecent.DataTextField = "SubEventName";
            ddsubecent.DataValueField = "ID";
            ddsubecent.DataBind();
            ddsubecent.Items.Insert(0, (new System.Web.UI.WebControls.ListItem("All Sub Event", "0")));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading events. Please try again later.");
        }
    }



    protected void ddlevent_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubevent();
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        if (Convert.ToInt32(ddlevent.SelectedItem.Value) != 0 && Convert.ToInt32(ddsubecent.SelectedItem.Value) != 0)
        {
            clsSubEvent cls = clsSubEvent.GetList.FirstOrDefault(c => c.ID == Convert.ToInt32(ddsubecent.SelectedItem.Value));
            clsEvent evt = clsEvent.GetList.FirstOrDefault(c => c.ID == Convert.ToInt32(ddlevent.SelectedItem.Value));
            var allBids = clsBid.GetList.FindAll(c => c.SubEventID == cls.ID && c.Failed != 1);
            var clbid = ((cls.SubEventType == "Reverse Auction" || cls.SubEventType == "Dutch Auction") ? allBids.OrderBy(c => Convert.ToDouble(c.Amount)) : allBids.OrderByDescending(c => Convert.ToDouble(c.Amount))).FirstOrDefault();

            if(allBids==null || allBids.Count==0)
            {
                ClientScripts.Alert("No bids found for the selected sub-event.");
                return;
            }

            var userdata = clsRegister.GetList.Find(x => x.UserID == clbid.UserId && x.Delete != 1);
            var Auctiontype = cls.SubEventType == "Reverse Auction" || cls.SubEventType == "Dutch Auction" ? "Reverse" : "Forward";
            var rank = cls.SubEventType == "Reverse Auction" || cls.SubEventType == "Dutch Auction" ? "L1" : "H1";
            List<clsEventTaxesAndEmd> taxes = clsEventTaxesAndEmd.GetList.FindAll(c => c.EventId == evt.ID);
            var FinalAmount = Convert.ToDouble(clbid.Amount) * Convert.ToDouble(cls.Quantity); 
            var GSTAmount = 0.00;
            var CGSTAmount = 0.00;
            var HoldEMD = 0.00;
            var Sdeposit = FinalAmount * 0.10;
            if (taxes != null)
            {
                var taxdata = taxes.Find(c => c.SubEventId == cls.ID);
                if (taxdata != null)
                {
                    
                    CGSTAmount = (FinalAmount * taxdata.CGST) / 100;
                    GSTAmount = (FinalAmount * taxdata.GST) / 100;
                    HoldEMD = Convert.ToDouble(taxdata.EmdAmount);

                }
            }
            var BalanceAmount = FinalAmount + CGSTAmount + GSTAmount-HoldEMD;
            
            string body = System.IO.File.ReadAllText(Server.MapPath("~/Sale_Intimation_Letter.html"));
            body = body.Replace("{{CompanyName}}", userdata.OrgName);
            body = body.Replace("{{city}}", userdata.City);
            body = body.Replace("{{state}}", userdata.State);
            body = body.Replace("{{BidRank}}", rank);
            body = body.Replace("{{AuctionType}}", Auctiontype);
            body = body.Replace("{{BuyerName}}", userdata.FirstName + " " + userdata.LastName);
            body = body.Replace("{{EventNo}}", cls.EventNo);
            body = body.Replace("{{AuctionDate}}", cls.StartDate.ToString());
            body = body.Replace("{{Mobile}}", userdata.CellNumber);
            body = body.Replace("{{startprice}}", cls.StartValue.ToString());
            body = body.Replace("{{Unit}}", cls.Unit);
            body = body.Replace("{{Quantity}}", cls.Quantity);
            body = body.Replace("{{finalPrice}}", clbid.Amount);
            body = body.Replace("{{Item}}", cls.SubEventName);
            body = body.Replace("{{Email}}", userdata.EmailId);
            body = body.Replace("{{TotalAmount}}", FinalAmount.ToString());
            body = body.Replace("{{GSTAmount}}", GSTAmount.ToString());
            body = body.Replace("{{SCTamount}}", CGSTAmount.ToString());
            body = body.Replace("{{EMDdeposit}}", HoldEMD.ToString());
            body = body.Replace("{{Sdeposit}}", Sdeposit.ToString());
            body = body.Replace("{{BalanceAmount}}", BalanceAmount.ToString());
            body = body.Replace("{{PaymentDate}}", DateTime.Today.AddDays(4).ToString("dd MMM yyyy"));
            body = body.Replace("{{Date}}", cls.StartDate.Value.ToString("yyyy-MM-dd"));
            txtmessage.Text = body;
            email.Value = userdata.EmailId;
        }
        else
        {
            ClientScripts.Alert("Please Select SubEvent First");
            return;
        }
    }
    
    
private string GeneratePdfFromHtml(string htmlBody, string fileName)
    {
        string folderPath = Server.MapPath("~/TempPDF");

        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);

        string filePath = Path.Combine(folderPath, fileName);
        string htmlWithImages = MakeImagesAbsolute(htmlBody);

        string xhtml = ConvertToXhtml(htmlWithImages);
      
       
        string logoPath = Server.MapPath("~/resources/images/logo.png");
        string bhelPath = Server.MapPath("~/img/bhel.png");
        string css = @"
    body {
        font-family: Arial, Helvetica, sans-serif;
        font-size: 8pt;
        color: #111111;
        line-height: 1.2;
    }

    p {
        font-size: 8pt;
        margin-top: 3pt;
        margin-bottom: 4pt;
    }

    h1 {
        font-size: 14pt;
        text-align: center;
        margin-bottom: 12pt;
border:1px solid #000;
    }

    h2 {
        font-size: 10pt;
        margin-top: 8pt;
        margin-bottom: 5pt;
    }

    table {
        width: 100%;
        border-collapse: collapse;
        margin-top: 5pt;
        margin-bottom: 5pt;
    }

    th, td {
        border: 1px solid #444444;
        padding: 2pt;
        vertical-align: middle;
        font-size: 6pt;
    }

    /* H1 Report title row */
    .h1-report .report-title {
        background-color: #E2EFDA;
        color: #000000;
        font-size: 12pt;
        font-weight: bold;
        text-align: left;
    }

    /* H1 Report column header row */
    .h1-report thead tr.header th {
        background-color: #1F4E78;
        color: #FFFFFF;
        font-weight: bold;
        text-align: center;
        vertical-align: middle;
    }

    .h1-report tbody td {
        background-color: #FFFFFF;
        color: #000000;
        font-size: 7pt;
    }

    .center {
        text-align: center;
    }

    .item {
        font-weight: bold;
    }

    .company, .email {
        text-align: center;
        font-size: 7pt;
    } .letter-header {
        display: flex;
        align-items: center;
        justify-content: space-between;
        width: 100%;
        min-height: 110px;
        padding: 10px 15px;
        box-sizing: border-box;
    }

    .logo-left,
    .logo-right {
        width: 20%;
        display: flex;
        align-items: center;
    }

    .logo-left {
        justify-content: flex-start;
    }

    .logo-right {
        justify-content: flex-end;
    }

        .logo-left img,
        .logo-right img {
            max-width: 150px;
            max-height: 85px;
            object-fit: contain;
        }

    .letter-title {
        width: 60%;
        text-align: center;
    }

        .letter-title h1 {
            font-size: 30px;
            font-weight: bold;
            margin: 0;
            color: #173b70;
            white-space: nowrap;
        }

    .header-line {
        border: 0;
        border-top: 3px solid #2365a5;
        margin: 5px 0 20px;
    }

    .page {
        margin: 0;
        padding: 0;
    }
";

        using (FileStream fs = new FileStream(
            filePath, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            Document document = new Document(
                PageSize.A4, 35f, 35f, 35f, 35f);

            PdfWriter writer = PdfWriter.GetInstance(document, fs);

            // Same method mein har PDF page par border
            writer.PageEvent = new PdfBorderPageEvent();

            document.Open();
            

           
            // Border draw karne ke liye inline page event use karne ke bajaye
            // neeche diya gaya PdfPageEventHelper class approach use karein.

            using (MemoryStream htmlStream = new MemoryStream(
                Encoding.UTF8.GetBytes(xhtml)))
            using (MemoryStream cssStream = new MemoryStream(
                Encoding.UTF8.GetBytes(css)))
            {
                XMLWorkerHelper.GetInstance().ParseXHtml(
                    writer,
                    document,
                    htmlStream,
                    cssStream,
                    Encoding.UTF8,
                    new XMLWorkerFontProvider());
            }

            document.Close();
        }

        return filePath;
    }


    private string ConvertToXhtml(string html)
    {
        if (string.IsNullOrWhiteSpace(html))
            return string.Empty;

        HtmlAgilityPack.HtmlDocument doc =
            new HtmlAgilityPack.HtmlDocument();

        doc.OptionFixNestedTags = true;
        doc.OptionAutoCloseOnEnd = true;
        doc.OptionWriteEmptyNodes = true;

        doc.LoadHtml(html);

        // Fix nested P tags
        FixNestedP(doc.DocumentNode);

        // Normalize void elements
        string[] voidTags =
        {
        "br", "hr", "img", "input",
        "meta", "link", "area", "base",
        "col", "embed", "param",
        "source", "track", "wbr"
    };

        foreach (string tag in voidTags)
        {
            var nodes = doc.DocumentNode
                .SelectNodes("//" + tag);

            if (nodes == null)
                continue;

            foreach (HtmlNode node in nodes)
            {
                // Preserve attributes and avoid duplicate slash
                node.Name = tag;

                if (node.ChildNodes.Count == 0)
                {
                    node.InnerHtml = string.Empty;
                }
            }
        }

        return doc.DocumentNode.InnerHtml;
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
    private string GetEmailBody(
    string bidderName,
    string auctionDate,
    string lotDescription)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append("<html>");
        sb.Append("<body style='font-family:Arial, sans-serif; font-size:13px; color:#111;'>");

        sb.Append("<p>Dear Sir/Ms. " + bidderName + "</p>");

        sb.Append("<p>Greetings of the Day!</p>");

        sb.Append("<p>");
        sb.Append("With reference to the Forward Auction conducted on behalf of ");
        sb.Append("<b>Bharat Heavy Electricals Limited (BHEL)</b> on ");
        sb.Append("<b>" + auctionDate + "</b>, ");
        sb.Append("we are pleased to inform you that you have been declared as the ");
        sb.Append("<b>H1 (Highest) Bidder</b> for the concerned lot ");
        sb.Append("(" + lotDescription + ").");
        sb.Append("</p>");

        sb.Append("<p>");
        sb.Append("Please find attached herewith the <b>Sale Intimation Letter</b> ");
        sb.Append("containing the details of the successful bid, Security Deposit payable ");
        sb.Append("to BHEL, and Global e-Auction Service Fee payable as per the applicable ");
        sb.Append("Auction Terms & Conditions.");
        sb.Append("</p>");

        sb.Append("<p>");
        sb.Append("You are requested to kindly go through the attached Sale Intimation Letter ");
        sb.Append("and complete the payment obligations without any further delay.");
        sb.Append("</p>");

        sb.Append("<p>");
        sb.Append("You are also requested to share the payment/transaction details with us ");
        sb.Append("immediately after making the payments for our records and further necessary processing.");
        sb.Append("</p>");

        sb.Append("<p>");
        sb.Append("We request you to treat the above payment requirements as important and avoid ");
        sb.Append("any delay in further processing of the auction and issuance of the necessary ");
        sb.Append("Sale/Work Order by BHEL, as applicable.");
        sb.Append("</p>");

        sb.Append("<p>");
        sb.Append("Please note that in case, you fail to make payment towards Security Deposit/ ");
        sb.Append("Material Value for any or all lots, your deposit is liable to be forfeited and/ ");
        sb.Append("or any action as deemed fit may be initiated against you.");
        sb.Append("</p>");

        // Space before signature
        sb.Append("<br/><br/>");

        sb.Append("<p>");
        sb.Append("Thanks & Kind regard<br/><br/>");

        sb.Append("<b>Ravi Kant</b><br/>");
        sb.Append("Mob:- 9582263207<br/>");
        sb.Append("E-mail: <a href='mailto:operation@global-eauction.com'>");
        sb.Append("operation@global-eauction.com</a>");
        sb.Append("</p>");

        // Logo
        sb.Append("<p>");
        sb.Append("<img src='cid:GeAPLogo' style='width:180px;' />");
        sb.Append("</p>");

        sb.Append("<p style='font-size:11px;'>");
        sb.Append("<b>S-10, 3rd Floor, Star City Mall, Mayur Palace</b><br/>");
        sb.Append("Mayur Vihar-I (Extn.), New Delhi-110091, India<br/>");
        sb.Append("Telephone: +91-11-47078988<br/>");

        sb.Append("Web: <a href='https://www.globalauction.com'>");
        sb.Append("www.globalauction.com</a> : For All Type of E-Auctions<br/>");

        sb.Append("<a href='https://www.global-eauction.com'>");
        sb.Append("www.global-eauction.com</a> : For All Type of E-Auctions<br/>");

        sb.Append("<a href='https://www.globalauctions.in'>");
        sb.Append("www.globalauctions.in</a> : For Logistics and Bank E-Auctions<br/>");

        sb.Append("</p>");

        sb.Append("<p style='text-align:center; color:green; font-style:italic;'>");
        sb.Append("\"Global e-Auction – A team of professionals as pioneers of e-auctions since 2000\"");
        sb.Append("</p>");

        sb.Append("</body>");
        sb.Append("</html>");

        return sb.ToString();
    }

    private string MakeImagesAbsolute(string html)
    {
        HtmlAgilityPack.HtmlDocument doc =
            new HtmlAgilityPack.HtmlDocument();

        doc.LoadHtml(html);

        var images = doc.DocumentNode.SelectNodes("//img[@src]");

        if (images != null)
        {
            foreach (HtmlNode img in images)
            {
                string src = img.GetAttributeValue("src", "");

                if (string.IsNullOrWhiteSpace(src))
                    continue;

                // Already absolute URL or base64
                if (src.StartsWith("http://",
                        StringComparison.OrdinalIgnoreCase) ||
                    src.StartsWith("https://",
                        StringComparison.OrdinalIgnoreCase) ||
                    src.StartsWith("data:",
                        StringComparison.OrdinalIgnoreCase) ||
                    src.StartsWith("file:",
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                // Convert relative path into physical path
                string relativePath = src
                    .Replace("/", "\\");

                string physicalPath;

                if (relativePath.StartsWith("~/"))
                {
                    physicalPath = Server.MapPath(relativePath);
                }
                else
                {
                    physicalPath = Server.MapPath(
                        "~/" + relativePath.TrimStart('\\'));
                }

                if (!System.IO.File.Exists(physicalPath))
                {
                    throw new Exception(
                        "PDF Image Not Found: " + physicalPath);
                }

                // Convert physical path into file URI
                string absoluteUri =
                    new Uri(physicalPath).AbsoluteUri;

                img.SetAttributeValue("src", absoluteUri);
            }
        }

        return doc.DocumentNode.InnerHtml;
    }

    public class PdfBorderPageEvent : iTextSharp.text.pdf.PdfPageEventHelper
    {
        public override void OnEndPage(
            iTextSharp.text.pdf.PdfWriter writer,
            iTextSharp.text.Document document)
        {
            iTextSharp.text.pdf.PdfContentByte canvas =
                writer.DirectContent;

            float margin = 20f;

            canvas.SaveState();
            canvas.SetColorStroke(iTextSharp.text.BaseColor.BLACK);
            canvas.SetLineWidth(1f);

            canvas.Rectangle(
                margin,
                margin,
                document.PageSize.Width - (margin * 2),
                document.PageSize.Height - (margin * 2));

            canvas.Stroke();
            canvas.RestoreState();
        }
    }
   
}