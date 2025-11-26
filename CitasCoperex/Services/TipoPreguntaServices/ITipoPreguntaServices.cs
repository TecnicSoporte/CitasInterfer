using CitasCoperex.Models;

namespace CitasCoperex.Services.TipoPreguntaServices
{
    public interface ITipoPreguntaServices
    {
        Task<List<TipoPreguntum>> GetAllAsync();
        Task<TipoPreguntum> GetByIdAsync(int id);
        Task<List<TipoPreguntum>> GetActivosAsync();

    }
}
