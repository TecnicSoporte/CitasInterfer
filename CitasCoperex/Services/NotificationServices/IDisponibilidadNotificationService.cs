namespace CitasCoperex.Services.NotificationServices
{
    public interface IDisponibilidadNotificationService
    {
        Task NotificarFechaNoDisponible(DateOnly fecha);
        Task NotificarHorarioNoDisponible(int idHorario);
        Task NotificarCambioVentanillas(int idHorario, int ventanillasDisponibles);
        Task VerificarYNotificarCambiosDisponibilidad(int idHorario);
    }
}
