using Microsoft.AspNet.SignalR;
using System;
using System.Threading.Tasks;

public class AuctionHub : Hub
{
    public static string GroupName(long eventId)
    {
        return "auction:" + eventId;
    }
    public static string UserGroupName(long userId)
    {
        return "user:" + userId;
    }
    public Task JoinAuction(string encryptedEventId)
    {
        try
        {
            long eventId = Convert.ToInt64(clsCrypto.Decrypt(encryptedEventId));
            long userId = Convert.ToInt64(AppDetails.GetActiveUser());

            return Task.WhenAll(
                Groups.Add(Context.ConnectionId, GroupName(eventId)),
                Groups.Add(Context.ConnectionId, UserGroupName(userId)));
        }
        catch
        {
            // Never break the SignalR connection because of group-join errors.
        }

        return Task.FromResult(0);
    }
    public static void NotifySubItemTimeChanged(
   long eventId,
   long subEventId,
   string endDate,
   string endTime,
   string endText)
    {
        var hub = GlobalHost.ConnectionManager
            .GetHubContext<AuctionHub>();

        hub.Clients.Group(GroupName(eventId))
            .subItemTimeChanged(new
            {
                EventId = eventId,
                SubEventId = subEventId,
                EndDate = endDate,
                EndTime = endTime,
                EndText = endText
            });
    }

    public Task LeaveAuction(string encryptedEventId)
    {
        try
        {
            long eventId = Convert.ToInt64(clsCrypto.Decrypt(encryptedEventId));
            long userId = Convert.ToInt64(AppDetails.GetActiveUser());

            Groups.Remove(Context.ConnectionId, GroupName(eventId));
            Groups.Remove(Context.ConnectionId, UserGroupName(userId));
        }
        catch
        {
        }

        return Task.FromResult(0);
    }
}

public class AuctionSignalRUpdate
{
    public long EventId { get; set; }
    public long SubEventId { get; set; }
    public clsBiddetails Bid { get; set; }
    public string EndDate { get; set; }
    public string EndTime { get; set; }
    public string EndText { get; set; }
}
