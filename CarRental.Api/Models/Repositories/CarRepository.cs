using CarRental.Api.Models;
using MySqlConnector;

namespace CarRental.Api.Repositories;

public class CarRepository
{
    private readonly string _connectionString;

    public CarRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Falta DefaultConnection");
    }

    public async Task<List<CarDto>> GetAllAsync()
    {
        var cars = new List<CarDto>();
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = "SELECT Id, Brand, Model, Price, Year FROM Cars ORDER BY Id DESC";
        await using var command = new MySqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            cars.Add(new CarDto
            {
                Id = reader.GetInt32("Id"),
                Brand = reader.GetString("Brand"),
                Model = reader.GetString("Model"),
                Price = reader.GetDecimal("Price"),
                Year = reader.GetInt32("Year")
            });
        }

        return cars;
    }

    public async Task<CarDto?> GetByIdAsync(int id)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = "SELECT Id, Brand, Model, Price, Year FROM Cars WHERE Id = @Id";
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;

        return new CarDto
        {
            Id = reader.GetInt32("Id"),
            Brand = reader.GetString("Brand"),
            Model = reader.GetString("Model"),
            Price = reader.GetDecimal("Price"),
            Year = reader.GetInt32("Year")
        };
    }

    public async Task<int> CreateAsync(CarDto car)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
            INSERT INTO Cars (Brand, Model, Price, Year)
            VALUES (@Brand, @Model, @Price, @Year);
            SELECT LAST_INSERT_ID();";

        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Brand", car.Brand);
        command.Parameters.AddWithValue("@Model", car.Model);
        command.Parameters.AddWithValue("@Price", car.Price);
        command.Parameters.AddWithValue("@Year", car.Year);

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task<bool> ValidateUserAsync(string email, string password)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = "SELECT COUNT(1) FROM Users WHERE Email = @Email AND Password = @Password";
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Email", email);
        command.Parameters.AddWithValue("@Password", password);

        var count = Convert.ToInt32(await command.ExecuteScalarAsync());
        return count > 0;
    }
}