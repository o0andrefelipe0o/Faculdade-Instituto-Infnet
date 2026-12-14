using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;

namespace AgenciaTurismo.Pages.Clientes
{
    // Exercício 11 - Página gerada por scaffolding (Páginas Razor usando o Entity Framework - CRUD) e personalizada.
    // Exercício 12 - Página protegida: apenas usuários autenticados acessam os dados dos clientes.
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly AgenciaTurismo.Data.AgenciaTurismoContext _context;

        private readonly LogService _logService;

        public IndexModel(AgenciaTurismo.Data.AgenciaTurismoContext context, LogService logService)
        {
            _context = context;
            _logService = logService;
        }

        public IList<Cliente> Cliente { get;set; } = default!;

        // Personalização: clientes excluídos logicamente aparecem em uma lista separada.
        public IList<Cliente> ClientesExcluidos { get; set; } = default!;

        public async Task OnGetAsync()
        {
            // Exercício 12 - A lista principal mostra apenas clientes sem DeletedAt.
            // Personalização: inclui as reservas para exibir a quantidade de cada cliente.
            Cliente = await _context.Clientes
                .Include(c => c.Reservas)
                .Where(c => c.DeletedAt == null)
                .OrderBy(c => c.Nome)
                .ToListAsync();

            ClientesExcluidos = await _context.Clientes
                .Where(c => c.DeletedAt != null)
                .OrderBy(c => c.Nome)
                .ToListAsync();
        }

        // Exercício 12 - Como o registro não foi apagado do banco, a exclusão lógica pode ser desfeita.
        public async Task<IActionResult> OnPostRestaurarAsync(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente != null && cliente.DeletedAt != null)
            {
                cliente.DeletedAt = null;
                await _context.SaveChangesAsync();

                _logService.Registrar?.Invoke($"Cliente #{cliente.Id} '{cliente.Nome}' restaurado.");

                TempData["Mensagem"] = $"Cliente '{cliente.Nome}' restaurado.";
            }

            return RedirectToPage();
        }
    }
}
