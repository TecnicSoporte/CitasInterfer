# Servicios de Negocio - CitasCoperex

Los servicios del sistema encapsulan la lógica de negocio compleja, coordinando operaciones entre múltiples entidades y proporcionando funcionalidades de alto nivel.

## 🏗️ Arquitectura de Servicios

### Principios de Diseño

- **Single Responsibility**: Cada servicio tiene una responsabilidad específica
- **Dependency Injection**: Todas las dependencias inyectadas vía constructor
- **Separation of Concerns**: Lógica de negocio separada de acceso a datos
- **Transaction Management**: Operaciones atómicas con rollback automático

### Patrones Implementados

| Patrón | Descripción | Ejemplos |
|--------|-------------|----------|
| **Service Layer** | Encapsulación de lógica de negocio | Todos los servicios |
| **Unit of Work** | Transacciones atómicas | `CitaCompletaService` |
| **Factory Pattern** | Creación de objetos complejos | Generación de formularios |
| **Observer Pattern** | Notificaciones asíncronas | Sistema SignalR |

## 🔧 Servicios Principales

### [CitaCompletaService](cita-completa-service.md)
**Propósito**: Gestión completa del proceso de creación de citas

- **Validaciones de negocio**: Restricción temporal de 24 horas
- **Asignación inteligente**: Ventanillas aleatorias para distribución equitativa
- **Transacciones complejas**: Cliente + Cita + HorarioVentanilla + Formulario
- **Notificaciones automáticas**: Correos y actualizaciones en tiempo real

```csharp
// Creación transaccional completa
var citaCreada = await _citaCompletaService.CrearCitaCompletaAsync(citaDto);
```

### [EmailService](email-service.md)
**Propósito**: Comunicación automatizada por correo electrónico

- **Templates HTML responsivos**: Diseño profesional y adaptable
- **Tipos de notificación**: Cliente (confirmación) y Vendedor (nueva cita)
- **Configuración SMTP segura**: Soporte para múltiples proveedores
- **Manejo robusto de errores**: Sin fallar operaciones críticas

```csharp
// Notificación al cliente con enlace de formulario
await _emailService.EnviarCorreoCitaGeneradaAsync(
    email, nombre, token, fecha, horaInicio, horaFin, ventanilla
);
```

### [FormularioGeneradoService](formulario-generado-service.md)
**Propósito**: Sistema de acceso mediante tokens únicos

- **Tokens seguros**: GUIDs únicos con expiración controlada
- **Acceso público**: Sin autenticación tradicional
- **Carga optimizada**: Eager loading de navegaciones complejas
- **Validación automática**: Verificación de vigencia temporal

```csharp
// Consulta completa por token con validación
var formulario = await _formularioService.ObtenerPorTokenAsync(token);
if (formulario?.EsValido == true) { /* mostrar información */ }
```

### DisponibilidadHorarioService
**Propósito**: Gestión de disponibilidad de horarios y ventanillas

- **Cálculos dinámicos**: Disponibilidad en tiempo real
- **Optimización de consultas**: Filtrado eficiente por estado
- **Algoritmos inteligentes**: Asignación equitativa de recursos
- **Integración temporal**: Fechas futuras y horarios válidos

```csharp
// Obtener horarios con ventanillas disponibles
var horariosDisponibles = await _disponibilidadService
    .GetHorariosDisponiblesPorFechaAsync(fecha);
```

### DisponibilidadNotificationService
**Propósito**: Notificaciones en tiempo real via SignalR

- **Eventos específicos**: Cambios de disponibilidad dirigidos
- **Grupos dinámicos**: Notificaciones por contexto
- **Integración automática**: Disparada por cambios en el sistema
- **Experiencia fluida**: Actualizaciones instantáneas en UI

```csharp
// Notificar cambios después de crear cita
await _notificationService.VerificarYNotificarCambiosDisponibilidad(idHorario);
```

## 🔄 Flujo de Interacción entre Servicios

### Creación de Cita Completa

```mermaid
graph TD
    A[CitaCompletaService] --> B[DisponibilidadHorarioService]
    A --> C[FormularioGeneradoService]
    A --> D[EmailService]
    A --> E[DisponibilidadNotificationService]

    B --> F{Validar Disponibilidad}
    F -->|✅ Disponible| G[Asignar Ventanilla]
    F -->|❌ No disponible| H[Error]

    G --> I[Crear Transacción]
    I --> J[Cliente + Cita + HorarioVentanilla]
    J --> C
    C --> K[Generar Token]

    K --> L[Commit Transacción]
    L --> D
    L --> E

    D --> M[Correo Cliente]
    D --> N[Correo Vendedor]
    E --> O[Notificación SignalR]

    style A fill:#e1f5fe
    style L fill:#c8e6c9
    style H fill:#ffcdd2
```

### Consulta de Disponibilidad

```mermaid
graph LR
    A[Cliente] --> B[DisponibilidadHorarioService]
    B --> C[Calcular Ventanillas Libres]
    C --> D[HorarioDisponibleDto]

    E[CitaCompletaService] --> F[Validar Disponibilidad]
    F --> G[Asignar Aleatoriamente]

    H[Crear Nueva Cita] --> I[DisponibilidadNotificationService]
    I --> J[Actualizar UI Tiempo Real]

    style D fill:#e8f5e8
    style J fill:#fff3cd
```

## 🎯 Inyección de Dependencias

### Configuración en Program.cs

```csharp
// Servicios de negocio
builder.Services.AddScoped<ICitaCompletaService, CitaCompletaService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IFormularioGeneradoService, FormularioGeneradoService>();
builder.Services.AddScoped<IDisponibilidadHorarioService, DisponibilidadHorarioService>();
builder.Services.AddScoped<IDisponibilidadNotificationService, DisponibilidadNotificationService>();

// Infraestructura
builder.Services.AddDbContext<CitasCoperexContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddSignalR();
```

### Patrón de Construcción

```csharp
public class CitaCompletaService : ICitaCompletaService
{
    private readonly CitasCoperexContext _context;
    private readonly IMapper _mapper;
    private readonly IDisponibilidadHorarioService _disponibilidadService;
    private readonly IEmailService _emailService;
    // ... más dependencias

    public CitaCompletaService(
        CitasCoperexContext context,
        IMapper mapper,
        IDisponibilidadHorarioService disponibilidadService,
        IEmailService emailService
        // ... inyección de todas las dependencias
    )
    {
        _context = context;
        _mapper = mapper;
        _disponibilidadService = disponibilidadService;
        _emailService = emailService;
        // ... asignación de dependencias
    }
}
```

## 🔒 Manejo de Transacciones

### Patrón Unit of Work

```csharp
public async Task<CitaReadDto> CrearCitaCompletaAsync(CitaCompletaCreateDto citaDto)
{
    using IDbContextTransaction transaction = await _context.Database.BeginTransactionAsync();

    try
    {
        // Validaciones de negocio
        await ValidarRegrasDeNegocio(citaDto);

        // Operaciones múltiples
        var cliente = await CrearCliente(citaDto);
        var cita = await CrearCita(cliente, citaDto);
        var formulario = await CrearFormulario(cita);

        // Commit atómico
        await transaction.CommitAsync();

        // Operaciones no críticas (correos, notificaciones)
        await EnviarNotificaciones(cita, formulario);

        return await ObtenerCitaCompleta(cita.Id);
    }
    catch
    {
        await transaction.RollbackAsync();
        throw;
    }
}
```

### Operaciones No Críticas

```csharp
// Después del commit, operaciones que no deben fallar la transacción
try
{
    await _emailService.EnviarCorreoCitaGeneradaAsync(/* parámetros */);
}
catch (Exception ex)
{
    _logger.LogWarning($"No se pudo enviar correo: {ex.Message}");
    // No relanzar la excepción - la cita ya se creó exitosamente
}
```

## 📊 Validaciones de Negocio

### Restricciones Temporales

```csharp
public async Task<bool> PuedeCrearNuevaCitaAsync(string cui)
{
    var ultimaCita = await _context.Citas
        .Include(c => c.IdClienteNavigation)
        .Where(c => c.IdClienteNavigation.Cui == cui)
        .OrderByDescending(c => c.FechaCreacion)
        .FirstOrDefaultAsync();

    if (ultimaCita == null) return true;

    var diferenciaTiempo = DateTime.Now - ultimaCita.FechaCreacion;
    return diferenciaTiempo.TotalHours >= 24;
}
```

### Validación de Disponibilidad

```csharp
public async Task<bool> TieneVentanillasDisponiblesAsync(int idHorario)
{
    var horario = await _context.Horarios.FindAsync(idHorario);
    if (horario == null || horario.Fecha < DateOnly.FromDateTime(DateTime.Today))
        return false;

    var horariosDisponibles = await GetHorariosDisponiblesPorFechaAsync(horario.Fecha);
    return horariosDisponibles.Any(h => h.IdHorario == idHorario && h.VentanillasDisponibles > 0);
}
```

## 🚀 Optimizaciones de Rendimiento

### Consultas Eficientes

```csharp
// Single query con múltiples navegaciones
var citaCompleta = await _context.Citas
    .Include(c => c.IdHorarioVentanillaNavigation)
        .ThenInclude(hv => hv.IdHorarioNavigation)
    .Include(c => c.IdHorarioVentanillaNavigation)
        .ThenInclude(hv => hv.IdVentanillaNavigation)
            .ThenInclude(v => v.IdVendedorNavigation)
    .Include(c => c.IdClienteNavigation)
    .FirstAsync(c => c.Id == citaId);
```

### Operaciones Asíncronas

```csharp
// Envío paralelo de correos
var tareaCorreoCliente = _emailService.EnviarCorreoCitaGeneradaAsync(/* parámetros cliente */);
var tareaCorreoVendedor = _emailService.EnviarCorreoNotificacionVendedorAsync(/* parámetros vendedor */);

// Esperar ambos correos en paralelo
await Task.WhenAll(tareaCorreoCliente, tareaCorreoVendedor);
```

### Caching Estratégico

```csharp
// Cache de horarios disponibles por fecha
public async Task<List<HorarioDisponibleDto>> GetHorariosDisponiblesConCacheAsync(DateOnly fecha)
{
    var cacheKey = $"horarios_disponibles_{fecha:yyyy-MM-dd}";
    var cached = await _cache.GetAsync<List<HorarioDisponibleDto>>(cacheKey);

    if (cached != null) return cached;

    var horarios = await GetHorariosDisponiblesPorFechaAsync(fecha);
    await _cache.SetAsync(cacheKey, horarios, TimeSpan.FromMinutes(5));

    return horarios;
}
```

## 🔍 Logging y Monitoreo

### Puntos de Logging Críticos

```csharp
// Inicio de operaciones importantes
_logger.LogInformation($"Iniciando creación de cita para CUI: {citaDto.Cui}");

// Después de validaciones críticas
_logger.LogInformation($"Validaciones exitosas para horario {citaDto.IdHorario}");

// Después de operaciones transaccionales
_logger.LogInformation($"Cita {cita.Id} creada exitosamente");

// Errores no críticos
_logger.LogWarning($"No se pudo enviar correo a {email}, pero cita fue creada");

// Errores críticos
_logger.LogError(ex, $"Error crítico creando cita para {citaDto.Cui}");
```

### Métricas de Negocio

```csharp
// Contadores de operaciones
_metrics.IncrementCounter("citas_creadas_total");
_metrics.IncrementCounter("emails_enviados_total", new[] { "type", "cliente" });
_metrics.RecordValue("tiempo_creacion_cita", stopwatch.ElapsedMilliseconds);

// Distribución de ventanillas
_metrics.IncrementCounter("ventanillas_asignadas", new[] { "numero", ventanilla.ToString() });
```

## 🧪 Testing de Servicios

### Mocking de Dependencias

```csharp
[Test]
public async Task CrearCitaCompleta_ConDatosValidos_DebeCrearExitosamente()
{
    // Arrange
    var mockDisponibilidad = new Mock<IDisponibilidadHorarioService>();
    var mockEmail = new Mock<IEmailService>();
    var mockFormulario = new Mock<IFormularioGeneradoService>();

    mockDisponibilidad.Setup(x => x.TieneVentanillasDisponiblesAsync(It.IsAny<int>()))
                     .ReturnsAsync(true);

    var service = new CitaCompletaService(context, mapper, mockDisponibilidad.Object,
                                        mockEmail.Object, mockFormulario.Object);

    // Act
    var resultado = await service.CrearCitaCompletaAsync(citaDto);

    // Assert
    Assert.IsNotNull(resultado);
    mockEmail.Verify(x => x.EnviarCorreoCitaGeneradaAsync(It.IsAny<string>(),
                                                         It.IsAny<string>(),
                                                         It.IsAny<Guid>(),
                                                         It.IsAny<DateTime>(),
                                                         It.IsAny<TimeSpan>(),
                                                         It.IsAny<TimeSpan>(),
                                                         It.IsAny<int>()), Times.Once);
}
```

### Testing de Transacciones

```csharp
[Test]
public async Task CrearCitaCompleta_ConErrorEnFormulario_DebeHacerRollback()
{
    // Arrange
    var mockFormulario = new Mock<IFormularioGeneradoService>();
    mockFormulario.Setup(x => x.CrearFormularioAsync(It.IsAny<FormularioGeneradoCreateDto>()))
                 .ThrowsAsync(new InvalidOperationException("Error simulado"));

    // Act & Assert
    await Assert.ThrowsAsync<InvalidOperationException>(() =>
        service.CrearCitaCompletaAsync(citaDto));

    // Verificar que no se crearon entidades
    var clienteCreado = await context.Clientes.AnyAsync(c => c.Cui == citaDto.Cui);
    Assert.IsFalse(clienteCreado);
}
```

Los servicios de CitasCoperex proporcionan una capa de negocio robusta y bien estructurada, coordinando operaciones complejas mientras mantienen la integridad de los datos y una experiencia de usuario fluida.