using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Student_Housing.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UtilityBillsController : ControllerBase
{
    private readonly string _connString;

    public UtilityBillsController(IConfiguration config)
    {
        _connString = config.GetConnectionString("DefaultConnection")!;
    }

    [HttpGet]
    public IActionResult GetUtilityBills([FromQuery] string? houseId)
    {
        var bills = new List<object>();
        using var conn = new SqlConnection(_connString);
        conn.Open();

        var sql = string.IsNullOrWhiteSpace(houseId)
            ? "SELECT House_ID, Year, Month, Gas_Bill, Electricity_Bill FROM Utilitybills"
            : "SELECT House_ID, Year, Month, Gas_Bill, Electricity_Bill FROM Utilitybills WHERE House_ID = @HouseId";

        using var cmd = new SqlCommand(sql, conn);
        if (!string.IsNullOrWhiteSpace(houseId))
        {
            cmd.Parameters.AddWithValue("@HouseId", houseId.Trim());
        }

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            bills.Add(new
            {
                House_ID = reader.IsDBNull(0) ? null : reader.GetString(0),
                Year = reader.IsDBNull(1) ? null : reader.GetString(1),
                Month = reader.IsDBNull(2) ? null : reader.GetString(2),
                Gas_Bill = reader.IsDBNull(3) ? null : reader.GetString(3),
                Electricity_Bill = reader.IsDBNull(4) ? null : reader.GetString(4)
            });
        }
        return Ok(bills);
    }
}