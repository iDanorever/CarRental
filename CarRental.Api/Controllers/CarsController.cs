using CarRental.Api.Models;
using CarRental.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController : ControllerBase
{
    private readonly CarRepository _repository;

    public CarsController(CarRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<List<CarDto>>> GetCars()
    {
        var cars = await _repository.GetAllAsync();
        return Ok(cars);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CarDto>> GetCar(int id)
    {
        var car = await _repository.GetByIdAsync(id);
        if (car is null) return NotFound();
        return Ok(car);
    }

    [HttpPost]
    public async Task<ActionResult<CarDto>> CreateCar([FromBody] CarDto dto)
    {
        int minAllowedYear = DateTime.UtcNow.Year - 5;
        if (dto.Year < minAllowedYear || dto.Year > DateTime.UtcNow.Year + 1)
        {
            return BadRequest($"El vehículo no puede tener más de 5 años de antigüedad (año mínimo: {minAllowedYear}).");
        }

        var id = await _repository.CreateAsync(dto);
        dto.Id = id;
        return CreatedAtAction(nameof(GetCar), new { id = dto.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCar(int id, [FromBody] CarDto dto)
    {
        int minAllowedYear = DateTime.UtcNow.Year - 5;
        if (dto.Year < minAllowedYear || dto.Year > DateTime.UtcNow.Year + 1)
            return BadRequest($"El vehículo no puede tener más de 5 años de antigüedad (año mínimo: {minAllowedYear}).");

        var updated = await _repository.UpdateCarAsync(id, dto);
        if (!updated) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCar(int id)
    {
        var deleted = await _repository.DeleteCarAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}