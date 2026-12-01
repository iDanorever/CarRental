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

    public async Task<bool> EmailExistsAsync(string email)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = "SELECT COUNT(1) FROM Users WHERE Email = @Email";
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Email", email);

        return Convert.ToInt32(await command.ExecuteScalarAsync()) > 0;
    }

    public async Task<int> RegisterUserAsync(RegisterDto dto)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
            INSERT INTO Users (Username, Email, Password)
            VALUES (@Username, @Email, @Password);
            SELECT LAST_INSERT_ID();";

        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Username", dto.Username);
        command.Parameters.AddWithValue("@Email", dto.Email);
        command.Parameters.AddWithValue("@Password", dto.Password);

        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }

    public async Task<bool> ResetPasswordAsync(string email, string newPassword)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = "UPDATE Users SET Password = @Password WHERE Email = @Email";
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Password", newPassword);
        command.Parameters.AddWithValue("@Email", email);

        return await command.ExecuteNonQueryAsync() > 0;
    }

    public async Task<int?> GetUserIdByEmailAsync(string email)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = "SELECT Id FROM Users WHERE Email = @Email LIMIT 1";
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Email", email);

        var result = await command.ExecuteScalarAsync();
        return result is null ? null : Convert.ToInt32(result);
    }

    public async Task<bool> UpdateCarAsync(int id, CarDto car)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
            UPDATE Cars 
            SET Brand = @Brand, Model = @Model, Price = @Price, Year = @Year 
            WHERE Id = @Id";

        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.Parameters.AddWithValue("@Brand", car.Brand);
        command.Parameters.AddWithValue("@Model", car.Model);
        command.Parameters.AddWithValue("@Price", car.Price);
        command.Parameters.AddWithValue("@Year", car.Year);

        return await command.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteCarAsync(int id)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = "DELETE FROM Cars WHERE Id = @Id";
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        return await command.ExecuteNonQueryAsync() > 0;
    }

    public async Task<List<RentalDto>> GetAllRentalsAsync()
    {
        var list = new List<RentalDto>();
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
            SELECT r.Id, r.UserId, r.CarId, r.StartDate, r.EndDate, r.Price,
            CONCAT(c.Brand, ' ', c.Model) AS CarName,
            u.Email AS UserEmail
            FROM Rentals r
            INNER JOIN Cars c ON r.CarId = c.Id
            INNER JOIN Users u ON r.UserId = u.Id
            ORDER BY r.Id DESC";

        await using var command = new MySqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(new RentalDto
            {
                Id = reader.GetInt32("Id"),
                UserId = reader.GetInt32("UserId"),
                CarId = reader.GetInt32("CarId"),
                StartDate = reader.GetDateTime("StartDate"),
                EndDate = reader.GetDateTime("EndDate"),
                Price = reader.GetDecimal("Price"),
                CarName = reader.GetString("CarName"),
                UserEmail = reader.GetString("UserEmail")
            });
        }
        return list;
    }

    public async Task<int> CreateRentalAsync(RentalDto rental)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
            INSERT INTO Rentals (UserId, CarId, StartDate, EndDate, Price)
            VALUES (@UserId, @CarId, @StartDate, @EndDate, @Price);
            SELECT LAST_INSERT_ID();";

        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@UserId", rental.UserId);
        command.Parameters.AddWithValue("@CarId", rental.CarId);
        command.Parameters.AddWithValue("@StartDate", rental.StartDate);
        command.Parameters.AddWithValue("@EndDate", rental.EndDate);
        command.Parameters.AddWithValue("@Price", rental.Price);

        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }
}