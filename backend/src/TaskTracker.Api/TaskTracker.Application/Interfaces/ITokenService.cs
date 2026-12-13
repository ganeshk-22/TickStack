using TaskTracker.Application.DTOs.Auth;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Interfaces;

public interface ITokenService
{
    AuthResponse CreateToken(User user);
}
