using Microsoft.AspNetCore.Mvc;
using homework.application.Entities;
using homework.application.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace homework.application.Features.Example;

[ApiController]
[Route("api/[controller]")]
public class ExampleController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ExampleController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Example
    [HttpGet]
    public async Task<ActionResult<IEnumerable<homework.application.Entities.Example>>> GetExamples()
    {
        return await _context.Examples.ToListAsync();
    }

    // GET: api/Example/5
    [HttpGet("{id}")]
    public async Task<ActionResult<homework.application.Entities.Example>> GetExample(int id)
    {
        var example = await _context.Examples.FindAsync(id);

        if (example == null)
        {
            return NotFound();
        }

        return example;
    }

    // POST: api/Example
    [HttpPost]
    public async Task<ActionResult<homework.application.Entities.Example>> CreateExample(homework.application.Entities.Example example)
    {
        example.CreatedAt = DateTime.UtcNow;
        _context.Examples.Add(example);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetExample), new { id = example.Id }, example);
    }

    // PUT: api/Example/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateExample(int id, homework.application.Entities.Example example)
    {
        if (id != example.Id)
        {
            return BadRequest();
        }

        var existingExample = await _context.Examples.FindAsync(id);
        if (existingExample == null)
        {
            return NotFound();
        }

        existingExample.UserId = example.UserId;
        existingExample.Password = example.Password;
        existingExample.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ExampleExists(id))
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

    // DELETE: api/Example/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteExample(int id)
    {
        var example = await _context.Examples.FindAsync(id);
        if (example == null)
        {
            return NotFound();
        }

        _context.Examples.Remove(example);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ExampleExists(int id)
    {
        return _context.Examples.Any(e => e.Id == id);
    }
}
