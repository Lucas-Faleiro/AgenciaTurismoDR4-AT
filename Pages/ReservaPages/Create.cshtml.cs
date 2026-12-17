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
public class CreateModel : PageModel
{
    private readonly AgenciaDeTurismoContext _context;
    private readonly IReservaService _reservaService;

    public CreateModel(AgenciaDeTurismoContext context, IReservaService reservaService)
    {
        _context = context;
        _reservaService = reservaService;
    }

    [BindProperty]
    public Reserva Reserva { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        await CarregarListasAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (ModelState.IsValid)
        {
            var erro = await _reservaService.ValidarAsync(Reserva);
            if (erro != null)
            {
                ModelState.AddModelError("", erro);
            }
        }

        if (!ModelState.IsValid)
        {
            await CarregarListasAsync();
            return Page();
        }

        Reserva.DataReserva = DateTime.Now;

        _context.Reservas.Add(Reserva);
        await _context.SaveChangesAsync();

        var log = LogService.LogsHandler();
        log($"Reserva {Reserva.Id} criada para {Reserva.NomeTitular} (cliente {Reserva.ClienteId}, pacote {Reserva.PacoteTuristicoId}) em {Reserva.DataReserva:dd/MM/yyyy HH:mm}");

        await _reservaService.VerificarLotacaoAsync(Reserva);

        return RedirectToPage("./Index");
    }

    private async Task CarregarListasAsync()
    {
        ViewData["ClienteId"] = new SelectList(await _context.Clientes.ToListAsync(), "Id", "Nome");
        ViewData["PacoteTuristicoId"] = new SelectList(
            await _context.PacotesTuristicos.Where(p => p.DataInicio > DateTime.Today).ToListAsync(), "Id", "Titulo");
    }
}
