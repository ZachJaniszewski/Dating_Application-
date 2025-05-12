using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

public class NotificationProvider : IUserIdProvider
{
    public string? GetUserId(HubConnectionContext connection)
    {
        var httpContext = connection.GetHttpContext();
        var userId = httpContext?.Request.Query["userId"];
        return userId;
    }
}
