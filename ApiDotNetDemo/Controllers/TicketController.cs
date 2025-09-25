using ApiDotNetDemo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiDotNetDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TicketController : ControllerBase
    {
        private readonly DeviceManagementContext _context;

        public TicketController(DeviceManagementContext context)
        {
            _context = context;
        }

        // GET: api/ticket
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ticket>>> GetAll()
        {
            return await _context.Tickets.ToListAsync();
        }

        // GET: api/ticket/T001
        [HttpGet("{id}")]
        public async Task<ActionResult<Ticket>> GetById(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);

            if (ticket == null)
                return NotFound();

            return ticket;
        }

        // POST: api/ticket
        [HttpPost]
        public async Task<ActionResult<Ticket>> Create([FromBody] Ticket ticket)
        {   
            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = ticket.TicketID }, ticket);
        }

        // GET: api/ticket/employee/E001/device/D001
        [HttpGet("employee/{employeeId}/device/{deviceId}")]
        public async Task<ActionResult<IEnumerable<Ticket>>> GetByEmployeeAndDevice(string employeeId, string deviceId)
        {
            var ticket = await _context.Tickets
                .Where(t => t.EmployeeID == employeeId && t.DeviceCode == deviceId).ToListAsync();

            if (ticket == null)
                return NotFound();

            return ticket;
        }


        // PUT: api/ticket/T001
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] Ticket updatedTicket)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
                return NotFound();

            // Cập nhật các field
            ticket.EmployeeID = updatedTicket.EmployeeID ?? ticket.EmployeeID;
            ticket.DeviceCode = updatedTicket.DeviceCode ?? ticket.DeviceCode;
            //ticket.DeviceType = updatedTicket.DeviceType ?? ticket.DeviceType;
            //ticket.Status = updatedTicket.Status ?? ticket.Status;
            ticket.Description = updatedTicket.Description ?? ticket.Description;
            ticket.AssignedIT = updatedTicket.AssignedIT ?? ticket.AssignedIT;
            ticket.ClosedAt = updatedTicket.ClosedAt ?? ticket.ClosedAt;
            ticket.ITNote = updatedTicket.ITNote ?? ticket.ITNote;
            ticket.RepairDetail = updatedTicket.RepairDetail ?? ticket.RepairDetail;
            ticket.AdminConfirm = updatedTicket.AdminConfirm ?? ticket.AdminConfirm;
            ticket.TempDevice = updatedTicket.TempDevice ?? ticket.TempDevice;
            ticket.UserConfirm = updatedTicket.UserConfirm ?? ticket.UserConfirm;

            _context.Tickets.Update(ticket);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/ticket/T001
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
                return NotFound();

            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
