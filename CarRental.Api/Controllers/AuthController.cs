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
        return Unauthorized(new { message = "Correo o contraseña incorrectos." });

    var userId = await _repository.GetUserIdByEmailAsync(dto.Email);
    return Ok(new { message = "Inicio de sesión exitoso", email = dto.Email, userId });
}

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        if (await _repository.EmailExistsAsync(dto.Email))
            return BadRequest(new { message = "Ese correo ya está registrado." });

        var id = await _repository.RegisterUserAsync(dto);
        return Ok(new { message = "Usuario registrado correctamente.", id });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
    {
        var updated = await _repository.ResetPasswordAsync(dto.Email, dto.NewPassword);
        if (!updated)
            return NotFound(new { message = "No existe una cuenta con ese correo." });

        return Ok(new { message = "Contraseña actualizada correctamente." });
    }
}