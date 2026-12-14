using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages.Account
{
    // Exercício 12 - Encerra a sessão removendo o cookie de autenticação.
    public class LogoutModel : PageModel
    {
        private readonly LogService _logService;

        public LogoutModel(LogService logService)
        {
            _logService = logService;
        }

        public IActionResult OnGet()
        {
            return RedirectToPage("/Index");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            string? usuario = User.Identity?.Name;

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            if (usuario != null)
            {
                _logService.Registrar?.Invoke($"Usuário '{usuario}' saiu do sistema.");
            }

            return RedirectToPage("/Index");
        }
    }
}
