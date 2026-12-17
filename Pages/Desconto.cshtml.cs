using System.ComponentModel.DataAnnotations;
using AgenciaDeTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaDeTurismo.Pages
{
    public class DescontoModel : PageModel
    {
        [BindProperty]
        [Display(Name = "Preço da diária")]
        [Required(ErrorMessage = "Informe o preço da diária.")]
        [Range(0.01, 1000000, ErrorMessage = "Informe um preço maior que zero.")]
        public decimal? Preco { get; set; }

        public decimal? PrecoComDesconto { get; set; }

        public decimal? ValorDesconto { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid || Preco is null)
            {
                return Page();
            }

            CalculateDelegate calcular = PacoteTuristicoService.TenPercentDiscount;

            PrecoComDesconto = calcular(Preco.Value);
            ValorDesconto = Preco.Value - PrecoComDesconto;

            return Page();
        }
    }
}
