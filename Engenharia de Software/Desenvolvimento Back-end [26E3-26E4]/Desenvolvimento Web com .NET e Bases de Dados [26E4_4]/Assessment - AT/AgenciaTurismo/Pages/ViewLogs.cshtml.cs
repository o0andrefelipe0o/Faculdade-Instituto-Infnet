using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Pages
{
    // Exercício 2 - Exibe o resultado do multicast delegate: o que foi gravado em memória (LogToMemory)
    // e no arquivo (LogToFile). O LogToConsole aparece na janela de console da aplicação.
    [Authorize]
    public class ViewLogsModel : PageModel
    {
        private readonly LogService _logService;

        public ViewLogsModel(LogService logService)
        {
            _logService = logService;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public IReadOnlyList<string> LogsEmMemoria { get; set; } = new List<string>();

        public List<string> LinhasDoArquivo { get; set; } = new();

        public string CaminhoArquivo { get; set; } = string.Empty;

        public void OnGet()
        {
            CarregarLogs();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                CarregarLogs();
                return Page();
            }

            // Uma única chamada executa LogToConsole, LogToFile e LogToMemory.
            _logService.Registrar?.Invoke($"Mensagem manual de {User.Identity?.Name}: {Input.Mensagem.Trim()}");

            TempData["Mensagem"] = "Mensagem registrada no console, no arquivo e na memória.";

            return RedirectToPage();
        }

        private void CarregarLogs()
        {
            LogsEmMemoria = _logService.LogsEmMemoria.Reverse().ToList();
            LinhasDoArquivo = _logService.LerUltimasLinhasDoArquivo(15);
            LinhasDoArquivo.Reverse();
            CaminhoArquivo = _logService.CaminhoRelativo;
        }

        public class InputModel
        {
            [Required(ErrorMessage = "Este campo é obrigatório.")]
            [MinLength(3, ErrorMessage = "Este campo deve ter no mínimo 3 caracteres.")]
            [StringLength(200, ErrorMessage = "Este campo deve ter no máximo 200 caracteres.")]
            [Display(Name = "Mensagem de log")]
            public string Mensagem { get; set; } = string.Empty;
        }
    }
}
