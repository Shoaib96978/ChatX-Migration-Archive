using Application_Layer.DTO_s.Response;
using Microsoft.AspNetCore.SignalR;

namespace ChatXWebApp.Hubs
{
    public class ChatHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            Console.WriteLine("🔥 CLIENT CONNECTED TO CHAT HUB!");

            Console.WriteLine($"Connection ID: {Context.ConnectionId}");

            await base.OnConnectedAsync();
        }
    }
}
