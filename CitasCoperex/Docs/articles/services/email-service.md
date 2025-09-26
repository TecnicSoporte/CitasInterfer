# EmailService - Servicio de Correo Electrónico

El `EmailService` gestiona el envío de correos electrónicos del sistema, proporcionando comunicación automatizada con clientes y vendedores mediante templates HTML responsivos.

## Información General

**Ubicación**: `CitasCoperex.Services.EmailService.EmailService`
**Interfaz**: `IEmailService`
**Tecnología**: MailKit con SMTP
**Propósito**: Notificaciones automáticas por correo con diseño profesional

### Características Principales

- **Templates HTML responsivos** con estilos CSS embebidos
- **Configuración SMTP segura** con StartTLS
- **Logging detallado** de éxitos y errores
- **Manejo robusto de errores** sin fallar operaciones críticas
- **Personalización dinámica** de contenido por tipo de correo

## Dependencias

| Servicio | Propósito |
|----------|-----------|
| `IConfiguration` | Configuración SMTP y URLs base |
| `IWebHostEnvironment` | Información del entorno de hosting |
| `ILogger<EmailService>` | Logging de operaciones y errores |

### Configuración Requerida

```json
{
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "Port": "587",
    "Username": "tu-email@gmail.com",
    "Password": "tu-password-app",
    "From": "noreply@citascoperex.com"
  },
  "AppSettings": {
    "BaseUrl": "https://tu-dominio.com"
  }
}
```

## Métodos Principales

### EnviarCorreoCitaGeneradaAsync

Envía correo de confirmación al cliente con enlace al formulario imprimible.

#### Parámetros
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `emailCliente` | `string` | Email de destino del cliente |
| `nombreCliente` | `string` | Nombre completo del cliente |
| `tokenFormulario` | `Guid` | Token único para acceder al formulario |
| `fechaCita` | `DateTime` | Fecha de la cita programada |
| `horaInicio` | `TimeSpan` | Hora de inicio de la cita |
| `horaFin` | `TimeSpan` | Hora de finalización de la cita |
| `numeroVentanilla` | `int` | Número de ventanilla asignada |

#### Template del Correo

```html
<html>
<head>
    <style>
        body { font-family: Arial, sans-serif; line-height: 1.6; color: #333; }
        .container { width: 100%; max-width: 600px; margin: 0 auto; padding: 20px; }
        h1 { color: #007bff; text-align: center; }
        .cita-details {
            background-color: #f8f9fa;
            padding: 20px;
            border-radius: 8px;
            margin: 20px 0;
            border-left: 4px solid #007bff;
        }
        .btn {
            display: inline-block;
            padding: 12px 30px;
            background-color: #007bff;
            color: #ffffff !important;
            text-decoration: none;
            border-radius: 5px;
            font-weight: bold;
        }
        .important-info {
            background-color: #d1ecf1;
            padding: 15px;
            border-radius: 5px;
            margin: 20px 0;
            border-left: 4px solid #17a2b8;
        }
    </style>
</head>
<body>
    <div class='container'>
        <h1>✅ ¡Su cita ha sido confirmada!</h1>

        <p>Estimado/a <strong>{nombreCliente}</strong>,</p>

        <div class='cita-details'>
            <h3>📋 Detalles de su Cita</h3>
            <p><strong>📅 Fecha:</strong> {fechaCita:dddd, dd 'de' MMMM 'de' yyyy}</p>
            <p><strong>🕐 Horario:</strong> {horaInicio} - {horaFin}</p>
            <p><strong>🏢 Ventanilla:</strong> Número {numeroVentanilla}</p>
        </div>

        <div class='important-info'>
            <h3>ℹ️ Información Importante</h3>
            <ul>
                <li>Ingrese al enlace para imprimir el formulario</li>
                <li>Imprima según sus preferencias</li>
                <li>Preséntese 15 minutos antes</li>
            </ul>
        </div>

        <div class='text-center'>
            <a href='{urlFormulario}' class='btn'>🔗 Acceder para imprimir</a>
        </div>
    </div>
</body>
</html>
```

#### Ejemplo de Uso

```csharp
var emailEnviado = await _emailService.EnviarCorreoCitaGeneradaAsync(
    "cliente@email.com",
    "Juan Pérez García",
    Guid.NewGuid(),
    DateTime.Now.AddDays(7),
    TimeSpan.FromHours(9),
    TimeSpan.FromHours(10),
    3
);

if (emailEnviado)
{
    Console.WriteLine("Correo enviado exitosamente");
}
```

### EnviarCorreoNotificacionVendedorAsync

Envía notificación al vendedor sobre nueva cita asignada a su ventanilla.

#### Parámetros
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `emailVendedor` | `string` | Email del vendedor |
| `nombreVendedor` | `string` | Nombre completo del vendedor |
| `nombreCliente` | `string` | Nombre del cliente |
| `telefonoCliente` | `string` | Teléfono del cliente |
| `emailCliente` | `string` | Email del cliente |
| `cui` | `string` | CUI del cliente |
| `fechaCita` | `DateTime` | Fecha de la cita |
| `horaInicio` | `TimeSpan` | Hora de inicio |
| `horaFin` | `TimeSpan` | Hora de finalización |
| `numeroVentanilla` | `int` | Número de ventanilla |
| `observaciones` | `string` | Observaciones del cliente |
| `numeroCita` | `int` | Número de cita generado |

#### Contenido del Correo

```html
<div class='container'>
    <h1>📅 Nueva Cita Programada</h1>

    <p>Estimado/a <strong>{nombreVendedor}</strong>,</p>

    <div class='cita-details'>
        <h3>🏢 Información de la Cita</h3>
        <p><strong>🎫 Número de Cita:</strong> {numeroCita}</p>
        <p><strong>📅 Fecha:</strong> {fechaCita}</p>
        <p><strong>🕐 Horario:</strong> {horaInicio} - {horaFin}</p>
        <p><strong>🏢 Ventanilla:</strong> Número {numeroVentanilla}</p>
    </div>

    <div class='cliente-details'>
        <h3>👤 Datos del Cliente</h3>
        <p><strong>👤 Nombre:</strong> {nombreCliente}</p>
        <p><strong>📱 Teléfono:</strong> {telefonoCliente}</p>
        <p><strong>📧 Email:</strong> {emailCliente}</p>
        <p><strong>🆔 CUI:</strong> {cui}</p>
    </div>

    <div class='observaciones'>
        <h3>📝 Observaciones del Cliente</h3>
        <p><em>{observaciones}</em></p>
    </div>

    <div class='highlight'>
        <h3>ℹ️ Recordatorio</h3>
        <ul>
            <li>El cliente debe presentar el formulario impreso</li>
            <li>Verifique que el CUI coincida con el documento</li>
            <li>Mantenga el horario programado</li>
        </ul>
    </div>
</div>
```

## Configuración SMTP

### Conexión Segura

```csharp
using var smtp = new SmtpClient();
await smtp.ConnectAsync(
    _configuration["EmailSettings:SmtpServer"],
    Int32.Parse(_configuration["EmailSettings:Port"]),
    SecureSocketOptions.StartTls
);

await smtp.AuthenticateAsync(
    _configuration["EmailSettings:Username"],
    _configuration["EmailSettings:Password"]
);

await smtp.SendAsync(email);
await smtp.DisconnectAsync(true);
```

### Proveedores Soportados

| Proveedor | SMTP Server | Puerto | Seguridad |
|-----------|-------------|--------|-----------|
| **Gmail** | smtp.gmail.com | 587 | StartTLS |
| **Outlook** | smtp-mail.outlook.com | 587 | StartTLS |
| **Yahoo** | smtp.mail.yahoo.com | 587 | StartTLS |
| **Custom** | tu-servidor.com | 587/465 | StartTLS/SSL |

### Configuración Gmail

```json
{
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "Port": "587",
    "Username": "tu-email@gmail.com",
    "Password": "abcd-efgh-ijkl-mnop", // App Password
    "From": "noreply@tu-empresa.com"
  }
}
```

**Nota**: Para Gmail, usar App Passwords en lugar de contraseña regular.

## Manejo de Errores

### Logging Detallado

```csharp
try
{
    // ... envío de correo ...
    _logger.LogInformation($"Correo enviado exitosamente a {emailCliente} para cita con token {tokenFormulario}");
    return true;
}
catch (Exception ex)
{
    _logger.LogError(ex, $"Error enviando correo a {emailCliente}: {ex.Message}");
    return false;
}
```

### Tipos de Errores Comunes

| Error | Causa | Solución |
|-------|-------|----------|
| **AuthenticationException** | Credenciales incorrectas | Verificar username/password |
| **SmtpException** | Servidor SMTP no responde | Verificar servidor y puerto |
| **ArgumentException** | Email malformado | Validar formato de email |
| **TimeoutException** | Conexión timeout | Aumentar timeout o verificar red |

### Manejo Robusto

```csharp
public async Task<bool> EnviarCorreoConReintentos(string email, string contenido, int maxReintentos = 3)
{
    for (int intento = 1; intento <= maxReintentos; intento++)
    {
        try
        {
            // ... lógica de envío ...
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogWarning($"Intento {intento} falló para {email}: {ex.Message}");

            if (intento == maxReintentos)
            {
                _logger.LogError($"Falló después de {maxReintentos} intentos para {email}");
                return false;
            }

            await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, intento))); // Backoff exponencial
        }
    }

    return false;
}
```

## Diseño de Templates

### Principios de Diseño

1. **Responsivo**: Funciona en móviles y desktop
2. **Accesible**: Colores con contraste adecuado
3. **Profesional**: Diseño limpio y consistente
4. **Funcional**: CTAs claros y enlaces prominentes

### Estilos CSS Embebidos

```css
/* Estilos base */
body {
    font-family: Arial, sans-serif;
    line-height: 1.6;
    color: #333;
}

/* Container principal */
.container {
    width: 100%;
    max-width: 600px;
    margin: 0 auto;
    padding: 20px;
}

/* Botones call-to-action */
.btn {
    display: inline-block;
    padding: 12px 30px;
    background-color: #007bff;
    color: #ffffff !important;
    text-decoration: none;
    border-radius: 5px;
    font-weight: bold;
}

/* Secciones destacadas */
.cita-details {
    background-color: #f8f9fa;
    padding: 20px;
    border-radius: 8px;
    border-left: 4px solid #007bff;
}
```

### Personalización por Cliente

```csharp
// Variables dinámicas en templates
var variables = new Dictionary<string, string>
{
    ["nombreCliente"] = citaDto.NombreCliente,
    ["fechaCita"] = fechaCita.ToString("dddd, dd 'de' MMMM 'de' yyyy"),
    ["horaInicio"] = $"{horaInicio.Hours:D2}:{horaInicio.Minutes:D2}",
    ["numeroVentanilla"] = numeroVentanilla.ToString(),
    ["urlFormulario"] = $"{baseUrl}/formulario/{tokenFormulario}"
};

// Reemplazar en template
var contenidoPersonalizado = template;
foreach (var variable in variables)
{
    contenidoPersonalizado = contenidoPersonalizado.Replace($"{{{variable.Key}}}", variable.Value);
}
```

## Integración con CitaCompletaService

### Flujo de Notificaciones

```csharp
// En CitaCompletaService después del commit
await transaction.CommitAsync();

// 1. Correo al cliente
var emailClienteEnviado = await _emailService.EnviarCorreoCitaGeneradaAsync(
    citaDto.EmailCliente,
    citaDto.NombreCliente,
    formulario.Token,
    horario.Fecha.ToDateTime(TimeOnly.MinValue),
    horario.HoraInicio.ToTimeSpan(),
    horario.HoraFin.ToTimeSpan(),
    numeroVentanilla
);

// 2. Correo al vendedor
var emailVendedorEnviado = await _emailService.EnviarCorreoNotificacionVendedorAsync(
    vendedor.Email,
    vendedor.NombreCompleto,
    citaDto.NombreCliente,
    // ... más parámetros
);

// 3. Log de resultados (no críticos)
if (!emailClienteEnviado)
{
    Console.WriteLine($"No se pudo enviar correo al cliente {citaDto.EmailCliente}");
}
```

### Manejo de Fallos No Críticos

- **Cita se crea**: Independientemente del éxito del correo
- **Logging detallado**: Para troubleshooting posterior
- **Reintentos opcionales**: Para fallos temporales
- **Monitoreo**: Métricas de tasa de entrega

## Optimizaciones y Mejores Prácticas

### Performance

```csharp
// Pool de conexiones SMTP reutilizables
private static readonly ObjectPool<SmtpClient> _smtpPool =
    new DefaultObjectPool<SmtpClient>(new SmtpClientPooledObjectPolicy());

// Envío en background para no bloquear respuesta
_ = Task.Run(async () => await EnviarCorreoAsync(email, contenido));
```

### Seguridad

- **No logging de credenciales** SMTP
- **Validación de emails** antes de envío
- **Rate limiting** para prevenir spam
- **Templates seguros** sin injection de HTML

### Monitoreo

```csharp
// Métricas importantes
_logger.LogInformation($"Email sent to {emailCliente} - Delivery time: {stopwatch.ElapsedMilliseconds}ms");

// Contadores para dashboard
_metrics.IncrementCounter("emails_sent_total", new[] { "type", "cliente" });
_metrics.IncrementCounter("emails_failed_total", new[] { "type", "cliente" });
```

### Testing

```csharp
// Mock para testing
public class MockEmailService : IEmailService
{
    public Task<bool> EnviarCorreoCitaGeneradaAsync(...) => Task.FromResult(true);
    public Task<bool> EnviarCorreoNotificacionVendedorAsync(...) => Task.FromResult(true);
}

// Test unitario
[Test]
public async Task EnviarCorreo_ConDatosValidos_DebeRetornarTrue()
{
    var resultado = await _emailService.EnviarCorreoCitaGeneradaAsync(
        "test@email.com", "Test User", Guid.NewGuid(),
        DateTime.Now, TimeSpan.FromHours(9), TimeSpan.FromHours(10), 1
    );

    Assert.IsTrue(resultado);
}
```

El `EmailService` es fundamental para la comunicación automatizada del sistema, proporcionando una experiencia profesional y confiable tanto para clientes como para el personal operativo.