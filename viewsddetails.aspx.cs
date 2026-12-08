using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class viewsddetails : System.Web.UI.Page
{
    public static string id;
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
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
            if (type.ToLower() == "invigilator")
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
                fill_Grid();

            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
   
    protected void gvDetails_PageIndexChanged(object sender, EventArgs e)
    {
        try
        {
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding the grid. Please try again later.");
        }
    }

    private void fill_Grid(List<clsSDDetail> clsDetail=null)
    {
        List<clsRegister> res = clsRegister.GetList;
        List<clsEvent> evt = clsEvent.GetList;
        if (clsDetail == null)
        {
            clsDetail = clsSDDetail.GetList;
        }
        var data = clsDetail.Select(x => new
        {
            ID = x.ID,
            EventNo = evt.Where(y => y.ID == x.EventID).Select(y => y.EventNo).FirstOrDefault(),
            EventName = x.EventName,
            subeventname = x.SubEventName,
            amount = x.AmountDeposit,
            name = x.AccountHolderName,
            date = x.TransactionDate,
            image = x.Screenshot,
            transactionid = x.TransactionID,
            bankname = x.BankName,
            type = x.DepositMethod,
            username = res.FirstOrDefault(y => y.UserID == x.UserID).OrganisationName,
            status = x.status == 0 ? "Pending" : x.status == 1 ? "Approved" : "Rejected"

        }).Take(100).ToList();

        gvDetails.DataSource = data;
        gvDetails.DataBind();
    }
    protected void gvDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvDetails.PageIndex = e.NewPageIndex;
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding the grid. Please try again later.");
        }
    }


    protected void btnfind_Click(object sender, EventArgs e)
    {
        var sddetail = clsSDDetail.GetList;
        if (Convert.ToInt32(ddlevent.SelectedItem.Value) != 0)
        {
            sddetail = sddetail.Where(x => x.EventID == Convert.ToInt32(ddlevent.SelectedItem.Value)).ToList();
        }
        if (Convert.ToInt32(ddsubecent.SelectedItem.Value) != 0)
        {
            sddetail = sddetail.Where(x => x.SubEventID == Convert.ToInt32(ddsubecent.SelectedItem.Value)).ToList();
        }
        fill_Grid(sddetail);
    }

    protected void ddlevent_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubevent();
    }
    public void Bindevent()
    {
        try
        {
            List<clsEvent> events = clsEvent.GetList;
            
            events.Remove(events.Find(a => a.ID == 0));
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
}