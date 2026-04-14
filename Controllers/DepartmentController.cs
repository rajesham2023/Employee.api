using Employee.api.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Employee.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly EmployeeDbContext _context;
        public DepartmentController(EmployeeDbContext context)
        {
            _context = context;
        }
        [HttpGet("GetAll")]        
        public IActionResult GetAllDepartments()
        {
            var _deplist = _context.Departments.ToList();
            return Ok(_deplist);
        }
        [HttpPost("Add")]
        public IActionResult AddDepartment([FromBody]Department dept)
        {
            bool exists = _context.Departments.Any(d=>d.Name.ToLower() == dept.Name.ToLower());
            if (exists)
            {
                return BadRequest("Department Already Exist");
            }
            _context.Departments.Add(dept);
            _context.SaveChanges();
            return Created("Department Added Successfully",dept);
        }

        [HttpPut("Update")]
        public IActionResult UpdateDepartment([FromBody] Department dept)
        {
            var existingdep = _context.Departments.Find(dept.DepartmentId);
            if (existingdep==null)
            {
                return NotFound("Department Not found");
            }
            existingdep.Name = dept.Name;
            existingdep.IsActive= dept.IsActive;            
            _context.SaveChanges();
            //return Ok("Department Update Successfully");
            return Created("Department Update Successfully",dept);
        }
        [HttpDelete("Delete/{id}")]
        public IActionResult DeleteDepartment(int id)
        {
            var existingdep = _context.Departments.Find(id);
            if (existingdep == null)
            {
                return NotFound("Department Not found");
            }
            _context.Departments.Remove(existingdep);
            _context.SaveChanges();
            return Created("Department Deleted Successfully", existingdep);
        }

    }
}
