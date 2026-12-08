using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class setreserveprice : System.Web.UI.Page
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
        if (type.ToLower() == "invigilator")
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
            var data= events.FindAll(c =>  c.EventType == "Forward Auction").OrderByDescending(c => c.ID).ToList();
            var activeevent= GetUserEvents(data);
            ddlevent.DataSource = activeevent;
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
        var subEventList = clsSubEvent.GetList.FindAll(x => x.EventID == Convert.ToInt32(ddlevent.SelectedItem.Value));
        var reserveList = clsReservePrice.GetList;
        var data = (from s in subEventList
                    join r in reserveList
                    on s.ID equals r.n_SubEventID
                    into deptGroup
                    from d in deptGroup.DefaultIfEmpty()
                    select new
                    {
                        SubEventID = s.ID,
                        subeventname = s.SubEventName,
                        startvalue = s.StartValue,
                        reserve_price = d == null ? 0 : d.reserve_price,
                        ReservedBy = (d == null|| (d.Reserved_by == Convert.ToInt64(AppDetails.GetActiveUser()))) ? true : false,
                        start=s.Start,
                        end = s.End,
                        STA=d == null ? 0 : d.sta_price,
                        increment= s.Increment,
                        password= d == null ? null : d.v_password
                    }).ToList();
        GridView1.DataSource = data;
        GridView1.DataBind();

    }

    protected void GridView1_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
    {
        try
        {
            logger.Info("hello");
            //NewEditIndex property used to determine the index of the row being edited.
            GridView1.EditIndex = e.NewEditIndex;
            ShowData();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
     protected void btnConfirmPassword_Click(object sender, EventArgs e)
    {
        

        int rowIndex = Convert.ToInt32(hdnRowIndex.Value);

        GridViewRow row = GridView1.Rows[rowIndex];
        Label id = row.FindControl("lbl_ID") as Label;
        Label name = row.FindControl("lbl_Name") as Label;
        TextBox amount =
            (TextBox)row.FindControl("txt_amount");

        TextBox start =
            (TextBox)row.FindControl("txt_start");

        TextBox increment =
            (TextBox)row.FindControl("txt_inc");

        TextBox sta =
            (TextBox)row.FindControl("txt_STA");


        


        if (!string.IsNullOrEmpty(amount.Text) && Convert.ToDouble(amount.Text) > 0 && !string.IsNullOrEmpty(sta.Text) && Convert.ToDouble(sta.Text) > 0 && !string.IsNullOrEmpty(increment.Text) && Convert.ToDouble(increment.Text) > 0 && !string.IsNullOrEmpty(start.Text) && Convert.ToDouble(start.Text) > 0)
        { if(Convert.ToDouble(amount.Text) < Convert.ToDouble(start.Text))
            {
                ScriptManager.RegisterStartupScript(
        this,
        GetType(),
        "password",
        "alert('Reserve Price is not smaller than start price');",
        true);

                return;
            }
            if (Convert.ToDouble(sta.Text) < 0)
            {
                ScriptManager.RegisterStartupScript(
        this,
        GetType(),
        "password",
        "alert('STA Price is not smaller than 0');",
        true);

                return;
            }
            var data = clsReservePrice.GetList.Find(x => x.n_SubEventID == Convert.ToInt32(id.Text));
            var subevent = clsSubEvent.GetList.Find(x => x.ID == Convert.ToInt32(id.Text));
            if (data != null && data.v_password != hdnPassword.Value)
            {
                ScriptManager.RegisterStartupScript(
        this,
        GetType(),
        "password",
        "alert('Invalid password');",
        true);

                return;
            }

            if (subevent != null)
            {
                subevent.StartValue = Convert.ToDouble(start.Text.Trim());
                subevent.Increment = Convert.ToDouble(increment.Text.Trim());

                subevent.update_Data();

            }

            if (data != null)
            {
                data.reserve_price = Convert.ToDouble(amount.Text.Trim());
                data.sta_price = Convert.ToDouble(sta.Text.Trim());
                data.is_reserveprice = true;
                data.v_password = hdnPassword.Value;
                data.update_Data();
                ClientScripts.Alert("Data updated Successfully");
            }
            else
            {
                var data1 = new clsReservePrice();
                data1.reserve_price = Convert.ToDouble(amount.Text.Trim());
                data1.is_reserveprice = true;
                data1.n_SubEventID = Convert.ToInt32(id.Text);
                data1.sta_price = Convert.ToDouble(sta.Text.Trim());
                data1.v_password = hdnPassword.Value;
                data1.insert_Data();
                ClientScripts.Alert("Data Saved Successfully");
                var evnt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt32(ddlevent.SelectedItem.Value));

                var Messagedata = "Dear Team,<br><br> This is to inform you that the reserve price has been successfully set for the respective auction/item(" + evnt.AuctionName + ") and item name(" + name.Text + ").<br><br> Regards,<br>Global E-Auction";
                clsMail.SendMail("operation@global-eauction.com", "Auction Reserve Price Info" + evnt.AuctionName, Messagedata, "care@global-eauction.com");
            }

            GridView1.EditIndex = -1;
            hdnPassword.Value = "";
            hdnRowIndex.Value = "";
            ShowData();
        }
        else
        {
            ClientScripts.Alert("Input All details.");
        }
    


    
        

        
    }
    protected void GridView1_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
    {
        try
        {
            GridView1.EditIndex = -1;
            ShowData();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }





    protected void ddlevent_SelectedIndexChanged(object sender, EventArgs e)
    {
        
            try
            {
                
                ShowData();
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message + ex.InnerException);
                ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
            }
        
    }





    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Button btnEdit = (Button)e.Row.FindControl("btn_Edit");

            DateTime endDate = Convert.ToDateTime(
                DataBinder.Eval(e.Row.DataItem, "End")
            );

            if (endDate < DateTime.Now)
            {
                btnEdit.Visible = false;
            }
        }
    }
}