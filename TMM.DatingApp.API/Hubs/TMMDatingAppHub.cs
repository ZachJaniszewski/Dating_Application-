using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using System.Text.RegularExpressions;

public class TMMDatingAppHub : Hub
{
    // The client calls this when they open the chat for a particular match ID
    public async Task JoinMatchGroup(int matchId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, GetGroupName(matchId));
    }

    // This is a helper to keep the group name consistent
    private string GetGroupName(int matchId) => $"match_{matchId}";
}
