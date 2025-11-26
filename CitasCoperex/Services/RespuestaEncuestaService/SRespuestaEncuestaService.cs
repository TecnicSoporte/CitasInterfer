using CitasCoperex.Models;
using Microsoft.EntityFrameworkCore;

namespace CitasCoperex.Services.RespuestaEncuestaService
{
    public class SRespuestaEncuestaService : IRespuestaEncuestaService
    {
        private readonly CitasCoperexContext _encuestaDBContext;

        public SRespuestaEncuestaService(CitasCoperexContext encuestaDBContext)
        {
            _encuestaDBContext = encuestaDBContext;
        }

        public async Task<List<RespuestaEncuestum>> GetAllAsync()
        {
            return await _encuestaDBContext.RespuestaEncuesta
                .Include(r => r.IdEncuestaNavigation)
                .Include(r => r.IdTipoDocuementoIdentificacionNavigation)
                .Include(r => r.IdGeneroNavigation)
                .Include(r => r.IdMunicipioNavigation)
                .OrderByDescending(r => r.FechaRealizacion)
                .ToListAsync();
        }

        public async Task<RespuestaEncuestum> GetByIdWithDetailsAsync(int id)
        {
            try
            {
                var result = await _encuestaDBContext.RespuestaEncuesta
                    .Include(r => r.IdEncuestaNavigation)
                    .Include(r => r.IdTipoDocuementoIdentificacionNavigation)
                    .Include(r => r.IdGeneroNavigation)
                    .Include(r => r.IdMunicipioNavigation)
                    .Include(r => r.RespuestaDetalles)
                        .ThenInclude(rd => rd.IdPreguntaNavigation)
                            .ThenInclude(p => p.IdTipoPreguntaNavigation)
                    .Include(r => r.RespuestaDetalles)
                        .ThenInclude(rd => rd.IdOpcionNavigation)
                    .Include(r => r.RespuestaDetalles)
                        .ThenInclude(rd => rd.RespuestaMultiples)
                            .ThenInclude(rm => rm.IdOpcionNavigation)
                    .FirstOrDefaultAsync(r => r.IdRespuestaEncuesta == id);

                if (result == null)
                {
                    throw new KeyNotFoundException($"No se encontró la respuesta de encuesta con ID {id}");
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al recuperar la respuesta de encuesta", ex);
            }
        }

        public async Task<MPaginatedResult<RespuestaEncuestum>> GetPaginatedAsync(
            int pageNumber,
            int pageSize,
            string searchTerm = "",
            int? idEncuesta = null)
        {
            IQueryable<RespuestaEncuestum> query = _encuestaDBContext.RespuestaEncuesta
                .Include(r => r.IdEncuestaNavigation)
                .Include(r => r.IdTipoDocuementoIdentificacionNavigation)
                .Include(r => r.IdGeneroNavigation)
                .Include(r => r.IdMunicipioNavigation);

            // Filtrar por encuesta si se especifica
            if (idEncuesta.HasValue)
            {
                query = query.Where(r => r.IdEncuesta == idEncuesta.Value);
            }

            // Filtro por término de búsqueda
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(r =>
                    (r.NumeroIdentificacion != null && r.NumeroIdentificacion.Contains(searchTerm)) ||
                    (r.IdEncuestaNavigation.Titulo != null && r.IdEncuestaNavigation.Titulo.Contains(searchTerm))
                );
            }

            // Ordenar por fecha más reciente
            query = query.OrderByDescending(r => r.FechaRealizacion);

            var totalItems = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new MPaginatedResult<RespuestaEncuestum>
            {
                Items = items,
                TotalCount = totalItems,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<List<RespuestaDetalle>> GetDetallesByRespuestaIdAsync(int idRespuestaEncuesta)
        {
            return await _encuestaDBContext.RespuestaDetalles
                .Include(rd => rd.IdPreguntaNavigation)
                    .ThenInclude(p => p.IdTipoPreguntaNavigation)
                .Include(rd => rd.IdOpcionNavigation)
                .Include(rd => rd.RespuestaMultiples)
                    .ThenInclude(rm => rm.IdOpcionNavigation)
                .Where(rd => rd.IdRespuestaEncuesta == idRespuestaEncuesta)
                .OrderBy(rd => rd.IdPregunta)
                .ToListAsync();
        }

        public async Task<bool> ExisteRespuestaAsync(int idEncuesta, int idTipoIdentificacion, string numeroIdentificacion)
        {
            return await _encuestaDBContext.RespuestaEncuesta
                .AnyAsync(r =>
                    r.IdEncuesta == idEncuesta &&
                    r.IdTipoDocuementoIdentificacion == idTipoIdentificacion &&
                    r.NumeroIdentificacion == numeroIdentificacion);
        }
    }
}