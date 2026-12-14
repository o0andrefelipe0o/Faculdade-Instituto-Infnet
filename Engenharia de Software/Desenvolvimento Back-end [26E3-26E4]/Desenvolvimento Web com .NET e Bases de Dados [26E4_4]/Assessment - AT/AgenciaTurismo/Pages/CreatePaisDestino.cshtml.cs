using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Pages
{
    // Exercício 6 - Cadastro de entidade com objeto complexo (evolução do CreateCountry do TP2):
    // o InputModel encapsula os campos do formulário e, depois de validado, vira um objeto PaisDestino gravado com EF Core.
    [Authorize]
    public class CreatePaisDestinoModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;

        private readonly LogService _logService;

        public CreatePaisDestinoModel(AgenciaTurismoContext context, LogService logService)
        {
            _context = context;
            _logService = logService;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public PaisDestino? PaisCadastrado { get; set; }

        public List<PaisDestino> Paises { get; set; } = new();

        public async Task OnGetAsync()
        {
            await CarregarPaisesAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            string nome = Input.Nome?.Trim() ?? string.Empty;
            string codigo = Input.CodigoIso?.Trim().ToUpperInvariant() ?? string.Empty;

            // Validações que dependem do banco: não permite país ou código repetido.
            if (!string.IsNullOrWhiteSpace(nome) &&
                await _context.PaisesDestino.AnyAsync(p => EF.Functions.Collate(p.Nome, "NOCASE") == nome))
            {
                ModelState.AddModelError("Input.Nome", "Este país já está cadastrado.");
            }

            if (!string.IsNullOrWhiteSpace(codigo) &&
                await _context.PaisesDestino.AnyAsync(p => p.CodigoIso == codigo))
            {
                ModelState.AddModelError("Input.CodigoIso", "Este código ISO já pertence a outro país.");
            }

            if (!ModelState.IsValid)
            {
                await CarregarPaisesAsync();
                return Page();
            }

            // Cria a instância de PaisDestino a partir do InputModel.
            var pais = new PaisDestino
            {
                Nome = nome,
                CodigoIso = codigo
            };

            await _context.PaisesDestino.AddAsync(pais);
            await _context.SaveChangesAsync();

            _logService.Registrar?.Invoke($"País de destino '{pais.Nome}' ({pais.CodigoIso}) cadastrado.");

            PaisCadastrado = pais;

            // Limpa o formulário para um novo cadastro.
            ModelState.Clear();
            Input = new InputModel();

            await CarregarPaisesAsync();
            return Page();
        }

        private async Task CarregarPaisesAsync()
        {
            Paises = await _context.PaisesDestino
                .OrderBy(p => p.Nome)
                .ToListAsync();
        }

        public class InputModel
        {
            [Required(ErrorMessage = "Este campo é obrigatório.")]
            [MinLength(3, ErrorMessage = "Este campo deve ter no mínimo 3 caracteres.")]
            [StringLength(100, ErrorMessage = "Este campo deve ter no máximo 100 caracteres.")]
            [Display(Name = "Nome do país")]
            public string Nome { get; set; } = string.Empty;

            [Required(ErrorMessage = "Este campo é obrigatório.")]
            [StringLength(2, MinimumLength = 2, ErrorMessage = "Este campo deve ter exatamente 2 caracteres.")]
            [RegularExpression("^[A-Za-z]{2}$", ErrorMessage = "Use apenas letras (ex.: BR, PT, FR).")]
            [Display(Name = "Código ISO (2 letras)")]
            public string CodigoIso { get; set; } = string.Empty;
        }
    }
}
