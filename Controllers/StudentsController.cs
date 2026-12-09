using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Student_Housing.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly string _connString;

    public StudentsController(IConfiguration config)
    {
        _connString = config.GetConnectionString("DefaultConnection")!;
    }

    [HttpGet]
    public IActionResult GetAllStudents()
    {
        var students = new List<object>();
        using var conn = new SqlConnection(_connString);
        conn.Open();

        using var cmd = new SqlCommand(
            "SELECT House_ID, Room_ID, Student_ID, Start_Year, End_Year, Student_Name, Student_Surname, Email, Phone_Number FROM Students", conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            students.Add(new
            {
                House_ID = reader.IsDBNull(0) ? (int?)null : (reader.IsDBNull(0) ? (int?)null : Convert.ToInt32(reader.GetValue(0))),
                Room_ID = reader.IsDBNull(1) ? (int?)null : (reader.IsDBNull(1) ? (int?)null : Convert.ToInt32(reader.GetValue(1))),
                Student_ID = (reader.IsDBNull(2) ? (int?)null : Convert.ToInt32(reader.GetValue(2))),
                Start_Year = reader.IsDBNull(3) ? (int?)null : Convert.ToInt32(reader.GetValue(3)),
                End_Year = reader.IsDBNull(4) ? (int?)null : Convert.ToInt32(reader.GetValue(4)),
                Student_Name = reader.IsDBNull(5) ? null : reader.GetString(5),
                Student_Surname = reader.IsDBNull(6) ? null : reader.GetString(6),
                Email = reader.IsDBNull(7) ? null : reader.GetString(7),
                Phone_Number = reader.IsDBNull(8) ? null : reader.GetString(8)
            });
        }
        return Ok(students);
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] StudentLoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            return BadRequest(new { message = "Email is required." });

        using var conn = new SqlConnection(_connString);
        conn.Open();

        using var cmd = new SqlCommand(
            "SELECT TOP 1 House_ID, Room_ID, Student_ID, Student_Name, Student_Surname, Email FROM Students WHERE LOWER(Email) = LOWER(@Email)", conn);
        cmd.Parameters.AddWithValue("@Email", request.Email.Trim());
        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            return Ok(new
            {
                message = "Login successful",
                student = new
                {
                    House_ID = reader.IsDBNull(0) ? (int?)null : (reader.IsDBNull(0) ? (int?)null : Convert.ToInt32(reader.GetValue(0))),
                    Room_ID = reader.IsDBNull(1) ? (int?)null : (reader.IsDBNull(1) ? (int?)null : Convert.ToInt32(reader.GetValue(1))),
                    Student_ID = (reader.IsDBNull(2) ? (int?)null : Convert.ToInt32(reader.GetValue(2))),
                    Student_Name = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Student_Surname = reader.IsDBNull(4) ? null : reader.GetString(4),
                    Email = reader.IsDBNull(5) ? null : reader.GetString(5)
                }
            });
        }

        return Unauthorized(new { message = "Student email not found." });
    }
}

public class StudentLoginRequest
{
    public string? Email { get; set; }
}
