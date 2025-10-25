using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Api.Data;
using Api.models;
using System.Data;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserRoleController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserRoleController(AppDbContext context)
        {
            _context = context;
        }



        [HttpPost]
        public async Task<ActionResult<UserRole>> AssignRoleToUser([FromBody] UserRole userRole)
        {
            try
            {
                if (userRole == null)
                    return BadRequest("UserRole data is null");

                if (userRole.RoleId == Guid.Empty || userRole.UserId == Guid.Empty)
                    return BadRequest("RoleId and UserId are required");

                var result = await _context.Database.ExecuteSqlRawAsync(
                    "EXEC sp_AssignRoleToUser @RoleId, @UserId",
                    new SqlParameter("@RoleId", userRole.RoleId),
                    new SqlParameter("@UserId", userRole.UserId)
                );

                if (result <= 0)
                    return BadRequest("Failed to assign role to user. User or Role may not exist.");

                return Ok(new { message = "Role successfully assigned to user", userRole });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }



        // DELETE api/UserRole
        [HttpDelete]
        public async Task<IActionResult> RemoveRoleFromUser([FromBody] UserRole userRole)
        {
            try
            {
                if (userRole == null)
                {
                    return BadRequest("UserRole data is null");
                }

                if (userRole.RoleId == Guid.Empty || userRole.UserId == Guid.Empty)
                {
                    return BadRequest("RoleId and UserId are required");
                }

                var result = await _context.Database.ExecuteSqlRawAsync(
                    "EXEC sp_RemoveRoleFromUser @RoleId, @UserId",
                    new SqlParameter("@RoleId", userRole.RoleId),
                    new SqlParameter("@UserId", userRole.UserId));

                if (result <= 0)
                {
                    return NotFound("User role assignment not found");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

       

      
    }
}