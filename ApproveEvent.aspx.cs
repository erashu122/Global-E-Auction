using NLog;
using NLog.Fluent;
using Spire.Doc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ApproveEvent : System.Web.UI.Page
{
    private const string SelectedEventKey = "ApprovalEventId";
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
            if (type.ToLower() == "subadmin")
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
                fill_Grid();

            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while loading the page. Please try again later.");
        }
    }
    protected void btnLogin_Click(object sender, EventArgs e)
    {
        try
        {
            long eventId;
            if (!long.TryParse(Convert.ToString(ViewState[SelectedEventKey]), out eventId))
                return;

            DscImplementation.VerifyDSC(HiddenField2.Value);
            clsEvent evnt = clsEvent.GeteventsbyId(eventId);
            if (evnt == null ||
                (string.Equals(AppDetails.GetUserType(), "client", StringComparison.OrdinalIgnoreCase) &&
                 evnt.CreatedBy != Convert.ToInt64(AppDetails.GetActiveUser())))
                return;

            string reason = message.Value;
            evnt.Is_Active = string.IsNullOrEmpty(reason);
            if (!string.IsNullOrEmpty(reason))
                evnt.Approval_Message = reason;

            evnt.Approve_Data();
            ViewState.Remove(SelectedEventKey);
            QueueApprovalNotifications(eventId, evnt.CreatedBy, evnt.AuctionName, evnt.EventName, reason);
            ClientScripts.Alert("Event status updated Successfully.");
            fill_Grid();
        }
        catch (Exception ex)
        {
            logger.Error(ex, "Could not update auction status.");
            ClientScripts.Alert("An error occurred while updating the event. Please try again later.");
        }
    }

    private static void QueueApprovalNotifications(long eventId, long creatorId, string auctionName, string eventName, string reason)
    {
        try
        {
            System.Web.Hosting.HostingEnvironment.QueueBackgroundWorkItem(cancellationToken =>
            {
                const string sender = "care@global-eauction.com";
                try
                {
                    var creator = clsLogin.GetbyId(creatorId);
                    if (creator != null)
                    {
                        string status = string.IsNullOrEmpty(reason)
                            ? " has been approved by the approval team."
                            : " has been rejected by the approval team due to " + reason + ". Please modify your auction and submit again for approval.";
                        string body = "Dear " + creator.UserName + ",<br><br> your auction(" + auctionName + ")" + status + "<br><br> Regards,<br>Global E-Auction Team";
                        clsMail.SendNotification(creator.EmailID, "Auction Status", body, sender);
                    }

                    if (cancellationToken.IsCancellationRequested)
                        return;

                    using (var db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString))
                    {
                        var recipients = db.clsRegisters
                            .Where(reg => reg.Delete == 0 && db.clsEventPermissions.Any(permission =>
                                permission.EventID == eventId && permission.Delete == 0 && permission.UserID == reg.UserID))
                            .Select(reg => new { reg.FirstName, reg.LastName, reg.EmailId })
                            .ToList();
                        if (recipients.Count == 0)
                            return;

                        string detailsUrl = "tech.globaleauction.com/viewevt.aspx?EventID=" + clsCrypto.Encrypt(eventId.ToString());
                        foreach (var recipient in recipients)
                        {
                            if (cancellationToken.IsCancellationRequested)
                                break;

                            string body = "Dear " + recipient.FirstName + " " + recipient.LastName +
                                ", <br> <b>This is to inform you that the event " + eventName + "  (Event ID: " + eventId +
                                ") has been modified. Please find the updated details below:<br> <a href='" + detailsUrl +
                                "'>clicking here Details</a> . <br><br>Regards,<br>Team Global E-Auction";
                            clsMail.SendNotification(recipient.EmailId, "Update: Event Modification (Re-Schedule )Notification", body, sender);
                        }
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex, "Could not prepare notifications for auction {0}.", eventId);
                }
            });
        }
        catch (InvalidOperationException ex)
        {
            logger.Error(ex, "Could not queue notifications for auction {0}.", eventId);
        }
    }

    protected void gvDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Page")
                return;
            string id = gvDetails.Rows[Convert.ToInt32(e.CommandArgument)].Cells[1].Text;
             if (e.CommandName == "Approve/Reject")
            {
                ViewState[SelectedEventKey] = id;
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "Sys.Application.add_load(function () { openpopup(); });", true);


            }

            else if (e.CommandName == "View")
            {
                Session["EventId"] = id;
                Response.Redirect("Seesubevent.aspx", false);
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message + ex.InnerException);
            ClientScripts.Alert("An error occurred while binding the grid. Please try again later.");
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

    private void fill_Grid()
    {
        using (var db = new AuctionDataClassesDataContext(SystemDetails.GetConnectionString))
        {
            var pending = db.clsEvents.Where(evnt => evnt.Delete == 0 &&
                (evnt.Is_Active == false || evnt.Is_Active == null) &&
                (evnt.Approval_Message == null || evnt.Approval_Message == ""));
            if (string.Equals(AppDetails.GetUserType(), "client", StringComparison.OrdinalIgnoreCase))
            {
                long userId = Convert.ToInt64(AppDetails.GetActiveUser());
                pending = pending.Where(evnt => evnt.CreatedBy == userId);
            }

            gvDetails.DataSource = pending.OrderByDescending(evnt => evnt.ID).ToList();
        }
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
}
