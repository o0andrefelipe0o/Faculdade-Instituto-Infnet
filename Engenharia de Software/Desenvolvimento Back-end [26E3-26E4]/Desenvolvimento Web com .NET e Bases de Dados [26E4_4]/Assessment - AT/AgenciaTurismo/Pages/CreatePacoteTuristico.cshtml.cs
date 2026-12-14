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
    // Exercício 5 (objetivo 2) - Cadastro de PacoteTuristico: o nome do pacote deve ter pelo menos 3 caracteres.
    [Authorize]
    public class CreatePacoteTuristicoModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;

        private readonly IPacoteService _pacoteService;

        public CreatePacoteTuristicoModel(AgenciaTurismoContext context, IPacoteService pacoteService)
        {
            _context = context;
            _pacoteService = pacoteService;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public List<PaisDestino> Paises { get; set; } = new();

        public async Task OnGetAsync()
        {
            await CarregarDestinosAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Validações customizadas com ModelState.AddModelError (mesmo recurso do TP2 - exercício 12).
            if (!string.IsNullOrWhiteSpace(Input.Titulo) && Input.Titulo.Trim().Length < 3)
            {
                ModelState.AddModelError("Input.Titulo", "O nome do pacote deve ter pelo menos 3 caracteres (sem contar espaços).");
            }

            if (Input.DataInicio.HasValue && Input.DataInicio.Value.Date <= DateTime.Today)
            {
                ModelState.AddModelError("Input.DataInicio", "A data de início deve ser uma data futura.");
            }

            // Regra de negócio: um pacote pode incluir vários destinos, mas precisa ter pelo menos um.
            if (Input.DestinosIds.Count == 0)
            {
                ModelState.AddModelError("Input.DestinosIds", "Selecione pelo menos um destino.");
            }

            if (!ModelState.IsValid)
            {
                await CarregarDestinosAsync();
                return Page();
            }

            // Os dados validados do InputModel são encapsulados em uma instância da entidade.
            var pacote = new PacoteTuristico
            {
                Titulo = Input.Titulo.Trim(),
                DataInicio = Input.DataInicio!.Value.Date,
                QuantidadeDias = Input.QuantidadeDias!.Value,
                CapacidadeMaxima = Input.CapacidadeMaxima!.Value,
                Preco = Input.Preco!.Value
            };

            await _pacoteService.CreateAsync(pacote, Input.DestinosIds);

            TempData["Mensagem"] = $"Pacote '{pacote.Titulo}' cadastrado com sucesso.";

            return RedirectToPage("/Index");
        }

        private async Task CarregarDestinosAsync()
        {
            Paises = await _context.PaisesDestino
                .Include(p => p.Cidades)
                .OrderBy(p => p.Nome)
                .ToListAsync();
        }

        public class InputModel
        {
            [Required(ErrorMessage = "Este campo é obrigatório.")]
            [MinLength(3, ErrorMessage = "O nome do pacote deve ter pelo menos 3 caracteres.")]
            [StringLength(100, ErrorMessage = "Este campo deve ter no máximo 100 caracteres.")]
            [Display(Name = "Nome do pacote")]
            public string Titulo { get; set; } = string.Empty;

            [Required(ErrorMessage = "Informe a data de início.")]
            [DataType(DataType.Date)]
            [Display(Name = "Data de início")]
            public DateTime? DataInicio { get; set; }

            [Required(ErrorMessage = "Informe a quantidade de dias.")]
            [Range(1, 60, ErrorMessage = "A duração deve estar entre 1 e 60 dias.")]
            [Display(Name = "Quantidade de dias")]
            public int? QuantidadeDias { get; set; }

            [Required(ErrorMessage = "Informe a capacidade máxima.")]
            [Range(1, 500, ErrorMessage = "A capacidade deve estar entre 1 e 500 participantes.")]
            [Display(Name = "Capacidade máxima (participantes)")]
            public int? CapacidadeMaxima { get; set; }

            [Required(ErrorMessage = "Informe o valor da diária.")]
            [Range(0.01, 100000, ErrorMessage = "Informe uma diária entre R$ 0,01 e R$ 100.000,00.")]
            [Display(Name = "Preço da diária (R$)")]
            public decimal? Preco { get; set; }

            [Display(Name = "Destinos")]
            public List<int> DestinosIds { get; set; } = new();
        }
    }
}
