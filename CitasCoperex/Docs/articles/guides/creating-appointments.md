# Guía: Creación de Citas Paso a Paso

Esta guía te mostrará cómo utilizar el sistema para crear citas completas de manera efectiva.

## Proceso Completo de Creación

### 1. Preparación de Datos

Antes de crear una cita, asegúrate de tener:
- **Horario disponible** seleccionado
- **Datos completos del cliente**
- **CUI válido** del cliente
- **Email confirmado** del cliente

### 2. Creación del DTO

```csharp
var citaCompleta = new CitaCompletaCreateDto
{
    // Horario seleccionado
    IdHorario = 123,

    // Datos del cliente
    NombreCliente = "Juan Carlos Pérez López",
    TelefonoCliente = "12345678",
    EmailCliente = "juan.perez@email.com",
    ConfirmarEmailCliente = "juan.perez@email.com", // Debe coincidir exactamente
    Cui = "1234567890123", // CUI guatemalteco válido

    // Información adicional
    Observaciones = "Primera consulta - solicita información sobre productos"
};
```

### 3. Validaciones Automáticas

El sistema validará automáticamente:

#### Restricción Temporal
```csharp
// Se verifica automáticamente que el cliente pueda crear una nueva cita
bool puedeCrear = await PuedeCrearNuevaCitaAsync(citaDto.Cui);
if (!puedeCrear)
{
    throw new InvalidOperationException(
        "Estimado usuario, debe esperar al menos 24 horas desde la generación de su última cita para generar una nueva cita."
    );
}
```

#### Disponibilidad de Horarios
```csharp
// Verificación automática de ventanillas disponibles
bool hayDisponibilidad = await TieneVentanillasDisponiblesAsync(citaDto.IdHorario);
if (!hayDisponibilidad)
{
    throw new InvalidOperationException("No hay ventanillas disponibles para este horario");
}
```

### 4. Llamada al Servicio

```csharp
try
{
    var citaCreada = await _citaCompletaService.CrearCitaCompletaAsync(citaCompleta);

    // La cita fue creada exitosamente
    Console.WriteLine($"Cita creada con ID: {citaCreada.Id}");
    Console.WriteLine($"Cliente: {citaCreada.Cliente?.Nombre}");
    Console.WriteLine($"Ventanilla asignada: {citaCreada.HorarioVentanilla?.Ventanilla?.Numero}");
}
catch (InvalidOperationException ex)
{
    // Manejar errores de negocio (24 horas, disponibilidad, etc.)
    Console.WriteLine($"Error: {ex.Message}");
}
catch (Exception ex)
{
    // Manejar otros errores
    Console.WriteLine($"Error inesperado: {ex.Message}");
}
```

## Flujo Interno del Sistema

### Paso 1: Validaciones Iniciales
1. Verifica restricción de 24 horas del cliente
2. Confirma disponibilidad de ventanillas para el horario
3. Valida formato y datos del DTO

### Paso 2: Asignación de Ventanilla
```csharp
// El sistema asigna automáticamente una ventanilla aleatoria
int numeroVentanilla = await AsignarVentanillaAleatoria(citaDto.IdHorario);
```

### Paso 3: Creación Transaccional
```csharp
using IDbContextTransaction transaction = await _context.Database.BeginTransactionAsync();

try
{
    // 1. Crear cliente
    var cliente = await CrearCliente(clienteDto);

    // 2. Crear/encontrar HorarioVentanilla
    var horarioVentanilla = await ObtenerHorarioVentanilla(idHorario, idVentanilla);

    // 3. Crear cita
    var cita = await CrearCita(citaDto, cliente.Id, horarioVentanilla.Id);

    // 4. Generar formulario con token
    var formulario = await GenerarFormulario(cita.Id);

    await transaction.CommitAsync();
}
catch
{
    await transaction.RollbackAsync();
    throw;
}
```

### Paso 4: Notificaciones
1. **Correo al cliente** con confirmación y token del formulario
2. **Correo al vendedor** con datos completos de la cita
3. **Actualización de disponibilidad** en tiempo real

## Validaciones Específicas de Campos

### CUI (Código Único de Identificación)
```csharp
[CuiSinGuiones]
[Required(ErrorMessage = "El CUI es requerido")]
public string? Cui { get; set; }
```

**Validaciones aplicadas:**
- Formato de 13 dígitos exactos
- Dígito verificador matemáticamente correcto
- Código de departamento válido (01-22)
- Código de municipio válido para el departamento
- Limpieza automática de guiones y espacios

### Email y Confirmación
```csharp
[EmailAddress(ErrorMessage = "Formato de email inválido")]
public string? EmailCliente { get; set; }

[Required(ErrorMessage = "La confirmación del email es obligatoria")]
[Compare(nameof(EmailCliente), ErrorMessage = "Los correos electrónicos no coinciden")]
public string ConfirmarEmailCliente { get; set; } = string.Empty;
```

### Teléfono
```csharp
[RegularExpression(@"^\d{8}$", ErrorMessage = "El teléfono debe contener 8 dígitos")]
[Required(ErrorMessage = "El número de teléfono es requerido")]
public string? TelefonoCliente { get; set; }
```

## Casos de Error Comunes

### Error de 24 Horas
```
"Estimado usuario, debe esperar al menos 24 horas desde la generación de su última cita para generar una nueva cita."
```
**Solución**: Esperar el tiempo requerido o verificar si el CUI es correcto.

### Sin Disponibilidad
```
"No hay ventanillas disponibles para este horario"
```
**Solución**: Seleccionar un horario diferente con disponibilidad.

### CUI Inválido
```
"CUI inválido: Dígito verificador incorrecto"
```
**Solución**: Verificar que el CUI esté completo y sea válido.

### Emails no Coinciden
```
"Los correos electrónicos no coinciden"
```
**Solución**: Asegurar que EmailCliente y ConfirmarEmailCliente sean idénticos.

## Mejores Prácticas

### 1. Validación Previa
```csharp
// Verificar disponibilidad antes de mostrar formulario al usuario
var fechasDisponibles = await _disponibilidadService.GetFechasDisponiblesAsync();
var horariosDisponibles = await _disponibilidadService.GetHorariosDisponiblesPorFechaAsync(fecha);
```

### 2. Manejo de Errores
```csharp
try
{
    var cita = await _service.CrearCitaCompletaAsync(dto);
    // Éxito
}
catch (InvalidOperationException ex) when (ex.Message.Contains("24 horas"))
{
    // Manejo específico para restricción temporal
}
catch (InvalidOperationException ex) when (ex.Message.Contains("ventanillas"))
{
    // Manejo específico para falta de disponibilidad
}
```

### 3. Feedback al Usuario
- Mostrar mensajes claros sobre restricciones
- Indicar horarios disponibles
- Confirmar creación exitosa con detalles de la cita
- Proporcionar número de referencia o token