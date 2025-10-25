using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Api.Data;
using Api.models;
using System.Data;
using Microsoft.AspNetCore.Rewrite;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RoleController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Role
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Roles>>> GetAllRoles()
        {
            try
            {
                var roles = await _context.Roles
                    .FromSqlRaw("EXEC sp_GetAllRoles")
                    .ToListAsync();
                return Ok(roles);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET api/Role/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Roles>> GetRoleById(Guid id)
        {
            try
            {
                var role = await _context.Roles
                    .FromSqlRaw("EXEC sp_GetRoleById @RoleId",
                        new SqlParameter("@RoleId", id))
                    .FirstOrDefaultAsync(); // Removed AsEnumerable()

                if (role == null)
                {
                    return NotFound($"Role with ID {id} not found");
                }
                return Ok(role);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<Roles>> CreateRole([FromBody] Roles role)
        {
            try
            {
                if (role == null)
                    return BadRequest("Role data is null");

                if (string.IsNullOrWhiteSpace(role.RoleName))
                    return BadRequest("RoleName is required");

                var parameters = new[]
                {
            new SqlParameter("@RoleName", role.RoleName),
            new SqlParameter("@Description", role.Description ?? (object)DBNull.Value)
        };

                var result = await _context.Set<Roles>()
                    .FromSqlRaw("EXEC sp_InsertRole @RoleName, @Description", parameters)
                    .AsNoTracking()
                    .ToListAsync();


                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }




        // PUT api/Role/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRole(Guid id, [FromBody] Roles role)
        {
            try
            {
                if (id != role.Roleid)
                {
                    return BadRequest("ID mismatch");
                }

                if (string.IsNullOrWhiteSpace(role.RoleName))
                {
                    return BadRequest("RoleName is required");
                }

                var result = await _context.Database.ExecuteSqlRawAsync(
                    "EXEC sp_UpdateRole @RoleId, @RoleName, @Description",
                    new SqlParameter("@RoleId", id),
                    new SqlParameter("@RoleName", role.RoleName),
                    new SqlParameter("@Description", role.Description ?? (object)DBNull.Value));

                if (result <= 0)
                {
                    return NotFound($"Role with ID {id} not found");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole(Guid id)
        {
            try
            {
                var result = await _context.Database.ExecuteSqlRawAsync(
                    "EXEC sp_DeleteRole @RoleId",
                    new SqlParameter("@RoleId", id));

                if (result <= 0)
                    return NotFound($"Role with ID {id} not found");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


    }
}