using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WorkAround.Data;
using WorkAround.Models;

namespace WorkAround.Controllers
{
    public class AppointmentData
    {
        public int ? Id { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; } = null;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
    public class WorkspaceIndexViewModel
    {
        public Workspace Workspace { get; set; }
        public IEnumerable<Employee> Employees { get; set; }
        public IEnumerable<Shift> Shifts { get; set; }

    }

    public class DetailsViewModel
    {
        public Shift Shift { get; set; }
        public Workspace Workspace { get; set; }
        public Employee Employee { get; set; }
        
    }
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<Employee> _userManager;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context, UserManager<Employee> userManager)
        {
            _logger = logger;
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            if (user == null)
                return View();
            var userShifts = _context.Shift.Where(s => s.EmployeeId == user.Id).Select(s => s.StartDate.Day);
            var viewModel = new WorkspaceIndexViewModel() {
                    Workspace = await _context.Workspace.FindAsync(user.WorkspaceId),
                    Shifts = await _context.Shift.Where(s => s.WorkspaceId == user.WorkspaceId 
                                                             && (s.EmployeeId == null || s.PreviouslyTaken) 
                                                             && s.StartDate.Date > DateTime.Today
                                                             && !userShifts.Contains(s.StartDate.Day))
                        .OrderBy(s => s.StartDate).ToListAsync(),
                    Employees = await _context.Employee.Where(e => e.WorkspaceId == user.WorkspaceId).ToListAsync()
                };

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) {
                return NotFound();
            }
            var shift = await _context.Shift
                .Include(s => s.Employee)
                .Include(s => s.Workspace)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (shift == null) {
                return NotFound();
            }

            var viewModel = new DetailsViewModel
            {
                Workspace = shift.Workspace,
                Employee = shift.Employee,
                Shift = shift
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> TakeShift(int id)
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            var shift = await _context.Shift.FindAsync(id);
            if (shift.EmployeeId == null || shift.PreviouslyTaken)
            {
                shift.TakeShift(user.Id);
                _context.Update(shift);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            else
            {
                return NotFound();
            }
        }

        public async Task<IActionResult> Calendar()
        {
            ViewBag.appointments = await GetScheduleData();
            ViewBag.workDays = new int[] { 1, 2, 3, 4, 5, 6 };
            return View();
        }

        public async Task<List<AppointmentData>> GetScheduleData()
        {
            List<AppointmentData> appData = new List<AppointmentData>();
            var user = await _userManager.GetUserAsync(HttpContext.User);
            var userShifts = _context.Shift.Where(s => s.EmployeeId == user.Id).Select(s => s.StartDate.Day);
            List<Shift> shifts = new(await _context.Shift.Where(s => s.WorkspaceId == user.WorkspaceId
                                                                     && (s.EmployeeId == null || s.PreviouslyTaken)
                                                                     && s.StartDate.Date > DateTime.Today
                                                                     && !userShifts.Contains(s.StartDate.Day)).OrderBy(s => s.StartDate).ToListAsync());
            foreach (var shift in shifts)
            {
                appData.Add(new AppointmentData {
                    Id = shift.Id,
                    Subject = shift.Type.ToString(),
                    StartTime = shift.StartDate,
                    EndTime = shift.EndDate
                });
            }
            return appData;
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
