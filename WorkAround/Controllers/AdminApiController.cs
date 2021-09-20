using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WorkAround.Controllers.Requests;
using WorkAround.Data;
using WorkAround.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WorkAround.Controllers
{
    [Route("[controller]")]
    [ApiConventionType(typeof(DefaultApiConventions))]
    [ApiController]
    public class AdminApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Employee> _userManager;

        public AdminApiController(ApplicationDbContext context, UserManager<Employee> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: adminApi/shift
        [HttpGet]
        [Route("shift")]
        public async Task<ActionResult<IEnumerable<Shift>>> GetShifts()
        {
            return Ok(await _context.Shift.ToListAsync());
        }

        // GET: adminApi/shift/workspace/1
        [HttpGet]
        [Route("shift/workspace/{workspaceId:int}")]
        public async Task<ActionResult<IEnumerable<Shift>>> GetShiftsFromWorkspace(int workspaceId)
        {
            return Ok(await _context.Shift.Where(s => s.WorkspaceId == workspaceId).ToListAsync());
        }

        // GET adminApi/shift/1
        [HttpGet]
        [Route(("shift/{id:int}"))]
        public async Task<ActionResult<Shift>> GetOneShift(int id)
        {
            return Ok(await _context.Shift.FindAsync(id));
        }

        // POST adminApi/shift
        [HttpPost]
        [Route(("shift"))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult> CreateShift(Shift shift)
        {
            await _context.Shift.AddAsync(shift);
            await _context.SaveChangesAsync();
            return Ok(shift);
        }

        // PUT adminApi/shift/
        [HttpPut]
        [Route(("shift"))]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<Shift>> EditShift(Shift shift)
        {
            try {
                _context.Shift.Update(shift);
                await _context.SaveChangesAsync();
            } catch {
                return NotFound();
            }
            return Ok(shift);
        }

        // DELETE adminApi/shift/1
        [HttpDelete]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [Route("shift/{id:int}")]
        public async Task<ActionResult> DeleteShift(int id)
        {
            var shift = await _context.Shift.FindAsync(id);
            if (shift == null) {
                return NotFound();
            }
            _context.Shift.Remove(shift);
            await _context.SaveChangesAsync();
            return NoContent();
        }


        // GET: adminApi/employee/1
        [HttpGet]
        [Route("employee/{workspaceId:int}")]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees(int workspaceId)
        {
            return Ok(await _context.Employee.Where(e => e.WorkspaceId == workspaceId).ToListAsync());
        }

        // GET adminApi/employee/id
        [HttpGet]
        [Route(("employee/{id}"))]
        public async Task<ActionResult<Employee>> GetOneEmployee(string id)
        {
            return Ok(await _context.Employee.FindAsync(id));
        }

        // POST adminApi/employee
        [HttpPost]
        [Route(("employee"))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult> CreateEmployee(CreateEmployeeRequest employee)
        {
           
            const string password = "Academy2!";
            var ph = new PasswordHasher<Employee>(); 

            var newEmployee = new Employee
            {
                Name = employee.Name,
                UserName = employee.Email,
                NormalizedUserName = employee.Email.ToUpper(),
                WorkspaceId = employee.WorkspaceId,
                Role = employee.Role,
                Email = employee.Email,
                EmailConfirmed = true,
                NormalizedEmail = employee.Email.ToUpper(),
                PhoneNumber = employee.PhoneNumber
            };
            var hash = ph.HashPassword(newEmployee, password);
            newEmployee.PasswordHash = hash;

            await _context.Employee.AddAsync(newEmployee);
            await _context.SaveChangesAsync();
            return Ok(newEmployee);
        }

        // 
        // PUT adminApi/employee/id
        [HttpPut]
        [Route(("employee/{id}"))]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<Employee>> EditEmployee(string id, UpdateEmployeeRequest updatedEmployee)
        {

            var employee = await _context.Employee.FindAsync(id);
            if (employee == null) {
                return NotFound();
            }

            employee.Name = updatedEmployee.Name;
            employee.WorkspaceId = updatedEmployee.WorkspaceId;
            employee.Role = updatedEmployee.Role;
            
            try {
                _context.Employee.Update(employee);
                await _context.SaveChangesAsync();
            } catch {
                return NotFound();
            }
            return Ok(employee);
        }

        // DELETE adminApi/employee/id
        [HttpDelete]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [Route("employee/{id}")]
        public async Task<ActionResult> DeleteEmployee(string id)
        {
            var employee = await _context.Employee.FindAsync(id);
            if (employee == null) {
                return NotFound();
            }

            var shifts = await _context.Shift.Where(s => s.EmployeeId == id).ToListAsync();
            foreach (var shift in shifts)
            {
                shift.EmployeeId = null;
                _context.Shift.Update(shift);
                await _context.SaveChangesAsync();
            }
            _context.Employee.Remove(employee);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
