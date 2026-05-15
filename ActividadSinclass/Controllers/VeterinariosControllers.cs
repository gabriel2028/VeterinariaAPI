using ActividadSinclass.Data;
using ActividadSinclass.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ActividadSinclass.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VeterinariosController : ControllerBase
    {
        private readonly VeterinariaContext _context;

        public VeterinariosController(VeterinariaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Veterinario>>> GetVeterinarios()
        {
            return await _context.Veterinarios.Include(v => v.Mascotas).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Veterinario>> GetVeterinario(int id)
        {
            var vet = await _context.Veterinarios.Include(v => v.Mascotas)
                                                 .FirstOrDefaultAsync(v => v.Id == id);
            if (vet == null) return NotFound();
            return vet;
        }

        [HttpPost]
        public async Task<ActionResult<Veterinario>> PostVeterinario(Veterinario veterinario)
        {
            _context.Veterinarios.Add(veterinario);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetVeterinario), new { id = veterinario.Id }, veterinario);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutVeterinario(int id, Veterinario veterinario)
        {
            if (id != veterinario.Id) return BadRequest();
            _context.Entry(veterinario).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVeterinario(int id)
        {
            var vet = await _context.Veterinarios.FindAsync(id);
            if (vet == null) return NotFound();
            _context.Veterinarios.Remove(vet);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}