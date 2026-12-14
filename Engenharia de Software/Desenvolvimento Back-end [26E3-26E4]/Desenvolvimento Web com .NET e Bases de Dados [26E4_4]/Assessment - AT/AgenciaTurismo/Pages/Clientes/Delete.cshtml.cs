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
    // Exercício 11 - Delete gerado por scaffolding.
    // Exercício 12 - Alterado para exclusão lógica: o registro não é removido do banco.
    [Authorize]
    public class DeleteModel : PageModel
    {
        private readonly AgenciaTurismo.Data.AgenciaTurismoContext _context;

        private readonly LogService _logService;

        public DeleteModel(AgenciaTurismo.Data.AgenciaTurismoContext context, LogService logService)
        {
            _context = context;
            _logService = logService;
        }

        public Cliente Cliente { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes
                .Include(c => c.Reservas)
                .FirstOrDefaultAsync(m => m.Id == id && m.DeletedAt == null);

            if (cliente is not null)
            {
                Cliente = cliente;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente != null && cliente.DeletedAt == null)
            {
                // Exclusão lógica: em vez de _context.Clientes.Remove(cliente), apenas preenche DeletedAt.
                // O cliente some das listagens, mas os dados e o histórico de reservas são preservados.
                cliente.DeletedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logService.Registrar?.Invoke($"Cliente #{cliente.Id} '{cliente.Nome}' excluído logicamente (DeletedAt preenchido).");

                TempData["Mensagem"] = $"Cliente '{cliente.Nome}' excluído. O registro foi mantido no banco de dados.";
            }

            return RedirectToPage("./Index");
        }
    }
}
