using CitasCoperex.Models;

namespace CitasCoperex.Services.RespuestaEncuestaService
{
    public interface IRespuestaEncuestaService
    {
        Task<List<RespuestaEncuestum>> GetAllAsync();
        Task<RespuestaEncuestum> GetByIdWithDetailsAsync(int id);
        Task<MPaginatedResult<RespuestaEncuestum>> GetPaginatedAsync(int pageNumber, int pageSize, string searchTerm = "", int? idEncuesta = null);
        Task<List<RespuestaDetalle>> GetDetallesByRespuestaIdAsync(int idRespuestaEncuesta);
        Task<bool> ExisteRespuestaAsync(int idEncuesta, int idTipoIdentificacion, string numeroIdentificacion);
    }
}