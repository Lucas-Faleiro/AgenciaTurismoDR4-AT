using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AgenciaDeTurismo.Models;
using AgenciaDeTurismo.Data;

namespace AgenciaDeTurismo.Pages.ReservaPages;

public class IndexModel : PageModel
{
    private readonly AgenciaDeTurismoContext _context;

    public IndexModel(AgenciaDeTurismoContext context)
    {
        _context = context;
    }

    public IList<Reserva> Reserva { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Reserva = await _context.Reservas
            .Include(r => r.Cliente)
            .Include(r => r.PacoteTuristico)
            .ToListAsync();
    }
}
