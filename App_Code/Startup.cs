using Microsoft.AspNet.SignalR;
using Owin;

public class AuctionStartup
{
    public void Configuration(IAppBuilder app)
    {
        app.MapSignalR("/signalr", new HubConfiguration
        {
            EnableDetailedErrors = false
        });
    }
}
