using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JWTAuthServer.controllers;

[Route("api/[controller]")]
[ApiController]
public class TestController : ControllerBase {
    
    [HttpGet("protegido")]
    [Authorize] // <--- LA CERRADURA
    public IActionResult GetProtegido() {
        return Ok("Si estás viendo esto, es porque tu JWT funciona, pana.");
    }
}