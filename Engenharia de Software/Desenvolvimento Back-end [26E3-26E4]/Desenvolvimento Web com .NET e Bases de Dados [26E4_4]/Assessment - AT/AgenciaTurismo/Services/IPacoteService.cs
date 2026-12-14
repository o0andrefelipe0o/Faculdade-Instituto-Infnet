using AgenciaTurismo.Models;

namespace AgenciaTurismo.Services
{
    public interface IPacoteService
    {
        Task<List<PacoteTuristico>> GetAllAsync();

        Task<PacoteTuristico?> GetByIdAsync(int id);

        Task CreateAsync(PacoteTuristico pacote, List<int> destinosIds);
    }
}
