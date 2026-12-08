using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NLog;

public partial class AcceptTNC : System.Web.UI.Page
{
    public static bool sts = false;
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();
    protected void Page_Init(object sender, EventArgs e)
    {
        ViewStateUserKey = Session.SessionID;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["CSRFToken"]==null)
            {
                Session["CSRFToken"] = Guid.NewGuid().ToString();
            }
            if (!IsPostBack)
            {
                ViewState["CSRFToken"] = Session["CSRFToken"].ToString();
                long user = Convert.ToInt64(AppDetails.GetActiveUser());
                string id = Request.QueryString["ID"];
                if (id != null)
                    id = clsCrypto.Decrypt(id);

                List<clsEvent> Auctions = clsEvent.GetList;//.FindAll(c => c.EventType != "Tenders");

                if (AppDetails.GetActiveUser() != "")
                {
                    Auctions = GetUserEvents(Auctions);
                    //AuctionComing = GetUserEvents(AuctionComing);
                }
                Auctions = Auctions.FindAll(c => c.End > DateTime.Now);
                ddlEvent.DataSource = Auctions;
                ddlEvent.DataTextField = "EventName";
                ddlEvent.DataValueField = "ID";
                ddlEvent.DataBind();
                ddlEvent.Items.Insert(0, new ListItem("Select", "0"));

                if (id != null)
                {
                    ddlEvent.SelectedIndex = ddlEvent.Items.IndexOf(ddlEvent.Items.FindByValue(id));
                    ddlEvent.Enabled = false;
                    sts = true;
                    btnnShow_Click(sender, e);
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while initializing the page. Please try again later.");
        }
    }
    protected List<clsEvent> GetUserEvents(List<clsEvent> Events)
    {
        List<clsEvent> even = new List<clsEvent>();
        long userid = Convert.ToInt64(AppDetails.GetActiveUser());
        var permitIds = clsEventPermission.GetEventIdsForUser(userid);
        Events = Events.FindAll(c => permitIds.Contains(c.ID));
        return Events;
    }

    protected void btnsubmit_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.HttpMethod.ToUpper() != "POST")
            {
                logger.Warn("Blocked non-POST upload attempt via: " + Request.HttpMethod);
                Response.StatusCode = 405; // Method Not Allowed
                Response.End();
                return;
            }
            if (!sts)
            {
                ClientScripts.Alert("Please see the event details");
                return;
            }
            if (!chkAccept.Checked)
            {
                ClientScripts.Alert("Please Accept Terms and Condition to continue");
                return;
            }
            //StringAndInt valid = DscImplementation.VerifyDSC(HiddenField2.Value);
            //if (valid.MyInt > 2)
            //{
            //    clsCertificate cc = clsCertificate.GetList.Where(x => x.UserId == Convert.ToInt32(AppDetails.GetActiveUser())).FirstOrDefault();
            //    if (cc != null && valid.MyString == cc.Alias && valid.certificate == cc.CertificatePath)
            //    {
                    clsTncAccept acc = new clsTncAccept();
                    acc.Accept = true;
                    acc.EventID = Convert.ToInt64(ddlEvent.SelectedItem.Value);
                    acc.UserID = Convert.ToInt64(AppDetails.GetActiveUser());
                   // acc.DSC_Name = valid.MyString;
                   // acc.DSC_Snumber = valid.serialNumber;
                    acc.insert_Data();
                    ddlEvent.SelectedIndex = 0;
                    ddlEvent.Enabled = true;
                    chkAccept.Checked = false;
                    tnc.InnerHtml = "";
                    logger.Info("Term & condition accepted by :" + AppDetails.GetUserName()+" and id is "+AppDetails.GetActiveUser());
                    string id = Request.QueryString["ID"];
                    if (id != null)
                    {
                        clsEvent evt = clsEvent.GetList.Find(c => c.ID == acc.EventID.Value);
                        if (evt != null)
                        {

                            if (evt.EventType == "Tenders")
                            {
                                Response.Write("<script LANGUAGE='JavaScript' >alert('Thank you for accepting terms and conditions.');window.location='TenderDetails.aspx?id=" + clsCrypto.Encrypt(acc.EventID.Value.ToString()) + "';</script>");
                            }
                            else if (evt.EventType == "Dutch Auction")
                            {
                                Response.Write("<script LANGUAGE='JavaScript' >alert('Thank you for accepting terms and conditions.');window.location='dutchGrid_details.aspx?key=" + clsCrypto.Encrypt("AcCuRaTeAuCtIoNeErS") + "&value=" + clsCrypto.Encrypt("^c(uR@79AuC+1oN9Er$") + "&id=" + id + "';</script>");

                            }
                            else if (evt.EventType == "Japanese Auction")
                            {
                                Response.Write("<script LANGUAGE='JavaScript' >alert('Thank you for accepting terms and conditions.');window.location='JapaneseGrid_details.aspx?key=" + clsCrypto.Encrypt("AcCuRaTeAuCtIoNeErS") + "&value=" + clsCrypto.Encrypt("^c(uR@79AuC+1oN9Er$") + "&id=" + id + "';</script>");

                            }
                            else if (evt.EventType == "Multicurrency Auction")
                            {
                                Response.Write("<script LANGUAGE='JavaScript' >alert('Thank you for accepting terms and conditions.');window.location='multicurrency_details.aspx?key=" + clsCrypto.Encrypt("AcCuRaTeAuCtIoNeErS") + "&value=" + clsCrypto.Encrypt("^c(uR@79AuC+1oN9Er$") + "&id=" + id + "';</script>");

                            }
                            else
                            {
                                Response.Write("<script LANGUAGE='JavaScript' >alert('Thank you for accepting terms and conditions.');window.location='grid_details.aspx?key=" + clsCrypto.Encrypt("AcCuRaTeAuCtIoNeErS") + "&value=" + clsCrypto.Encrypt("^c(uR@79AuC+1oN9Er$") + "&id=" + id + "';</script>");

                            }


                        }
                    }
                    else
                        ClientScripts.Alert("Thank you for accepting terms and conditions.");
        //}
        //        else
        //{
        //    ClientScripts.Alert("DSC not matched");
        //    return;
        //}
    //}
    //        else
    //        {
    //            string message = (valid.MyInt > 1) ? "DSC Invalid" : (valid.MyInt > 0 ? "Please try Again" : "No certificate Found");
    //ClientScripts.Alert(message);
    //            return;

    //        }
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("Unable to save");
        }
    }

    protected void btnnShow_Click(object sender, EventArgs e)
    {
        try
        {
            sts = true;
            long userid = Convert.ToInt64(AppDetails.GetActiveUser());
            btnsubmit.Enabled = true;
            chkAccept.Checked = false;
            chkAccept.Enabled = true;
            clsTncAccept acc = new clsTncAccept();
            acc.UserID = userid;
            acc.EventID = Convert.ToInt64(ddlEvent.SelectedItem.Value);
            if (acc.Exists() && acc.Accept.Value)
            {
                ClientScripts.Alert("You have already accepted Term and condition for this event.");
                btnsubmit.Enabled = false;
                chkAccept.Checked = true;
                chkAccept.Enabled = false;
            }
            clsEvent evt = clsEvent.GetList.Find(c => c.ID == Convert.ToInt64(ddlEvent.SelectedItem.Value));
            if (evt == null)
            {
                ClientScripts.Alert("Event is not available. Please try again");
                tnc.InnerHtml = "";
                return;
            }
            string st = evt.TnC;
            clsUserDoc letterhead = clsUserDoc.GetList.Find(c => c.DocType == DocumentUpload.Letter_Head && c.UserID == userid);
            clsUserDoc stamp = clsUserDoc.GetList.Find(c => c.DocType == DocumentUpload.Stamp && c.UserID == userid);
            clsUserDoc sign = clsUserDoc.GetList.Find(c => c.DocType == DocumentUpload.Sign && c.UserID == userid);

            string lh = "", stm = "", sgn = "";
            if (letterhead != null)
                lh = letterhead.DocFile;
            if (stamp != null)
                stm = stamp.DocFile;
            if (sign != null) sgn = sign.DocFile;
            string str = "<p><img src='" + lh + "' style='width:775px;'></p>";
            str += st;
            //str += "<br /><br /><p style='text-align: right;'><img src='" + stm + "' style='width:150px;' /></p>";
            clsRegister r = clsRegister.GetList.Find(c => c.UserID == userid);
            str += "<p><b>Name of the Company: </b>" + r.OrgName + "</br>" +
                    "<b>Contact Person(s): </b>" + r.Name + "</br>" +
                    "<b>Designation: </b> " + r.Designation + "</br>" +
                    "<b>Address: </b> " + r.Address + "</br>" +
                    "<b>GST No.: </b> " + r.GSTNo + "   <b>PAN NO.: </b>" + r.PANNo + "</br>" +
                    "<b>Mobile No.: </b>" + r.CellNumber + "</br>" +
                    "<b>E-Mail: </b> " + r.EmailId + "<br/><br/><br/><b>SIGNATURE AND STAMP</b></p>";
            str += "<br />" +
                (sgn == "" ? "" : "<br /><p style='text-align: left;'><img src='" + sgn + "' style='width:150px;' /></p>")
                + "<br /><p style='text-align: left;'><img src='" + stm + "' style='width:150px;' /></p>";
            tnc.InnerHtml = str;


        }
        catch (Exception ex)
        {
            logger.Error(ex);
            ClientScripts.Alert("Unable to open. Please try again");
        }
    }
}