namespace CitasCoperex.Hubs
{
    // Interfaces para definir los métodos que el cliente puede recibir
    public interface IDisponibilidadClient
    {
        Task FechaNoDisponible(string fecha);
        Task HorarioNoDisponible(int idHorario);
        Task ActualizarVentanillasDisponibles(int idHorario, int ventanillasDisponibles);
    }
}