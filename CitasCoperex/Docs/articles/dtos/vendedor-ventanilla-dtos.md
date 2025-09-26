# DTOs de Vendedor y Ventanilla

Los DTOs de Vendedor y Ventanilla gestionan la información del personal de atención y los recursos físicos del sistema.

## VendedorReadDto

**Ubicación**: `CitasCoperex.DTOs.VendedorDTOs.VendedorReadDto`

DTO para leer y mostrar información completa de vendedores del sistema. Se utiliza para consultas y navegaciones donde se necesita mostrar datos del vendedor asignado a ventanillas.

### Propiedades

| Propiedad | Tipo | Descripción | Obligatorio |
|-----------|------|-------------|-------------|
| `Id` | `int` | Identificador único del vendedor | Sí |
| `PrimerNombre` | `string` | Primer nombre del vendedor | Sí |
| `SegundoNombre` | `string?` | Segundo nombre (opcional) | No |
| `PrimerApellido` | `string` | Primer apellido del vendedor | Sí |
| `SegundoApellido` | `string?` | Segundo apellido (opcional) | No |
| `TercerNombre` | `string` | Tercer nombre (inicializado como vacío) | No |
| `Email` | `string?` | Correo electrónico del vendedor | No |
| `Telefono` | `string?` | Número de teléfono del vendedor | No |

### Propiedad Computada

#### NombreCompleto
```csharp
public string NombreCompleto =>
    $"{PrimerNombre} {SegundoNombre} {TercerNombre} {PrimerApellido} {SegundoApellido}"
    .Trim().Replace("  ", " ");
```

**Características del Nombre Completo:**
- **Concatenación inteligente** de todos los nombres y apellidos
- **Eliminación automática** de espacios extra
- **Manejo de campos null** sin errores
- **Formato consistente** independientemente de qué campos estén llenos

**Ejemplos de resultado:**
- `"Juan Carlos Pérez García"` (con segundo nombre y segundo apellido)
- `"María López"` (solo nombre y apellido básicos)
- `"José Antonio Ruiz Mendoza"` (nombres complejos)

### Sistema de Nombres Guatemaltecos

El diseño del DTO soporta la complejidad de los nombres guatemaltecos:

#### Estructura Típica
- **PrimerNombre**: Siempre presente (José, María, Juan, etc.)
- **SegundoNombre**: Común en Guatemala (Antonio, Carlos, etc.)
- **TercerNombre**: Para casos especiales de nombres múltiples
- **PrimerApellido**: Siempre presente (García, López, etc.)
- **SegundoApellido**: Muy común en Guatemala (apellido materno)

#### Ventajas del Diseño
- **Flexibilidad** para nombres complejos
- **Compatibilidad** con documentos oficiales guatemaltecos
- **Formateo automático** sin configuración manual
- **Soporte** para convenciones locales de nombres

### Información de Contacto

#### Email
- **Propósito**: Comunicaciones operativas con el personal
- **Validaciones**: Formato válido cuando se proporciona
- **Uso**: Notificaciones automáticas, coordinación interna
- **Privacidad**: Solo visible para personal autorizado

#### Teléfono
- **Formato**: Teléfonos guatemaltecos (8 dígitos)
- **Propósito**: Coordinación directa y emergencias
- **Validaciones**: Formato guatemalteco en DTOs de creación
- **Uso**: Contacto inmediato para cambios operativos

### Uso en el Sistema

#### Navegaciones desde Ventanillas
```csharp
public class VentanillaReadDto
{
    public VendedorReadDto Vendedor { get; set; }
}
```

#### Identificación en Citas
```csharp
// Mostrar responsable de atención
var mensaje = $"Su cita será atendida por: {vendedor.NombreCompleto}";
var ventanillaInfo = $"Ventanilla {numeroVentanilla} - {vendedor.NombreCompleto}";
```

#### Comunicaciones Automatizadas
```csharp
// Notificación al vendedor sobre nueva cita
if (!string.IsNullOrEmpty(vendedor.Email))
{
    await _emailService.EnviarCorreoNotificacionVendedorAsync(
        vendedor.Email,
        vendedor.NombreCompleto, // Usa el nombre completo formateado
        // ... otros parámetros
    );
}
```

## VentanillaSimpleReadDto

**Ubicación**: `CitasCoperex.DTOs.VentanillaDTOs.VentanillaSimpleReadDto`

DTO para leer información básica de ventanillas sin navegaciones complejas. Se utiliza como navegación en otros DTOs donde se necesita información esencial de la ventanilla sin sobrecarga de datos.

### Propiedades

| Propiedad | Tipo | Descripción |
|-----------|------|-------------|
| `Id` | `int` | Identificador único de la ventanilla |
| `Numero` | `int` | Número identificativo físico de la ventanilla |
| `Estado` | `bool?` | Estado operativo actual de la ventanilla |
| `IdVendedor` | `int?` | ID del vendedor asignado a esta ventanilla |

### Control de Estados

#### Estados Operativos
| Estado | Descripción | Impacto en Disponibilidad |
|--------|-------------|--------------------------|
| `true` | **Activa** - Operativa para asignaciones | Se incluye en cálculos de disponibilidad |
| `false` | **Inactiva** - Temporalmente deshabilitada | Se excluye pero preserva configuración |
| `null` | **Indefinido** - Estado en transición | Poco común en operación normal |

#### Casos de Uso para Estados
- **Mantenimiento**: Deshabilitar ventanillas sin eliminar configuración
- **Gestión de recursos**: Ajustar capacidad según personal disponible
- **Operaciones especiales**: Reservar ventanillas para eventos específicos
- **Auditoría**: Mantener historial sin afectar operación actual

### Identificación Física

#### Número de Ventanilla
- **Propósito**: Identificar físicamente la ubicación de atención
- **Características**: Único en todo el sistema, corresponde a numeración física
- **Uso**: Instrucciones al cliente ("Su cita es en Ventanilla 3")
- **Inmutabilidad**: No cambia para mantener consistencia operativa

### Optimización vs Completitud

#### Diferencias con VentanillaReadDto

| Aspecto | VentanillaSimpleReadDto | VentanillaReadDto |
|---------|------------------------|-------------------|
| **Navegación Vendedor** | Solo `IdVendedor` | `VendedorReadDto` completo |
| **Transferencia de datos** | Mínima | Completa |
| **Rendimiento** | Optimizado | Más pesado |
| **Uso típico** | Navegaciones internas | Administración completa |

#### Ventajas de la Versión Simple
- **Reduce joins complejos** en consultas frecuentes
- **Mejora rendimiento** en navegaciones anidadas
- **Facilita caching** por estructura liviana
- **IdVendedor disponible** para consultas posteriores si se requiere

### Uso en Navegaciones

#### HorarioVentanillaReadDto
```csharp
public class HorarioVentanillaReadDto
{
    // Navegación optimizada sin sobrecarga del vendedor
    public VentanillaSimpleReadDto? Ventanilla { get; set; }
}
```

#### Consultas Optimizadas
```csharp
// Mostrar ventanilla sin cargar datos completos del vendedor
var asignacion = await _context.HorarioVentanillas
    .Include(hv => hv.IdVentanillaNavigation) // Solo datos básicos
    .FirstAsync(hv => hv.Id == id);

var ventanillaNumero = asignacion.IdVentanillaNavigation.Numero;
var vendedorId = asignacion.IdVentanillaNavigation.IdVendedor;

// Cargar vendedor solo si se necesita información completa
if (necesitaInfoVendedor)
{
    var vendedor = await _context.Vendedores.FindAsync(vendedorId);
}
```

### Validaciones y Relaciones

#### IdVendedor
- **Puede ser null**: Ventanilla sin vendedor asignado temporalmente
- **Integridad referencial**: Debe referenciar vendedor válido cuando tiene valor
- **Flexibilidad**: Permite gestión independiente de asignaciones
- **Coordinación**: Cambios requieren coordinación con gestión de personal

#### Numero
- **Unicidad**: Debe ser único en todo el sistema
- **Correspondencia física**: Debe coincidir con numeración del local
- **Inmutabilidad**: No debe cambiar una vez asignado
- **Validación**: Debe ser positivo y único

## Patrones de Uso

### Para Mostrar Información Básica
```csharp
// Listado simple de ventanillas
var ventanillas = await _context.Ventanillas
    .Where(v => v.Estado == true)
    .Select(v => new VentanillaSimpleReadDto
    {
        Id = v.Id,
        Numero = v.Numero,
        Estado = v.Estado,
        IdVendedor = v.IdVendedor
    })
    .ToListAsync();
```

### Para Navegaciones Eficientes
```csharp
// En HorarioVentanillaReadDto
public class HorarioVentanillaReadDto
{
    public VentanillaSimpleReadDto? Ventanilla { get; set; }

    // Método para obtener vendedor cuando se necesite
    public async Task<VendedorReadDto?> GetVendedorAsync(DbContext context)
    {
        if (Ventanilla?.IdVendedor == null) return null;

        var vendedor = await context.Vendedores
            .FindAsync(Ventanilla.IdVendedor);
        return _mapper.Map<VendedorReadDto>(vendedor);
    }
}
```

### Para Análisis de Utilización
```csharp
// Análisis por ventanilla sin cargar datos innecesarios
var utilizacionVentanillas = await _context.HorarioVentanillas
    .Include(hv => hv.IdVentanillaNavigation)
    .GroupBy(hv => hv.IdVentanillaNavigation.Numero)
    .Select(g => new
    {
        NumeroVentanilla = g.Key,
        CantidadAsignaciones = g.Count(),
        AsignacionesActivas = g.Count(hv => hv.Estado == true)
    })
    .ToListAsync();
```

## Integración con Servicios

### CitaCompletaService
- Utiliza `VentanillaSimpleReadDto` en navegaciones de `HorarioVentanillaReadDto`
- Accede a `IdVendedor` para notificaciones cuando se requiere
- Optimiza consultas evitando cargar datos completos del vendedor innecesariamente

### DisponibilidadHorarioService
- Filtra ventanillas por `Estado = true` para cálculos de disponibilidad
- Utiliza `Numero` para generar listas de ventanillas libres
- Optimiza rendimiento usando solo datos básicos de ventanillas

### EmailService
- Carga `VendedorReadDto` completo solo cuando se necesita enviar notificaciones
- Utiliza `NombreCompleto` calculado para personalización de correos
- Accede a información de contacto para envío de notificaciones operativas