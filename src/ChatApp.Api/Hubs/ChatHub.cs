using ChatApp.Application.Features.Chat;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ChatApp.Api.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private readonly IMediator _mediator;

    public ChatHub(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task JoinRoom(Guid roomId)
    {
        var groupName = roomId.ToString();
        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        await Clients.Group(groupName).SendAsync("ReceiveMessage", "System", $"User {Context.UserIdentifier} has joined the group.");
    }

    public async Task LeaveRoom(Guid roomId)
    {
        var groupName = roomId.ToString();
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        await Clients.Group(groupName).SendAsync("ReceiveMessage", "System", $"User {Context.UserIdentifier} has left the group.");
    }

    public async Task SendMessage(Guid roomId, string message)
    {
        var userId = Guid.Parse(Context.User!.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        
        var messageDto = await _mediator.Send(new SendMessageCommand(userId, roomId, message));

        await Clients.Group(roomId.ToString()).SendAsync("ReceiveMessage", messageDto);
    }
}
