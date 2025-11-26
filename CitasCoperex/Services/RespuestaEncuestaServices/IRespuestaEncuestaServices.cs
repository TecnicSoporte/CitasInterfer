using CitasCoperex.Models;

namespace CitasCoperex.Services.RespuestaEncuestaServices
{
    public interface IRespuestaEncuestaServices
    {
        Task<List<RespuestaEncuestum>> GetAllAsync();
        Task<RespuestaEncuestum> GetByIdAsync(int id);
        Task<RespuestaEncuestum> GetByIdWithDetallesAsync(int id);
        Task<List<RespuestaEncuestum>> GetByEncuestaAsync(int idEncuesta);
        Task<int> AddAsync(RespuestaEncuestum respuestaEncuesta);
        Task<bool> UpdateAsync(RespuestaEncuestum respuestaEncuesta);
        Task<bool> DeleteAsync(int id);
        Task<int> GetCountByEncuestaAsync(int idEncuesta);

        Task<bool> ExisteRespuestaAsync(int idEncuesta, int idTipoIdentificacion, string numeroIdentificacion);

    }
}
