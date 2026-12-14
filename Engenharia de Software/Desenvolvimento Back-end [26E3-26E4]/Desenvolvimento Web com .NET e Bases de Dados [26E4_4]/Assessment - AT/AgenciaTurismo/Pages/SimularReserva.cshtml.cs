using AgenciaTurismo.Delegates;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Pages
{
    // Exercício 3 - Uso de Func com expressão lambda integrado a uma página Razor:
    // valor total da reserva com base no tamanho do pacote (dias) e no Preço (diária).
    public class SimularReservaModel : PageModel
    {
        private readonly IPacoteService _pacoteService;

        public SimularReservaModel(IPacoteService pacoteService)
        {
            _pacoteService = pacoteService;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public List<PacoteTuristico> Pacotes { get; set; } = new();

        public decimal? ValorTotal { get; set; }

        public decimal? ValorTotalComDesconto { get; set; }

        // Preenche o formulário com os dados de um pacote escolhido no catálogo (ex.: /SimularReserva?pacoteId=1).
        public async Task OnGetAsync(int? pacoteId)
        {
            Pacotes = await _pacoteService.GetAllAsync();

            var pacote = Pacotes.FirstOrDefault(p => p.Id == pacoteId);

            if (pacote != null)
            {
                Input.TituloPacote = pacote.Titulo;
                Input.QuantidadeDias = pacote.QuantidadeDias;
                Input.Diaria = pacote.Preco;
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Pacotes = await _pacoteService.GetAllAsync();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Func<int, decimal, decimal>: recebe a quantidade de dias e a diária e retorna o valor total.
            Func<int, decimal, decimal> calcularValorTotal = RegrasDeCalculo.CalcularValorTotal;

            ValorTotal = calcularValorTotal(Input.QuantidadeDias!.Value, Input.Diaria!.Value);

            // Combinação com o exercício 1: o mesmo Func, aplicado à diária com desconto do CalculateDelegate.
            CalculateDelegate aplicarDesconto = RegrasDeCalculo.AplicarDezPorCento;

            ValorTotalComDesconto = calcularValorTotal(Input.QuantidadeDias.Value, aplicarDesconto(Input.Diaria.Value));

            return Page();
        }

        public class InputModel
        {
            public string? TituloPacote { get; set; }

            [Required(ErrorMessage = "Informe a quantidade de dias.")]
            [Range(1, 60, ErrorMessage = "A quantidade de dias deve estar entre 1 e 60.")]
            [Display(Name = "Quantidade de dias")]
            public int? QuantidadeDias { get; set; }

            [Required(ErrorMessage = "Informe o valor da diária.")]
            [Range(0.01, 100000, ErrorMessage = "Informe uma diária maior que zero.")]
            [Display(Name = "Valor da diária (R$)")]
            public decimal? Diaria { get; set; }
        }
    }
}
