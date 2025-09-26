# CitaCompletaService - Servicio de Creación de Citas

El `CitaCompletaService` es el servicio central que gestiona todo el flujo de creación de citas completas en el sistema, desde la validación inicial hasta las notificaciones finales.

## Información General

**Ubicación**: `CitasCoperex.Services.CitaServices.CitaCompletaService`
**Interfaz**: `ICitaCompletaService`
**Propósito**: Creación transaccional de citas completas con validaciones de negocio

### Responsabilidades Principales

- **Validación temporal**: Restricción de 24 horas entre citas por cliente
- **Gestión de disponibilidad**: Verificación y asignación de ventanillas
- **Creación transaccional**: Cliente, Cita, HorarioVentanilla y Formulario
- **Notificaciones**: Correos automáticos y actualizaciones en tiempo real
- **Integridad de datos**: Rollback automático en caso de errores

## Dependencias Inyectadas

| Servicio | Propósito |
|----------|-----------|
| `CitasCoperexContext` | Acceso a base de datos |
| `IMapper` | Conversión entre DTOs y entidades |
| `IDisponibilidadHorarioService` | Verificación de disponibilidad |
| `IDisponibilidadNotificationService` | Notificaciones en tiempo real |
| `IFormularioGeneradoService` | Generación de formularios con tokens |
| `IEmailService` | Envío de correos electrónicos |
| `IWebHostEnvironment` | Información del entorno de hosting |

## Flujo Principal: CrearCitaCompletaAsync

### Diagrama de Flujo

```mermaid
graph TD
    A[CitaCompletaCreateDto] --> B[Iniciar Transacción]
    B --> C{Validar 24h}
    C -->|❌ No válido| Z1[Error: Debe esperar 24h]
    C -->|✅ Válido| D{Verificar Disponibilidad}
    D -->|❌ Sin ventanillas| Z2[Error: No hay disponibilidad]
    D -->|✅ Disponible| E[Asignar Ventanilla Aleatoria]

    E --> F[Buscar/Crear HorarioVentanilla]
    F --> G[Crear Cliente]
    G --> H[Crear Cita]
    H --> I[Crear Formulario]
    I --> J[Commit Transacción]

    J --> K[Enviar Correo Cliente]
    J --> L[Enviar Correo Vendedor]
    J --> M[Notificar Cambios Disponibilidad]

    K --> N[Retornar CitaReadDto]
    L --> N
    M --> N

    style A fill:#e1f5fe
    style N fill:#c8e6c9
    style Z1 fill:#ffcdd2
    style Z2 fill:#ffcdd2
    style J fill:#fff3e0
```

### Implementación Paso a Paso

#### 1. Validación Temporal (24 horas)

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

**Propósito**: Prevenir abuso del sistema y garantizar disponibilidad equitativa

#### 2. Verificación de Disponibilidad

```csharp
if (!await _disponibilidadHorarioService.TieneVentanillasDisponiblesAsync(citaDto.IdHorario))
{
    throw new InvalidOperationException("No hay ventanillas disponibles para este horario");
}
```

**Validación**: Confirma que el horario seleccionado tiene ventanillas libres

#### 3. Asignación Aleatoria de Ventanillas

```csharp
public async Task<int> AsignarVentanillaAleatoria(int idHorario)
{
    var horarios = await _disponibilidadHorarioService
        .GetHorariosDisponiblesPorFechaAsync((await _context.Horarios.FindAsync(idHorario))!.Fecha);

    var horarioDisponible = horarios.FirstOrDefault(h => h.IdHorario == idHorario);

    if (horarioDisponible?.VentanillasLibres?.Any() != true)
    {
        throw new InvalidOperationException("No hay ventanillas disponibles");
    }

    int indiceAleatorio = _random.Next(horarioDisponible.VentanillasLibres.Count);
    return horarioDisponible.VentanillasLibres[indiceAleatorio];
}
```

**Características**:
- **Distribución equitativa** de carga entre ventanillas
- **Selección aleatoria** para evitar patrones predecibles
- **Validación robusta** de disponibilidad real

#### 4. Gestión de HorarioVentanilla

```csharp
var horarioVentanilla = await _context.HorarioVentanillas
    .FirstOrDefaultAsync(hv => hv.IdHorario == citaDto.IdHorario && hv.IdVentanilla == ventanilla.Id);

if (horarioVentanilla == null)
{
    var horarioVentanillaDto = new HorarioVentanillaCreateDto
    {
        IdHorario = citaDto.IdHorario,
        IdVentanilla = ventanilla.Id,
        Estado = true
    };

    horarioVentanilla = _mapper.Map<HorarioVentanilla>(horarioVentanillaDto);
    _context.HorarioVentanillas.Add(horarioVentanilla);
    await _context.SaveChangesAsync();
}
```

**Lógica**: Crear relación horario-ventanilla solo si no existe

#### 5. Creación de Entidades

```csharp
// Cliente
var clienteCreateDto = new ClienteCreateDto
{
    Nombre = citaDto.NombreCliente,
    Telefono = citaDto.TelefonoCliente,
    Email = citaDto.EmailCliente,
    FechaRegistro = DateTime.Now,
    Cui = citaDto.Cui,
    Estado = true
};
var cliente = _mapper.Map<Cliente>(clienteCreateDto);
_context.Clientes.Add(cliente);
await _context.SaveChangesAsync();

// Cita
var citaCreateDto = new CitaCreateDto
{
    IdHorarioVentanilla = horarioVentanilla.Id,
    IdCliente = cliente.Id,
    Observaciones = citaDto.Observaciones
};
var cita = _mapper.Map<Cita>(citaCreateDto);
_context.Citas.Add(cita);
await _context.SaveChangesAsync();

// Formulario
var formularioDto = new FormularioGeneradoCreateDto
{
    IdCita = cita.Id,
    FechaExpiracion = DateTime.Now.AddDays(30)
};
var formulario = await _formularioService.CrearFormularioAsync(formularioDto);
```

#### 6. Confirmación de Transacción

```csharp
await transaction.CommitAsync();
```

**Crítico**: Solo después del commit se ejecutan notificaciones

#### 7. Notificaciones por Correo

##### Correo al Cliente
```csharp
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
}
```

##### Correo al Vendedor
```csharp
if (ventanillaConVendedor?.IdVendedorNavigation != null &&
    !string.IsNullOrEmpty(ventanillaConVendedor.IdVendedorNavigation.Email))
{
    var emailVendedorEnviado = await _emailService.EnviarCorreoNotificacionVendedorAsync(
        ventanillaConVendedor.IdVendedorNavigation.Email,
        ventanillaConVendedor.IdVendedorNavigation.Nombre,
        citaDto.NombreCliente,
        // ... más parámetros
    );
}
```

#### 8. Notificaciones en Tiempo Real

```csharp
// Notificar cambios de disponibilidad
await _notificationService.VerificarYNotificarCambiosDisponibilidad(citaDto.IdHorario);

// Verificar si la fecha completa perdió disponibilidad
var fechasDisponibles = await _disponibilidadHorarioService.GetFechasDisponiblesAsync();
if (!fechasDisponibles.Contains(horario.Fecha))
{
    await _notificationService.NotificarFechaNoDisponible(horario.Fecha);
}
```

#### 9. Retorno de Datos Completos

```csharp
var citaCreada = await _context.Citas
    .Include(c => c.IdHorarioVentanillaNavigation)
        .ThenInclude(hv => hv.IdHorarioNavigation)
    .Include(c => c.IdHorarioVentanillaNavigation)
        .ThenInclude(hv => hv.IdVentanillaNavigation)
    .Include(c => c.IdClienteNavigation)
    .FirstAsync(c => c.Id == cita.Id);

return _mapper.Map<CitaReadDto>(citaCreada);
```

## Manejo de Errores y Transacciones

### Patrón Unit of Work

```csharp
using IDbContextTransaction transaction = await _context.Database.BeginTransactionAsync();

try
{
    // ... operaciones ...
    await transaction.CommitAsync();
}
catch
{
    await transaction.RollbackAsync();
    throw;
}
```

### Tipos de Errores Manejados

| Error | Causa | Mensaje |
|-------|-------|---------|
| **InvalidOperationException** | Cliente debe esperar 24h | "Estimado usuario, debe esperar al menos 24 horas..." |
| **InvalidOperationException** | Sin ventanillas disponibles | "No hay ventanillas disponibles para este horario" |
| **InvalidOperationException** | Ventanilla no encontrada | "Ventanilla {número} no encontrada" |

### Rollback Automático

- **Falla en cualquier paso**: Toda la transacción se revierte
- **Integridad garantizada**: No quedan datos inconsistentes
- **Propagación de errores**: Excepciones originales se mantienen

## Validaciones de Negocio

### Restricción Temporal

```csharp
// Regla: 24 horas mínimo entre citas por CUI
var diferenciaTiempo = DateTime.Now - ultimaCita.FechaCreacion;
return diferenciaTiempo.TotalHours >= 24;
```

### Disponibilidad Real

- **Verificación doble**: Antes y durante la asignación
- **Actualización en tiempo real**: Considera cambios concurrentes
- **Ventanillas activas**: Solo ventanillas con `Estado = true`

### Integridad Referencial

- **Horario válido**: Debe existir en la base de datos
- **Ventanilla activa**: Debe tener vendedor asignado
- **CUI único**: Validado por el sistema de validación CUI

## Patrones Implementados

### 1. Dependency Injection
Todas las dependencias inyectadas via constructor

### 2. Unit of Work
Transacciones de Entity Framework para operaciones atómicas

### 3. Service Layer
Encapsulación de lógica de negocio compleja

### 4. Command Pattern
`CitaCompletaCreateDto` como comando que ejecuta múltiples operaciones

### 5. Factory Pattern
Creación de múltiples entidades relacionadas a partir de un DTO

## Optimizaciones de Rendimiento

### Consultas Eficientes

```csharp
// Single query con múltiples includes para datos completos
var citaCreada = await _context.Citas
    .Include(c => c.IdHorarioVentanillaNavigation)
        .ThenInclude(hv => hv.IdHorarioNavigation)
    .Include(c => c.IdHorarioVentanillaNavigation)
        .ThenInclude(hv => hv.IdVentanillaNavigation)
    .Include(c => c.IdClienteNavigation)
    .FirstAsync(c => c.Id == cita.Id);
```

### Generador de Números Aleatorios

```csharp
private static readonly Random _random = new Random();
```

**Ventaja**: Instancia estática compartida para eficiencia

### Notificaciones Asíncronas

- **Envío paralelo** de correos al cliente y vendedor
- **No bloquean** el retorno de la respuesta principal
- **Logging de errores** sin fallar la operación principal

## Casos de Uso y Ejemplos

### Crear Cita Completa

```csharp
var citaDto = new CitaCompletaCreateDto
{
    IdHorario = 123,
    NombreCliente = "Juan Pérez García",
    TelefonoCliente = "12345678",
    EmailCliente = "juan@email.com",
    ConfirmarEmailCliente = "juan@email.com",
    Cui = "1234567890123",
    Observaciones = "Primera cita para compra de stand"
};

try
{
    var citaCreada = await _citaCompletaService.CrearCitaCompletaAsync(citaDto);
    Console.WriteLine($"Cita creada con ID: {citaCreada.Id}");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
```

### Validar Capacidad del Cliente

```csharp
var puedeCrear = await _citaCompletaService.PuedeCrearNuevaCitaAsync("1234567890123");
if (!puedeCrear)
{
    // Mostrar mensaje de espera al usuario
    return BadRequest("Debe esperar 24 horas antes de crear una nueva cita");
}
```

### Asignación Manual de Ventanilla

```csharp
try
{
    var numeroVentanilla = await _citaCompletaService.AsignarVentanillaAleatoria(horarioId);
    Console.WriteLine($"Ventanilla asignada: {numeroVentanilla}");
}
catch (InvalidOperationException)
{
    // No hay ventanillas disponibles
    return NotFound("Horario sin disponibilidad");
}
```

## Monitoreo y Logging

### Puntos de Logging Recomendados

```csharp
// Al inicio del proceso
_logger.LogInformation($"Iniciando creación de cita para CUI: {citaDto.Cui}");

// Después de validaciones críticas
_logger.LogInformation($"Ventanilla {numeroVentanilla} asignada para horario {citaDto.IdHorario}");

// Después del commit
_logger.LogInformation($"Cita {cita.Id} creada exitosamente para cliente {cliente.Id}");

// Errores de notificación (no críticos)
_logger.LogWarning($"No se pudo enviar correo al cliente {citaDto.EmailCliente}");
```

### Métricas Importantes

- **Tiempo de ejecución** del método completo
- **Tasa de éxito** vs errores por tipo
- **Distribución de ventanillas** asignadas
- **Horarios más demandados**
- **Patrones de error** por validación

El `CitaCompletaService` es el núcleo del sistema de citas, garantizando integridad, performance y una experiencia de usuario fluida mediante la coordinación de múltiples servicios especializados.