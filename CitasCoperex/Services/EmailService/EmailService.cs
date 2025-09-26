using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace CitasCoperex.Services.EmailService
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, IWebHostEnvironment hostEnvironment, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _hostEnvironment = hostEnvironment;
            _logger = logger;
        }

        public async Task<bool> EnviarCorreoCitaGeneradaAsync(string emailCliente, string nombreCliente, Guid tokenFormulario, DateTime fechaCita, TimeSpan horaInicio, TimeSpan horaFin, int numeroVentanilla)
        {
            if (string.IsNullOrEmpty(emailCliente) || string.IsNullOrEmpty(nombreCliente))
            {
                return false;
            }

            try
            {
                var email = new MimeMessage();
                email.From.Add(MailboxAddress.Parse(_configuration["EmailSettings:From"]));
                email.To.Add(MailboxAddress.Parse(emailCliente));
                email.Subject = "Confirmación de Cita - CitasCoperex";

                // Obtener la URL base desde la configuración
                var baseUrl = _configuration["AppSettings:BaseUrl"];
                var urlFormulario = $"{baseUrl}/formulario/{tokenFormulario}";

                // Resto del código permanece igual...
                var horaInicioStr = $"{horaInicio.Hours:D2}:{horaInicio.Minutes:D2}";
                var horaFinStr = $"{horaFin.Hours:D2}:{horaFin.Minutes:D2}";

                var builder = new BodyBuilder();
                builder.HtmlBody = $@"
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                        .container {{ width: 100%; max-width: 600px; margin: 0 auto; padding: 20px; }}
                        h1 {{ color: #007bff; text-align: center; }}
                        .cita-details {{ background-color: #f8f9fa; padding: 20px; border-radius: 8px; margin: 20px 0; border-left: 4px solid #007bff; }}
                        .btn {{ display: inline-block; padding: 12px 30px; background-color: #007bff; color: #ffffff !important; text-decoration: none; border-radius: 5px; font-weight: bold; }}
                        .btn:hover {{ background-color: #0056b3; color: #ffffff !important; }}
                        .important-info {{ background-color: #fff3cd; padding: 15px; border-radius: 5px; margin: 20px 0; border-left: 4px solid #ffc107; }}
                        .footer {{ margin-top: 30px; font-size: 0.8em; color: #666; text-align: center; }}
                        .text-center {{ text-align: center; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <h1>✅ ¡su cita ha sido confirmada!</h1>
                
                        <p>Estimado/a <strong>{nombreCliente}</strong>,</p>
                
                        <p>Su cita ha sido programada exitosamente. A continuación, encontrará los detalles:</p>
                
                        <div class='cita-details'>
                            <h3>📋 Detalles de su Cita</h3>
                            <p><strong>📅 Fecha:</strong> {fechaCita:dddd, dd 'de' MMMM 'de' yyyy}</p>
                            <p><strong>🕐 Horario:</strong> {horaInicioStr} - {horaFinStr}</p>
                            <p><strong>🏢 Ventanilla:</strong> Número {numeroVentanilla}</p>
                        </div>
                
                        <div style='margin: 25px 0; padding: 15px; background-color: #d1ecf1; border-radius: 5px; border-left: 4px solid #17a2b8;'>
                            <h3>ℹ️ Información Importante</h3>
                            <ul>
                                <strong>Por favor ingrese al enlace para imprimir el formulario que deberá presentar el día de su cita.</strong>
                                <li>Una vez ingresado al enlace encontrará el botón de <strong>imprimir.</strong></li>
                                <li>imprima el formulario según sus preferencias de impresión y presentelo el día de su cita.</li>
                                <li>Le recomendamos presentarse <strong>15 minutos antes</strong> de su hora programada.</li>
                            </ul>
                        </div>

                        <div class='text-center'>
                            <a href='{urlFormulario}' class='btn' style='color: #ffffff !important; text-decoration: none;'>🔗 Acceder para imprimir</a>
                        </div>
                 
                        <div style='text-align: center; margin-top: 40px;'>
                            <p style='font-size: 16px; color: #007bff;'>
                                <strong>¡Lo esperamos!</strong>
                            </p>
                        </div>
                
                        <div class='footer'>
                            <hr style='border: none; border-top: 1px solid #ddd; margin: 20px 0;'>
                            <p>Este es un correo automático, por favor no responda a este mensaje.</p>
                            <p>© 2025 Coperex - Todos los derechos reservados.</p>
                        </div>
                    </div>
                </body>
                </html>";

                email.Body = builder.ToMessageBody();

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(_configuration["EmailSettings:SmtpServer"], Int32.Parse(_configuration["EmailSettings:Port"]), SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_configuration["EmailSettings:Username"], _configuration["EmailSettings:Password"]);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);

                _logger.LogInformation($"Correo enviado exitosamente a {emailCliente} para cita con token {tokenFormulario}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error enviando correo a {emailCliente}: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> EnviarCorreoNotificacionVendedorAsync(string emailVendedor, string nombreVendedor, string nombreCliente, string telefonoCliente, string emailCliente, string cui, DateTime fechaCita, TimeSpan horaInicio, TimeSpan horaFin, int numeroVentanilla, string observaciones, int numeroCita)
        {
            if (string.IsNullOrEmpty(emailVendedor) || string.IsNullOrEmpty(nombreVendedor))
            {
                return false;
            }

            try
            {
                var email = new MimeMessage();
                email.From.Add(MailboxAddress.Parse(_configuration["EmailSettings:From"]));
                email.To.Add(MailboxAddress.Parse(emailVendedor));
                email.Subject = $"Nueva Cita #{numeroCita} - Ventanilla {numeroVentanilla}";

                // Formatear las horas de manera simple
                var horaInicioStr = $"{horaInicio.Hours:D2}:{horaInicio.Minutes:D2}";
                var horaFinStr = $"{horaFin.Hours:D2}:{horaFin.Minutes:D2}";

                var builder = new BodyBuilder();
                builder.HtmlBody = $@"
        <html>
        <head>
            <style>
                body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                .container {{ width: 100%; max-width: 600px; margin: 0 auto; padding: 20px; }}
                h1 {{ color: #007bff; text-align: center; }}
                .cita-details {{ background-color: #f8f9fa; padding: 20px; border-radius: 8px; margin: 20px 0; border-left: 4px solid #007bff; }}
                .cliente-details {{ background-color: #e7f3ff; padding: 20px; border-radius: 8px; margin: 20px 0; border-left: 4px solid #007bff; }}
                .observaciones {{ background-color: #fff3cd; padding: 15px; border-radius: 5px; margin: 20px 0; border-left: 4px solid #ffc107; }}
                .footer {{ margin-top: 30px; font-size: 0.8em; color: #666; text-align: center; }}
                .highlight {{ background-color: #d4edda; padding: 10px; border-radius: 5px; margin: 10px 0; }}
            </style>
        </head>
        <body>
            <div class='container'>
                <h1>📅 Nueva Cita Programada</h1>
                
                <p>Estimado/a <strong>{nombreVendedor}</strong>,</p>
                
                <p>Se ha programado una nueva cita en su ventanilla. A continuación, encontrará los detalles:</p>
                
                <div class='cita-details'>
                    <h3>🏢 Información de la Cita</h3>
                    <p><strong>🎫 Número de Cita:</strong> {numeroCita}</p>
                    <p><strong>📅 Fecha:</strong> {fechaCita:dddd, dd 'de' MMMM 'de' yyyy}</p>
                    <p><strong>🕐 Horario:</strong> {horaInicioStr} - {horaFinStr}</p>
                    <p><strong>🏢 Ventanilla:</strong> Número {numeroVentanilla}</p>
                </div>
                
                <div class='cliente-details'>
                    <h3>👤 Datos del Cliente</h3>
                    <p><strong>👤 Nombre:</strong> {nombreCliente}</p>
                    <p><strong>📱 Teléfono:</strong> {(!string.IsNullOrEmpty(telefonoCliente) ? telefonoCliente : "No proporcionado")}</p>
                    <p><strong>📧 Email:</strong> {(!string.IsNullOrEmpty(emailCliente) ? emailCliente : "No proporcionado")}</p>
                    <p><strong>🆔 CUI:</strong> {cui}</p>
                </div>";

                // Agregar observaciones solo si existen
                if (!string.IsNullOrEmpty(observaciones))
                {
                    builder.HtmlBody += $@"
                <div class='observaciones'>
                    <h3>📝 Observaciones del Cliente</h3>
                    <p><em>{observaciones}</em></p>
                </div>";
                }

                builder.HtmlBody += $@"
                <div class='highlight'>
                    <h3>ℹ️ Recordatorio</h3>
                    <ul>
                        <li>El cliente debe presentar el formulario impreso</li>
                        <li>Verifique que el CUI coincida con el documento de identidad</li>
                        <li>Mantenga el horario programado para optimizar el servicio</li>
                    </ul>
                </div>
                
                <div style='text-align: center; margin-top: 40px;'>
                    <p style='font-size: 16px; color: #007bff;'>
                        <strong>¡Que tenga un excelente día!</strong>
                    </p>
                </div>
                
                <div class='footer'>
                    <hr style='border: none; border-top: 1px solid #ddd; margin: 20px 0;'>
                    <p>Este es un correo automático, por favor no responda a este mensaje.</p>
                    <p>© 2025 CitasCoperex - Gestión de Citas</p>
                </div>
            </div>
        </body>
        </html>";

                email.Body = builder.ToMessageBody();

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(_configuration["EmailSettings:SmtpServer"], Int32.Parse(_configuration["EmailSettings:Port"]), SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_configuration["EmailSettings:Username"], _configuration["EmailSettings:Password"]);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);

                _logger.LogInformation($"Correo de notificación enviado exitosamente al vendedor {nombreVendedor} ({emailVendedor})");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error enviando correo al vendedor {emailVendedor}: {ex.Message}");
                return false;
            }
        }
    }
}
