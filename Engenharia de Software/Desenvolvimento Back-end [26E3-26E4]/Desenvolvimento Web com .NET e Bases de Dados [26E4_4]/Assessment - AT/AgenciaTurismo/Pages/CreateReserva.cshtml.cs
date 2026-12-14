using AgenciaTurismo.Data;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Pages
{
    // Exercício 5 (objetivo 1) - Cadastro de Reserva com model binding e validação (ModelState.IsValid).
    [Authorize]
    public class CreateReservaModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;

        private readonly IReservaService _reservaService;

        public CreateReservaModel(AgenciaTurismoContext context, IReservaService reservaService)
        {
            _context = context;
            _reservaService = reservaService;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public SelectList Clientes { get; set; } = null!;

        public SelectList Pacotes { get; set; } = null!;

        // Permite chegar com o pacote já selecionado a partir do catálogo (ex.: /CreateReserva?pacoteId=2).
        public async Task OnGetAsync(int? pacoteId)
        {
            Input.PacoteTuristicoId = pacoteId;

            await CarregarListasAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // 1) Validação das Data Annotations do InputModel.
            if (!ModelState.IsValid)
            {
                await CarregarListasAsync();
                return Page();
            }

            // 2) Regras de negócio (data futura, vagas, reserva duplicada) verificadas no serviço.
            var resultado = await _reservaService.CreateAsync(
                Input.ClienteId!.Value,
                Input.PacoteTuristicoId!.Value,
                Input.ContatoEmergencia);

            if (!resultado.Sucesso)
            {
                // O erro de regra de negócio é exibido junto ao campo correspondente, na própria página.
                ModelState.AddModelError(resultado.Campo, resultado.Mensagem);
                await CarregarListasAsync();
                return Page();
            }

            TempData["Mensagem"] = resultado.Mensagem;

            if (resultado.CapacidadeAtingida)
            {
                TempData["Alerta"] = "Esta reserva ocupou a última vaga: o pacote atingiu a capacidade máxima e novas reservas serão bloqueadas.";
            }

            return RedirectToPage("/ReservaDetails", new { id = resultado.Reserva!.Id });
        }

        private async Task CarregarListasAsync()
        {
            var clientes = await _context.Clientes
                .Where(c => c.DeletedAt == null)
                .OrderBy(c => c.Nome)
                .ToListAsync();

            Clientes = new SelectList(clientes, "Id", "Nome");

            var pacotes = await _context.PacotesTuristicos
                .Include(p => p.Reservas)
                .OrderBy(p => p.DataInicio)
                .ToListAsync();

            // O texto de cada opção mostra a data e as vagas, mas a validação final é feita no servidor.
            var opcoes = pacotes.Select(p => new
            {
                p.Id,
                Descricao = $"{p.Titulo} — início em {p.DataInicio:dd/MM/yyyy} — " +
                    (!p.DataFutura ? "encerrado"
                        : p.VagasDisponiveis == 0 ? "esgotado"
                        : $"{p.VagasDisponiveis} vaga(s)")
            });

            Pacotes = new SelectList(opcoes, "Id", "Descricao");
        }

        public class InputModel
        {
            [Required(ErrorMessage = "Selecione um cliente.")]
            [Display(Name = "Cliente")]
            public int? ClienteId { get; set; }

            [Required(ErrorMessage = "Selecione um pacote turístico.")]
            [Display(Name = "Pacote turístico")]
            public int? PacoteTuristicoId { get; set; }

            // Campo de texto com preenchimento obrigatório e comprimento mínimo.
            [Required(ErrorMessage = "Este campo é obrigatório.")]
            [MinLength(10, ErrorMessage = "Informe o nome e o telefone do contato (mínimo de 10 caracteres).")]
            [StringLength(100, ErrorMessage = "Este campo deve ter no máximo 100 caracteres.")]
            [Display(Name = "Contato de emergência (nome e telefone)")]
            public string ContatoEmergencia { get; set; } = string.Empty;
        }
    }
}
