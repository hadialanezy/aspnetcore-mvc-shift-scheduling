using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkAround.Data;
using WorkAround.Models;

namespace WorkAround.Controllers
{
    public class EmployeeIndexViewModel
    {
        public Employee User { get; set; }
        public Workspace Workspace { get; set; }
        public IEnumerable<Shift> Shifts { get; set; }

    }
    public class EmployeeController : Controller
    {
        private readonly UserManager<Employee> _userManager;
        private readonly ApplicationDbContext _context;

        public EmployeeController(UserManager<Employee> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // GET: EmployeeController
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            var viewModel = new EmployeeIndexViewModel
            {
                User = user,
                Workspace = await _context.Workspace.FindAsync(user.WorkspaceId),
                Shifts = await _context.Shift.Where(s => s.Employee.Id == user.Id && s.StartDate.Date >= DateTime.Today)
                    .Include(s => s.Workspace)
                    .OrderBy(s => s.StartDate)
                    .ToListAsync()
            };
            return View(viewModel);
        }

        // GET: EmployeeController/Details/5
        public IActionResult Details(int id)
        {
            return View();
        }


        // GET: EmployeeController/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                NotFound();
            }

            var employee = await _context.Employee.FindAsync(id);
            if (employee == null)
            {
                NotFound();
            }

            return View(employee);
        }

        [HttpPost]
        public async Task<IActionResult> SwapShift(int id)
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            var shift = await _context.Shift.FindAsync(id);
            shift.SwapShift(user.Id);
            _context.Update(shift);
            await _context.SaveChangesAsync();
            Thread.Sleep(5000);
            return RedirectToAction(nameof(Index));
        }


        // POST: EmployeeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Employee employee)
        {
            if (id != employee.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(employee);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (id != employee.Id)
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                return RedirectToAction(nameof(Index));
            }

            return View(employee);
        }

        // GET: EmployeeController/Delete/5
        public async Task <IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employee.FirstOrDefaultAsync(e => e.Id == id);
            if (employee == null)
            {
                return NotFound();
            }
            
            return View(employee);
        }

        // POST: EmployeeController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task <IActionResult> DeleteConfirmed(string id)
        {
            var employee = await _context.Employee.FindAsync(id);
            if (id != employee.Id)
            {
                return NotFound();
            }

            _context.Employee.Remove(employee);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
