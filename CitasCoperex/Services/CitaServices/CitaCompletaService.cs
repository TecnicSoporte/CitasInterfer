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
    public class CitaCompletaService : ICitaCompletaService
    {
        private readonly CitasCoperexContext _context;
        private readonly IMapper _mapper;
        private readonly IDisponibilidadHorarioService _disponibilidadHorarioService;
        private readonly IDisponibilidadNotificationService _notificationService;
        private IFormularioGeneradoService _formularioService;
        private readonly IEmailService _emailService;
        private readonly IWebHostEnvironment webHostEnvironment;
        private static readonly Random _random = new Random();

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

        public async Task<CitaReadDto> CrearCitaCompletaAsync(CitaCompletaCreateDto citaDto)
        {
            using IDbContextTransaction transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Validar que el cliente pueda crear una nueva cita (24 horas de espera)
                if (!await PuedeCrearNuevaCitaAsync(citaDto.Cui!))
                {
                    throw new InvalidOperationException("Estimado usuario debe esperar al menos 24 horas desde la generación de su última cita para generar una nueva cita.");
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
                        citaDto.Observaciones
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