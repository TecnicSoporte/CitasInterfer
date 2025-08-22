using CitasCoperex.DTOs.HorarioDTOs;
using CitasCoperex.Models;
using Microsoft.EntityFrameworkCore;

namespace CitasCoperex.Services.HorarioServices
{
    public class DisponibilidadHorarioService : IDisponibilidadHorarioService
    {
        private readonly CitasCoperexContext _context;

        public DisponibilidadHorarioService(CitasCoperexContext context)
        {
            _context = context;
        }

        public async Task<List<DateOnly>> GetFechasDisponiblesAsync()
        {
            // Obtener total de ventanillas dinámicamente
            var totalVentanillasActivas = await _context.Ventanillas
                .CountAsync(v => v.Estado == true);

            List<DateOnly>? fechas = await _context.Horarios
                .Where(horario => horario.Fecha >= DateOnly.FromDateTime(DateTime.Now))
                .Select(horario => horario.Fecha)
                .Distinct()
                .ToListAsync();

            var fechasDisponibles = new List<DateOnly>();

            foreach (DateOnly fecha in fechas)
            {
                bool tieneDisponibilidad = await _context.Horarios
                    .Where(horario => horario.Fecha == fecha)
                    .AnyAsync(horario => _context.HorarioVentanillas
                        .Count(horarioVentanilla => horarioVentanilla.IdHorario == horario.Id && horarioVentanilla.Estado == true) < totalVentanillasActivas);

                if (tieneDisponibilidad)
                {
                    fechasDisponibles.Add(fecha);
                }
            }

            return [.. fechasDisponibles.OrderBy(dateOnly => dateOnly)];
        }

        public async Task<List<HorarioDisponibleDto>> GetHorariosDisponiblesPorFechaAsync(DateOnly fecha)
        {
            List<Horario>? horarios = await _context.Horarios
                .Where(horario => horario.Fecha == fecha)
                .Include(horario => horario.HorarioVentanillas)
                .ThenInclude(horarioVentanilla => horarioVentanilla.IdVentanillaNavigation) //Navegación a Ventanilla
                .ToListAsync();

            List<HorarioDisponibleDto>? horariosDisponibles = new();

            foreach (Horario? horario in horarios)
            {
                List<int>? ventanillasAsignadas = horario.HorarioVentanillas
                    .Where(hv => hv.Estado == true)
                    .Select(hv => hv.IdVentanillaNavigation.Numero)
                    .ToList();

                List<int>? ventanillasActivas = await _context.Ventanillas
                    .Where(v => v.Estado == true)
                    .Select(v => v.Numero)
                    .ToListAsync();

                List<int>? ventanillasLibres = ventanillasActivas
                    .Where(v => !ventanillasAsignadas.Contains(v))
                    .ToList();

                if (ventanillasLibres.Any())
                {
                    horariosDisponibles.Add(new HorarioDisponibleDto
                    {
                        IdHorario = horario.Id,
                        Fecha = horario.Fecha,
                        HoraInicio = horario.HoraInicio,
                        HoraFin = horario.HoraFin,
                        VentanillasDisponibles = ventanillasLibres.Count,
                        VentanillasLibres = ventanillasLibres
                    });
                }
            }

            return [.. horariosDisponibles.OrderBy(h => h.HoraInicio)];
        }

        public async Task<bool> TieneVentanillasDisponiblesAsync(int idHorario)
        {
            int totalVentanillasActivas = await _context.Ventanillas
                .CountAsync(v => v.Estado == true);

            // Consulta la tabla de relaciones entre horarios y ventanillas para contar cuántas ventanillas activas ya están asignadas al horario específico.
            int ventanillasAsignadas = await _context.HorarioVentanillas
                .CountAsync(horarioVentanilla => horarioVentanilla.IdHorario == idHorario && horarioVentanilla.Estado == true);

            return ventanillasAsignadas < totalVentanillasActivas;
        }
    }
}
