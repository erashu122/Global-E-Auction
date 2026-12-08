using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Web.SessionState;
using System.Reflection;
using System.Collections;
using NLog;

public partial class eventstatus : System.Web.UI.Page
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
            fill_Data();
        }
        catch(Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
    protected List<clsSubEvent> GetUserEvents(List<clsEvent> Events)
    {
        List<clsSubEvent> even = new List<clsSubEvent>();
        long userid = Convert.ToInt64(AppDetails.GetActiveUser());
        var permitIDs = clsEventPermission.GetEventIdsForUser(userid);
       List<decimal> events = Events.FindAll(c => permitIDs.Contains(c.ID)).Select(a => a.ID).ToList();
       
            even = clsSubEvent.GetList.Where(x => events.Contains(Convert.ToDecimal(x.EventID))).ToList();
            
       
        return even;
    }
    protected void fill_Data()
    {
        List<clsSubEvent> SubEvents;
        List<clsEvent> Events = clsEvent.GetList;
        List<clsEvent> Auctions = Events.FindAll(c => c.EventType != "Tenders");
        string user = AppDetails.GetActiveUser();
        clsRegister reg = clsRegister.GetList.Find(c => c.UserID == Convert.ToInt64(user));
        string type = "";
        if (reg != null)
            type = reg.Type;
        if (type.ToLower() == "buyer")
            Auctions = Auctions.FindAll(c => c.EventType == "Forward Auction" || c.EventType == "Dutch Auction" || c.EventType == "Timed Auction" || c.EventType == "Japanese Auction" || c.EventType == "Multicurrency Auction");
        else if (type.ToLower() == "seller")
            Auctions = Auctions.FindAll(c => c.EventType == "Reverse Auction");

        List<clsEvent> AuctionLive = Auctions.FindAll(c => c.Start <= SystemDetails.IndiaNow && c.End >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();
       
        if (user != "")
        {
            SubEvents = GetUserEvents(AuctionLive);
            gvAddUser.DataSource = SubEvents;
            //AuctionComing = GetUserEvents(AuctionComing);
        }
        
        gvAddUser.DataBind();

        
    }
    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            // Check if the row is a data row
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var dd = e.Row.Cells[0].Text;
                var cell = e.Row.Cells[7];
                var arraybid = clsBid.GetList.FindAll(c => c.SubEventID == Convert.ToInt64(dd)).OrderByDescending(x => x.ID).Select(x => x.Amount).FirstOrDefault();
                if (arraybid != null)
                {

                    cell.Text = arraybid.ToString();
                }
                else
                {

                    cell.Text = "0.00";
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }

    protected void gvAddUser_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "View")
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = gvAddUser.Rows[rowNum];
                decimal subeventid = Convert.ToDecimal(row.Cells[0].Text);
                itemno.InnerText = row.Cells[3].Text;
                List<clsEventPermission> usereventlist = clsEventPermission.GetList.Where(x => x.SubEventID == subeventid).ToList();
                List<long> userlist = usereventlist.Select(x => Convert.ToInt64(x.UserID)).ToList();
                List<clsRegister> name = clsRegister.GetList.Where(x => userlist.Contains(Convert.ToInt64(x.UserID))).Select(x => new clsRegister { OrganisationName = x.OrganisationName, UserID = x.UserID }).ToList();
                List<long> acc = clsTncAccept.GetList.Where(c => c.EventID == usereventlist[0].EventID && userlist.Contains(Convert.ToInt64(c.UserID))).Select(x => Convert.ToInt64(x.UserID)).ToList();
                List<string> accname = clsRegister.GetList.Where(x => acc.Contains(Convert.ToInt64(x.UserID))).Select(x => x.OrganisationName).ToList();
                List<clsUserLog> logs = clsUserLog.GetList.Where(x => userlist.Contains(Convert.ToInt64(x.UserID))).GroupBy(x => x.UserID).Select(x => x.OrderByDescending(y => y.ID).First()).ToList();

                var html = "";
                foreach (var i in name)
                {
                    if (accname.Contains(i.OrganisationName))

                    {
                        long? usd = i.UserID;
                        if (logs.Any(x => x.UserID == usd && x.LogStatus == "Login"))
                        {
                            html += "<tr><td>" + i.OrganisationName + "</td><td><i class='fa fa-circle' style='font-size:20px; color: green'></i> Online</td></tr>";
                        }
                        else
                        {
                            html += "<tr><td>" + i.OrganisationName + "</td><td><i class='fa fa-circle' style='font-size:20px; color: yellow'></i> Last Seen</td></tr>";
                        }

                    }
                    else
                    {
                        html += "<tr><td>" + i.OrganisationName + "</td><td><i class='fa fa-circle' style='font-size:20px; color: red'></i> Offline</td></tr>";
                    }


                }

                //tbody.Controls.Add(html);
                tbody.InnerHtml = html;
                Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "showmodal()", true);
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
}