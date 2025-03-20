using Microsoft.AspNetCore.SignalR;

namespace TMM.DatingApp.API.Hubs
{
    public class TMMDatingAppHub : Hub
    {
        public async Task SendMessage()
        {
            await Clients.All.SendAsync("NewMessageRecieved");
        }
    }
}
