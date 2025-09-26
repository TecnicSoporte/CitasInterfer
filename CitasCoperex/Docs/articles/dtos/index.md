# DTOs del Sistema CitasCoperex

Los Data Transfer Objects (DTOs) son el mecanismo principal de comunicación entre las diferentes capas del sistema, proporcionando una abstracción limpia y validada de los datos.

## 🏗️ Arquitectura de DTOs

### Principios de Diseño

- **Command-Query Separation**: DTOs separados para lectura (`ReadDto`) y escritura (`CreateDto`)
- **Validación en la frontera**: Validaciones aplicadas en los DTOs de entrada
- **Optimización de navegaciones**: DTOs simples vs completos según el caso de uso
- **Mapeo automático**: Integración con AutoMapper para conversiones eficientes

### Convenciones de Nomenclatura

| Sufijo | Propósito | Ejemplo |
|--------|-----------|---------|
| `CreateDto` | Crear nuevas entidades | `ClienteCreateDto` |
| `ReadDto` | Leer información completa | `CitaReadDto` |
| `SimpleReadDto` | Leer información básica | `HorarioSimpleReadDto` |
| `UpdateDto` | Actualizar entidades existentes | `ClienteUpdateDto` |

## 📋 Categorías de DTOs

### [DTOs de Horario](horario-dtos.md)
Gestión de información temporal y disponibilidad de ventanillas.

- **HorarioDisponibleDto**: Consulta de disponibilidad con ventanillas libres
- **HorarioSimpleReadDto**: Información básica para navegaciones optimizadas

### [DTOs de HorarioVentanilla](horario-ventanilla-dtos.md)
Relación entre horarios y ventanillas para asignación de citas.

- **HorarioVentanillaCreateDto**: Crear asignaciones horario-ventanilla
- **HorarioVentanillaReadDto**: Información completa con navegaciones

### [DTOs de Vendedor y Ventanilla](vendedor-ventanilla-dtos.md)
Personal de atención y recursos físicos del sistema.

- **VendedorReadDto**: Información completa del personal con nombre calculado
- **VentanillaSimpleReadDto**: Datos básicos de ventanillas para navegaciones

### DTOs de Cliente
Gestión de información de clientes con validación de CUI guatemalteco.

- **ClienteCreateDto**: Registro de nuevos clientes
- **ClienteReadDto**: Información completa para mostrar

### DTOs de Cita
Gestión del proceso completo de citas.

- **CitaCompletaCreateDto**: Creación transaccional cliente + cita
- **CitaCreateDto**: Crear cita con cliente existente
- **CitaReadDto**: Información completa con navegaciones

### DTOs de Formularios
Sistema de acceso mediante tokens únicos.

- **FormularioGeneradoCreateDto**: Crear formularios con tokens
- **FormularioGeneradoReadDto**: Información del formulario creado
- **FormularioGeneradoByTokenDto**: Consulta completa por token con validación

## 🔄 Flujos de Transformación

### Creación de Cita Completa

```mermaid
graph TD
    A[CitaCompletaCreateDto] --> B[Validaciones]
    B --> C[ClienteCreateDto]
    B --> D[HorarioVentanillaCreateDto]
    B --> E[CitaCreateDto]
    B --> F[FormularioGeneradoCreateDto]

    C --> G[ClienteReadDto]
    D --> H[HorarioVentanillaReadDto]
    E --> I[CitaReadDto]
    F --> J[FormularioGeneradoReadDto]

    G --> K[Respuesta Completa]
    H --> K
    I --> K
    J --> K
```

### Navegaciones Optimizadas

```mermaid
graph LR
    A[CitaReadDto] --> B[ClienteReadDto]
    A --> C[HorarioVentanillaReadDto]

    C --> D[HorarioSimpleReadDto]
    C --> E[VentanillaSimpleReadDto]

    E --> F[IdVendedor]

    style D fill:#e8f5e8
    style E fill:#e8f5e8
    style F fill:#fff3cd
```

## 🎯 Patrones de Optimización

### DTOs Simples vs Completos

| Escenario | DTO Recomendado | Ventaja |
|-----------|-----------------|---------|
| **Navegación anidada** | `SimpleReadDto` | Reduce joins y transferencia |
| **Administración completa** | `ReadDto` | Información contextual completa |
| **Listados básicos** | `SimpleReadDto` | Mejor rendimiento |
| **Detalles específicos** | `ReadDto` | Experiencia de usuario rica |

### Estrategias de Carga

```csharp
// Lazy Loading - Solo cuando se necesite
public VentanillaSimpleReadDto? Ventanilla { get; set; }

// Eager Loading - Información completa
var cita = await _context.Citas
    .Include(c => c.IdHorarioVentanillaNavigation)
        .ThenInclude(hv => hv.IdHorarioNavigation)
    .Include(c => c.IdHorarioVentanillaNavigation)
        .ThenInclude(hv => hv.IdVentanillaNavigation)
    .Include(c => c.IdClienteNavigation)
    .FirstAsync(c => c.Id == id);
```

## 📊 [Diagramas de Relaciones](../architecture/dto-relationships.md)

Visualización completa de las relaciones entre DTOs del sistema con:

- **Diagramas UML** de clases y relaciones
- **Flujos de transformación** paso a paso
- **Matriz de dependencias** entre DTOs
- **Patrones de diseño** identificados

## 🔧 Configuración de AutoMapper

### Configuraciones Especiales

```csharp
// Generación automática de valores
CreateMap<FormularioGeneradoCreateDto, FormulariosGenerado>()
    .ForMember(dest => dest.Token, opt => opt.MapFrom(src => Guid.NewGuid()))
    .ForMember(dest => dest.FechaCreacion, opt => opt.MapFrom(src => DateTime.Now));

// Validación de vigencia
CreateMap<FormulariosGenerado, FormularioGeneradoByTokenDto>()
    .ForMember(dest => dest.EsValido, opt => opt.MapFrom(src =>
        src.FechaExpiracion == null || src.FechaExpiracion > DateTime.Now));

// Nombres completos calculados
CreateMap<Vendedor, VendedorReadDto>()
    .ForMember(dest => dest.NombreCompleto, opt => opt.MapFrom(src =>
        $"{src.PrimerNombre} {src.SegundoNombre} {src.TercerNombre} {src.PrimerApellido} {src.SegundoApellido}"
        .Trim().Replace("  ", " ")));
```

### Proyecciones Optimizadas

```csharp
// Para consultas que solo necesitan datos específicos
var ventanillasBasicas = await _context.Ventanillas
    .Select(v => new VentanillaSimpleReadDto
    {
        Id = v.Id,
        Numero = v.Numero,
        Estado = v.Estado,
        IdVendedor = v.IdVendedor
    })
    .ToListAsync();
```

## 🚀 Mejores Prácticas

### Validaciones

```csharp
public class CitaCompletaCreateDto
{
    [Required(ErrorMessage = "El nombre del cliente es requerido")]
    public string NombreCliente { get; set; } = string.Empty;

    [CuiSinGuiones(ErrorMessage = "CUI debe tener formato válido")]
    public string Cui { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Email debe tener formato válido")]
    public string EmailCliente { get; set; } = string.Empty;

    [Compare(nameof(EmailCliente), ErrorMessage = "Los emails deben coincidir")]
    public string ConfirmarEmailCliente { get; set; } = string.Empty;
}
```

### Inicialización Segura

```csharp
public class HorarioVentanillaReadDto
{
    // Inicialización de colecciones para evitar null reference
    public List<CitaReadDto> Citas { get; set; } = new List<CitaReadDto>();
}

public class HorarioDisponibleDto
{
    // Inicialización de listas específicas
    public List<int> VentanillasLibres { get; set; } = new List<int>();
}
```

### Documentación XML

Todos los DTOs incluyen documentación XML completa que describe:

- **Propósito específico** del DTO
- **Casos de uso principales**
- **Relaciones con otros DTOs**
- **Optimizaciones de rendimiento**
- **Consideraciones de seguridad**

Los DTOs del sistema CitasCoperex proporcionan una base sólida para la comunicación entre capas, optimizando tanto el rendimiento como la mantenibilidad del código.