using JWTAuthServer.models.dto;
using JWTAuthServer.models.entities;

namespace JWTAuthServer.interfaces;

public interface IAuthService {
    Task<string?> LoginAsync(UserDto request);
    Task<User?> RegisterAsync(UserDto request);
}