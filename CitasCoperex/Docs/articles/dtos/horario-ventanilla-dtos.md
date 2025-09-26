# DTOs de HorarioVentanilla

Los DTOs de HorarioVentanilla gestionan la relación entre horarios y ventanillas, estableciendo qué ventanillas están disponibles en cada bloque temporal.

## HorarioVentanillaCreateDto

**Ubicación**: `CitasCoperex.DTOs.HorarioVentanillaDTOs.HorarioVentanillaCreateDto`

DTO para crear asignaciones de ventanillas a horarios específicos. Se utiliza para establecer la relación entre horarios y ventanillas, permitiendo que las citas se asignen a combinaciones específicas.

### Propiedades

| Propiedad | Tipo | Descripción | Validación |
|-----------|------|-------------|------------|
| `IdHorario` | `int` | ID del horario al cual se asignará la ventanilla | `[Required]` |
| `IdVentanilla` | `int` | ID de la ventanilla que se asignará al horario | `[Required]` |
| `Estado` | `bool?` | Estado de la asignación (por defecto: `true`) | Opcional |

### Validaciones y Reglas de Negocio

- **IdHorario**: Debe referenciar un horario existente y válido
- **IdVentanilla**: Debe referenciar una ventanilla existente y activa
- **Estado**: Se convierte automáticamente a `true` si es `null`
- **Unicidad**: La combinación horario-ventanilla no debe existir previamente si está activa

### Configuración en AutoMapper

```csharp
CreateMap<HorarioVentanillaCreateDto, HorarioVentanilla>()
    .ForMember(dest => dest.Id, opt => opt.Ignore()) // Auto-generado
    .ForMember(dest => dest.FechaAsignacion, opt => opt.MapFrom(src => DateTime.Now))
    .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => src.Estado ?? true));
```

### Uso en CitaCompletaService

```csharp
// Crear asignación automática cuando no existe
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

## HorarioVentanillaReadDto

**Ubicación**: `CitasCoperex.DTOs.HorarioVentanillaDTOs.HorarioVentanillaReadDto`

DTO para leer información completa de asignaciones horario-ventanilla con todas sus navegaciones. Se utiliza para mostrar la relación completa entre horarios, ventanillas y las citas asociadas.

### Propiedades

| Propiedad | Tipo | Descripción |
|-----------|------|-------------|
| `Id` | `int` | Identificador único de la asignación |
| `IdHorario` | `int` | ID del horario asociado |
| `IdVentanilla` | `int` | ID de la ventanilla asociada |
| `Estado` | `bool?` | Estado actual de la asignación |
| `FechaAsignacion` | `DateTime?` | Fecha de creación de la asignación |

### Propiedades de Navegación

| Navegación | Tipo | Descripción |
|------------|------|-------------|
| `Horario` | `HorarioSimpleReadDto?` | Información básica del horario |
| `Ventanilla` | `VentanillaSimpleReadDto?` | Información básica de la ventanilla |
| `Citas` | `List<CitaReadDto>` | Lista de citas asignadas a esta combinación |

### Navegaciones Incluidas

#### Horario (HorarioSimpleReadDto)
- **Id**: Identificador del horario
- **Fecha**: Día específico del horario
- **HoraInicio**: Hora de inicio del bloque
- **HoraFin**: Hora de finalización del bloque

#### Ventanilla (VentanillaSimpleReadDto)
- **Id**: Identificador de la ventanilla
- **Numero**: Número físico de la ventanilla
- **Estado**: Estado operativo de la ventanilla
- **IdVendedor**: ID del vendedor asignado

#### Citas (Lista de CitaReadDto)
- Lista completa de todas las citas programadas para esta combinación
- Incluye información del cliente, estado de la cita, observaciones
- Historial completo de utilización de la asignación

### Casos de Uso

#### Administración
```csharp
// Visualizar asignaciones completas con contexto
var asignaciones = await _context.HorarioVentanillas
    .Include(hv => hv.IdHorarioNavigation)
    .Include(hv => hv.IdVentanillaNavigation)
    .Include(hv => hv.Citas)
    .ToListAsync();

var asignacionesDto = _mapper.Map<List<HorarioVentanillaReadDto>>(asignaciones);
```

#### Monitoreo y Reportes
```csharp
// Analizar utilización por combinación horario-ventanilla
foreach (var asignacion in asignacionesDto)
{
    var utilizacion = (double)asignacion.Citas.Count / capacidadMaxima * 100;
    Console.WriteLine($"Ventanilla {asignacion.Ventanilla?.Numero}: {utilizacion:F1}%");
}
```

#### Auditoría
```csharp
// Rastrear historial de asignaciones
var historicoAsignaciones = asignacionesDto
    .OrderBy(a => a.FechaAsignacion)
    .ToList();
```

## Control de Estados

### Estados de Asignación

| Estado | Descripción | Impacto |
|--------|-------------|---------|
| `true` | **Activa** - Operativa para nuevas citas | Se incluye en cálculos de disponibilidad |
| `false` | **Inactiva** - Temporalmente deshabilitada | Se excluye de disponibilidad pero preserva historial |
| `null` | **Indefinido** - Estado en transición | Se convierte automáticamente a `true` |

### Casos de Uso para Estados

#### Mantenimiento
```csharp
// Deshabilitar ventanilla específica temporalmente
var asignacion = await _context.HorarioVentanillas
    .FirstAsync(hv => hv.IdHorario == horarioId && hv.IdVentanilla == ventanillaId);

asignacion.Estado = false; // Deshabilitar sin eliminar
await _context.SaveChangesAsync();
```

#### Gestión de Recursos
```csharp
// Ajustar capacidad según disponibilidad de personal
var asignacionesVentanilla = await _context.HorarioVentanillas
    .Where(hv => hv.IdVentanilla == ventanillaEnMantenimiento)
    .ToListAsync();

foreach (var asignacion in asignacionesVentanilla)
{
    asignacion.Estado = false; // Suspender temporalmente
}
```

## Optimizaciones de Rendimiento

### Eager Loading
```csharp
var asignacionCompleta = await _context.HorarioVentanillas
    .Include(hv => hv.IdHorarioNavigation)
    .Include(hv => hv.IdVentanillaNavigation)
    .Include(hv => hv.Citas)
        .ThenInclude(c => c.IdClienteNavigation)
    .FirstAsync(hv => hv.Id == id);
```

### Paginación para Listas Grandes
```csharp
var asignacionesPaginadas = await _context.HorarioVentanillas
    .Include(hv => hv.IdHorarioNavigation)
    .Include(hv => hv.IdVentanillaNavigation)
    .Skip(pageSize * pageIndex)
    .Take(pageSize)
    .ToListAsync();
```

### Projection para Estadísticas
```csharp
var estadisticas = await _context.HorarioVentanillas
    .Select(hv => new
    {
        hv.Id,
        VentanillaNumero = hv.IdVentanillaNavigation.Numero,
        CantidadCitas = hv.Citas.Count(),
        FechaHorario = hv.IdHorarioNavigation.Fecha
    })
    .ToListAsync();
```

## Diferencias entre DTOs

| Aspecto | HorarioVentanillaCreateDto | HorarioVentanillaReadDto |
|---------|---------------------------|-------------------------|
| **Propósito** | Crear asignaciones | Leer información completa |
| **Navegaciones** | Ninguna | Horario, Ventanilla, Citas |
| **Validaciones** | Required en IDs | No aplica |
| **AutoMapper** | Configuración especial | Mapeo automático |
| **Uso principal** | CitaCompletaService | Administración y reportes |

## Integración con el Sistema de Citas

### Flujo de Creación de Asignaciones

1. **CitaCompletaService** verifica si existe asignación horario-ventanilla
2. Si no existe, crea `HorarioVentanillaCreateDto` con IDs correspondientes
3. AutoMapper convierte a entidad con configuraciones automáticas
4. Se persiste en base de datos con ID auto-generado
5. Se usa la asignación para crear la cita asociada

### Impacto en Disponibilidad

- **DisponibilidadHorarioService** filtra por `Estado = true`
- **CitaCompletaService** valida estado antes de usar asignaciones
- Cambios de estado afectan inmediatamente los cálculos de disponibilidad
- Solo asignaciones activas se consideran para nuevas citas