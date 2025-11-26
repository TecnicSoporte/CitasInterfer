using CitasCoperex.Models;

namespace CitasCoperex.Services.OpcionRespuestaServices
{
    public interface IOpcionRespuestaServices
    {
        Task<List<OpcionRespuestum>> GetAllAsync();
        Task<OpcionRespuestum> GetByIdAsync(int id);
        Task<List<OpcionRespuestum>> GetByPreguntaAsync(int idPregunta);
        Task<bool> AddUpdateAsync(OpcionRespuestum opcionRespuesta);
        Task<bool> DeleteAsync(int id);
        Task<bool> DeleteByPreguntaAsync(int idPregunta);
        Task<bool> AddMultipleAsync(List<OpcionRespuestum> opciones);

    }
}
