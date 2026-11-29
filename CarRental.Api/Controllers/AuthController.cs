using CarRental.Api.Models;
using CarRental.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly CarRepository _repository;

    public AuthController(CarRepository repository)
    {
        _repository = repository;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var valid = await _repository.ValidateUserAsync(dto.Email, dto.Password);
        if (!valid)
        {
            return Unauthorized(new { message = "Correo o contraseña incorrectos." });
        }

        return Ok(new { message = "Inicio de sesión exitoso", email = dto.Email });
    }
}