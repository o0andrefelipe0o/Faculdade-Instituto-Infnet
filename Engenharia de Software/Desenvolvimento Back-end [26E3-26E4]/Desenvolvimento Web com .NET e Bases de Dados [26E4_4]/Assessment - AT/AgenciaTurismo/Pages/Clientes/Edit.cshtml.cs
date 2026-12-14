using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;

namespace AgenciaTurismo.Pages.Clientes
{
    // Exercício 11 - Edit gerado por scaffolding e personalizado.
    [Authorize]
    public class EditModel : PageModel
    {
        private readonly AgenciaTurismo.Data.AgenciaTurismoContext _context;

        private readonly LogService _logService;

        public EditModel(AgenciaTurismo.Data.AgenciaTurismoContext context, LogService logService)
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

            // Exercício 12 - Clientes excluídos logicamente não podem ser editados.
            var cliente =  await _context.Clientes.FirstOrDefaultAsync(m => m.Id == id && m.DeletedAt == null);
            if (cliente == null)
            {
                return NotFound();
            }
            Cliente = cliente;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clienteParaAtualizar = await _context.Clientes.FirstOrDefaultAsync(m => m.Id == id && m.DeletedAt == null);
            if (clienteParaAtualizar == null)
            {
                return NotFound();
            }

            Cliente = clienteParaAtualizar;

            // Personalização: o scaffold usa Attach + EntityState.Modified, que sobrescreveria DataCadastro e DeletedAt.
            // Com TryUpdateModelAsync (mesmo recurso do EditProperty do TP3) apenas Nome e Email são alterados.
            if (!await TryUpdateModelAsync<Cliente>(clienteParaAtualizar, nameof(Cliente), c => c.Nome, c => c.Email))
            {
                return Page();
            }

            clienteParaAtualizar.Nome = clienteParaAtualizar.Nome.Trim();
            clienteParaAtualizar.Email = clienteParaAtualizar.Email.Trim().ToLowerInvariant();

            if (await _context.Clientes.AnyAsync(c =>
                    c.Id != clienteParaAtualizar.Id &&
                    c.DeletedAt == null &&
                    c.Email == clienteParaAtualizar.Email))
            {
                ModelState.AddModelError("Cliente.Email", "Já existe um cliente cadastrado com este e-mail.");
                return Page();
            }

            await _context.SaveChangesAsync();

            _logService.Registrar?.Invoke($"Cliente #{clienteParaAtualizar.Id} '{clienteParaAtualizar.Nome}' atualizado.");

            TempData["Mensagem"] = $"Cliente '{clienteParaAtualizar.Nome}' atualizado com sucesso.";

            return RedirectToPage("./Index");
        }
    }
}
