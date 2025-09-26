# Sistema de Citas

El módulo de citas es el núcleo del sistema CitasCoperex, proporcionando funcionalidad completa para la gestión del ciclo de vida de las citas.

## Componentes Principales

### CitaCompletaCreateDto
DTO principal para crear citas completas que incluye:
- Datos del cliente (nombre, teléfono, email, CUI)
- Confirmación de email
- Observaciones de la cita
- Validaciones integradas

**Características:**
- Validación completa de CUI guatemalteco
- Confirmación de email obligatoria
- Teléfono de 8 dígitos
- Observaciones opcionales

### CitaCreateDto
DTO para creación interna de citas cuando las entidades relacionadas ya existen:
- ID de HorarioVentanilla
- ID de Cliente
- Observaciones

### CitaReadDto
DTO de respuesta que incluye navegaciones completas:
- Información de la cita
- Datos del cliente asociado
- Detalles del horario y ventanilla
- Información del vendedor

## Servicios

### CitaCompletaService
Servicio principal que gestiona la creación completa de citas:

**Métodos principales:**
- `CrearCitaCompletaAsync()` - Proceso transaccional completo
- `AsignarVentanillaAleatoria()` - Asignación equitativa de ventanillas
- `PuedeCrearNuevaCitaAsync()` - Validación de restricciones temporales

**Flujo de creación:**
1. Validación de restricción de 24 horas
2. Verificación de disponibilidad
3. Asignación aleatoria de ventanilla
4. Creación de cliente
5. Creación de cita
6. Generación de formulario con token
7. Envío de notificaciones

## Reglas de Negocio

### Restricciones Temporales
- **24 horas de espera** entre citas del mismo cliente (identificado por CUI)
- Validación automática antes de crear nueva cita

### Asignación de Ventanillas
- **Asignación aleatoria** para distribución equitativa
- Verificación de disponibilidad en tiempo real
- Creación automática de relaciones HorarioVentanilla

### Validaciones
- **CUI guatemalteco válido** con dígito verificador
- **Email confirmado** para evitar errores de captura
- **Formato de teléfono** guatemalteco (8 dígitos)

## Notificaciones

### Correo al Cliente
- Confirmación de cita creada
- Token del formulario
- Detalles de fecha, hora y ventanilla
- Información del vendedor asignado

### Correo al Vendedor
- Notificación de nueva cita
- Datos completos del cliente
- Información de horario y ventanilla
- Observaciones de la cita

## Transaccionalidad

Todo el proceso de creación de citas se realiza dentro de una transacción de base de datos:
- **Rollback automático** en caso de error
- **Consistencia garantizada** de los datos
- **Operaciones atómicas** para mantener integridad

## Ejemplos de Uso

### Crear Cita Completa
```csharp
var citaDto = new CitaCompletaCreateDto
{
    IdHorario = 123,
    NombreCliente = "Juan Pérez",
    TelefonoCliente = "12345678",
    EmailCliente = "juan@email.com",
    ConfirmarEmailCliente = "juan@email.com",
    Cui = "1234567890123",
    Observaciones = "Primera consulta"
};

var citaCreada = await _citaCompletaService.CrearCitaCompletaAsync(citaDto);
```

### Validar Restricción Temporal
```csharp
bool puedeCrear = await _citaCompletaService.PuedeCrearNuevaCitaAsync("1234567890123");
if (!puedeCrear)
{
    throw new InvalidOperationException("Debe esperar 24 horas desde su última cita");
}
```

## Integración con Otros Módulos

- **Clientes**: Creación automática de nuevos clientes
- **Horarios**: Verificación de disponibilidad y asignación
- **Notificaciones**: Envío automático de correos
- **Formularios**: Generación de tokens únicos
- **Validaciones**: Integración con validadores CUI