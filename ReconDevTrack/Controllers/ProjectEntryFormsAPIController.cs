using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReconDevTrack.Data;
using ReconDevTrack.Models;

namespace ReconDevTrack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectEntryFormsAPIController : ControllerBase
    {
        private readonly ReconDevTrackDbContext _context;

        public ProjectEntryFormsAPIController(ReconDevTrackDbContext context)
        {
            _context = context;
        }

        // GET: api/ProjectEntryFormsAPI
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProjectEntryForm>>> GetProjectLists()
        {
          if (_context.ProjectLists == null)
          {
              return NotFound();
          }
            return await _context.ProjectLists.ToListAsync();
        }

        // GET: api/ProjectEntryFormsAPI/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectEntryForm>> GetProjectEntryForm(Guid id)
        {
          if (_context.ProjectLists == null)
          {
              return NotFound();
          }
            var projectEntryForm = await _context.ProjectLists.FindAsync(id);

            if (projectEntryForm == null)
            {
                return NotFound();
            }

            return projectEntryForm;
        }

        // PUT: api/ProjectEntryFormsAPI/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProjectEntryForm(Guid id, ProjectEntryForm projectEntryForm)
        {
            if (id != projectEntryForm.ProjectId)
            {
                return BadRequest();
            }

            _context.Entry(projectEntryForm).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProjectEntryFormExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/ProjectEntryFormsAPI
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ProjectEntryForm>> PostProjectEntryForm(ProjectEntryForm projectEntryForm)
        {
          if (_context.ProjectLists == null)
          {
              return Problem("Entity set 'ReconDevTrackDbContext.ProjectLists'  is null.");
          }
            _context.ProjectLists.Add(projectEntryForm);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetProjectEntryForm", new { id = projectEntryForm.ProjectId }, projectEntryForm);
        }

        // DELETE: api/ProjectEntryFormsAPI/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProjectEntryForm(Guid id)
        {
            if (_context.ProjectLists == null)
            {
                return NotFound();
            }
            var projectEntryForm = await _context.ProjectLists.FindAsync(id);
            if (projectEntryForm == null)
            {
                return NotFound();
            }

            _context.ProjectLists.Remove(projectEntryForm);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProjectEntryFormExists(Guid id)
        {
            return (_context.ProjectLists?.Any(e => e.ProjectId == id)).GetValueOrDefault();
        }
    }
}
