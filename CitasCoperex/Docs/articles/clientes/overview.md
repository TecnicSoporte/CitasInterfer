# Gestión de Clientes

El módulo de clientes maneja el registro y administración de usuarios que pueden solicitar citas en el sistema.

## ClienteCreateDto

DTO para crear nuevos clientes con validaciones específicas para Guatemala.

### Propiedades

#### Información Personal
- **Nombre**: Campo obligatorio para el nombre completo
- **Teléfono**: Formato guatemalteco de 8 dígitos (opcional)
- **Email**: Dirección de correo válida (opcional)

#### Identificación
- **CUI**: Código Único de Identificación guatemalteco (obligatorio)
  - Validación completa con dígito verificador
  - Verificación de códigos de departamento y municipio
  - Limpieza automática de guiones y espacios

#### Control del Sistema
- **FechaRegistro**: Establecida automáticamente al crear
- **Estado**: Activo por defecto (true)

## Validaciones Implementadas

### Validación de CUI
Utiliza `CuiSinGuionesAttribute` que proporciona:

```csharp
[CuiSinGuiones]
[Required(ErrorMessage = "El CUI es obligatorio")]
public string? Cui { get; set; }
```

**Características de la validación:**
- Formato de 13 dígitos exactos
- Cálculo matemático del dígito verificador
- Validación de códigos geográficos guatemaltecos
- Mensajes de error específicos y detallados

### Validación de Teléfono
```csharp
[Phone(ErrorMessage = "Formato de teléfono inválido")]
[MaxLength(8, ErrorMessage = "El número de teléfono no puede exceder los 8 caracteres")]
public string? Telefono { get; set; }
```

### Validación de Email
```csharp
[EmailAddress(ErrorMessage = "Formato de email inválido")]
public string? Email { get; set; }
```

## Flujo de Creación

1. **Validación de datos** usando Data Annotations
2. **Verificación de CUI único** en el sistema
3. **Establecimiento automático** de fecha de registro
4. **Estado activo** por defecto
5. **Persistencia** en base de datos

## Reglas de Negocio

### Unicidad de CUI
- Cada CUI debe ser único en el sistema
- Previene duplicación de clientes
- Base para control de restricciones temporales

### Estados de Cliente
- **Activo (true)**: Puede crear citas
- **Inactivo (false)**: Bloqueado administrativamente

### Control Temporal
- Los clientes se identifican por CUI para restricciones de 24 horas
- Histórico de citas asociado al CUI

## Integración con Sistema de Citas

### Creación Automática
Durante el proceso de `CitaCompletaCreateDto`:
```csharp
ClienteCreateDto clienteCreateDto = new()
{
    Nombre = citaDto.NombreCliente,
    Telefono = citaDto.TelefonoCliente,
    Email = citaDto.EmailCliente,
    FechaRegistro = DateTime.Now,
    Cui = citaDto.Cui,
    Estado = true
};
```

### Navegación en CitaReadDto
```csharp
public ClienteReadDto? Cliente { get; set; }
```

## Casos de Uso

### Registro Manual de Cliente
```csharp
var nuevoCliente = new ClienteCreateDto
{
    Nombre = "María González",
    Telefono = "87654321",
    Email = "maria@email.com",
    Cui = "9876543210987"
    // FechaRegistro y Estado se establecen automáticamente
};
```

### Validación de CUI Específica
El sistema valida automáticamente:
- **Formato**: Exactamente 13 dígitos
- **Dígito verificador**: Cálculo matemático correcto
- **Geografía**: Códigos de departamento y municipio válidos
- **Limpieza**: Elimina automáticamente guiones y espacios

## Mensajes de Error Específicos

La validación CUI proporciona mensajes detallados:
- "El CUI debe tener exactamente 13 dígitos (tiene X)"
- "CUI inválido: Dígito verificador incorrecto"
- "CUI inválido: Código de departamento no válido"
- "CUI inválido: Código de municipio no válido"

## Auditoría y Seguimiento

### Información de Registro
- **FechaRegistro**: Timestamp de creación automático
- **Trazabilidad**: Histórico de citas por CUI
- **Control de acceso**: Estado activo/inactivo

### Relación con Citas
- Un cliente puede tener múltiples citas
- Restricción de 24 horas entre citas
- Identificación única por CUI para controles