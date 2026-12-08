using NLog;
using System;
using System.Activities.Statements;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class EMDtransaction : System.Web.UI.Page
{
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
            List<clsEvent> events = clsEvent.GetList.FindAll(c => c.EventType =="Forward Auction"); 
            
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
   
    public void Bindgrid(long EventID)
    {
        if (ddlevent.SelectedIndex < 1)
        {
            ClientScripts.Alert("Please Select Event First");
            return;
        }
        List<clsGatewayPayment> emdpayment = clsGatewayPayment.GetList.FindAll(x=>x.EventId==EventID);
        var subevents = clsSubEvent.GetsubeventById(EventID);
        var data = emdpayment.Select(x => new
        {
            x.Id,
            x.EventName,
            x.OrderId,
            x.GatewayTransactionId,
            x.Amount,
            x.CreatedOn,
            x.PaymentStatus,x.RefundAmount,x.RefundedOn,x.RefundStatus,x.RefundTransactionId,
            SubEventName = string.Join(", ", subevents.Where(y => x.SubEventId.Contains(y.ID.ToString())).Select(y => y.SubEventName))
        });
        gvdocument.DataSource = data;
        gvdocument.DataBind();

    }


    protected void gvdocument_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
           
            
                string status = e.CommandName ;
                string id = e.CommandArgument.ToString();
                var data = clsGatewayPayment.GetList.Find(x => x.Id == Convert.ToInt32(id));
                if (data != null)
                {
                data.PaymentStatus = status;

                    data.update_Data();
                ClientScripts.Alert("Updated Successfully.");
            }
            else
            {
                ClientScripts.Alert("Record not found.");
            }

                Bindgrid(Convert.ToInt64(ddlevent.SelectedItem.Value));
            
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding the grid. Please try again later.");
        }
    }

   
}