using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Pages
{
    // Exercício 6 (complemento) - Cadastro de CidadeDestino associada a um PaisDestino (relacionamento 1:N).
    [Authorize]
    public class CreateCidadeDestinoModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;

        private readonly LogService _logService;

        public CreateCidadeDestinoModel(AgenciaTurismoContext context, LogService logService)
        {
            _context = context;
            _logService = logService;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public SelectList Paises { get; set; } = null!;

        public async Task OnGetAsync()
        {
            await CarregarPaisesAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            string nome = Input.Nome?.Trim() ?? string.Empty;

            if (Input.PaisDestinoId.HasValue &&
                !await _context.PaisesDestino.AnyAsync(p => p.Id == Input.PaisDestinoId))
            {
                ModelState.AddModelError("Input.PaisDestinoId", "País não encontrado.");
            }

            if (Input.PaisDestinoId.HasValue && !string.IsNullOrWhiteSpace(nome) &&
                await _context.CidadesDestino.AnyAsync(c =>
                    c.PaisDestinoId == Input.PaisDestinoId && EF.Functions.Collate(c.Nome, "NOCASE") == nome))
            {
                ModelState.AddModelError("Input.Nome", "Esta cidade já está cadastrada para o país selecionado.");
            }

            if (!ModelState.IsValid)
            {
                await CarregarPaisesAsync();
                return Page();
            }

            var cidade = new CidadeDestino
            {
                Nome = nome,
                PaisDestinoId = Input.PaisDestinoId!.Value
            };

            await _context.CidadesDestino.AddAsync(cidade);
            await _context.SaveChangesAsync();

            _logService.Registrar?.Invoke($"Cidade de destino '{cidade.Nome}' cadastrada.");

            TempData["Mensagem"] = $"Cidade '{cidade.Nome}' cadastrada com sucesso.";

            return RedirectToPage("/Destinos");
        }

        private async Task CarregarPaisesAsync()
        {
            var paises = await _context.PaisesDestino
                .OrderBy(p => p.Nome)
                .ToListAsync();

            Paises = new SelectList(paises, nameof(PaisDestino.Id), nameof(PaisDestino.Nome));
        }

        public class InputModel
        {
            [Required(ErrorMessage = "Este campo é obrigatório.")]
            [MinLength(3, ErrorMessage = "Este campo deve ter no mínimo 3 caracteres.")]
            [StringLength(100, ErrorMessage = "Este campo deve ter no máximo 100 caracteres.")]
            [Display(Name = "Nome da cidade")]
            public string Nome { get; set; } = string.Empty;

            [Required(ErrorMessage = "Selecione o país.")]
            [Display(Name = "País")]
            public int? PaisDestinoId { get; set; }
        }
    }
}
