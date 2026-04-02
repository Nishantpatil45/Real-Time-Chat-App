using ChatApp.Domain.Entities;

namespace ChatApp.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
