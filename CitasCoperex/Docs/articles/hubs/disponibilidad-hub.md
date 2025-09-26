# DisponibilidadHub - SignalR en Tiempo Real

El `DisponibilidadHub` es el centro de comunicación en tiempo real del sistema, notificando instantáneamente cambios de disponibilidad a todos los clientes conectados.

## Información General

**Ubicación**: `CitasCoperex.Hubs.DisponibilidadHub`
**Hereda de**: `Hub<IDisponibilidadClient>`
**Propósito**: Comunicación bidireccional en tiempo real sobre cambios de disponibilidad

### Características Principales

- **Comunicación type-safe** mediante `IDisponibilidadClient`
- **Gestión de grupos** para notificaciones dirigidas
- **Limpieza automática** de conexiones al desconectar
- **Escalabilidad** compatible con backplane de Redis

## Arquitectura SignalR

### Patrón Hub-Client

```mermaid
graph TB
    A[Clientes Web] --> B[DisponibilidadHub]
    B --> C[IDisponibilidadClient Interface]
    C --> D[Métodos del Cliente]

    E[DisponibilidadNotificationService] --> B
    F[CitaCompletaService] --> E

    D --> G[FechaNoDisponible]
    D --> H[HorarioNoDisponible]
    D --> I[ActualizarVentanillasDisponibles]
```

### Interfaz IDisponibilidadClient

Define los métodos que pueden invocarse en los clientes:

```csharp
public interface IDisponibilidadClient
{
    Task FechaNoDisponible(string fecha);
    Task HorarioNoDisponible(int idHorario);
    Task ActualizarVentanillasDisponibles(int idHorario, int ventanillas);
}
```

## Métodos del Hub

### JoinGroup(string groupName)

Añade la conexión actual a un grupo específico para recibir notificaciones dirigidas.

#### Parámetros
- `groupName`: Nombre del grupo al cual unirse

#### Ejemplos de Grupos
```javascript
// Usuarios viendo una fecha específica
await connection.invoke("JoinGroup", "fecha-2024-03-15");

// Usuarios consultando un horario específico
await connection.invoke("JoinGroup", "horario-123");

// Vista general de calendario
await connection.invoke("JoinGroup", "calendarioGeneral");

// Personal administrativo
await connection.invoke("JoinGroup", "admin");
```

#### Ventajas de la Agrupación
- **Reduce tráfico** enviando solo notificaciones relevantes
- **Mejora rendimiento** del servidor
- **Experiencias personalizadas** según contexto del usuario
- **Facilita debugging** y monitoreo

### LeaveGroup(string groupName)

Remueve la conexión actual de un grupo específico.

#### Casos de Uso
```javascript
// Usuario navega de una fecha a otra
await connection.invoke("LeaveGroup", "fecha-2024-03-15");
await connection.invoke("JoinGroup", "fecha-2024-03-16");

// Usuario cambia de vista
await connection.invoke("LeaveGroup", "horario-123");
await connection.invoke("JoinGroup", "calendarioGeneral");
```

#### Beneficios
- **Optimización de recursos** del servidor
- **Mejor experiencia** sin notificaciones irrelevantes
- **Debugging más preciso** con grupos específicos

### OnDisconnectedAsync(Exception? exception)

Maneja la desconexión automática de clientes.

#### Funcionalidades
- **Limpieza automática** de todos los grupos
- **Liberación de recursos** asociados
- **Logging opcional** para monitoreo

#### Tipos de Desconexión
- **Normal**: Usuario cierra navegador o navega fuera
- **Por timeout**: Problemas de red o inactividad
- **Por error**: Problemas del servidor o excepciones
- **Programática**: Aplicación llama explícitamente a disconnect()

## Integración con el Sistema

### DisponibilidadNotificationService

Servicio que utiliza el Hub para enviar notificaciones:

```csharp
public class DisponibilidadNotificationService
{
    private readonly IHubContext<DisponibilidadHub, IDisponibilidadClient> _hubContext;

    public async Task NotificarFechaNoDisponible(DateOnly fecha)
    {
        await _hubContext.Clients.All
            .FechaNoDisponible(fecha.ToString("yyyy-MM-dd"));
    }

    public async Task NotificarHorarioNoDisponible(int idHorario)
    {
        await _hubContext.Clients.All
            .HorarioNoDisponible(idHorario);
    }

    public async Task ActualizarVentanillasDisponibles(int idHorario, int ventanillas)
    {
        await _hubContext.Clients.Group($"horario-{idHorario}")
            .ActualizarVentanillasDisponibles(idHorario, ventanillas);
    }
}
```

### CitaCompletaService

Disparador principal de notificaciones:

```csharp
public async Task<CitaReadDto> CrearCitaCompletaAsync(CitaCompletaCreateDto citaDto)
{
    // ... creación de cita ...

    // Notificar cambios después de confirmar transacción
    await _notificationService.VerificarYNotificarCambiosDisponibilidad(citaDto.IdHorario);

    // Verificar si la fecha completa perdió disponibilidad
    var fechasDisponibles = await _disponibilidadHorarioService.GetFechasDisponiblesAsync();
    if (!fechasDisponibles.Contains(horario.Fecha))
    {
        await _notificationService.NotificarFechaNoDisponible(horario.Fecha);
    }

    return citaCreada;
}
```

## Configuración del Sistema

### Program.cs

```csharp
// Registrar SignalR
builder.Services.AddSignalR();

// Registrar servicios relacionados
builder.Services.AddScoped<IDisponibilidadNotificationService, DisponibilidadNotificationService>();

var app = builder.Build();

// Configurar endpoint del hub
app.MapHub<DisponibilidadHub>("/DisponibilidadHub");
```

### Cliente JavaScript/Blazor

```javascript
// Establecer conexión
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/DisponibilidadHub")
    .build();

// Configurar manejadores de eventos
connection.on("FechaNoDisponible", function (fecha) {
    console.log(`Fecha ${fecha} ya no tiene disponibilidad`);
    // Actualizar UI - remover fecha del calendario
    removerFechaDelCalendario(fecha);
});

connection.on("HorarioNoDisponible", function (idHorario) {
    console.log(`Horario ${idHorario} ya no está disponible`);
    // Actualizar UI - deshabilitar horario
    deshabilitarHorario(idHorario);
});

connection.on("ActualizarVentanillasDisponibles", function (idHorario, ventanillas) {
    console.log(`Horario ${idHorario} ahora tiene ${ventanillas} ventanillas disponibles`);
    // Actualizar contador en tiempo real
    actualizarContadorVentanillas(idHorario, ventanillas);
});

// Iniciar conexión
await connection.start();

// Unirse a grupos relevantes
await connection.invoke("JoinGroup", "fecha-2024-03-15");
```

## Casos de Uso en Tiempo Real

### 1. Sistema de Citas Concurrentes

**Problema**: Múltiples usuarios consultando disponibilidad simultáneamente

**Solución**:
```javascript
// Usuario A está viendo horarios del 15 de marzo
await connection.invoke("JoinGroup", "fecha-2024-03-15");

// Usuario B crea una cita, agotando un horario
// Sistema automáticamente notifica a Usuario A
connection.on("HorarioNoDisponible", function(idHorario) {
    // UI se actualiza inmediatamente
    $("#horario-" + idHorario).addClass("no-disponible");
});
```

### 2. Actualizaciones de Capacidad

**Problema**: Mostrar información precisa de ventanillas disponibles

**Solución**:
```javascript
// Usuario viendo horario específico
await connection.invoke("JoinGroup", "horario-123");

// Recibir actualizaciones de capacidad en tiempo real
connection.on("ActualizarVentanillasDisponibles", function(idHorario, ventanillas) {
    $("#ventanillas-disponibles-" + idHorario).text(ventanillas + " disponibles");

    if (ventanillas === 0) {
        $("#btn-seleccionar-" + idHorario).prop("disabled", true);
    }
});
```

### 3. Administración en Tiempo Real

**Problema**: Personal administrativo necesita visibilidad completa

**Solución**:
```javascript
// Administradores reciben todas las notificaciones
await connection.invoke("JoinGroup", "admin");

connection.on("FechaNoDisponible", function(fecha) {
    // Dashboard administrativo se actualiza
    actualizarDashboard(fecha, "fecha_completa");
});

connection.on("HorarioNoDisponible", function(idHorario) {
    // Métricas de utilización en tiempo real
    actualizarMetricasUtilizacion(idHorario);
});
```

## Consideraciones de Rendimiento

### Gestión de Conexiones

- **Limpieza automática** al desconectar previene memory leaks
- **Grupos específicos** reducen tráfico innecesario
- **Operaciones idempotentes** evitan errores de estado

### Escalabilidad

```csharp
// Para escalamiento horizontal con Redis
builder.Services.AddSignalR()
    .AddStackExchangeRedis(connectionString);
```

### Optimizaciones

- **Notificaciones dirigidas** usando grupos en lugar de broadcast masivo
- **Batching de notificaciones** cuando sea apropiado
- **Validación de disponibilidad** antes de enviar notificaciones

## Patrones de Manejo de Errores

### Reconexión Automática

```javascript
connection.onclose(async () => {
    // Intentar reconectar automáticamente
    await start();

    // Re-unirse a grupos relevantes
    await rejoinRelevantGroups();
});

async function start() {
    try {
        await connection.start();
        console.log("SignalR Connected.");
    } catch (err) {
        console.log(err);
        setTimeout(start, 5000); // Reintentar en 5 segundos
    }
}
```

### Manejo de Grupos Perdidos

```javascript
// Verificar estado de grupos después de reconectar
connection.onreconnected(async () => {
    // Re-unirse a grupos según estado actual de la aplicación
    const currentDate = getCurrentSelectedDate();
    if (currentDate) {
        await connection.invoke("JoinGroup", `fecha-${currentDate}`);
    }

    const currentHorario = getCurrentSelectedHorario();
    if (currentHorario) {
        await connection.invoke("JoinGroup", `horario-${currentHorario}`);
    }
});
```

## Monitoreo y Debugging

### Logging de Conexiones

```csharp
public override async Task OnConnectedAsync()
{
    var connectionId = Context.ConnectionId;
    var user = Context.User?.Identity?.Name ?? "Anonymous";

    _logger.LogInformation($"Usuario {user} conectado: {connectionId}");

    await base.OnConnectedAsync();
}
```

### Métricas de Grupos

```csharp
// Extensión para monitorear grupos activos
public async Task<int> GetGroupMemberCount(string groupName)
{
    // Implementación específica según backplane utilizado
    // Redis, SQL Server, etc.
}
```

El `DisponibilidadHub` es fundamental para proporcionar una experiencia de usuario fluida y actualizada en tiempo real, eliminando la necesidad de polling y garantizando que todos los usuarios tengan información precisa sobre la disponibilidad del sistema.