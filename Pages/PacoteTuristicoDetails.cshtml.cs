using AgenciaDeTurismo.Data;
using AgenciaDeTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaDeTurismo.Pages
{
    public class PacoteTuristicoDetailsModel : PageModel
    {
        private readonly AgenciaDeTurismoContext _context;

        public PacoteTuristicoDetailsModel(AgenciaDeTurismoContext context)
        {
            _context = context;
        }

        public PacoteTuristico Pacote { get; set; } = new();

        public int VagasOcupadas { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var pacote = await _context.PacotesTuristicos
                .Include(p => p.CidadesDestino)
                    .ThenInclude(c => c.PaisDestino)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pacote == null)
            {
                return NotFound();
            }

            Pacote = pacote;
            VagasOcupadas = await _context.Reservas.CountAsync(r => r.PacoteTuristicoId == id);
            return Page();
        }
    }
}
