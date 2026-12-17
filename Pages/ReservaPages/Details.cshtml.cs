using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AgenciaDeTurismo.Models;
using AgenciaDeTurismo.Data;

namespace AgenciaDeTurismo.Pages.ReservaPages;

public class DetailsModel : PageModel
{
    private readonly AgenciaDeTurismoContext _context;

    public DetailsModel(AgenciaDeTurismoContext context)
    {
        _context = context;
    }

    public Reserva Reserva { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reserva = await _context.Reservas
            .Include(r => r.Cliente)
            .Include(r => r.PacoteTuristico)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (reserva == null)
        {
            return NotFound();
        }

        Reserva = reserva;
        return Page();
    }
}
