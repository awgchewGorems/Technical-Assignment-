using Api.Data;
using Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public ItemsController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // GET: api/items
        [HttpGet]
        public async Task<IActionResult> GetAllItems()
        {
            try
            {
                string connString = _configuration.GetConnectionString("DefaultConnection");
                using SqlConnection conn = new(connString);
                using SqlCommand cmd = new("sp_GetAllItems", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                DataTable dt = new();
                dt.Load(reader);

                var result = new List<Dictionary<string, object>>();
                foreach (DataRow row in dt.Rows)
                {
                    var dict = new Dictionary<string, object>();
                    foreach (DataColumn col in dt.Columns)
                        dict[col.ColumnName] = row[col];
                    result.Add(dict);
                }

                return Ok(result);
            }
            catch (SqlException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // GET: api/items/{id}   -> returns all items for a user (CreatedBy)
        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<Items>>> GetItemsByUserId(Guid id)
        {
            try
            {
                var param = new SqlParameter("@Ids", id);

                var items = _context.Items
                    .FromSqlRaw("EXEC sp_GetItemById @Ids", param)
                    .AsEnumerable();  // returns all results, not just first

                if (!items.Any())
                    return NotFound();

                return Ok(items);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        // POST: api/items
        [HttpPost]
        public async Task<ActionResult> CreateItem([FromBody] Itemss item)
        {
            try
            {
                string connString = _configuration.GetConnectionString("DefaultConnection");

                using SqlConnection conn = new(connString);
                using SqlCommand cmd = new("sp_InsertItem", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@Title", item.title);
                cmd.Parameters.AddWithValue("@Content", (object?)item.content ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedBy", (object?)item.createdBy ?? DBNull.Value);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                // Return the inserted object as confirmation (without fetching)
                return Ok(new
                {
                    item.title,
                    item.content,
                    item.createdBy
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateItem(int id, [FromBody] Itemse item)
        {
            try
            {
                if (id != item.id)
                    return BadRequest("ID mismatch");

                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC sp_UpdateItem @Id, @Title, @Content",
                    new SqlParameter("@Id", id),
                    new SqlParameter("@Title", item.title),
                    new SqlParameter("@Content", (object?)item.content ?? DBNull.Value)
                );

                return Ok(new
                {
                    message = "Item updated successfully",
                    data = new { item.id, item.title, item.content }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }




        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteItem(int id)
        {
            try
            {
                string connString = _configuration.GetConnectionString("DefaultConnection");

                using SqlConnection conn = new(connString);
                using SqlCommand cmd = new("sp_DeleteItem", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@Id", id);

                await conn.OpenAsync();
                int rowsAffected = await cmd.ExecuteNonQueryAsync(); // will return number of rows deleted

                if (rowsAffected == 0)
                    return NotFound();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        // DTO for POST
        public class Itemss
        {
            public string content { get; set; }
            public string? title { get; set; }
            public Guid? createdBy { get; set; }
        }
        public class Itemse
        {
            public string content { get; set; }
            public string? title { get; set; }
            public int? id { get; set; }
        }
    }
}
