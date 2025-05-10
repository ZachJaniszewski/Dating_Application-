using Microsoft.AspNetCore.SignalR;
using System.Linq;
using System.Security.Claims;
using System.Text.RegularExpressions;

public class TMMDatingAppHub : Hub
{
    private static readonly Dictionary<string, HashSet<int>> GroupUsers = new();
    private static readonly Dictionary<string, int> ConnectionToUserId = new();

    // For message notifications
    public async Task JoinMatchGroup(string groupName, int userId)
    {
        if (!GroupUsers.ContainsKey(groupName))
        {
            GroupUsers[groupName] = new HashSet<int>();
        }

        GroupUsers[groupName].Add(userId);
        ConnectionToUserId[Context.ConnectionId] = userId;

        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        if (ConnectionToUserId.TryGetValue(Context.ConnectionId, out var userId))
        {
            foreach (var group in GroupUsers.Keys)
            {
                GroupUsers[group].Remove(userId);
            }
            ConnectionToUserId.Remove(Context.ConnectionId);
        }

        return base.OnDisconnectedAsync(exception);
    }

    // For notification messages
    public async Task CreateUserGroup(int userId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");
    }

    // Static method to check presence
    public static bool IsUserInGroup(string groupName, int userId)
    {
        return GroupUsers.TryGetValue(groupName, out var users) && users.Contains(userId);
    }
}
