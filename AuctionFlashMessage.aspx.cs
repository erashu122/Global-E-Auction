using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;


public partial class AuctionFlashMessage : System.Web.UI.Page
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
                fill_Grid(ddlEvents.SelectedItem.Value);
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void ddlUser_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            fill_Grid(ddlEvents.SelectedItem.Value);
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }

    private void fill_Events()
    {
        List<clsEvent> Events = clsEvent.GetList.FindAll(x=>x.End.CompareTo(DateTime.Now) > 0);
        ddlEvents.DataSource = Events.OrderByDescending(c => c.ID).ToList();
        ddlEvents.DataTextField = "EventName";
        ddlEvents.DataValueField = "ID";
        ddlEvents.DataBind();
        ddlEvents.Items.Insert(0, new ListItem("Select", "0"));
    }
    protected void gvDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName != "Page")
            {
                lblid.Text = gvDetails.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text;

                clsAuctionFlashMsg seven = clsAuctionFlashMsg.GetList.Find(c => c.ID == Convert.ToInt64(lblid.Text));

                if (e.CommandName == "Select")
                {
                    ddlEvents.SelectedIndex = ddlEvents.Items.IndexOf(ddlEvents.Items.FindByValue(seven.EventID));
                    txtMessage.Text = seven.Message;
                    btnSubmit.Text = "Modify";
                }
                else
                {
                    seven.delete_Data();
                    ClientScripts.Alert("Data Deleted Successfully");
                    fill_Grid(ddlEvents.SelectedItem.Value);
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void gvDetails_RowEditing(object sender, GridViewEditEventArgs e)
    {

    }
    protected void gvDetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

    }
    private void fill_Grid(string eventID)
    {
        List<clsAuctionFlashMsg> sevens = clsAuctionFlashMsg.GetList.FindAll(c => c.EventID == eventID);
        gvDetails.DataSource = sevens;
        gvDetails.DataBind();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            SanitizeInput.SanitizeText_TextBox(txtMessage);
            Page.Validate();
            if (!Page.IsValid) { return; }
            if (txtMessage.Text=="")
            {
                ClientScripts.Alert("Not supported this type messages. please change input message");
                return;
            }
            if (txtMessage.Text.Length > 500)
            {
                ClientScripts.Alert("Message size max 500 Character");
                return;
            }
            
            clsAuctionFlashMsg sig = new clsAuctionFlashMsg();
            sig.EventID = ddlEvents.SelectedItem.Value;
            sig.Message = txtMessage.Text;

            if (btnSubmit.Text == "Submit")
                sig.insert_Data();
            else
                sig.ID = Convert.ToInt64(lblid.Text);
            sig.update_Data();

            ClientScripts.AlertandReload("Data Saved Successfully");
            txtMessage.Text = "";
            ddlEvents.SelectedIndex = 0;
            btnSubmit.Text = "Submit";
            fill_Grid("0");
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
            fill_Grid(ddlEvents.SelectedItem.Value);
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
            fill_Grid(ddlEvents.SelectedItem.Value);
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
            txtMessage.Text = "";
            ddlEvents.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
}