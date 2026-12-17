using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AgenciaDeTurismo.Models;
using AgenciaDeTurismo.Data;
using AgenciaDeTurismo.Services;

namespace AgenciaDeTurismo.Pages.ReservaPages;

[Authorize]
public class EditModel : PageModel
{
    private readonly AgenciaDeTurismoContext _context;
    private readonly IReservaService _reservaService;

    public EditModel(AgenciaDeTurismoContext context, IReservaService reservaService)
    {
        _context = context;
        _reservaService = reservaService;
    }

    public Reserva Reserva { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reserva = await _context.Reservas.FindAsync(id);
        if (reserva == null)
        {
            return NotFound();
        }

        Reserva = reserva;
        await CarregarListasAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reserva = await _context.Reservas.FindAsync(id);
        if (reserva == null)
        {
            return NotFound();
        }

        if (await TryUpdateModelAsync(reserva, "Reserva", r => r.NomeTitular, r => r.ClienteId, r => r.PacoteTuristicoId))
        {
            var erro = await _reservaService.ValidarAsync(reserva);
            if (erro == null)
            {
                await _context.SaveChangesAsync();
                await _reservaService.VerificarLotacaoAsync(reserva);
                return RedirectToPage("./Index");
            }

            ModelState.AddModelError("", erro);
        }

        Reserva = reserva;
        await CarregarListasAsync();
        return Page();
    }

    private async Task CarregarListasAsync()
    {
        ViewData["ClienteId"] = new SelectList(await _context.Clientes.ToListAsync(), "Id", "Nome");
        ViewData["PacoteTuristicoId"] = new SelectList(await _context.PacotesTuristicos.ToListAsync(), "Id", "Titulo");
    }
}
