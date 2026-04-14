using Employee.api.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly EmployeeDbContext _context;
        public DashboardController(EmployeeDbContext context)
        {
            _context = context;
        }


        [HttpGet("GetDashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            try
            {
                DashboardModel model = new DashboardModel();
                model.DepartmentCount =  _context.Departments.Count();
                model.DesignationCount = _context.Designations.Count();
                model.EmployeeCount = _context.Employees.Count();
                return Ok(model);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while fetching Dashboard.",
                    error = ex.Message
                });
            }
        }



    }
}
