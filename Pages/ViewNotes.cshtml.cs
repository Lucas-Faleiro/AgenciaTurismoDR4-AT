using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaDeTurismo.Pages
{
    public class ViewNotesModel : PageModel
    {
        private readonly string _pasta = Path.Combine("wwwroot", "files");

        [BindProperty]
        [Required(ErrorMessage = "Escreva o conteúdo da anotação.")]
        public string Conteudo { get; set; } = "";

        public List<string> Arquivos { get; set; } = new();

        public string? ArquivoSelecionado { get; set; }

        public string? ConteudoSelecionado { get; set; }

        public void OnGet(string? arquivo)
        {
            CarregarArquivos();

            if (arquivo != null && Arquivos.Contains(arquivo))
            {
                ArquivoSelecionado = arquivo;
                ConteudoSelecionado = System.IO.File.ReadAllText(Path.Combine(_pasta, arquivo));
            }
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                CarregarArquivos();
                return Page();
            }

            Directory.CreateDirectory(_pasta);

            var nome = $"nota_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            System.IO.File.WriteAllText(Path.Combine(_pasta, nome), Conteudo);

            return RedirectToPage(new { arquivo = nome });
        }

        private void CarregarArquivos()
        {
            Directory.CreateDirectory(_pasta);

            Arquivos = Directory.GetFiles(_pasta, "*.txt")
                .Select(f => Path.GetFileName(f))
                .ToList();
        }
    }
}
