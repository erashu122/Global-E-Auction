using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class _Default : System.Web.UI.Page
{
    public string key1 = "", key2 = "";
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            
            if (!IsPostBack)
			{
                // Clear session and cookies
                logger.Info("default page postback");
    //            Session.Clear();
				//Session.Abandon();
				//Response.Cookies.Clear();
				//ClearCookies();
				ViewState["CSRFToken"] = Guid.NewGuid().ToString();
                Response.Cookies["Captcha"].Value = ClientScripts.SetCaptchaText();
                fill_Data();

            }
            key1 = "607490BE-18CA-43D7-B11A-57E2621B";
            key2 = "2D59831C-78AC-42";
		}
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading page. Please try again later.");
        }
    }
	private void ClearCookies()
	{
		HttpCookieCollection cookies = HttpContext.Current.Request.Cookies;
		if (cookies != null && cookies.Count > 0)
		{
			foreach (var key in cookies.AllKeys)
			{
				Response.Cookies[key].Expires = SystemDetails.IndiaNow;
				Response.Cookies[key].Value = null;
			}
		}
	}
	protected void gvRemUser_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowIndex < 0)
                return;
            e.Row.Cells[1].Text = (e.Row.RowIndex + 1).ToString();
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }

        //if (((GridView)sender).ID.IndexOf("Tender") > 0)
        //    e.Row.Cells[4].Text = sub.Count().ToString();
        //else
        //    e.Row.Cells[5].Text = sub.Count.ToString();

    }
    protected void gvLiveTender_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Request")
            {
                GridView gv = sender as GridView;
                clsTenderRequest tr = new clsTenderRequest();
                tr.Userid = Convert.ToInt64(AppDetails.GetActiveUser());
                tr.EventId = Convert.ToInt64(gv.Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text);
                tr.ActiveUser = AppDetails.GetActiveUser();
                tr.UserSystem = SystemDetails.GetUser_IP();
                tr.insert_Data();
                ClientScripts.Alert("Request send sucussfully");
                fill_Data();
            }
            if (e.CommandName == "View")
            {
                //Response.Redirect("viewevt.aspx?EventID=" + clsCrypto.Encrypt((sender as GridView).Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text), false);
                Response.Redirect("viewevt.aspx?EventID=" + clsCrypto.Encrypt(e.CommandArgument.ToString()), false);

            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void fill_Data()
    {

        List<clsEvent> MyEvents = clsEvent.GetActiveList();
        List<clsEvent> Auctions = MyEvents.FindAll(c => c.EventType != "Tenders");
        List<clsEvent> Tenders = MyEvents.FindAll(c => c.EventType == "Tenders");
        List<clsEvent> AuctionLive = Auctions.FindAll(c => c.Start <= SystemDetails.IndiaNow && c.End >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();
        gvAddUser.DataSource = AuctionLive;
        gvAddUser.DataBind();
        lblliveauction.Visible = (AuctionLive.Count == 0);
        // 1366/14251/00824 05/03/2014 10:32:52
        List<clsEvent> evt = MyEvents.FindAll(c => c.End > DateTime.Now).OrderBy(c => c.Start).ToList();
        gvEvents.DataSource = evt;
        gvEvents.DataBind();
        List<clsEvent> evt1 = MyEvents.FindAll(c => c.End < DateTime.Now).OrderBy(c => c.Start).ToList();
        GridView2.DataSource = evt1;
        GridView2.DataBind();

        List<clsEvent> AuctionComing = Auctions.FindAll(c => c.Start >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();
        //if (AuctionLive.Count() > 5) AuctionComing.RemoveRange(5, AuctionComing.Count() - 5);
        gvRemUser.DataSource = AuctionComing;
        gvRemUser.DataBind();

        var sealedTenders = Tenders.FindAll(c => c.TimeExtension == 3 && c.End >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();
        GridView1.DataSource = sealedTenders;
        GridView1.DataBind();
        lblSealed.Visible = sealedTenders.Count == 0;
        lblupcAuction.Visible = (AuctionComing.Count == 0);
        List<clsEvent> TenderLive = Tenders.FindAll(c => c.Start <= SystemDetails.IndiaNow && c.End >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();
        //if (TenderLive.Count() > 5) TenderLive.RemoveRange(5, TenderLive.Count() - 5);
        //TenderLive = GetUsertender(TenderLive);
        gvLiveTender.DataSource = TenderLive;
        gvLiveTender.DataBind();
        lbllivetenders.Visible = (TenderLive.Count == 0);
        List<clsEvent> TenderComing = Tenders.FindAll(c => c.Start >= SystemDetails.IndiaNow).OrderBy(c => c.Start).ToList();
        //if (TenderComing.Count() > 5) TenderComing.RemoveRange(5, TenderComing.Count() - 5);
        //TenderComing = GetUsertender(TenderComing);
        gvUpCTender.DataSource = TenderComing;
        gvUpCTender.DataBind();
        lblupctenders.Visible = (TenderComing.Count == 0);
        List<clsAdvertisement> ads = clsAdvertisement.GetList.FindAll(c => c.StartDate.Value.Date <= DateTime.Now.Date && c.EndDate.Value.Date >= DateTime.Now.Date);
        clsAdvertisement ad = new clsAdvertisement();
        ad.AdDescription = "We are going to show you ads here";
        ad.AdImage = "tnc.png";
        ad.AdLink = "http://google.com";
        ad.Title = "Your Ad Title is Here.";
        //ads.Add(ad); ads.Add(ad); ads.Add(ad); ads.Add(ad); ads.Add(ad);
        rptAds.DataSource = ads.OrderBy(c => c.AdPosition).ToList();
        rptAds.DataBind();
        lblAdCount.Text = ads.Count.ToString();
        List<clsListing> lisiting = clsListing.GetList;
        lisiting = lisiting.FindAll(c => c.StartDate.Value.Date <= SystemDetails.IndiaNow.Date && c.Approved).OrderBy(c => c.StartDate).ToList();
        //if (TenderComing.Count() > 5) TenderComing.RemoveRange(5, TenderComing.Count() - 5);
        //TenderComing = GetUsertender(TenderComing);
        gvSaleListing.DataSource = lisiting;
        gvSaleListing.DataBind();
        lbllisting.Visible = (lisiting.Count == 0);

    }


    protected void gvSaleListing_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "View")
            {
                Response.Redirect("lstDetails.aspx?ID=" + clsCrypto.Encrypt((sender as GridView).Rows[Convert.ToInt32(e.CommandArgument)].Cells[0].Text), false);
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding grid. Please try again later.");
        }
    }
    protected void btnLogin_Click(object sender, EventArgs e)
    {

        try

        {

            logger.Info("Login Page Start.");

            if (Request.Cookies["Captcha"].Value != txtCaptcha.Value)

            {

                ClientScripts.Alert("Invalid Captcha! Please Try Again");

                btnrefresh_Click(sender, e);

                return;

            }



            StringAndInt valid = DscImplementation.VerifyDSC(HiddenField2.Value);

            logger.Info("validate DSC" + valid.MyInt);

            if (valid.MyInt > 2)

            {



                List<LoginUser> lst;

                if (Application["Login"] == null)

                {

                    lst = new List<LoginUser>();

                }

                else

                    lst = (List<LoginUser>)Application["Login"];

                LoginUser l = new LoginUser();



                clsUserLog log = new clsUserLog();

                clsLogin login = clsLogin.GetList.Find(c => c.UserName == txtUser.Value.Trim());

                string userip = SystemDetails.GetUser_IP();

                clsLoginFail fail = clsLoginFail.GetList.Where(c => c.UserSystem == userip).FirstOrDefault();



                clsCertificate cc = (login != null) ? clsCertificate.GetList.Where(x => x.UserId == login.UserId).FirstOrDefault() : null;

                if (login != null && (login.LoginOnce == null || login.LoginOnce == 0) && (login.UserType == "administrator" ||
            login.UserType == "client" || login.UserType == "invigilator" || login.UserType == "SubAdmin"))

                {

                    if (clsCertificate.GetList.Exists(x => x.CertificatePath == valid.certificate && x.UserId != login.UserId))

                    {

                        ClientScripts.Alert("This certificate is used with other account.");

                        btnrefresh_Click(sender, e);

                        return;

                    }

                    if (cc != null)

                    {

                        cc.delete_Data();

                    }

                    cc = new clsCertificate();

                    cc.ActiveUser = login.ActiveUser;

                    cc.UserSystem = SystemDetails.GetUser_IP();

                    cc.Alias = valid.MyString;

                    cc.CertificatePath = valid.certificate;

                    cc.Expiry = Convert.ToDateTime(valid.expiredate);

                    cc.Type = "Token";

                    cc.UserId = login.UserId;

                    cc.insert_Data();

                }

                if (fail == null)

                {

                    fail = new clsLoginFail();

                    fail.Attempt = 0;

                    if (login != null)

                        fail.UserID = Convert.ToDecimal(login.UserId);

                }

                if (login == null)

                {
                    fail.Attempt++;
                    lblLoginFail.Text = "You have Attempt for " + fail.Attempt.ToString() + " times out 3. After 3 failed logins, Your Accounts will be blocked.";
                     if (fail.Attempt == 1)
                        fail.insert_Data();
                    else
                        fail.update_Data();
                    if (fail.Attempt >= 3)

                        ClientScripts.Call("window.parent.location.href='Blocked.aspx';");

                    btnrefresh_Click(sender, e);

                    ClientScripts.Alert("Invalid User Details");

                    logger.Info("Invalid User Details");

                    return;

                }



                log.LogStatus = "Login Failed Due to Invalid ID : " + txtUser.Value;

                log.UserID = login.UserId;

                log.UserSystem = SystemDetails.GetUser_IP();

                clsRegister reg = clsRegister.GetList.Find(c => c.EmailId == log.UserName);

                logger.Info(log.LogStatus);

                if (reg != null && reg.ExpiryDate.Date < DateTime.Now.Date)

                {
                    ClientScripts.Alert("Your Subscription has expired. Please renew you membership.");

                    btnrefresh_Click(sender, e);

                    return;
                }
            if (txtPwd.Value.Trim().Length < 64)
            {
                txtPwd.Value = clsCrypto.ComputeSHA256(txtPwd.Value.Trim());
            }
            if (login.Password == txtPwd.Value.Trim() || login.DefaultPassword == txtPwd.Value.Trim())

                {

                    logger.Info("158------------" + valid.MyString);

                    if (cc != null && valid.MyString == cc.Alias && valid.certificate == cc.CertificatePath)

                    {



                        if (login.UserType == "PremiumUser")

                        {

                            clsPremiumUser u = clsPremiumUser.GetList.Find(c => c.UserID == login.UserId);

                            if (u == null || u.EndDate.Value.Date < DateTime.Now.Date)

                            {

                                if (u != null)

                                {

                                    u.Expired = true;

                                    u.update_Data();

                                }

                                login.UserType = "Customer";

                                login.update_Data();

                            }

                        }

                        log.LogStatus = "Login";

                        log.DSC_Name = valid.MyString;

                        log.DSC_Snumber = valid.serialNumber;

                        log.Logintoken = Guid.NewGuid();

                        log.insert_Data();

                        l.loginTime = DateTime.Now;

                        l.PersonName = login.PersonName;

                        l.userid = login.UserId.Value.ToString();

                        l.username = login.UserName;

                        l.IPAddress = SystemDetails.GetUser_IP();

                        lst.Add(l);

                        LoginUser.checkActiveUsers(lst);

                        Application["Login"] = lst;



                        Response.Cookies["AA_Name"].Value = clsCrypto.Encrypt(login.UserName);

                        Response.Cookies["AA_User"].Value = clsCrypto.Encrypt(login.UserId.ToString());

                        Response.Cookies["AA_Type"].Value = clsCrypto.Encrypt(login.UserType);

                        if (reg != null)

                        {

                            Response.Cookies["currency"].Value = clsCrypto.Encrypt(reg.currency_type);

                            Response.Cookies["currency"].Expires = SystemDetails.IndiaNow.AddHours(6);

                        }



                        Response.Cookies["AA_Name"].Expires = SystemDetails.IndiaNow.AddHours(6);

                        Response.Cookies["AA_User"].Expires = SystemDetails.IndiaNow.AddHours(6);

                        Response.Cookies["AA_Type"].Expires = SystemDetails.IndiaNow.AddHours(6);



                        login.LoginOnce = 1;

                        fail.delete_Data();

                        login.update_Data();
                        logger.Info("user redirect to default");
                        Response.Redirect("default.aspx",false);
                       // ClientScripts.Call("window.parent.location.href='index.aspx';");
                    }
                    else
                    {
                        ClientScripts.Alert("DSC not matched");
                        Response.Cookies["Captcha"].Value = ClientScripts.SetCaptchaText();
                        return;
                    }
                }
                else
                {
                    fail.UserID = log.UserID.Value;
                    log.LogStatus = "Login Failed Due to Incorrect Password. Id=" + txtUser.Value + "; Password=" + txtPwd.Value;
                    fail.Attempt++;
                    log.insert_Data();
                    lblLoginFail.Text = "You have Attempt for " + fail.Attempt.ToString() + " times out 3. After 3 failed logins, Your Accounts will be blocked.";

                    if (fail.Attempt == 1)
                        fail.insert_Data();
                    else
                        fail.update_Data();

                    if (fail.Attempt >= 3)
                        ClientScripts.Call("window.parent.location.href='Blocked.aspx';");
                    btnrefresh_Click(sender, e);
                    ClientScripts.Alert("Invalid Login Details");
                }
            }
            else
            {
                string message = (valid.MyInt > 1) ? "DSC Invalid" : (valid.MyInt > 0 ? "Please try Again" : "No certificate Found");
                ClientScripts.Alert(message);
                Response.Cookies["Captcha"].Value = ClientScripts.SetCaptchaText();
                return;

            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while login. Please try again later.");
        }

    }
    protected void btnrefresh_Click(object sender, EventArgs e)
    {
        Response.Cookies["Captcha"].Value = ClientScripts.SetCaptchaText();
    }
}
