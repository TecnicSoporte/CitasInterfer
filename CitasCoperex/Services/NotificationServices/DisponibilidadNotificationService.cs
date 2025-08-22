using CitasCoperex.Hubs;
using CitasCoperex.Services.HorarioServices;
using CitasCoperex.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace CitasCoperex.Services.NotificationServices
{
    public class DisponibilidadNotificationService : IDisponibilidadNotificationService
    {
        private readonly IHubContext<DisponibilidadHub, IDisponibilidadClient> _hubContext;
        private readonly IDisponibilidadHorarioService _disponibilidadService;
        private readonly CitasCoperexContext _context;

        public DisponibilidadNotificationService(
            IHubContext<DisponibilidadHub, IDisponibilidadClient> hubContext,
            IDisponibilidadHorarioService disponibilidadService,
            CitasCoperexContext context)
        {
            _hubContext = hubContext;
            _disponibilidadService = disponibilidadService;
            _context = context;
        }

        public async Task NotificarFechaNoDisponible(DateOnly fecha)
        {
            await _hubContext.Clients.All.FechaNoDisponible(fecha.ToString("yyyy-MM-dd"));
        }

        public async Task NotificarHorarioNoDisponible(int idHorario)
        {
            await _hubContext.Clients.All.HorarioNoDisponible(idHorario);
        }

        public async Task NotificarCambioVentanillas(int idHorario, int ventanillasDisponibles)
        {
            await _hubContext.Clients.All.ActualizarVentanillasDisponibles(idHorario, ventanillasDisponibles);
        }

        public async Task VerificarYNotificarCambiosDisponibilidad(int idHorario)
        {
            try
            {
                // Verificar si el horario aún tiene ventanillas disponibles
                bool tieneVentanillas = await _disponibilidadService.TieneVentanillasDisponiblesAsync(idHorario);

                if (!tieneVentanillas)
                {
                    await NotificarHorarioNoDisponible(idHorario);
                }
                else
                {
                    // Obtener la fecha del horario específico desde la base de datos
                    var horarioEntity = await _context.Horarios.FindAsync(idHorario);
                    if (horarioEntity != null)
                    {
                        var horarios = await _disponibilidadService.GetHorariosDisponiblesPorFechaAsync(horarioEntity.Fecha);
                        var horario = horarios.FirstOrDefault(h => h.IdHorario == idHorario);
                        if (horario != null)
                        {
                            await NotificarCambioVentanillas(idHorario, horario.VentanillasDisponibles);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log del error
                Console.Error.WriteLine($"Error verificando disponibilidad: {ex.Message}");
            }
        }
    }
}