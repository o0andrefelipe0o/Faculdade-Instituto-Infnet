using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AgenciaTurismo.Pages
{
    // Exercício 8 - Sistema de notas com leitura e escrita de arquivos (System.IO) na pasta wwwroot/files.
    // Reúne em uma única página o SaveNote e o ReadNotes do TP2 (exercícios 10 e 11).
    [Authorize]
    public class ViewNotesModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        private readonly LogService _logService;

        public ViewNotesModel(IWebHostEnvironment environment, LogService logService)
        {
            _environment = environment;
            _logService = logService;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public List<NotaArquivo> Arquivos { get; set; } = new();

        public string? ArquivoSelecionado { get; set; }

        public string? ConteudoArquivo { get; set; }

        private string PastaArquivos => Path.Combine(_environment.WebRootPath, "files");

        public void OnGet()
        {
            CarregarArquivos();
        }

        // Objetivo 1 - Cria a anotação como um arquivo .txt em wwwroot/files.
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                CarregarArquivos();
                return Page();
            }

            Directory.CreateDirectory(PastaArquivos);

            // O nome do arquivo é gerado pelo sistema (nunca vem do usuário), como no TP2: nota-{timestamp}.txt.
            string fileName = $"nota-{DateTime.Now:yyyyMMddHHmmssfff}.txt";

            string filePath = Path.Combine(PastaArquivos, fileName);

            System.IO.File.WriteAllText(filePath, Input.Conteudo, Encoding.UTF8);

            _logService.Registrar?.Invoke($"Nota '{fileName}' salva em wwwroot/files.");

            TempData["Mensagem"] = $"Nota salva com sucesso no arquivo {fileName}.";

            // Após o envio, volta para a listagem dos arquivos disponíveis.
            return RedirectToPage();
        }

        // Objetivo 2 - Lê o arquivo .txt selecionado e exibe o seu conteúdo.
        public IActionResult OnGetView(string fileName)
        {
            CarregarArquivos();

            // Path.GetFileName remove qualquer caminho (ex.: "../../appsettings.json"), evitando acesso fora da pasta.
            string safeFileName = Path.GetFileName(fileName ?? string.Empty);

            string filePath = Path.Combine(PastaArquivos, safeFileName);

            if (string.IsNullOrWhiteSpace(safeFileName) ||
                safeFileName != fileName ||
                !safeFileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase) ||
                !System.IO.File.Exists(filePath))
            {
                return NotFound();
            }

            ArquivoSelecionado = safeFileName;

            // O conteúdo é exibido com @Model.ConteudoArquivo, que o Razor codifica em HTML (ex.: <script> vira texto).
            ConteudoArquivo = System.IO.File.ReadAllText(filePath, Encoding.UTF8);

            return Page();
        }

        private void CarregarArquivos()
        {
            if (!Directory.Exists(PastaArquivos))
            {
                return;
            }

            Arquivos = new DirectoryInfo(PastaArquivos)
                .GetFiles("*.txt")
                .OrderByDescending(f => f.LastWriteTime)
                .Select(f => new NotaArquivo(f.Name, f.Length, f.LastWriteTime))
                .ToList();
        }

        public record NotaArquivo(string Nome, long TamanhoEmBytes, DateTime DataModificacao);

        public class InputModel
        {
            [Required(ErrorMessage = "Este campo é obrigatório.")]
            [MinLength(3, ErrorMessage = "A nota deve ter no mínimo 3 caracteres.")]
            [StringLength(5000, ErrorMessage = "A nota deve ter no máximo 5000 caracteres.")]
            [Display(Name = "Conteúdo da nota")]
            public string Conteudo { get; set; } = string.Empty;
        }
    }
}
