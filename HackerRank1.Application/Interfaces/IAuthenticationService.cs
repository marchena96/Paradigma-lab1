using HackerRank1.Application.DTOs;

namespace HackerRank1.Application.Interfaces;

public interface IAuthenticationService
{
    Task<User?> AuthenticateAsync(string email, string password);
}
