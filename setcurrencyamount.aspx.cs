using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class setcurrencyamount : System.Web.UI.Page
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
    protected void ShowData()
    {
       var currencydd= from post in Currency_amount.GetList
                        join meta in CurrencyPrice_auctionWise.GetList on post.id equals meta.currencyid where meta.auctionid== Convert.ToInt64(ddlevent.SelectedItem.Value)
                                       select new { Post = post, Meta = meta };
        List<currencyinfo> d = new List<currencyinfo>();
        foreach (var item in currencydd)
        {
            currencyinfo dd = new currencyinfo
            {
                amount=item.Meta.amount,
                id=item.Meta.id,
                currency_name=item.Post.currency_name
            };
            d.Add(dd);
        }
        GridView1.DataSource = d;
        GridView1.DataBind();
       
    }

    protected void GridView1_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
    {
        try
        {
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
    protected void GridView1_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
    {
        try
        {
            Label id = GridView1.Rows[e.RowIndex].FindControl("lbl_ID") as Label;
            TextBox amount = GridView1.Rows[e.RowIndex].FindControl("txt_amount") as TextBox;
            if (!string.IsNullOrEmpty(amount.Text))
            {
                CurrencyPrice_auctionWise sig = new CurrencyPrice_auctionWise();
                sig.amount = Convert.ToDecimal(amount.Text.Trim());
                sig.id = Convert.ToInt32(id.Text);

                if (sig.Exists())
                {
                    sig.update_Data();
                }
                ClientScripts.Alert("Data Saved Successfully");
                GridView1.EditIndex = -1;
                ShowData();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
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
        clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlevent.SelectedItem.Value));
         if (evt != null && evt.End.CompareTo(DateTime.Now) < 0)
        {
            ddlevent.SelectedIndex = 0;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not set amount in  Expired event');", true);

        }
        else if (evt != null && evt.Start.CompareTo(DateTime.Now) < 0)
        {
            ddlevent.SelectedIndex = 0;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", "alert('You can not set amount in Live event');", true);


        }
        else
        {
            try
            {
                List<CurrencyPrice_auctionWise> data = CurrencyPrice_auctionWise.GetList.FindAll(x => x.auctionid == Convert.ToInt64(ddlevent.SelectedItem.Value));
                List<Currency_amount> _currencydata = Currency_amount.GetList.Where(x => !data.Any(y => y.currencyid == x.id)).ToList();
                clsSubEvent sub = new clsSubEvent();
                ddlcurrency.DataSource = _currencydata;
                ddlcurrency.DataTextField = "Currency_name";
                ddlcurrency.DataValueField = "ID";
                ddlcurrency.DataBind();
                ddlcurrency.Items.Insert(0, (new System.Web.UI.WebControls.ListItem("All Currency", "0")));
                ShowData();
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message + ex.InnerException);
                ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
            }
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlcurrency.SelectedItem.Value != "0")
            {
                CurrencyPrice_auctionWise data = CurrencyPrice_auctionWise.GetList.FindAll(x => x.auctionid == Convert.ToInt64(ddlevent.SelectedItem.Value) && x.currencyid == int.Parse(ddlcurrency.SelectedItem.Value)).FirstOrDefault();
                if (data == null)
                {
                    CurrencyPrice_auctionWise adddata = new CurrencyPrice_auctionWise
                    {
                        amount = Convert.ToDecimal(txtamount.Text.Trim()),
                        auctionid = int.Parse(ddlevent.SelectedItem.Value),
                        currencyid = int.Parse(ddlcurrency.SelectedItem.Value)

                    };
                    adddata.insert_Data();
                    ShowData();
                }
            }
            else
            {
                ClientScripts.Alert("please select currencys");
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while saving the currency price. Please try again.");
        }

    }
}