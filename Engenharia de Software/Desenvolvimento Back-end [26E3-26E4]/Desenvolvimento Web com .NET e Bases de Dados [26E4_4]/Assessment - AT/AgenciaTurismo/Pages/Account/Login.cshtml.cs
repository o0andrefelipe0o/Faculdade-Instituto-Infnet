using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace AgenciaTurismo.Pages.Account
{
    // Exercício 12 - Autenticação simples com login e senha definidos no código (sem base de dados).
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private const string UsuarioValido = "admin";

        private const string SenhaValida = "agencia123";

        private readonly LogService _logService;

        public LoginModel(LogService logService)
        {
            _logService = logService;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        // Página protegida que o usuário tentou abrir antes do login (preenchida pelo middleware de autenticação).
        [BindProperty(SupportsGet = true)]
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

            if (Input.Usuario != UsuarioValido || Input.Senha != SenhaValida)
            {
                ModelState.AddModelError(string.Empty, "Usuário ou senha inválidos.");
                _logService.Registrar?.Invoke("Tentativa de login com usuário ou senha inválidos.");
                return Page();
            }

            // Cria a identidade do usuário (claims) e grava o cookie de autenticação.
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, UsuarioValido),
                new Claim(ClaimTypes.Role, "Administrador")
            };

            var identidade = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identidade),
                new AuthenticationProperties { IsPersistent = Input.LembrarMe });

            _logService.Registrar?.Invoke($"Usuário '{UsuarioValido}' entrou no sistema.");

            // Só redireciona para endereços da própria aplicação.
            if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
            {
                return LocalRedirect(ReturnUrl);
            }

            return RedirectToPage("/Index");
        }

        public class InputModel
        {
            [Required(ErrorMessage = "Informe o usuário.")]
            [Display(Name = "Usuário")]
            public string Usuario { get; set; } = string.Empty;

            [Required(ErrorMessage = "Informe a senha.")]
            [DataType(DataType.Password)]
            [Display(Name = "Senha")]
            public string Senha { get; set; } = string.Empty;

            [Display(Name = "Manter conectado")]
            public bool LembrarMe { get; set; }
        }
    }
}
