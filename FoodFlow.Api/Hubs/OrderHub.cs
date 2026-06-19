using FoodFlow.Application.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace FoodFlow.Api.Hubs;

[Authorize]
public sealed class OrderHub : Hub
{
    private readonly ICurrentUserContext _currentUser;

    public OrderHub(ICurrentUserContext currentUser)
    {
        _currentUser = currentUser;
    }

    public override async Task OnConnectedAsync()
    {
        var companyId = _currentUser.RequireCompanyId();
        await Groups.AddToGroupAsync(Context.ConnectionId, GroupName(companyId));
        await base.OnConnectedAsync();
    }

    public static string GroupName(Guid companyId)
    {
        return $"company:{companyId}";
    }
}
