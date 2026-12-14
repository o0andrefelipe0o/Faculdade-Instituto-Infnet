using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Services
{
    public class ReservaService : IReservaService
    {
        private readonly AgenciaTurismoContext _context;

        private readonly LogService _logService;

        public ReservaService(AgenciaTurismoContext context, LogService logService)
        {
            _context = context;
            _logService = logService;
        }

        public async Task<List<Reserva>> GetAllAsync()
        {
            return await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.PacoteTuristico)
                .OrderByDescending(r => r.DataReserva)
                .ThenByDescending(r => r.Id)
                .ToListAsync();
        }

        public async Task<Reserva?> GetByIdAsync(int id)
        {
            return await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.PacoteTuristico)
                    .ThenInclude(p => p.Destinos)
                        .ThenInclude(d => d.PaisDestino)
                .Include(r => r.PacoteTuristico)
                    .ThenInclude(p => p.Reservas)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<ResultadoReserva> CreateAsync(int clienteId, int pacoteTuristicoId, string contatoEmergencia)
        {
            // Clientes excluídos logicamente (DeletedAt preenchido) não podem fazer novas reservas.
            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.Id == clienteId && c.DeletedAt == null);

            if (cliente == null)
            {
                return Falha("Input.ClienteId", "Cliente não encontrado.");
            }

            var pacote = await _context.PacotesTuristicos
                .FirstOrDefaultAsync(p => p.Id == pacoteTuristicoId);

            if (pacote == null)
            {
                return Falha("Input.PacoteTuristicoId", "Pacote turístico não encontrado.");
            }

            // Apenas pacotes com data futura podem ser reservados.
            if (pacote.DataInicio.Date <= DateTime.Today)
            {
                return Falha("Input.PacoteTuristicoId",
                    $"O pacote '{pacote.Titulo}' começou em {pacote.DataInicio:dd/MM/yyyy}. Apenas pacotes com data futura podem ser reservados.");
            }

            DateTime dataReserva = DateTime.Today;

            // O cliente não pode reservar o mesmo pacote mais de uma vez para a mesma data.
            bool reservaDuplicada = await _context.Reservas.AnyAsync(r =>
                r.ClienteId == clienteId &&
                r.PacoteTuristicoId == pacoteTuristicoId &&
                r.DataReserva == dataReserva);

            if (reservaDuplicada)
            {
                return Falha("Input.PacoteTuristicoId",
                    $"{cliente.Nome} já possui uma reserva do pacote '{pacote.Titulo}' para a data {dataReserva:dd/MM/yyyy}.");
            }

            var reserva = new Reserva
            {
                ClienteId = clienteId,
                PacoteTuristicoId = pacoteTuristicoId,
                DataReserva = dataReserva,
                ContatoEmergencia = contatoEmergencia.Trim()
            };

            // Exercício 4 - Inscreve o manipulador do evento CapacityReached (registro no console).
            reserva.CapacityReached += ExibirAlertaCapacidade;

            int totalReservas = await _context.Reservas
                .CountAsync(r => r.PacoteTuristicoId == pacoteTuristicoId);

            // Ao atingir o número máximo de participantes, novas reservas são bloqueadas.
            // A nova reserva ultrapassaria a capacidade, então o evento é disparado e a reserva não é gravada.
            if (totalReservas >= pacote.CapacidadeMaxima)
            {
                reserva.VerificarCapacidade(pacote, totalReservas + 1);

                _logService.Registrar?.Invoke(
                    $"Reserva bloqueada: o pacote '{pacote.Titulo}' não possui vagas ({totalReservas}/{pacote.CapacidadeMaxima}).");

                return Falha("Input.PacoteTuristicoId",
                    $"O pacote '{pacote.Titulo}' atingiu a capacidade máxima de {pacote.CapacidadeMaxima} participantes. Não há vagas disponíveis.",
                    capacidadeAtingida: true);
            }

            await _context.Reservas.AddAsync(reserva);
            await _context.SaveChangesAsync();

            // Exercício 2 - Registra a operação no console, no arquivo e na memória com uma única chamada.
            _logService.Registrar?.Invoke(
                $"Reserva #{reserva.Id} criada: cliente '{cliente.Nome}', pacote '{pacote.Titulo}' ({totalReservas + 1}/{pacote.CapacidadeMaxima} vagas ocupadas).");

            // Exercício 4 - Se esta reserva ocupou a última vaga, o evento avisa que o pacote lotou.
            bool lotou = reserva.VerificarCapacidade(pacote, totalReservas + 1);

            return new ResultadoReserva
            {
                Sucesso = true,
                Reserva = reserva,
                CapacidadeAtingida = lotou,
                Mensagem = $"Reserva #{reserva.Id} registrada com sucesso para {cliente.Nome}."
            };
        }

        // Exercício 4 - Manipulador do evento, registra o alerta no console.
        private static void ExibirAlertaCapacidade(object? sender, CapacityReachedEventArgs e)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            if (e.CapacidadeUltrapassada)
            {
                Console.WriteLine($"[ALERTA] {DateTime.Now:HH:mm:ss} - Reserva bloqueada! O pacote '{e.TituloPacote}' já atingiu a capacidade máxima de {e.CapacidadeMaxima} participantes.");
            }
            else
            {
                Console.WriteLine($"[ALERTA] {DateTime.Now:HH:mm:ss} - O pacote '{e.TituloPacote}' atingiu a capacidade máxima de {e.CapacidadeMaxima} participantes. Novas reservas serão bloqueadas.");
            }

            Console.ResetColor();
        }

        private static ResultadoReserva Falha(string campo, string mensagem, bool capacidadeAtingida = false)
        {
            return new ResultadoReserva
            {
                Sucesso = false,
                Campo = campo,
                Mensagem = mensagem,
                CapacidadeAtingida = capacidadeAtingida
            };
        }
    }
}
