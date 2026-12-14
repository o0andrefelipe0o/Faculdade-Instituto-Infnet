using AgenciaTurismo.Delegates;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IPacoteService _pacoteService;

        public IndexModel(IPacoteService pacoteService)
        {
            _pacoteService = pacoteService;
        }

        public List<PacoteTuristico> Pacotes { get; set; } = new();

        // Exercício 3 - O Func<int, decimal, decimal> também é usado no catálogo para exibir o valor total do pacote.
        public Func<int, decimal, decimal> CalcularValorTotal { get; } = RegrasDeCalculo.CalcularValorTotal;

        public async Task OnGetAsync()
        {
            Pacotes = await _pacoteService.GetAllAsync();
        }
    }
}
