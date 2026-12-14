using AgenciaTurismo.Models;

namespace AgenciaTurismo.Services
{
    public interface IReservaService
    {
        Task<List<Reserva>> GetAllAsync();

        Task<Reserva?> GetByIdAsync(int id);

        Task<ResultadoReserva> CreateAsync(int clienteId, int pacoteTuristicoId, string contatoEmergencia);
    }
}
