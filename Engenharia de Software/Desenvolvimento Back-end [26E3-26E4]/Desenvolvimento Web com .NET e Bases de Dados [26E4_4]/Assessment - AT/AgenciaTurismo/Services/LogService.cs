namespace AgenciaTurismo.Services
{
    // Exercício 2 - Registro de logs com multicast delegate.
    // Registrado como Singleton no Program.cs para que os logs em memória sejam compartilhados entre as requisições.
    public class LogService
    {
        private readonly string _caminhoArquivo;

        private readonly List<string> _logsEmMemoria = new();

        private readonly object _trava = new();

        // Action<string> multicast, uma única chamada executa os três métodos, na ordem em que foram adicionados.
        public Action<string>? Registrar { get; }

        public LogService(IWebHostEnvironment environment)
        {
            _caminhoArquivo = Path.Combine(environment.ContentRootPath, "Logs", "agencia-log.txt");
            CaminhoRelativo = Path.GetRelativePath(environment.ContentRootPath, _caminhoArquivo);

            Action<string> registrar = LogToConsole;
            registrar += LogToFile;
            registrar += LogToMemory;

            Registrar = registrar;
        }

        public string CaminhoArquivo => _caminhoArquivo;

        // Caminho exibido na página ViewLogs, relativo à pasta do projeto (ex.: Logs/agencia-log.txt).
        public string CaminhoRelativo { get; private set; } = string.Empty;

        public IReadOnlyList<string> LogsEmMemoria
        {
            get
            {
                lock (_trava)
                {
                    return _logsEmMemoria.ToList();
                }
            }
        }

        public void LogToConsole(string mensagem)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[CONSOLE] {DateTime.Now:HH:mm:ss} - {mensagem}");
            Console.ResetColor();
        }

        public void LogToFile(string mensagem)
        {
            try
            {
                lock (_trava)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(_caminhoArquivo)!);

                    File.AppendAllText(
                        _caminhoArquivo,
                        $"{DateTime.Now:dd/MM/yyyy HH:mm:ss} - {mensagem}{Environment.NewLine}");
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[ARQUIVO] Falha ao gravar o log: {ex.Message}");
                Console.ResetColor();
            }
        }

        public void LogToMemory(string mensagem)
        {
            lock (_trava)
            {
                _logsEmMemoria.Add($"{DateTime.Now:dd/MM/yyyy HH:mm:ss} - {mensagem}");
            }
        }

        // Le as ultimas linhas gravadas por LogToFile, para exibição na página ViewLogs.
        public List<string> LerUltimasLinhasDoArquivo(int quantidade)
        {
            lock (_trava)
            {
                if (!File.Exists(_caminhoArquivo))
                {
                    return new List<string>();
                }

                return File.ReadLines(_caminhoArquivo)
                    .TakeLast(quantidade)
                    .ToList();
            }
        }
    }
}
