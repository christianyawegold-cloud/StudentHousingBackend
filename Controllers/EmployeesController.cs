using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Student_Housing.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly string _connString;

    public EmployeesController(IConfiguration config)
    {
        _connString = config.GetConnectionString("DefaultConnection")!;
    }

    [HttpGet]
    public IActionResult GetAllEmployees()
    {
        var employees = new List<object>();
        using var conn = new SqlConnection(_connString);
        conn.Open();

        using var cmd = new SqlCommand(
            "SELECT Employee_ID, Name, Surname, Email, Monthly_Salary, Job_Title, Start_Date, Location, Manager FROM Employees", conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            employees.Add(new
            {
                Employee_ID = reader.GetInt32(0),
                Name = reader.IsDBNull(1) ? null : reader.GetString(1),
                Surname = reader.IsDBNull(2) ? null : reader.GetString(2),
                Email = reader.IsDBNull(3) ? null : reader.GetString(3),
                Monthly_Salary = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4),
                Job_Title = reader.IsDBNull(5) ? null : reader.GetString(5),
                Start_Date = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6),
                Location = reader.IsDBNull(7) ? null : reader.GetString(7),
                Manager = reader.IsDBNull(8) ? null : reader.GetString(8)
            });
        }
        return Ok(employees);
    }
}