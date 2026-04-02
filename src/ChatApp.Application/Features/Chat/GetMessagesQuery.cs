using ChatApp.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ChatApp.Application.Features.Chat;

public record MessageDto(Guid Id, string Content, DateTime Timestamp, string Username);

public record GetMessagesQuery(Guid RoomId) : IRequest<List<MessageDto>>;

public class GetMessagesQueryHandler : IRequestHandler<GetMessagesQuery, List<MessageDto>>
{
    private readonly IApplicationDbContext _context;

    public GetMessagesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<MessageDto>> Handle(GetMessagesQuery request, CancellationToken cancellationToken)
    {
        return await _context.Messages
            .Where(m => m.ChatRoomId == request.RoomId)
            .OrderBy(m => m.Timestamp)
            .Select(m => new MessageDto(m.Id, m.Content, m.Timestamp, m.User.Username))
            .ToListAsync(cancellationToken);
    }
}
