using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class SetTaxesandemd : System.Web.UI.Page
{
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
                fill_Events();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
   

    private void fill_Events()
    {
        List<clsEvent> Events = clsEvent.GetList;
        ddlEvent.DataSource = Events.OrderByDescending(c => c.ID).ToList();
        ddlEvent.DataTextField = "EventName";
        ddlEvent.DataValueField = "ID";
        ddlEvent.DataBind();
        ddlEvent.Items.Insert(0, new ListItem("Select", "0"));
       
    }
    public void BindSubevent()
    {
        try
        {
            List<clsSubEvent> subevents = clsSubEvent.GetList.FindAll(x => x.EventID == Convert.ToInt64(ddlEvent.SelectedValue));

            ddlsubevent.DataSource = subevents.OrderByDescending(c => c.ID);
            ddlsubevent.DataTextField = "SubEventName";
            ddlsubevent.DataValueField = "ID";
            ddlsubevent.DataBind();
            ddlsubevent.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading events. Please try again later.");
        }
    }
    protected void ddlEvent_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BindSubevent();
            fill_Grid(Convert.ToInt32(ddlEvent.SelectedItem.Value));
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("An error occurred while processing your request. Please try again later.");
        }
    }
    protected void ddlsubevent_SelectedIndexChanged(object sender, EventArgs e)
    {
        //clsEventTaxesAndEmd emd = clsEventTaxesAndEmd.GetList.Find(x => x.EventId == Convert.ToInt64(ddlEvent.SelectedValue) && x.SubEventId == Convert.ToInt64(ddlsubevent.SelectedValue) && x.Status);
        //if (emd != null)
        //{
        //    txtDepositedAmt.Value = emd.EmdAmount.ToString();
        //    txtDepositedAmt.Disabled = true;
        //}
        //else
        //{
        //    ClientScripts.Alert("EMD Amount is not set by Admin pls contact to admin.");
        //    return;
        //}
    }
    protected void gvDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName != "Page")
            {
                lblid.Text = gvDetails.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text;

                clsEventTaxesAndEmd seven = clsEventTaxesAndEmd.GetList.Find(c => c.Id == Convert.ToInt64(lblid.Text));

                if (e.CommandName == "Select")
                {
                    ddlEvent.SelectedIndex = ddlEvent.Items.IndexOf(ddlEvent.Items.FindByValue(seven.EventId.ToString()));
                    BindSubevent();
                    ddlsubevent.SelectedIndex = ddlsubevent.Items.IndexOf(ddlsubevent.Items.FindByValue(seven.SubEventId.ToString()));
                    txtcgst.Value = seven.CGST.ToString();
                    txtgst.Value = seven.GST.ToString();
                    txtemdamt.Value = seven.EmdAmount.ToString();

                    btnSubmit.Text = "Modify";
                }
                
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
      private void fill_Grid(int eventID)
    {
        List<clsEventTaxesAndEmd> sevens = clsEventTaxesAndEmd.GetList.FindAll(c => c.EventId == eventID);
        gvDetails.DataSource = sevens;
        gvDetails.DataBind();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            clsEventTaxesAndEmd tmd = clsEventTaxesAndEmd.GetList.Find(x => x.EventId == Convert.ToInt32(ddlEvent.SelectedValue) && x.SubEventId == Convert.ToInt32(ddlsubevent.SelectedValue));
            if(tmd!=null)
            {
                tmd.GST = Convert.ToInt32(txtgst.Value);
                tmd.CGST = Convert.ToInt32(txtcgst.Value);
                tmd.EmdAmount = Convert.ToDecimal(txtemdamt.Value);

                tmd.update_Data();

            }
            else
            {
                var dst = new clsEventTaxesAndEmd {
                    EventId= Convert.ToInt32(ddlEvent.SelectedValue),
                    SubEventId= Convert.ToInt32(ddlsubevent.SelectedValue),
                    GST = Convert.ToInt32(txtgst.Value),
                    CGST = Convert.ToInt32(txtcgst.Value),
                    EmdAmount = Convert.ToDecimal(txtemdamt.Value),
                    Status=true
                };
                dst.insert_Data();
            }



                ClientScripts.Alert("Data Saved Successfully");

            txtemdamt.Value = string.Empty;
            txtcgst.Value = string.Empty;
            txtgst.Value = string.Empty;
            btnSubmit.Text = "Submit";
            fill_Grid(Convert.ToInt32(ddlEvent.SelectedItem.Value));

        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while saving the data. Please try again later.");
        }
    }
    protected void gvDetails_PageIndexChanged(object sender, EventArgs e)
    {
        try
        {
            fill_Grid(Convert.ToInt32(ddlEvent.SelectedItem.Value));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void gvDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvDetails.PageIndex = e.NewPageIndex;
            fill_Grid(Convert.ToInt32(ddlEvent.SelectedItem.Value));
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            
            ddlEvent.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
}