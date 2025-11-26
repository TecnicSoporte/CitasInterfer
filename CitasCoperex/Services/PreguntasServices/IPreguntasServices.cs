using CitasCoperex.Models;

namespace CitasCoperex.Services.PreguntasServices
{
    public interface IPreguntasServices
    {
        // Métodos básicos CRUD
        Task<List<Preguntum>> GetAllAsync();
        Task<Preguntum> GetByIdAsync(int id);
        Task<Preguntum> GetByIdWithOpcionesAsync(int id);
        Task<Preguntum> GetByIdWithOptionsAsync(int id);
        Task<List<Preguntum>> GetByEncuestaAsync(int idEncuesta);
        Task<MPaginatedResult<Preguntum>> GetPaginatedAsync(int pageNumber, int pageSize, string searchTerm = "", int? idEncuesta = null);
        Task<bool> AddUpdateAsync(Preguntum pregunta);
        Task<bool> UpdateAsync(Preguntum pregunta);
        Task<bool> DeleteAsync(int id);

        // Métodos auxiliares
        Task<bool> ActivarDesactivarAsync(int id, bool activo);
        Task<int> GetCountByEncuestaAsync(int idEncuesta);

        // Método nuevo para orden manual
        Task<bool> CambiarOrdenAsync(int idPregunta, int nuevoOrden);
    }
}