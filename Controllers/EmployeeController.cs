using Employee.api.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeDbContext _context;
        public EmployeeController(EmployeeDbContext context)
        {
            _context = context;
        }

        // GET: api/Employee
        //[HttpGet]
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var employees = await _context.Employees.ToListAsync();
                return Ok(employees);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while fetching employees.",
                    error = ex.Message
                });
            }
        }


        // GET: api/Employee/5
        [HttpGet("GetById/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var employee = await _context.Employees.FindAsync(id);

                if (employee == null)
                    return NotFound(new { message = "Employee not found." });

                return Ok(employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while fetching employee.",
                    error = ex.Message
                });
            }
        }



        // POST: api/Employee
        // [HttpPost]
        [HttpPost("Add")]
        public async Task<IActionResult> Create([FromBody] EmployeeModel employee)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                bool emailExists = await _context.Employees
                    .AnyAsync(e => e.Email == employee.Email);

                if (emailExists)
                    return BadRequest(new { message = "Email already exists." });

                bool contactExists = await _context.Employees
                    .AnyAsync(e => e.ContactNo == employee.ContactNo);

                if (contactExists)
                    return BadRequest(new { message = "Contact number already exists." });

                employee.CreatedDate = DateTime.Now;
                employee.ModifiedDate = DateTime.Now;

                await _context.Employees.AddAsync(employee);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = employee.EmployeeId }, employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while creating employee.",
                    error = ex.Message
                });
            }
        }


        // PUT: api/Employee/5
        //[HttpPut("{id:int}")]
        [HttpPut("Update")]
        public async Task<IActionResult> Update(int id, [FromBody] EmployeeModel employee)
        {
            try
            {
                //  if (id != employee.EmployeeId)
                //     return BadRequest(new { message = "Employee ID mismatch." });

                id = employee.EmployeeId;

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var existingEmployee = await _context.Employees.FindAsync(id);

                if (existingEmployee == null)
                    return NotFound(new { message = "Employee not found." });

                bool emailExists = await _context.Employees
                    .AnyAsync(e => e.Email == employee.Email && e.EmployeeId != id);

                if (emailExists)
                    return BadRequest(new { message = "Email already exists." });

                bool contactExists = await _context.Employees
                    .AnyAsync(e => e.ContactNo == employee.ContactNo && e.EmployeeId != id);

                if (contactExists)
                    return BadRequest(new { message = "Contact number already exists." });

                existingEmployee.Name = employee.Name;
                existingEmployee.ContactNo = employee.ContactNo;
                existingEmployee.Email = employee.Email;
                existingEmployee.City = employee.City;
                existingEmployee.State = employee.State;
                existingEmployee.PinCode = employee.PinCode;
                existingEmployee.AltContactNo = employee.AltContactNo;
                existingEmployee.Address = employee.Address;
                existingEmployee.DesignationId = employee.DesignationId;
                existingEmployee.ModifiedDate = DateTime.Now;

                _context.Employees.Update(existingEmployee);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Employee updated successfully.",
                    data = existingEmployee
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while updating employee.",
                    error = ex.Message
                });
            }
        }


        // DELETE: api/Employee/5
        //[HttpDelete("{id:int}")]
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var employee = await _context.Employees.FindAsync(id);

                if (employee == null)
                    return NotFound(new { message = "Employee not found." });

                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Employee deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while deleting employee.",
                    error = ex.Message
                });
            }
        }



        // GET: api/Employee/filter
        [HttpGet("filter")]
        public async Task<IActionResult> Filter(
            string? name,
            string? city,
            string? state,
            int? designationId,
            string? sortBy = "EmployeeId",
            string? sortOrder = "asc",
            int pageNumber = 1,
            int pageSize = 10)
        {
            try
            {
                var query = _context.Employees.AsQueryable();

                // Filtering
                if (!string.IsNullOrWhiteSpace(name))
                    query = query.Where(e => e.Name.Contains(name));

                if (!string.IsNullOrWhiteSpace(city))
                    query = query.Where(e => e.City.Contains(city));

                if (!string.IsNullOrWhiteSpace(state))
                    query = query.Where(e => e.State.Contains(state));

                if (designationId.HasValue)
                    query = query.Where(e => e.DesignationId == designationId.Value);

                // Sorting
                query = (sortBy?.ToLower(), sortOrder?.ToLower()) switch
                {
                    ("name", "desc") => query.OrderByDescending(e => e.Name),
                    ("name", _) => query.OrderBy(e => e.Name),

                    ("city", "desc") => query.OrderByDescending(e => e.City),
                    ("city", _) => query.OrderBy(e => e.City),

                    ("state", "desc") => query.OrderByDescending(e => e.State),
                    ("state", _) => query.OrderBy(e => e.State),

                    ("createddate", "desc") => query.OrderByDescending(e => e.CreatedDate),
                    ("createddate", _) => query.OrderBy(e => e.CreatedDate),

                    (_, "desc") => query.OrderByDescending(e => e.EmployeeId),
                    _ => query.OrderBy(e => e.EmployeeId)
                };

                // Total records count
                var totalRecords = await query.CountAsync();

                // Pagination
                var employees = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return Ok(new
                {
                    pageNumber,
                    pageSize,
                    totalRecords,
                    totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize),
                    data = employees
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while filtering employees.",
                    error = ex.Message
                });
            }
        }


        // POST: api/Employee/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var employee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.Email == request.Email && e.ContactNo == request.ContactNo);

                if (employee == null)
                {
                    return Unauthorized(new
                    {
                        message = "Invalid email or password."
                    });
                }

                return Ok(new
                {
                    message = "Login successful.",
                    data = new
                    {
                        employee.EmployeeId,
                        employee.Name,
                        employee.Email,
                        employee.DesignationId,
                        employee.Role
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while logging in.",
                    error = ex.Message
                });
            }
        }



    }
}
