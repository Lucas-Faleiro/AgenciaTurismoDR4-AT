using System.ComponentModel.DataAnnotations;
using AgenciaDeTurismo.Data;
using AgenciaDeTurismo.Models;
using AgenciaDeTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgenciaDeTurismo.Pages
{
    public class CalculoReservaModel : PageModel
    {
        private readonly AgenciaDeTurismoContext _context;

        public CalculoReservaModel(AgenciaDeTurismoContext context)
        {
            _context = context;
        }

        [BindProperty]
        [Display(Name = "Pacote")]
        [Required(ErrorMessage = "Escolha um pacote.")]
        public int? PacoteId { get; set; }

        [BindProperty]
        [Display(Name = "Quantidade de dias")]
        [Required(ErrorMessage = "Informe a quantidade de dias.")]
        [Range(1, 60, ErrorMessage = "A quantidade de dias deve ser entre 1 e 60.")]
        public int? Dias { get; set; }

        public PacoteTuristico? PacoteSelecionado { get; set; }

        public decimal? Total { get; set; }

        public async Task OnGetAsync()
        {
            await CarregarPacotesAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await CarregarPacotesAsync();

            if (!ModelState.IsValid || PacoteId is null || Dias is null)
            {
                return Page();
            }

            PacoteSelecionado = await _context.PacotesTuristicos.FindAsync(PacoteId.Value);
            if (PacoteSelecionado == null)
            {
                ModelState.AddModelError(nameof(PacoteId), "Pacote não encontrado.");
                return Page();
            }

            Total = PacoteTuristicoService.CalculateTotal(Dias.Value, PacoteSelecionado.Preco);

            return Page();
        }

        private async Task CarregarPacotesAsync()
        {
            ViewData["PacoteId"] = new SelectList(await _context.PacotesTuristicos.ToListAsync(), "Id", "Titulo");
        }
    }
}
