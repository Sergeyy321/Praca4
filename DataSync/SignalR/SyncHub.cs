using Microsoft.AspNetCore.SignalR;

namespace DataSync.SignalR
{
    public class SyncHub : Hub
    {
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}