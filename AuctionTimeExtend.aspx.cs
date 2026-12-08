using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using System.IO;
using System.Text;
using NLog;

public partial class AuctionTimeExtend : System.Web.UI.Page
{
    //static clsBid[] arraybid;
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    string subeventName = "";
    int k = 0;
    List<clsEvent> events;
    protected void Page_PreInit(object sender, EventArgs e)
    {
        try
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
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while initializing the page. Please try again later.");
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["CSRFToken"] == null)
            {
                Session["CSRFToken"] = Guid.NewGuid().ToString();
            }
            if (!IsPostBack)
            {
                ViewState["CSRFToken"] = Session["CSRFToken"].ToString();
                Bindevent();
                
                //Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));            
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }

    public void Bindevent()
    {
        try
        {
            List<clsEvent> events = clsEvent.GetList;
            events = events.FindAll(c => c.End >= DateTime.Now);
            events.RemoveAll(a => a.ID == 0);
            ddlevent.DataSource = events/*.FindAll(c => c.EventType != "Tenders")*/.OrderByDescending(c => c.ID);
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
            ClientScripts.Alert("An error occurred while loading sub events. Please try again later.");
        }
    }

    protected void btnfind_Click(object sender, EventArgs e)
    {
        try
        {
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding the page. Please try again later.");
        }
    }
    protected void chkReserve_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < gvdocument.Rows.Count; i++)
                ((CheckBox)gvdocument.Rows[i].Cells[0].FindControl("chkSelect")).Checked = chkAll.Checked;
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding the page. Please try again later.");
        }
    }
    public void Bindgrid(long EventID)
    {
        if (ddlevent.SelectedIndex < 1)
        {
            ClientScripts.Alert("Please Select Event First");
            return;
        }
        List<clsSubEvent> subEvents = clsSubEvent.GetList;
        subEvents = subEvents.FindAll(c => c.EventID == Convert.ToInt64(ddlevent.SelectedItem.Value));
        if (ddsubecent.SelectedIndex > 0)
        { subEvents = subEvents.FindAll(c => c.ID == Convert.ToInt64(ddsubecent.SelectedItem.Value)); }
        gvdocument.DataSource = subEvents;
        gvdocument.DataBind();

    }
    protected void ddlevent_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            var events = clsEvent.GeteventsbyId(Convert.ToInt64(ddlevent.SelectedItem.Value));
            //if (events[0].End.CompareTo(DateTime.Now) < 0)
            //{
            //    ddlevent.SelectedIndex = 0;
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not modify start or end date & time in  Expired event');", true);

            //}
            //else if (events[0].Start.CompareTo(DateTime.Now) < 0)
            //{
            //    ddlevent.SelectedIndex = 0;
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not modify start or end date & time in Live event');", true);


            //}


            gvdocument.DataBind();
            BindSubevent();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding the page. Please try again later.");
        }
    }
    protected void btnexcel_Click(object sender, EventArgs e)
    {
        try
        {
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            gvdocument.AllowPaging = false;
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));
            gvdocument.RenderControl(hw);
            string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            string header = ClientScripts.getHeaderExcel().Replace("_imagepath", Server.MapPath("resources/images/logo.png"));
            StringBuilder sb = new StringBuilder();
            sb.Append(header);
            sb.Append(gridHTML);
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Bidlog_" + ddlevent.SelectedItem.Text + "_" + ddsubecent.SelectedItem.Text + ".xls"));
            Response.ContentType = "application/ms-excel";
            Response.Write(sb);
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while exporting the excel file. Please try again later.");
        }
    }
    
    protected void btnpdf_Click(object sender, EventArgs e)
    {
        try
        {
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            gvdocument.AllowPaging = false;
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));
            gvdocument.RenderControl(hw);
            string gridHTML = sw.ToString().Replace("\"", "'").Replace(System.Environment.NewLine, "");
            string header = ClientScripts.getHeader().Replace("_imagepath", Server.MapPath("resources/images/logo.png")) + "<br /><h3 style='text-align:center;'>Rank Analysis Details</h3>";
            StringBuilder sb = new StringBuilder();
            sb.Append(header + "<br/>");
            sb.Append("<style>table {width:750px;} th,td{padding:3px;}</style>");
            clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
            sb.Append("<p><b>Organisation</b> : " + evt.Onbehalf + "</p>");
            sb.Append("<p><b>Event Name</b> : " + ddlevent.SelectedItem.Text + "                <b>Event Type : </b> " + evt.EventType + "</p>");
            sb.Append("<p><b>Bid Started At</b> : " + evt.Start.ToString("dd-MMM-yyyy hh:mm:ss") + "       <b>Bid Ended At</b> : " + evt.End.ToString("dd-MMM-yyyy hh:mm:ss") + "</p><br/>");
            sb.Append(gridHTML);
            sb.Append(ClientScripts.getFooter());
            Response.ClearContent();
            Response.ContentType = "application.pdf";
            Response.AddHeader("content-disposition", "attachment;filename=RankAnalysis_" + ddlevent.SelectedItem.Text + "_" + ddsubecent.SelectedItem.Text + ".pdf");
            //Response.Cache.SetCacheability(HttpCacheability.NoCache);

            StringReader sr = new StringReader(sb.ToString());
            iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 10f, 10f, 20f, 0f);
            //if (chkLandscape.Checked) pdfDoc.SetPageSize(iTextSharp.text.PageSize.A4.Rotate());
            pdfDoc.SetPageSize(iTextSharp.text.PageSize.A4.Rotate());
            iTextSharp.text.pdf.PdfWriter writer = iTextSharp.text.pdf.PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
            pdfDoc.Open();
            //htmlparser.Parse(sr);
            iTextSharp.tool.xml.XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);
            pdfDoc.Close();
            Response.Write(pdfDoc);
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while exporting the pdf file. Please try again later.");
        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        /*Verifies that the control is rendered */
    }
    protected void gvdocument_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvdocument.PageIndex = e.NewPageIndex;
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }


    protected void gvdocument_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowIndex == -1)
                return;

            if (e.Row.Cells[1].Text == subeventName)
                k++;
            else
            {
                k = 1;
                subeventName = e.Row.Cells[1].Text;
            }
            if (events == null)
                events = clsEvent.GetList;
            e.Row.Cells[0].Text = (e.Row.RowIndex + 1).ToString();
            e.Row.Cells[4].Text = k.ToString();
            clsRegister reg = clsRegister.GetList.Find(a => a.UserID == Convert.ToInt64(e.Row.Cells[6].Text));
            if (reg == null)
                e.Row.Cells[3].Text = "No Bid";
            else
                e.Row.Cells[3].Text = reg.OrgName;
            e.Row.Cells[5].Text = "Rs." + e.Row.Cells[5].Text;
            string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
            if (string.IsNullOrEmpty(type))
            {
                var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
                type = rg.UserType;
            }
            if (type.ToLower() == "invigilator")
            {
                clsEvent evt = events.Find(c => c.ID == Convert.ToInt64(e.Row.Cells[7].Text));
                if (evt.Encrypted == 1)
                    e.Row.Cells[3].Text = ((e.Row.RowIndex % 2 == 0) ? clsCrypto.Encrypt(GenralFunction.reverseString(e.Row.Cells[3].Text)) : clsCrypto.Encrypt(e.Row.Cells[3].Text)).Substring(0, 6);
                else
                {
                    if (evt.End > DateTime.UtcNow.AddMinutes(330))
                    {
                        e.Row.Cells[3].Text = ((e.Row.RowIndex % 2 == 0) ? clsCrypto.Encrypt(GenralFunction.reverseString(e.Row.Cells[3].Text)) : clsCrypto.Encrypt(e.Row.Cells[3].Text)).Substring(0, 6);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        try
        {
            if (gvdocument.Rows.Count < 1)
            {
                ClientScripts.Alert("Please Add Sub lots in the list. Please click on find after selecting desired auction and sublot.");
                return;
            }


            clsEvent evt = clsEvent.GeteventsbyId(Convert.ToInt64(ddlevent.SelectedItem.Value));
            List<clsSubEvent> sEvents = clsSubEvent.GetsubeventById(Convert.ToInt64(ddlevent.SelectedItem.Value));
            foreach (GridViewRow gvr in gvdocument.Rows)
            {
                CheckBox chk = gvr.Cells[1].FindControl("chkSelect") as CheckBox;
                if (!chk.Checked)
                    continue;
                long id = Convert.ToInt64(gvr.Cells[0].Text);
                clsSubEvent sub = sEvents.Find(c => c.ID == id);
                int mins = 0;
                int.TryParse(txtTime.Text, out mins);
                if (mins == 0)
                {
                    ClientScripts.Alert("Please mention time to extend");
                    return;
                }
                if (rdoEnd.Checked)
                {
                    DateTime dtEnd = sub.End.AddMinutes(mins);
                    sub.EndDate = dtEnd.Date;
                    sub.EndTime = dtEnd.TimeOfDay;
                    sub.update_Data();

                    if (evt != null)
                    {
                        if (evt.End < sub.End)
                        {
                            evt.EndDate = sub.EndDate;
                            evt.EndTime = sub.EndTime;
                            evt.update_Data();
                        }
                    }
                }
                else
                {
                    DateTime dtStart = sub.Start.AddMinutes(mins);
                    sub.StartDate = dtStart.Date;
                    sub.StartTime = dtStart.TimeOfDay;
                    sub.update_Data();

                    if (evt != null)
                    {
                        if (evt.End < sub.End)
                        {
                            evt.EndDate = sub.EndDate;
                            evt.EndTime = sub.EndTime;
                            evt.update_Data();
                        }
                    }
                }
                if (rdoEnd.Checked)
                {
                    AuctionHub.NotifySubItemTimeChanged(
                        Convert.ToInt64(evt.ID),
                        Convert.ToInt64(sub.ID),
                        sub.EndDate.Value.ToString("dd-MMM-yyyy"),
                        sub.EndTime.Value.ToString(@"hh\:mm\:ss"),
                        sub.End.ToString("yyyy-MM-ddTHH:mm:ss")
                    );
                }
            }
            ClientScripts.Alert("Time Extended Successfully");
            Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));



        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while adding data. Please try again later.");
        }
    }
}
