using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaDeTurismo.Pages
{
    public class LoginModel : PageModel
    {
        private const string UsuarioValido = "admin";
        private const string SenhaValida = "admin";

        [BindProperty]
        [Display(Name = "Usuário")]
        [Required(ErrorMessage = "Informe o usuário.")]
        public string Usuario { get; set; } = string.Empty;

        [BindProperty]
        [Display(Name = "Senha")]
        [Required(ErrorMessage = "Informe a senha.")]
        [DataType(DataType.Password)]
        public string Senha { get; set; } = string.Empty;

        [BindProperty]
        public string? ReturnUrl { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (Usuario != UsuarioValido || Senha != SenhaValida)
            {
                ModelState.AddModelError("", "Usuário ou senha inválidos.");
                return Page();
            }

            var claims = new List<Claim> { new(ClaimTypes.Name, Usuario) };
            var identidade = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identidade));

            return LocalRedirect(ReturnUrl ?? "/");
        }
    }
}
