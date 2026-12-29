using Farmacia.Application.DTOs;

namespace Farmacia.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginDto loginDto);
}