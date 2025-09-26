namespace CitasCoperex.Services.EmailService
{
    public interface IEmailService
    {
        Task<bool> EnviarCorreoCitaGeneradaAsync(string emailCliente, string nombreCliente, Guid tokenFormulario, DateTime fechaCita, TimeSpan horaInicio, TimeSpan horaFin, int numeroVentanilla);
        Task<bool> EnviarCorreoNotificacionVendedorAsync(string emailVendedor, string nombreVendedor, string nombreCliente, string telefonoCliente, string emailCliente, string cui, DateTime fechaCita, TimeSpan horaInicio, TimeSpan horaFin, int numeroVentanilla, string observaciones, int numeroCita);
    }
}
