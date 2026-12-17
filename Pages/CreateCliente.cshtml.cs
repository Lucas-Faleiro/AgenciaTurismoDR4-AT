using Microsoft.AspNetCore.Authorization;
using AgenciaDeTurismo.Data;
using AgenciaDeTurismo.Models;
using AgenciaDeTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaDeTurismo.Pages
{
    [Authorize]
    public class CreateClienteModel : PageModel
    {
        private readonly AgenciaDeTurismoContext _context;

        public CreateClienteModel(AgenciaDeTurismoContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Cliente Cliente { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Clientes.Add(Cliente);
            await _context.SaveChangesAsync();

            var log = LogService.LogsHandler();
            log($"Cliente {Cliente.Id} criado: {Cliente.Nome} ({Cliente.Email}) em {DateTime.Now:dd/MM/yyyy HH:mm}");

            TempData["Mensagem"] = $"Cliente {Cliente.Nome} cadastrado com sucesso!";
            return RedirectToPage();
        }
    }
}
