using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Student_Housing.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClimateController : ControllerBase
{
    private readonly string _connString;

    public ClimateController(IConfiguration config)
    {
        _connString = config.GetConnectionString("DefaultConnection")!;
    }

    [HttpGet]
    public IActionResult GetLatestReadings()
    {
        var readings = new List<object>();
        using var conn = new SqlConnection(_connString);
        conn.Open();

        using var cmd = new SqlCommand(
            "SELECT TOP 20 ReadingId, RoomName, Temperature, Humidity, RecordedAt FROM ClimateReadings ORDER BY RecordedAt DESC", conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            readings.Add(new
            {
                ReadingId = reader.GetInt32(0),
                RoomName = reader.GetString(1),
                Temperature = reader.GetDecimal(2),
                Humidity = reader.GetDecimal(3),
                RecordedAt = reader.GetDateTime(4)
            });
        }
        return Ok(readings);
    }

    [HttpPost]
    public IActionResult AddReading([FromBody] ClimateInput input)
    {
        if (input.Temperature < -20 || input.Temperature > 60 || input.Humidity < 0 || input.Humidity > 100)
            return BadRequest("Sensor values out of valid range.");

        using var conn = new SqlConnection(_connString);
        conn.Open();

        using var cmd = new SqlCommand(
            "INSERT INTO ClimateReadings (RoomName, Temperature, Humidity) VALUES (@Room, @Temp, @Hum)", conn);
        cmd.Parameters.AddWithValue("@Room", string.IsNullOrWhiteSpace(input.RoomName) ? "Living Room" : input.RoomName);
        cmd.Parameters.AddWithValue("@Temp", input.Temperature);
        cmd.Parameters.AddWithValue("@Hum", input.Humidity);
        cmd.ExecuteNonQuery();

        return Ok(new { message = "Reading saved" });
    }
}

public class ClimateInput
{
    public string? RoomName { get; set; }
    public decimal Temperature { get; set; }
    public decimal Humidity { get; set; }
}