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
    // Exercício 11 - Create gerado por scaffolding e personalizado.
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly AgenciaTurismo.Data.AgenciaTurismoContext _context;

        private readonly LogService _logService;

        public CreateModel(AgenciaTurismo.Data.AgenciaTurismoContext context, LogService logService)
        {
            _context = context;
            _logService = logService;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        public Cliente Cliente { get; set; } = new();

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            // Personalização: em vez de [BindProperty] na entidade inteira, apenas Nome e Email são lidos do formulário
            // (proteção contra overposting). A data de cadastro é preenchida pelo sistema.
            var novoCliente = new Cliente { DataCadastro = DateTime.Today };
            Cliente = novoCliente;

            if (!await TryUpdateModelAsync<Cliente>(novoCliente, nameof(Cliente), c => c.Nome, c => c.Email))
            {
                return Page();
            }

            novoCliente.Nome = novoCliente.Nome.Trim();
            novoCliente.Email = novoCliente.Email.Trim().ToLowerInvariant();

            // Personalização: não permite dois clientes ativos com o mesmo e-mail.
            if (await _context.Clientes.AnyAsync(c => c.DeletedAt == null && c.Email == novoCliente.Email))
            {
                ModelState.AddModelError("Cliente.Email", "Já existe um cliente cadastrado com este e-mail.");
                return Page();
            }

            _context.Clientes.Add(novoCliente);
            await _context.SaveChangesAsync();

            _logService.Registrar?.Invoke($"Cliente #{novoCliente.Id} '{novoCliente.Nome}' cadastrado.");

            TempData["Mensagem"] = $"Cliente '{novoCliente.Nome}' cadastrado com sucesso.";

            return RedirectToPage("./Index");
        }
    }
}
