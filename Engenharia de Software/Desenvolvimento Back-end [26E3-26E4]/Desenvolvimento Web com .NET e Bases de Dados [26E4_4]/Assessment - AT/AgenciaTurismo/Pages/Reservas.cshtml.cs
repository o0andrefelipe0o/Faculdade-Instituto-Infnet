using AgenciaTurismo.Delegates;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages
{
    [Authorize]
    public class ReservasModel : PageModel
    {
        private readonly IReservaService _reservaService;

        public ReservasModel(IReservaService reservaService)
        {
            _reservaService = reservaService;
        }

        public List<Reserva> Reservas { get; set; } = new();

        public Func<int, decimal, decimal> CalcularValorTotal { get; } = RegrasDeCalculo.CalcularValorTotal;

        public async Task OnGetAsync()
        {
            Reservas = await _reservaService.GetAllAsync();
        }
    }
}
