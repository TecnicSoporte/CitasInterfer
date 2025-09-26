# FormularioGeneradoService - Gestión de Formularios con Tokens

El `FormularioGeneradoService` gestiona la creación y consulta de formularios con tokens únicos que permiten acceso seguro a información de citas sin autenticación tradicional.

## Información General

**Ubicación**: `CitasCoperex.Services.FormularioServices.FormularioGeneradoService`
**Interfaz**: `IFormularioGeneradoService`
**Propósito**: Sistema de acceso mediante tokens únicos para formularios de citas

### Características Principales

- **Tokens únicos GUID** con probabilidad prácticamente nula de duplicación
- **Validación automática de vigencia** basada en fechas de expiración
- **Carga optimizada** con eager loading de navegaciones complejas
- **Acceso público seguro** sin requerir autenticación tradicional
- **Control temporal** mediante fechas de expiración configurables

## Dependencias

| Servicio | Propósito |
|----------|-----------|
| `CitasCoperexContext` | Acceso a base de datos para operaciones CRUD |
| `IMapper` | Mapeo entre entidades y DTOs con configuraciones especializadas |

## Sistema de Tokens

### Generación de Tokens

Los tokens se generan automáticamente mediante AutoMapper con la siguiente configuración:

```csharp
CreateMap<FormularioGeneradoCreateDto, FormulariosGenerado>()
    .ForMember(dest => dest.Id, opt => opt.Ignore()) // Auto-generado por BD
    .ForMember(dest => dest.Token, opt => opt.MapFrom(src => Guid.NewGuid()))
    .ForMember(dest => dest.FechaCreacion, opt => opt.MapFrom(src => DateTime.Now))
    .ForMember(dest => dest.FechaExpiracion, opt => opt.MapFrom(src => src.FechaExpiracion));
```

### Características de Seguridad

- **GUID únicos**: 128 bits de entropía, prácticamente imposible de adivinar
- **No información sensible**: El token no contiene datos de la cita
- **Acceso limitado**: Solo permite acceso a la cita específica asociada
- **Expiración controlada**: Ventana temporal limitada de acceso

## Métodos Principales

### CrearFormularioAsync

Crea un nuevo formulario generado con token único asociado a una cita específica.

#### Firma
```csharp
Task<FormularioGeneradoReadDto> CrearFormularioAsync(FormularioGeneradoCreateDto formularioDto)
```

#### Parámetros
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `formularioDto` | `FormularioGeneradoCreateDto` | DTO con IdCita y FechaExpiracion |

#### Proceso de Creación

```csharp
public async Task<FormularioGeneradoReadDto> CrearFormularioAsync(FormularioGeneradoCreateDto formularioDto)
{
    // 1. AutoMapper convierte DTO a entidad con configuraciones automáticas
    var formulario = _mapper.Map<FormulariosGenerado>(formularioDto);

    // 2. Persiste en base de datos
    _context.FormulariosGenerados.Add(formulario);
    await _context.SaveChangesAsync();

    // 3. Crea DTO de respuesta manualmente para garantizar inclusión del token
    return new FormularioGeneradoReadDto
    {
        Id = formulario.Id,
        IdCita = formulario.IdCita,
        Token = formulario.Token,           // Token generado automáticamente
        FechaCreacion = formulario.FechaCreacion,
        FechaExpiracion = formulario.FechaExpiracion
    };
}
```

#### Configuración Automática por AutoMapper

| Campo | Valor | Descripción |
|-------|-------|-------------|
| `Id` | Auto-generado | Primary key de base de datos |
| `Token` | `Guid.NewGuid()` | Token único generado automáticamente |
| `FechaCreacion` | `DateTime.Now` | Timestamp de creación |
| `FechaExpiracion` | Del DTO | Fecha límite de validez (puede ser null) |
| `IdCita` | Del DTO | Foreign key hacia la cita asociada |

#### Ejemplo de Uso

```csharp
// En CitaCompletaService después de crear la cita
var formularioDto = new FormularioGeneradoCreateDto
{
    IdCita = cita.Id,
    FechaExpiracion = DateTime.Now.AddDays(30) // Válido por 30 días
};

var formulario = await _formularioService.CrearFormularioAsync(formularioDto);

// El token se incluye en el correo al cliente
var urlFormulario = $"{baseUrl}/formulario/{formulario.Token}";
```

### ObtenerPorTokenAsync

Recupera información completa de una cita usando su token único asociado.

#### Firma
```csharp
Task<FormularioGeneradoByTokenDto?> ObtenerPorTokenAsync(Guid token)
```

#### Parámetros
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `token` | `Guid` | Token único que identifica el formulario |

#### Navegaciones Cargadas

La consulta utiliza eager loading para cargar toda la información relacionada:

```csharp
var formulario = await _context.FormulariosGenerados
    .Include(f => f.IdCitaNavigation)                    // Información básica de la cita
        .ThenInclude(c => c.IdClienteNavigation)         // Datos del cliente
    .Include(f => f.IdCitaNavigation)                    // Asignación de horario y ventanilla
        .ThenInclude(c => c.IdHorarioVentanillaNavigation)
            .ThenInclude(hv => hv.IdHorarioNavigation)   // Información temporal
    .Include(f => f.IdCitaNavigation)                    // Información de ventanilla y vendedor
        .ThenInclude(c => c.IdHorarioVentanillaNavigation)
            .ThenInclude(hv => hv.IdVentanillaNavigation)
    .FirstOrDefaultAsync(f => f.Token == token);
```

#### Información Incluida en la Respuesta

```csharp
public class FormularioGeneradoByTokenDto
{
    public Guid Token { get; set; }              // Token original para referencia
    public bool EsValido { get; set; }           // Validación automática de vigencia
    public CitaReadDto? Cita { get; set; }       // Información completa de la cita
}
```

#### Validación Automática de Vigencia

AutoMapper calcula automáticamente la validez del token:

```csharp
CreateMap<FormulariosGenerado, FormularioGeneradoByTokenDto>()
    .ForMember(dest => dest.EsValido, opt => opt.MapFrom(src =>
        src.FechaExpiracion == null || src.FechaExpiracion > DateTime.Now))
    .ForMember(dest => dest.Cita, opt => opt.MapFrom(src => src.IdCitaNavigation));
```

#### Lógica de Validación

| Condición | Resultado | Descripción |
|-----------|-----------|-------------|
| `FechaExpiracion == null` | `EsValido = true` | Token sin expiración |
| `FechaExpiracion > DateTime.Now` | `EsValido = true` | Token dentro del período válido |
| `FechaExpiracion <= DateTime.Now` | `EsValido = false` | Token expirado |

#### Ejemplo de Uso

```csharp
// En controlador público para acceso a formularios
[HttpGet("/formulario/{token}")]
public async Task<IActionResult> MostrarFormulario(Guid token)
{
    var formulario = await _formularioService.ObtenerPorTokenAsync(token);

    if (formulario == null)
    {
        return NotFound("Formulario no encontrado");
    }

    if (!formulario.EsValido)
    {
        return BadRequest("El enlace ha expirado");
    }

    // Mostrar información completa de la cita
    return View(formulario);
}
```

## Estructura de DTOs

### FormularioGeneradoCreateDto

DTO para crear nuevos formularios con tokens únicos.

```csharp
public class FormularioGeneradoCreateDto
{
    [Required]
    public int IdCita { get; set; }                    // Cita asociada (obligatorio)
    public DateTime? FechaExpiracion { get; set; }     // Fecha límite (opcional)
}
```

### FormularioGeneradoReadDto

DTO de respuesta con información del formulario creado.

```csharp
public class FormularioGeneradoReadDto
{
    public int Id { get; set; }                        // ID en base de datos
    public int IdCita { get; set; }                    // ID de cita asociada
    public Guid Token { get; set; }                    // Token único generado
    public DateTime FechaCreacion { get; set; }        // Timestamp de creación
    public DateTime? FechaExpiracion { get; set; }     // Fecha de expiración
}
```

### FormularioGeneradoByTokenDto

DTO para consulta completa por token con validación de vigencia.

```csharp
public class FormularioGeneradoByTokenDto
{
    public Guid Token { get; set; }                    // Token de referencia
    public bool EsValido { get; set; }                 // Validación de vigencia
    public CitaReadDto? Cita { get; set; }             // Información completa de cita
}
```

## Información Completa de la Cita

Cuando se consulta por token, se incluye toda la información relevante:

### Datos del Cliente
- Nombre completo, teléfono, email, CUI
- Fecha de registro y estado

### Información Temporal
- Fecha de la cita
- Hora de inicio y finalización
- Duración del bloque horario

### Detalles de Atención
- Número de ventanilla asignada
- Información del vendedor responsable
- Estado operativo de la ventanilla

### Datos de la Cita
- Número de cita único
- Fecha de creación
- Estado actual
- Observaciones del cliente

## Casos de Uso

### 1. Acceso Público a Formularios

```csharp
// Usuario hace clic en enlace del correo
var token = Guid.Parse("12345678-1234-1234-1234-123456789012");
var formulario = await _formularioService.ObtenerPorTokenAsync(token);

if (formulario?.EsValido == true)
{
    // Mostrar formulario imprimible con todos los datos
    var datosCompletos = formulario.Cita;
    return View("FormularioImprimible", datosCompletos);
}
```

### 2. Validación Antes de Mostrar Información

```csharp
public async Task<bool> ValidarTokenAsync(Guid token)
{
    var formulario = await _formularioService.ObtenerPorTokenAsync(token);
    return formulario?.EsValido == true;
}
```

### 3. Información para Impresión

```csharp
// Generar PDF o vista de impresión
var formulario = await _formularioService.ObtenerPorTokenAsync(token);
var datosImpresion = new
{
    Cliente = formulario.Cita.Cliente.Nombre,
    CUI = formulario.Cita.Cliente.Cui,
    Fecha = formulario.Cita.HorarioVentanilla.Horario.Fecha,
    Horario = $"{formulario.Cita.HorarioVentanilla.Horario.HoraInicio} - {formulario.Cita.HorarioVentanilla.Horario.HoraFin}",
    Ventanilla = formulario.Cita.HorarioVentanilla.Ventanilla.Numero,
    Vendedor = formulario.Cita.HorarioVentanilla.Ventanilla.Vendedor?.NombreCompleto
};
```

## Optimizaciones de Rendimiento

### Single Query con Múltiples Includes

```csharp
// Una sola consulta para toda la información necesaria
var formulario = await _context.FormulariosGenerados
    .Include(f => f.IdCitaNavigation)
        .ThenInclude(c => c.IdClienteNavigation)
    .Include(f => f.IdCitaNavigation)
        .ThenInclude(c => c.IdHorarioVentanillaNavigation)
            .ThenInclude(hv => hv.IdHorarioNavigation)
    .Include(f => f.IdCitaNavigation)
        .ThenInclude(c => c.IdHorarioVentanillaNavigation)
            .ThenInclude(hv => hv.IdVentanillaNavigation)
    .FirstOrDefaultAsync(f => f.Token == token);
```

### Búsqueda Eficiente por Índice

```sql
-- Índice recomendado en la tabla FormulariosGenerados
CREATE INDEX IX_FormulariosGenerados_Token ON FormulariosGenerados (Token);
```

### Caching de Tokens Frecuentes

```csharp
// Implementación con caché para tokens accedidos frecuentemente
public async Task<FormularioGeneradoByTokenDto?> ObtenerPorTokenConCacheAsync(Guid token)
{
    var cacheKey = $"formulario_token_{token}";
    var cached = await _cache.GetAsync<FormularioGeneradoByTokenDto>(cacheKey);

    if (cached != null) return cached;

    var resultado = await ObtenerPorTokenAsync(token);

    if (resultado?.EsValido == true)
    {
        await _cache.SetAsync(cacheKey, resultado, TimeSpan.FromMinutes(15));
    }

    return resultado;
}
```

## Consideraciones de Seguridad

### Tokens No Adivinables

- **128 bits de entropía** en cada GUID
- **Probabilidad de colisión** prácticamente nula
- **No patrones predecibles** en la generación

### Acceso Controlado

- **Solo información de la cita asociada** al token
- **No navegación hacia otras citas** o datos de otros clientes
- **Validación de vigencia** en cada acceso
- **No exposición** de tokens de otras citas

### Gestión de Expiración

```csharp
// Configuración típica de expiración
var formularioDto = new FormularioGeneradoCreateDto
{
    IdCita = citaId,
    FechaExpiracion = DateTime.Now.AddDays(30) // 30 días de validez
};

// Token sin expiración (para casos especiales)
var formularioPermanente = new FormularioGeneradoCreateDto
{
    IdCita = citaId,
    FechaExpiracion = null // Válido indefinidamente
};
```

## Integración con el Sistema

### CitaCompletaService

```csharp
// Creación automática de formulario después de cita exitosa
var formularioDto = new FormularioGeneradoCreateDto
{
    IdCita = cita.Id,
    FechaExpiracion = DateTime.Now.AddDays(30)
};

var formulario = await _formularioService.CrearFormularioAsync(formularioDto);

// Token se incluye en correo de confirmación
await _emailService.EnviarCorreoCitaGeneradaAsync(
    cliente.Email,
    cliente.Nombre,
    formulario.Token, // Token para acceso al formulario
    // ... otros parámetros
);
```

### Controladores Públicos

```csharp
[AllowAnonymous]
[Route("formulario/{token}")]
public class FormularioController : Controller
{
    public async Task<IActionResult> Index(Guid token)
    {
        var formulario = await _formularioService.ObtenerPorTokenAsync(token);

        if (formulario?.EsValido != true)
        {
            return View("TokenInvalido");
        }

        return View("Formulario", formulario);
    }
}
```

El `FormularioGeneradoService` proporciona un sistema seguro y eficiente para el acceso público a información de citas mediante tokens únicos, facilitando la impresión de formularios sin comprometer la seguridad del sistema.