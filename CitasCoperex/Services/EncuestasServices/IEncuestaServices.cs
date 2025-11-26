using CitasCoperex.Models;

namespace CitasCoperex.Services.EncuestasServices
{
    public interface IEncuestaServices
    {
        Task<List<Encuestum>> GetAllAsync();
        Task<Encuestum> GetByIdAsync(int id);
        Task<Encuestum> GetByIdWithPreguntasAsync(int id);
        Task<MPaginatedResult<Encuestum>> GetPaginatedAsync(int pageNumber, int pageSize, string searchTerm = "", bool sortAscending = true);
        Task<bool> AddUpdateAsync(Encuestum encuesta);
        Task<bool> DeleteAsync(int id);
        Task<List<Encuestum>> GetEncuestasActivasAsync();
        Task<bool> ActivarDesactivarAsync(int id, bool activo);

    }
}
