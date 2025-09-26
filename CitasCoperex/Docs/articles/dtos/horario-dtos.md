# DTOs de Horario

Los DTOs de horario manejan la información temporal del sistema de citas y la disponibilidad de ventanillas.

## HorarioDisponibleDto

**Ubicación**: `CitasCoperex.DTOs.HorarioDTOs.HorarioDisponibleDto`

DTO especializado para mostrar información de horarios con disponibilidad de ventanillas. Se utiliza para consultar y mostrar horarios que tienen al menos una ventanilla libre para nuevas citas.

### Propiedades

| Propiedad | Tipo | Descripción |
|-----------|------|-------------|
| `IdHorario` | `int` | Identificador único del horario en el sistema |
| `Fecha` | `DateOnly` | Fecha del horario disponible |
| `HoraInicio` | `TimeOnly` | Hora de inicio del horario disponible |
| `HoraFin` | `TimeOnly` | Hora de finalización del horario disponible |
| `VentanillasDisponibles` | `int` | Número total de ventanillas disponibles |
| `VentanillasLibres` | `List<int>` | Lista de números específicos de ventanillas libres |

### Características Principales

- **Cálculo dinámico de disponibilidad**: Se calcula en tiempo real el número de ventanillas disponibles
- **Lista específica de ventanillas**: Proporciona números exactos de ventanillas libres para asignación
- **Optimización de consultas**: Evita cargar navegaciones innecesarias
- **Asignación aleatoria**: Facilita la selección equitativa de ventanillas

### Uso en el Sistema

```csharp
// Obtener horarios disponibles para una fecha
var horariosDisponibles = await _disponibilidadService
    .GetHorariosDisponiblesPorFechaAsync(fecha);

// Seleccionar horario con más disponibilidad
var horarioOptimo = horariosDisponibles
    .OrderByDescending(h => h.VentanillasDisponibles)
    .FirstOrDefault();
```

### Flujo de Generación

1. **DisponibilidadHorarioService** consulta horarios con ventanillas disponibles
2. Se filtran solo horarios que tengan al menos una ventanilla libre
3. Se calcula dinámicamente el número de ventanillas disponibles
4. Se proporciona lista específica de números de ventanillas libres
5. El usuario o sistema puede seleccionar un horario para crear la cita

## HorarioSimpleReadDto

**Ubicación**: `CitasCoperex.DTOs.HorarioDTOs.HorarioSimpleReadDto`

DTO para leer información básica de horarios sin navegaciones complejas. Se utiliza como navegación en otros DTOs donde se necesita información simple del horario.

### Propiedades

| Propiedad | Tipo | Descripción |
|-----------|------|-------------|
| `Id` | `int` | Identificador único del horario |
| `Fecha` | `DateOnly` | Fecha del horario |
| `HoraInicio` | `TimeOnly` | Hora de inicio del bloque horario |
| `HoraFin` | `TimeOnly` | Hora de finalización del bloque horario |

### Ventajas de Simplicidad

- **Reduce transferencia de datos** innecesarios
- **Mejora rendimiento** al evitar joins complejos
- **Facilita caching** por su estructura simple
- **Apropiado para navegaciones** donde el contexto completo no es necesario

### Uso en Navegaciones

```csharp
public class HorarioVentanillaReadDto
{
    // Navegación simple sin sobrecarga
    public HorarioSimpleReadDto? Horario { get; set; }
}
```

## Diferencias entre DTOs de Horario

| Aspecto | HorarioDisponibleDto | HorarioSimpleReadDto |
|---------|---------------------|---------------------|
| **Propósito** | Consultar disponibilidad | Navegación simple |
| **Complejidad** | Cálculos de disponibilidad | Solo información temporal |
| **Navegaciones** | Ninguna | Ninguna |
| **Uso principal** | Selección de horarios | Mostrar información básica |
| **Rendimiento** | Optimizado para disponibilidad | Optimizado para velocidad |

## Patrones de Uso

### Para Consultar Disponibilidad
```csharp
// Obtener fechas con disponibilidad
var fechasDisponibles = await _disponibilidadService.GetFechasDisponiblesAsync();

// Para cada fecha, obtener horarios disponibles
foreach (var fecha in fechasDisponibles)
{
    var horarios = await _disponibilidadService
        .GetHorariosDisponiblesPorFechaAsync(fecha);
}
```

### Para Mostrar Información Básica
```csharp
// En navegaciones donde solo se necesita información temporal
public class HorarioVentanillaReadDto
{
    public HorarioSimpleReadDto? Horario { get; set; }
}
```

## Integración con Servicios

### DisponibilidadHorarioService
- Genera `HorarioDisponibleDto` con cálculos de disponibilidad
- Filtra horarios por disponibilidad de ventanillas
- Proporciona listas precisas de ventanillas libres

### CitaCompletaService
- Utiliza `HorarioDisponibleDto` para validar disponibilidad
- Selecciona ventanillas aleatoriamente de `VentanillasLibres`
- Valida horarios antes de crear citas

### AutoMapper
- Mapeo directo desde entidades `Horario`
- Configuraciones automáticas sin especializaciones
- Optimizado para rendimiento en consultas frecuentes