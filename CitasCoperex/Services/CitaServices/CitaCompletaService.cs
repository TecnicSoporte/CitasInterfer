using AutoMapper;
using CitasCoperex.DTOs.CitaDTOs;
using CitasCoperex.DTOs.ClientesDTOs;
using CitasCoperex.DTOs.FormulariosDTO;
using CitasCoperex.DTOs.HorarioDTOs;
using CitasCoperex.DTOs.HorarioVentanillaDTOs;
using CitasCoperex.Models;
using CitasCoperex.Services.EmailService;
using CitasCoperex.Services.FormularioServices;
using CitasCoperex.Services.HorarioServices;
using CitasCoperex.Services.NotificationServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace CitasCoperex.Services.CitaServices
{
    /// <summary>
    /// Servicio que gestiona la creación completa de citas en el sistema, encapsulando todo el flujo
    /// desde la validación inicial hasta la notificación final.
    /// </summary>
    /// <remarks>
    /// Este servicio centraliza la lógica compleja de creación de citas que involucra:
    /// - Validación de restricciones temporales (24 horas entre citas)
    /// - Verificación de disponibilidad de horarios y ventanillas
    /// - Asignación automática y aleatoria de ventanillas
    /// - Creación transaccional de entidades relacionadas (Cliente, Cita, HorarioVentanilla)
    /// - Generación de formularios con tokens únicos
    /// - Envío de notificaciones por correo al cliente y vendedor
    /// - Actualización de disponibilidad en tiempo real
    ///
    /// Patrones implementados:
    /// - Dependency Injection para desacoplamiento
    /// - Unit of Work mediante transacciones de Entity Framework
    /// - Service Layer para encapsular lógica de negocio
    /// </remarks>
    public class CitaCompletaService : ICitaCompletaService
    {
        /// <summary>
        /// Contexto de Entity Framework para acceso a datos.
        /// </summary>
        private readonly CitasCoperexContext _context;

        /// <summary>
        /// AutoMapper para conversión entre DTOs y entidades.
        /// </summary>
        private readonly IMapper _mapper;

        /// <summary>
        /// Servicio para gestión de disponibilidad de horarios y ventanillas.
        /// </summary>
        private readonly IDisponibilidadHorarioService _disponibilidadHorarioService;

        /// <summary>
        /// Servicio para notificaciones de cambios de disponibilidad.
        /// </summary>
        private readonly IDisponibilidadNotificationService _notificationService;

        /// <summary>
        /// Servicio para generación de formularios con tokens únicos.
        /// </summary>
        private IFormularioGeneradoService _formularioService;

        /// <summary>
        /// Servicio para envío de correos electrónicos.
        /// </summary>
        private readonly IEmailService _emailService;

        /// <summary>
        /// Información del entorno de hosting.
        /// </summary>
        private readonly IWebHostEnvironment webHostEnvironment;

        /// <summary>
        /// Generador de números aleatorios para asignación equitativa de ventanillas.
        /// </summary>
        private static readonly Random _random = new Random();

        /// <summary>
        /// Inicializa una nueva instancia del servicio CitaCompletaService.
        /// </summary>
        /// <param name="context">Contexto de Entity Framework</param>
        /// <param name="mapper">AutoMapper para conversiones</param>
        /// <param name="disponibilidadService">Servicio de disponibilidad de horarios</param>
        /// <param name="notificationService">Servicio de notificaciones</param>
        /// <param name="formularioService">Servicio de generación de formularios</param>
        /// <param name="emailService">Servicio de correo electrónico</param>
        /// <param name="webHostEnvironment">Entorno de hosting</param>
        public CitaCompletaService(
     CitasCoperexContext context,
     IMapper mapper,
     IDisponibilidadHorarioService disponibilidadService,
     IDisponibilidadNotificationService notificationService,
     IFormularioGeneradoService formularioService,
     IEmailService emailService,
     IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _mapper = mapper;
            _disponibilidadHorarioService = disponibilidadService;
            _notificationService = notificationService;
            _formularioService = formularioService;
            _emailService = emailService;
            this.webHostEnvironment = webHostEnvironment;
        }

        /// <summary>
        /// Crea una cita completa de manera transaccional, incluyendo cliente, cita, formulario y notificaciones.
        /// </summary>
        /// <param name="citaDto">DTO con todos los datos necesarios para crear la cita completa</param>
        /// <returns>CitaReadDto con la información completa de la cita creada</returns>
        /// <exception cref="InvalidOperationException">
        /// Se lanza cuando:
        /// - El cliente debe esperar 24 horas desde su última cita
        /// - No hay ventanillas disponibles para el horario seleccionado
        /// - No se encuentra la ventanilla asignada
        /// </exception>
        /// <remarks>
        /// Flujo de ejecución:
        /// 1. Inicia transacción de base de datos
        /// 2. Valida restricción temporal de 24 horas
        /// 3. Verifica disponibilidad de ventanillas
        /// 4. Asigna ventanilla aleatoriamente
        /// 5. Crea/encuentra relación HorarioVentanilla
        /// 6. Registra nuevo cliente
        /// 7. Crea la cita asociada
        /// 8. Genera formulario con token (válido 30 días) (TODO: implementar expiración)
        /// 9. Confirma transacción
        /// 10. Envía correos al cliente y vendedor
        /// 11. Notifica cambios de disponibilidad
        /// 12. Retorna cita creada con navegaciones completas
        ///
        /// En caso de error, se realiza rollback automático de la transacción.
        /// </remarks>
        public async Task<CitaReadDto> CrearCitaCompletaAsync(CitaCompletaCreateDto citaDto)
        {
            using IDbContextTransaction transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Validar que el cliente pueda crear una nueva cita (24 horas de espera)
                if (!await PuedeCrearNuevaCitaAsync(citaDto.Cui!))
                {
                    throw new InvalidOperationException("Estimado usuario, debe esperar al menos 24 horas desde la generación de su última cita para generar una nueva cita.");
                }
                // Verificar disponibilidad de horarios y ventanillas
                if (!await _disponibilidadHorarioService.TieneVentanillasDisponiblesAsync(citaDto.IdHorario))
                {
                    throw new InvalidOperationException("No hay ventanillas disponibles para este horario");
                }

                // Asignar ventanilla aleatoria
                int numeroVentanilla = await AsignarVentanillaAleatoria(citaDto.IdHorario);

                // Obtener ID de ventanilla
                Ventanilla? ventanilla = await _context.Ventanillas
                    .FirstOrDefaultAsync(v => v.Numero == numeroVentanilla && v.Estado == true);

                if (ventanilla == null)
                {
                    throw new InvalidOperationException($"Ventanilla {numeroVentanilla} no encontrada");
                }

                // Crear o encontrar HorarioVentanilla
                HorarioVentanilla? horarioVentanilla = await _context.HorarioVentanillas
                    .FirstOrDefaultAsync(hv => hv.IdHorario == citaDto.IdHorario && hv.IdVentanilla == ventanilla.Id);

                if (horarioVentanilla == null)
                {
                    HorarioVentanillaCreateDto? horarioVentanillaDto = new HorarioVentanillaCreateDto
                    {
                        IdHorario = citaDto.IdHorario,
                        IdVentanilla = ventanilla.Id,
                        Estado = true
                    };

                    horarioVentanilla = _mapper.Map<HorarioVentanilla>(horarioVentanillaDto);
                    _context.HorarioVentanillas.Add(horarioVentanilla);
                    await _context.SaveChangesAsync();
                }

                // Crear cliente
                ClienteCreateDto clienteCreateDto = new()
                {
                    Nombre = citaDto.NombreCliente,
                    Telefono = citaDto.TelefonoCliente,
                    Email = citaDto.EmailCliente,
                    FechaRegistro = DateTime.Now,
                    Cui = citaDto.Cui,
                    Estado = true
                };

                Cliente? cliente = _mapper.Map<Cliente>(clienteCreateDto);
                _context.Clientes.Add(cliente);
                await _context.SaveChangesAsync();

                // Crear cita
                CitaCreateDto? citaCreateDto = new CitaCreateDto
                {
                    IdHorarioVentanilla = horarioVentanilla.Id,
                    IdCliente = cliente.Id, // Usar el ID del cliente creado
                    Observaciones = citaDto.Observaciones
                };

                Cita? cita = _mapper.Map<Cita>(citaCreateDto);
                _context.Citas.Add(cita);
                await _context.SaveChangesAsync();

                // Crear formulario
                FormularioGeneradoCreateDto formularioDto = new()
                {
                    IdCita = cita.Id,
                    FechaExpiracion = DateTime.Now.AddDays(30)
                };

                FormularioGeneradoReadDto formularioGeneradoReadDto = await _formularioService.CrearFormularioAsync(formularioDto);

                await transaction.CommitAsync();

                // Obtener información completa para los correos
                Horario? horarioInfo = await _context.Horarios.FirstAsync(h => h.Id == citaDto.IdHorario);

                // Obtener información del vendedor de la ventanilla asignada
                Ventanilla? ventanillaConVendedor = await _context.Ventanillas
                    .Include(v => v.IdVendedorNavigation)
                    .FirstOrDefaultAsync(v => v.Numero == numeroVentanilla && v.Estado == true);

                // 1.Enviar correo al cliente
                if (!string.IsNullOrEmpty(citaDto.EmailCliente))
                {
                    var emailClienteEnviado = await _emailService.EnviarCorreoCitaGeneradaAsync(
                        citaDto.EmailCliente,
                        citaDto.NombreCliente,
                        formularioGeneradoReadDto.Token,
                        horarioInfo.Fecha.ToDateTime(TimeOnly.MinValue),
                        horarioInfo.HoraInicio.ToTimeSpan(),
                        horarioInfo.HoraFin.ToTimeSpan(),
                        numeroVentanilla
                    );

                    if (!emailClienteEnviado)
                    {
                        Console.WriteLine($"No se pudo enviar el correo al cliente {citaDto.EmailCliente}");
                    }
                }

                // 2. Enviar correo al vendedor
                if (ventanillaConVendedor?.IdVendedorNavigation != null &&
                    !string.IsNullOrEmpty(ventanillaConVendedor.IdVendedorNavigation.Email))
                {
                    bool emailVendedorEnviado = await _emailService.EnviarCorreoNotificacionVendedorAsync(
                        ventanillaConVendedor.IdVendedorNavigation.Email,
                        ventanillaConVendedor.IdVendedorNavigation.Nombre,
                        citaDto.NombreCliente,
                        citaDto.TelefonoCliente,
                        citaDto.EmailCliente,
                        citaDto.Cui,
                        horarioInfo.Fecha.ToDateTime(TimeOnly.MinValue),
                        horarioInfo.HoraInicio.ToTimeSpan(),
                        horarioInfo.HoraFin.ToTimeSpan(),
                        numeroVentanilla,
                        citaDto.Observaciones,
                        cita.Id
                    );

                    if (!emailVendedorEnviado)
                    {
                        Console.WriteLine($"No se pudo enviar el correo al vendedor {ventanillaConVendedor.IdVendedorNavigation.Email}");
                    }
                }
                else
                {
                    Console.WriteLine($"No se encontró vendedor con email para la ventanilla {numeroVentanilla}");
                }

                // Notificar cambios de disponibilidad después de confirmar la transacción
                await _notificationService.VerificarYNotificarCambiosDisponibilidad(citaDto.IdHorario);

                // Verificar si la fecha completa ya no tiene disponibilidad
                var horario = await _context.Horarios.FindAsync(citaDto.IdHorario);
                if (horario != null)
                {
                    var fechasDisponibles = await _disponibilidadHorarioService.GetFechasDisponiblesAsync();
                    if (!fechasDisponibles.Contains(horario.Fecha))
                    {
                        await _notificationService.NotificarFechaNoDisponible(horario.Fecha);
                    }
                }

                // Retornar cita creada con navegación incluye Cliente
                var citaCreada = await _context.Citas
                    .Include(c => c.IdHorarioVentanillaNavigation)
                        .ThenInclude(hv => hv.IdHorarioNavigation)
                    .Include(c => c.IdHorarioVentanillaNavigation)
                        .ThenInclude(hv => hv.IdVentanillaNavigation)
                    .Include(c => c.IdClienteNavigation)
                    .FirstAsync(c => c.Id == cita.Id);

                return _mapper.Map<CitaReadDto>(citaCreada);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        /// <summary>
        /// Asigna aleatoriamente una ventanilla disponible para un horario específico.
        /// </summary>
        /// <param name="idHorario">Identificador del horario para el cual asignar ventanilla</param>
        /// <returns>Número de la ventanilla asignada</returns>
        /// <exception cref="InvalidOperationException">Se lanza cuando no hay ventanillas disponibles</exception>
        /// <remarks>
        /// Lógica de asignación:
        /// 1. Obtiene horarios disponibles para la fecha del horario especificado
        /// 2. Filtra el horario específico y sus ventanillas libres
        /// 3. Selecciona aleatoriamente una ventanilla de las disponibles usando Random
        /// 4. Retorna el número de ventanilla para asignación
        ///
        /// La asignación aleatoria garantiza distribución equitativa de la carga de trabajo
        /// entre las diferentes ventanillas disponibles.
        /// </remarks>
        public async Task<int> AsignarVentanillaAleatoria(int idHorario)
        {
            List<HorarioDisponibleDto>? horarios = await _disponibilidadHorarioService.GetHorariosDisponiblesPorFechaAsync(
                (await _context.Horarios.FindAsync(idHorario))!.Fecha);

            HorarioDisponibleDto? horarioDisponible = horarios.FirstOrDefault(horarioDisponibleDTO => horarioDisponibleDTO.IdHorario == idHorario);

            if (horarioDisponible?.VentanillasLibres?.Any() != true)
            {
                throw new InvalidOperationException("No hay ventanillas disponibles");
            }

            int indiceAleatorio = _random.Next(horarioDisponible.VentanillasLibres.Count);
            return horarioDisponible.VentanillasLibres[indiceAleatorio];
        }

        /// <summary>
        /// Valida si un cliente puede crear una nueva cita basado en la restricción temporal de 24 horas.
        /// </summary>
        /// <param name="cui">Código Único de Identificación del cliente</param>
        /// <returns>
        /// true si puede crear una nueva cita (sin citas anteriores o han pasado 24+ horas);
        /// false si debe esperar más tiempo
        /// </returns>
        /// <remarks>
        /// Regla de negocio implementada:
        /// - Un cliente identificado por CUI solo puede generar una cita cada 24 horas
        /// - Se busca la cita más reciente del cliente por CUI
        /// - Si no tiene citas anteriores, se permite crear nueva cita
        /// - Si tiene citas anteriores, se calcula la diferencia de tiempo desde la última
        /// - Se permite nueva cita solo si han transcurrido al menos 24 horas (1440 minutos)
        ///
        /// Esta restricción previene el abuso del sistema y garantiza disponibilidad equitativa.
        /// </remarks>
        public async Task<bool> PuedeCrearNuevaCitaAsync(string cui)
        {
            // Buscar la cita más reciente del cliente por CUI
            var ultimaCita = await _context.Citas
                .Include(c => c.IdClienteNavigation)
                .Where(c => c.IdClienteNavigation.Cui == cui)
                .OrderByDescending(c => c.FechaCreacion)
                .FirstOrDefaultAsync();

            // Si no tiene citas anteriores, puede crear una nueva
            if (ultimaCita == null)
                return true;

            // Verificar si han pasado al menos 24 horas desde la última cita
            var diferenciaTiempo = DateTime.Now - ultimaCita.FechaCreacion;
            return diferenciaTiempo.TotalHours >= 24;
        }
    }
}