using ChatApp.Application.Common.Interfaces;
using ChatApp.Domain.Entities;
using MediatR;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatApp.Application.Features.Auth;

public record RegisterCommand(string Username, string Password) : IRequest<string>;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, string>
{
    private readonly IApplicationDbContext _context;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public RegisterCommandHandler(IApplicationDbContext context, IJwtTokenGenerator jwtTokenGenerator)
    {
        _context = context;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<string> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var hash = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(request.Password)));
        
        var user = new User
        {
            Username = request.Username,
            PasswordHash = hash
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        return _jwtTokenGenerator.GenerateToken(user);
    }
}
