using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;


public partial class TenderDetails : System.Web.UI.Page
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
        if (type.ToLower() == "subadmin"
            || type.ToLower() == "administrator"
            || type.ToLower() == "client"
            || type.ToLower() == "invigilator")
        {
            Response.Redirect(AppDetails.getIndexPage(type), false);
        }


    }
    protected void Page_Load(object sender, EventArgs e)
    {
        //Response.AppendHeader("Refresh", "60");
        try
        {
            if (!Page.IsPostBack)
            {
                if (string.IsNullOrEmpty(HttpContext.Current.Request.QueryString["ID"]))
                {
                    Response.Redirect(AppDetails.getIndexPage(Session["AA_Type"].ToString()), false);
                }
                List<clsLogin> logs = clsLogin.GetList;
                long Uid = Convert.ToInt64(AppDetails.GetActiveUser());
                clsLogin log = logs.Find(c => c.UserId == Uid);
                if (log != null)
                    Response.Cookies["AA_Name"].Value = clsCrypto.Encrypt(log.UserName);
                string id = "";
                id = Request.QueryString["id"];
                id = clsCrypto.Decrypt(id);
                clsEvent evnt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(id));
                List<clsTncAccept> emds = clsTncAccept.GetList;
                clsTncAccept emd = emds.Find(c => c.UserID == Uid && c.EventID.Value == evnt.ID);
                if (emd == null)
                {
                    ClientScripts.Call("alert('You have not accepted Terms and Condition. Please Accept Terms and Condition First'); window.location.href='AcceptTNC.aspx?id=" + clsCrypto.Encrypt(evnt.ID.ToString()) + "';");
                    return;
                }
                lbluser.Text = AppDetails.GetUserName();
                string type = Session["AA_Type"] != null ? Session["AA_Type"].ToString().ToLower() : "";
                if (string.IsNullOrEmpty(type))
                {
                    var rg = clsLogin.GetList.FirstOrDefault(x => x.UserId.ToString() == AppDetails.GetActiveUser());
                    type = rg.UserType;
                }
                if (type.ToLower() != "customer")
                {
                    ClientScripts.Call("alert('You are not authorized for this Event. Please contact to Site Administrator.'); close();");
                    return;
                }

                Fill_Grid();


                Timer1.Interval = GetInterval(evnt.Start, evnt.End);
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
    public int GetInterval(DateTime start, DateTime end)
    {
        TimeSpan ts = start.Subtract(end);
        int intvl = (ts.TotalMinutes % 5 == 0) ? 5 : (ts.TotalMinutes % 3 == 0) ? 3 : 2;
        return (intvl * 60000);
    }
    public void Fill_Grid()
    {
        string id = ""; 
        long Uid = Convert.ToInt64(AppDetails.GetActiveUser());
        id = Request.QueryString["id"];
        if (id == null)
        {
            ClientScripts.Call("alert('Invalid Event Encountered. Please Try Again'); close();");
            return;
        }
        id = clsCrypto.Decrypt(id);
        clsEvent evnt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(id));
        if (evnt == null)
        {
            ClientScripts.Call("alert('Invalid Event Encountered. Please Try Again'); close();");
            return;
        }
        if (clsEventPermission.GetList.Find(c => c.EventID == evnt.ID && c.UserID == Uid) == null)
        {
            ClientScripts.Call("alert('This Event has been expired. Please contact to Global E-Auction.'); close();");
            return;
        }
        lblEvent.Text = evnt.EventName;
        lblonbehalf.Text = evnt.Onbehalf;
        if (evnt.Start > SystemDetails.IndiaNow)
        {
            ClientScripts.Call("alert('Event  not started yet. Please wait.'); close();");
            return;
        }
if (evnt.End < SystemDetails.IndiaNow)
        {
            ClientScripts.Call("alert('Event has been expired.');window.location='index-cust.aspx'; close();");
            return;
        }

        fill_list();
    }
    public void fill_list()
    {
        string id = "";
        id = Request.QueryString["id"];
        id = clsCrypto.Decrypt(id);
        string Uid = AppDetails.GetActiveUser();
        clsEvent evnt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(id));
        List<clsSubEvent> subs = clsSubEvent.GetList.FindAll(c => c.EventID == evnt.ID);
        subs = subs.FindAll(c => c.End >= DateTime.Now);
        List<clsEventPermission> perms = clsEventPermission.GetList.FindAll(c => c.EventID == evnt.ID && c.UserID == Convert.ToInt64(Uid));
        List<decimal> seIDs = perms.Select(c => c.SubEventID.Value).ToList();
        subs = subs.FindAll(c => seIDs.Contains(c.ID));
        subs.ForEach(c => { c.ActiveUser = GetAmt(Uid, Convert.ToInt64(c.ID)); c.UserSystem = (Convert.ToInt32((c.End - DateTime.Now).TotalHours) + ":" + Math.Abs((c.End - DateTime.Now).Minutes)); });
        List<clsQuotation> quotes = clsQuotation.GetList.FindAll(c => c.EventID == evnt.ID);
        List<decimal> qIDs = quotes.FindAll(c => c.UserId == Convert.ToInt64(Uid)).Select(c => c.SubEventID.Value).ToList();
        subs = subs.FindAll(c => !qIDs.Contains(c.ID));   
        gvData.DataSource = subs;
        gvData.DataBind();
        lblNoEvent.Visible = subs.Count == 0;
    }
    public string GetAmt(string Userid, long SubEvent)
    {
        clsQuotation qt = clsQuotation.GetList.Find(c => c.SubEventID == SubEvent && c.UserId == Convert.ToInt64(Userid));
        if (qt == null)
            return "0";
        else
            return qt.Amount.ToString();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            clsQuotation qt = new clsQuotation();
            GridViewRow gvr = (sender as Button).Parent.Parent as GridViewRow;
            clsSubEvent sub = clsSubEvent.GetList.Find(c => c.ID == Convert.ToInt64(gvr.Cells[12].Text));
            long UserId = Convert.ToInt64(AppDetails.GetActiveUser());
            clsEventPermission evp = clsEventPermission.GetList.Find(c => c.SubEventID == sub.ID && c.UserID == UserId);
            if (evp == null)
            {
                ClientScripts.Alert("Permission has been withdrawn. Please Contact Global E-Auction for any Query");
                return;
            }
            if (sub.End < DateTime.UtcNow.AddHours(5).AddMinutes(30))
            {
                ClientScripts.Alert("This Sub-Lot has been expired. Please Contact Global E-Auction for any Query");
                return;
            }
            if (sub != null)
            {
                qt.ActiveUser = AppDetails.GetActiveUser();
                TextBox txt = gvr.Cells[8].FindControl("txtBid") as TextBox;
                double amt = 0;
                double.TryParse(txt.Text, out amt);
                if (amt < 1)
                {
                    ClientScripts.Call("alert('Invalid Amount. Please Try Again');");
                    return;
                }
                qt.Amount = Convert.ToDouble(txt.Text);
                qt.CreationDate = SystemDetails.IndiaNow;
                qt.EventID = sub.EventID;
                qt.Failed = 0;
                qt.ModificationDate = SystemDetails.IndiaNow;
                qt.QuoteDate = SystemDetails.IndiaNow.Date;
                qt.QuoteStatus = "Q";
                qt.QuoteTime = new TimeSpan(SystemDetails.IndiaNow.TimeOfDay.Hours, SystemDetails.IndiaNow.TimeOfDay.Minutes, SystemDetails.IndiaNow.TimeOfDay.Seconds);
                qt.SubEventID = sub.ID;
                qt.UserId = UserId;
                qt.UserSystem = SystemDetails.GetUser_IP();
                clsQuotation qot = clsQuotation.GetList.Find(c => c.SubEventID == qt.SubEventID && c.UserId == qt.UserId);
                if (qot == null)
                    qt.insert_Data();
                else
                {
                    qt.ID = qot.ID;
                    qt.update_Data();
                }
                ClientScripts.Alert("Quotation Entered Successfully");
                fill_list();
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while submitting data. Please try again later.");
        }

    }
    protected void Timer1_Tick(object sender, EventArgs e)
    {
        try
        {
            Fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding data. Please try again later.");
        }
    }
}