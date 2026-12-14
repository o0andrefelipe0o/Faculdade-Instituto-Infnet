using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages
{
    // Lista os países e cidades de destino com a quantidade de pacotes de cada cidade (controle de disponibilidade de destinos).
    public class DestinosModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;

        public DestinosModel(AgenciaTurismoContext context)
        {
            _context = context;
        }

        public List<PaisDestino> Paises { get; set; } = new();

        public async Task OnGetAsync()
        {
            Paises = await _context.PaisesDestino
                .Include(p => p.Cidades)
                    .ThenInclude(c => c.Pacotes)
                .OrderBy(p => p.Nome)
                .ToListAsync();
        }
    }
}
