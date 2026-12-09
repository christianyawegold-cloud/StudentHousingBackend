using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Student_Housing.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertiesController : ControllerBase
{
    private readonly string _connString;

    public PropertiesController(IConfiguration config)
    {
        _connString = config.GetConnectionString("DefaultConnection")!;
    }

    [HttpGet]
    public IActionResult GetAllProperties()
    {
        var properties = new List<object>();
        using var conn = new SqlConnection(_connString);
        conn.Open();

        using var cmd = new SqlCommand(
            "SELECT ID, City, Address, Rooms_Available, Square_Meters, Rental_Price_per_Room FROM Properties", conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            properties.Add(new
            {
                ID = reader.GetInt32(0),
                City = reader.IsDBNull(1) ? null : reader.GetString(1),
                Address = reader.IsDBNull(2) ? null : reader.GetString(2),
                Rooms_Available = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3),
                Square_Meters = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4),
                Rental_Price_per_Room = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5)
            });
        }
        return Ok(properties);
    }
}