using ChatApp.Application.Common.Interfaces;
using ChatApp.Domain.Entities;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ChatApp.Application.Features.Chat;

public record SendMessageCommand(Guid UserId, Guid RoomId, string Content) : IRequest<MessageDto>;

public class SendMessageCommandHandler : IRequestHandler<SendMessageCommand, MessageDto>
{
    private readonly IApplicationDbContext _context;

    public SendMessageCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MessageDto> Handle(SendMessageCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FindAsync(new object[] { request.UserId }, cancellationToken);
        if (user == null)
            throw new Exception("User not found");

        var message = new Message
        {
            UserId = request.UserId,
            ChatRoomId = request.RoomId,
            Content = request.Content,
            Timestamp = DateTime.UtcNow
        };

        _context.Messages.Add(message);
        await _context.SaveChangesAsync(cancellationToken);

        return new MessageDto(message.Id, message.Content, message.Timestamp, user.Username);
    }
}
