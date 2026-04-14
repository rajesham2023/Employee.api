using Employee.api.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DesignationController : ControllerBase
    {
        private readonly EmployeeDbContext _context;
        public DesignationController(EmployeeDbContext context)
        {
            _context = context;
        }


        // GET: api/Designation
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var designations = await _context.Designations.ToListAsync();
                return Ok(designations);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while fetching designations.",
                    error = ex.Message
                });
            }
        }


        // GET: api/Designation/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var designation = await _context.Designations.FindAsync(id);

                if (designation == null)
                    return NotFound(new { message = "Designation not found." });

                return Ok(designation);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while fetching the designation.",
                    error = ex.Message
                });
            }
        }


        // POST: api/Designation
        [HttpPost("Add")]
        public async Task<IActionResult> Create([FromBody] Designation designation)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                await _context.Designations.AddAsync(designation);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = designation.DesignationId }, designation);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while creating the designation.",
                    error = ex.Message
                });
            }
        }

        // PUT: api/Designation/5
        //[HttpPut("{id:int}")]
        [HttpPut("Update")]
        public async Task<IActionResult> Update(int id, [FromBody] Designation designation)
        {
            try
            {
                //if (id != designation.DesignationId)
                  //  return BadRequest(new { message = "Designation ID mismatch." });

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var existingDesignation = await _context.Designations.FindAsync(designation.DesignationId);

                if (existingDesignation == null)
                    return NotFound(new { message = "Designation not found." });

                existingDesignation.Name = designation.Name;
                existingDesignation.DepartmentId = designation.DepartmentId;

                _context.Designations.Update(existingDesignation);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Designation updated successfully.",
                    data = existingDesignation
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while updating the designation.",
                    error = ex.Message
                });
            }
        }


        // DELETE: api/Designation/5
        // [HttpDelete("{id:int}")]
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var designation = await _context.Designations.FindAsync(id);

                if (designation == null)
                    return NotFound(new { message = "Designation not found." });

                _context.Designations.Remove(designation);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Designation deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while deleting the designation.",
                    error = ex.Message
                });
            }
        }


        // GET: api/Designation/filter?name=manager&departmentId=2
        [HttpGet("filter")]
        public async Task<IActionResult> Filter(string? name, int? departmentId)
        {
            try
            {
                var query = _context.Designations.AsQueryable();

                if (!string.IsNullOrWhiteSpace(name))
                {
                    query = query.Where(d => d.Name.Contains(name));
                }

                if (departmentId.HasValue)
                {
                    query = query.Where(d => d.DepartmentId == departmentId.Value);
                }

                var result = await query.ToListAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while filtering designations.",
                    error = ex.Message
                });
            }
        }




    }
}
