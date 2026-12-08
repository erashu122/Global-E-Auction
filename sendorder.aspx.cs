using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class sendorder : System.Web.UI.Page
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
            ddlevent.DataSource = events.FindAll(c => c.EventType != "Tenders").OrderByDescending(c => c.ID);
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
            if (ddlevent.SelectedItem.Value != "0")
            {
                if (txtmessage.Text != "")
                {

                    var permissionlist = clsEventPermission.GetList.FindAll(x => x.EventID == Convert.ToInt64(ddlevent.SelectedItem.Value));
                    List<clsRegister> regs = clsRegister.GetList.FindAll(x => permissionlist.Any(y => y.UserID == x.UserID)).ToList();
                    if (regs.Any())
                    {
                        foreach (var data in regs)
                        {
                            string body = "Dear " + data.FirstName + " " + data.LastName + ", <br>";
                            clsMail.SendbusinessMail(data.EmailId, "Order Notification", body + txtmessage.Text, "care@global-eauction.com");

                        }
                        ClientScripts.Alert("Email Send Successfully");
                        txtmessage.Text = string.Empty;
                    }
                    else
                    {
                        ClientScripts.Alert("No Email Found");
                    }

                }
                else
                {
                    ClientScripts.Alert("please input Message");
                }
            }
            else
            {

                ClientScripts.Alert("please select Event");
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An unexpected error occurred while sending emails. Please try again later.");
        }

    }

    protected void ddlevent_SelectedIndexChanged(object sender, EventArgs e)
    {
        var userids = clsEventPermission.GetList.FindAll(x => x.EventID == Convert.ToInt64(ddlevent.SelectedItem.Value)).Select(x => x.UserID).ToList();
        if (userids.Any())
        {
            var regs = clsRegister.GetList.FindAll(x => userids.Contains(x.UserID) && x.Delete != 1).ToList();
            DropDownList1.DataSource = regs;
            DropDownList1.DataTextField = "EmailId";
            DropDownList1.DataValueField = "UserID";
            DropDownList1.DataBind();
            DropDownList1.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        }
        else
        {
            DropDownList1.Items.Clear();
            DropDownList1.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        }

    }
}