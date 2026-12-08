using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class reauction : System.Web.UI.Page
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
   

    //ShowData method for Displaying Data in Gridview
    public void Bindevent()
    {
        try
        {
            List<clsEvent> events = clsEvent.GetList;
          
            ddlevent.DataSource = events.FindAll(c => c.EndDate<DateTime.Now).OrderByDescending(c => c.ID);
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
    protected void ShowData()
    {
        var data=clsSubEvent.GetList.FindAll(x => x.EventID == Convert.ToInt64(ddlevent.SelectedItem.Value));
        GridView1.DataSource = data;
        GridView1.DataBind();

    }

  

    protected void ddlevent_SelectedIndexChanged(object sender, EventArgs e)
    {

        ShowData();
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            if(ddlevent.SelectedItem.Value!="0")
            {
                var data = clsSubEvent.GetList.FindAll(x => x.EventID == Convert.ToInt64(ddlevent.SelectedItem.Value));
                var data1 = clsEvent.GetList.Find(x => x.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
                data1.EndDate = Convert.ToDateTime(txtDatestart.Value);
                data1.EndTime = Convert.ToDateTime(txtTimeStart.Value).TimeOfDay;
                data1.Is_Active = false;
                data1.update_Data();
                foreach(var a in data)
                {
                    a.EndDate = Convert.ToDateTime(txtDatestart.Value);
                    a.EndTime = Convert.ToDateTime(txtTimeStart.Value).TimeOfDay;
                    a.update_Data();
                }
                ClientScripts.Alert("Re auction created successfully. now approve this event");

            }
            else
            {
                ClientScripts.Alert("Please select event first. ");
            }
            
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while saving the currency price. Please try again.");
        }

    }
}