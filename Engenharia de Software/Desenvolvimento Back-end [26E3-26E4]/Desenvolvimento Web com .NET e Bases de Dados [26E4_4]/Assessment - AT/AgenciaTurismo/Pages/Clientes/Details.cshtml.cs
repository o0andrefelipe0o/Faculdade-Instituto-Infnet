using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AgenciaTurismo.Data;
using AgenciaTurismo.Delegates;
using AgenciaTurismo.Models;

namespace AgenciaTurismo.Pages.Clientes
{
    // Exercício 11 - Details gerado por scaffolding e personalizado para exibir as reservas do cliente.
    [Authorize]
    public class DetailsModel : PageModel
    {
        private readonly AgenciaTurismo.Data.AgenciaTurismoContext _context;

        public DetailsModel(AgenciaTurismo.Data.AgenciaTurismoContext context)
        {
            _context = context;
        }

        public Cliente Cliente { get; set; } = default!;

        public Func<int, decimal, decimal> CalcularValorTotal { get; } = RegrasDeCalculo.CalcularValorTotal;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Personalização: carrega os dados relacionados (reservas, pacotes e destinos) para exibir na página.
            var cliente = await _context.Clientes
                .Include(c => c.Reservas)
                    .ThenInclude(r => r.PacoteTuristico)
                        .ThenInclude(p => p.Destinos)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (cliente is not null)
            {
                Cliente = cliente;

                return Page();
            }

            return NotFound();
        }
    }
}
