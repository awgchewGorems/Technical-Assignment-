using Api.Data;
using Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public UsersController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                string connString = _configuration.GetConnectionString("DefaultConnection");
                using SqlConnection conn = new SqlConnection(connString);
                using SqlCommand cmd = new SqlCommand("getallusers", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                DataTable dt = new DataTable();
                dt.Load(reader);
                var result = new List<Dictionary<string, object>>();
                foreach (DataRow row in dt.Rows)
                {
                    var dict = new Dictionary<string, object>();
                    foreach (DataColumn col in dt.Columns)
                    {
                        dict[col.ColumnName] = row[col];
                    }
                    result.Add(dict);
                }

                return Ok(result);
            }
            catch (SqlException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("roles")]
        public async Task<IActionResult> GetAllRoles()
        {
            try
            {
                string connString = _configuration.GetConnectionString("DefaultConnection");
                using SqlConnection conn = new SqlConnection(connString);
                using SqlCommand cmd = new SqlCommand("sp_GetAllRoles", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                DataTable dt = new DataTable();
                dt.Load(reader);
                var result = new List<Dictionary<string, object>>();
                foreach (DataRow row in dt.Rows)
                {
                    var dict = new Dictionary<string, object>();
                    foreach (DataColumn col in dt.Columns)
                    {
                        dict[col.ColumnName] = row[col];
                    }
                    result.Add(dict);
                }

                return Ok(result);
            }
            catch (SqlException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("user-roles")]
        public async Task<IActionResult> GetAllUserRoles()
        {
            try
            {
                string connString = _configuration.GetConnectionString("DefaultConnection");
                using SqlConnection conn = new SqlConnection(connString);
                using SqlCommand cmd = new SqlCommand("sp_GetAllUserRole", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                DataTable dt = new DataTable();
                dt.Load(reader);
                var result = new List<Dictionary<string, object>>();
                foreach (DataRow row in dt.Rows)
                {
                    var dict = new Dictionary<string, object>();
                    foreach (DataColumn col in dt.Columns)
                    {
                        dict[col.ColumnName] = row[col];
                    }
                    result.Add(dict);
                }

                return Ok(result);
            }
            catch (SqlException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(Users user)
        {
            try
            {
                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(user.Password);
                await _context.Database.ExecuteSqlInterpolatedAsync($@"
                    EXEC CreateUser 
                        @FName = {user.FName}, 
                        @MName = {user.MName}, 
                        @LName = {user.LName}, 
                        @Email = {user.Email}, 
                        @Address = {user.Address}, 
                        @UserName = {user.UserName}, 
                        @Password = {hashedPassword}");

                return Ok(new { message = "User created successfully" });
            }
            catch (SqlException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update(Users user)
        {
            try
            {
                await _context.Database.ExecuteSqlInterpolatedAsync($@"
            EXEC UpdateUser 
                @UserId = {user.UserId},
                @FName = {user.FName}, 
                @MName = {user.MName}, 
                @LName = {user.LName}, 
                @Email = {user.Email}, 
                @Address = {user.Address}, 
                @UserName = {user.UserName}");

                return Ok(new { message = "User updated successfully" });
            }
            catch (SqlException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("delete/{userId}")]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            try
            {
                // Validate if userId is a valid GUID
                if (!Guid.TryParse(userId, out Guid userGuid))
                {
                    return BadRequest(new { error = "Invalid User ID format. Must be a valid GUID." });
                }

                string connString = _configuration.GetConnectionString("DefaultConnection");
                using SqlConnection conn = new SqlConnection(connString);
                using SqlCommand cmd = new SqlCommand("deleteuser", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = userGuid });

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                if (reader.HasRows)
                {
                    reader.Read();
                    string message = reader["Message"].ToString();
                    bool success = Convert.ToBoolean(reader["Success"]);

                    if (success)
                    {
                        return Ok(new { message = message });
                    }
                    else
                    {
                        return NotFound(new { error = message });
                    }
                }

                return BadRequest(new { error = "Unexpected response from server" });
            }
            catch (SqlException ex) when (ex.Number == 547) // Foreign key constraint violation
            {
                return BadRequest(new { error = "Cannot delete user. Please remove user roles first." });
            }
            catch (SqlException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Internal server error: " + ex.Message });
            }
        }

    }
}