using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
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

        public AdminApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: adminApi/shift
        [HttpGet]
        [Route("shift")]
        public async Task<ActionResult<IEnumerable<Shift>>> GetShifts()
        {
            return Ok(await _context.Shift.ToListAsync());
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
                _context.Update(shift);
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
    }
}
