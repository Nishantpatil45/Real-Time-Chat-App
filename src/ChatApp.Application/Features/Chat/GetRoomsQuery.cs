using ChatApp.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ChatApp.Application.Features.Chat;

public record RoomDto(Guid Id, string Name, string GroupName);

public record GetRoomsQuery() : IRequest<List<RoomDto>>;

public class GetRoomsQueryHandler : IRequestHandler<GetRoomsQuery, List<RoomDto>>
{
    private readonly IApplicationDbContext _context;

    public GetRoomsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<RoomDto>> Handle(GetRoomsQuery request, CancellationToken cancellationToken)
    {
        return await _context.ChatRooms
            .Select(r => new RoomDto(r.Id, r.Name, r.GroupName))
            .ToListAsync(cancellationToken);
    }
}
