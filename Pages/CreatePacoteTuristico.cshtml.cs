using Microsoft.AspNetCore.Authorization;
using AgenciaDeTurismo.Data;
using AgenciaDeTurismo.Models;
using AgenciaDeTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaDeTurismo.Pages
{
    [Authorize]
    public class CreatePacoteTuristicoModel : PageModel
    {
        private readonly AgenciaDeTurismoContext _context;

        public CreatePacoteTuristicoModel(AgenciaDeTurismoContext context)
        {
            _context = context;
        }

        [BindProperty]
        public PacoteTuristico Pacote { get; set; } = new();

        public void OnGet()
        {
            Pacote.DataInicio = DateTime.Today.AddDays(1);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Pacote.DataInicio <= DateTime.Today)
            {
                ModelState.AddModelError("Pacote.DataInicio", "A data de início deve ser a partir de amanhã.");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.PacotesTuristicos.Add(Pacote);
            await _context.SaveChangesAsync();

            var log = LogService.LogsHandler();
            log($"Pacote {Pacote.Id} criado: {Pacote.Titulo} ({Pacote.DataInicio:dd/MM/yyyy}) em {DateTime.Now:dd/MM/yyyy HH:mm}");

            TempData["Mensagem"] = $"Pacote {Pacote.Titulo} cadastrado com sucesso!";
            return RedirectToPage();
        }
    }
}
