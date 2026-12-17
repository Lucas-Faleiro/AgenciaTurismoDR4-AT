using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AgenciaDeTurismo.Models;
using AgenciaDeTurismo.Data;
using AgenciaDeTurismo.Services;
using Microsoft.AspNetCore.Authorization;

namespace AgenciaDeTurismo.Pages.ReservaPages;

[Authorize]
public class DeleteModel : PageModel
{
    private readonly AgenciaDeTurismoContext _context;

    public DeleteModel(AgenciaDeTurismoContext context)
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

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reserva = await _context.Reservas.FindAsync(id);
        if (reserva != null)
        {
            reserva.DeletedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            var log = LogService.LogsHandler();
            log($"Reserva {reserva.Id} de {reserva.NomeTitular} excluída em {reserva.DeletedAt:dd/MM/yyyy HH:mm}");
        }

        return RedirectToPage("./Index");
    }
}
