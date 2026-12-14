using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Services
{
    public class PacoteService : IPacoteService
    {
        private readonly AgenciaTurismoContext _context;

        private readonly LogService _logService;

        public PacoteService(AgenciaTurismoContext context, LogService logService)
        {
            _context = context;
            _logService = logService;
        }

        public async Task<List<PacoteTuristico>> GetAllAsync()
        {
            return await _context.PacotesTuristicos
                .Include(p => p.Destinos)
                    .ThenInclude(d => d.PaisDestino)
                .Include(p => p.Reservas)
                .OrderBy(p => p.DataInicio)
                .ToListAsync();
        }

        public async Task<PacoteTuristico?> GetByIdAsync(int id)
        {
            return await _context.PacotesTuristicos
                .Include(p => p.Destinos)
                    .ThenInclude(d => d.PaisDestino)
                .Include(p => p.Reservas)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task CreateAsync(PacoteTuristico pacote, List<int> destinosIds)
        {
            // Associa as cidades escolhidas ao pacote (relacionamento N:N).
            pacote.Destinos = await _context.CidadesDestino
                .Where(c => destinosIds.Contains(c.Id))
                .ToListAsync();

            await _context.PacotesTuristicos.AddAsync(pacote);
            await _context.SaveChangesAsync();

            _logService.Registrar?.Invoke(
                $"Pacote #{pacote.Id} '{pacote.Titulo}' cadastrado com {pacote.Destinos.Count} destino(s).");
        }
    }
}
