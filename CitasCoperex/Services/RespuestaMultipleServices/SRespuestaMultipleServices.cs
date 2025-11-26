using CitasCoperex.Models;
using Microsoft.EntityFrameworkCore;

namespace CitasCoperex.Services.RespuestaMultipleServices
{
    public class SRespuestaMultipleServices : IRespuestaMultipleServices
    {
        private readonly CitasCoperexContext _encuestaDBContext;

        public SRespuestaMultipleServices(CitasCoperexContext encuestaDBContext)
        {
            _encuestaDBContext = encuestaDBContext;
        }

        public async Task<bool> AddAsync(RespuestaMultiple respuestaMultiple)
        {
            try
            {
                await _encuestaDBContext.RespuestaMultiples.AddAsync(respuestaMultiple);
                await _encuestaDBContext.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> AddMultipleAsync(List<RespuestaMultiple> respuestasMultiples)
        {
            try
            {
                await _encuestaDBContext.RespuestaMultiples.AddRangeAsync(respuestasMultiples);
                await _encuestaDBContext.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<RespuestaMultiple>> GetByRespuestaDetalleAsync(int idRespuestaDetalle)
        {
            return await _encuestaDBContext.RespuestaMultiples
                .Where(rm => rm.IdRespuestaDetalle == idRespuestaDetalle)
                .ToListAsync();
        }

        public async Task<bool> DeleteByRespuestaDetalleAsync(int idRespuestaDetalle)
        {
            var multiples = await _encuestaDBContext.RespuestaMultiples
                .Where(rm => rm.IdRespuestaDetalle == idRespuestaDetalle)
                .ToListAsync();

            if (multiples.Any())
            {
                _encuestaDBContext.RespuestaMultiples.RemoveRange(multiples);
                await _encuestaDBContext.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}