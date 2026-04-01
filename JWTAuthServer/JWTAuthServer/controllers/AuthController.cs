using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using JWTAuthServer.interfaces;
using JWTAuthServer.models.dto;
using JWTAuthServer.models.entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace JWTAuthServer.controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController (IAuthService authService) : ControllerBase {

    public static User user = new User();
    
    [HttpPost("register")]
    public async Task<ActionResult<User>> Register(UserDto request) {
        var user = await authService.RegisterAsync(request);

        if (user == null) return BadRequest("Ya existe un usuario con ese nombre");
        return Ok(user);
    }

    [HttpPost("login")]
    public async Task<ActionResult<string>> Login(UserDto request) {

        var token = await authService.LoginAsync(request);
        if (token == null) return BadRequest("Nombre o contraseña invalida");
        
        return Ok(token);
    }
    
}