using CarRental.Api.Models;
using CarRental.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RentalsController : ControllerBase
{
    private readonly CarRepository _repository;

    public RentalsController(CarRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<List<RentalDto>>> GetRentals()
    {
        return Ok(await _repository.GetAllRentalsAsync());
    }

    [HttpPost]
    public async Task<IActionResult> CreateRental([FromBody] RentalDto dto)
    {
        if (dto.EndDate <= dto.StartDate)
            return BadRequest(new { message = "La fecha de devolución debe ser posterior a la de inicio." });

        var car = await _repository.GetByIdAsync(dto.CarId);
        if (car is null)
            return NotFound(new { message = "Vehículo no encontrado." });

        int days = Math.Max(1, (int)(dto.EndDate.Date - dto.StartDate.Date).TotalDays);
        dto.Price = days * car.Price;

        var id = await _repository.CreateRentalAsync(dto);
        dto.Id = id;
        return Ok(dto);
    }
}