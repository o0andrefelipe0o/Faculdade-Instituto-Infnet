using AgenciaTurismo.Delegates;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages
{
    // Exercício 7 - Detalhamento via roteamento na URL: o id da reserva chega pela rota (/ReservaDetails/123).
    [Authorize]
    public class ReservaDetailsModel : PageModel
    {
        private readonly IReservaService _reservaService;

        public ReservaDetailsModel(IReservaService reservaService)
        {
            _reservaService = reservaService;
        }

        public Reserva Reserva { get; set; } = null!;

        public decimal ValorTotal { get; set; }

        public decimal DiariaComDesconto { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var reserva = await _reservaService.GetByIdAsync(id);

            if (reserva == null)
            {
                return NotFound();
            }

            Reserva = reserva;

            // Exercício 3 - valor total da reserva calculado pelo Func.
            ValorTotal = RegrasDeCalculo.CalcularValorTotal(reserva.PacoteTuristico.QuantidadeDias, reserva.PacoteTuristico.Preco);

            // Exercício 1 - diária com desconto calculada pelo CalculateDelegate.
            CalculateDelegate aplicarDesconto = RegrasDeCalculo.AplicarDezPorCento;
            DiariaComDesconto = aplicarDesconto(reserva.PacoteTuristico.Preco);

            return Page();
        }
    }
}
