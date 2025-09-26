# Documentación Técnica - Sistema CitasCoperex

## Cómo levantar el servicio de documentación

### Prerequisitos
1. Tener instalado **DocFX** globalmente:
   ```bash
   dotnet tool install -g docfx
   ```

### Pasos para iniciar la documentación

1. **Navegar al directorio del proyecto:**
   ```bash
   cd D:\OneDrive\CitasCoperex\CitasCoperex\Docs
   ```

2. **Ejecutar DocFX con el archivo de configuración:**
   ```bash
   docfx docfx.json --serve
   ```

3. **Acceder a la documentación:**
   - La documentación estará disponible en: `http://localhost:8080`
   - El servicio se ejecutará en modo watch, actualizándose automáticamente con los cambios

### Estructura de archivos
- `docfx.json`: Archivo de configuración principal
- `Docs/`: Carpeta que contiene toda la documentación en Markdown
- `_site/`: Carpeta generada automáticamente con el sitio web estático

### Características habilitadas
- ✅ Búsqueda en el sitio
- ✅ Generación de PDF
- ✅ Template moderno
- ✅ Documentación de API automática desde el código fuente

---

## Resumen Ejecutivo
CitasCoperex es un sistema desarrollado en **Blazor Server** para la gestión de citas de compra de stands. El sistema implementa una arquitectura limpia con separación por capas, utilizando **Entity Framework Core**, **AutoMapper**, **SignalR** para tiempo real, y un sistema de validación de CUI compartido por el MINFIN.

## 1. Modelos de Datos y Relaciones

### **Cliente** (`CitasCoperex\Models\Cliente.cs`)
- **Propósito**: Representa a los clientes que solicitan citas
- **Propiedades**: Id, Nombre, Telefono, Email, Cui, FechaRegistro, Estado
- **Relaciones**: Uno a muchos con Cita
- **Validaciones**: CUI de 13 dígitos, Email válido, Estado activo por defecto

### **Cita** (`CitasCoperex\Models\Cita.cs`)
- **Propósito**: Representa las citas programadas
- **Propiedades**: Id, IdCliente, IdHorarioVentanilla, FechaCreacion, Estado, Observaciones
- **Relaciones**: 
  - Muchos a uno con Cliente
  - Muchos a uno con HorarioVentanilla
  - Uno a muchos con FormulariosGenerado

### **Ventanilla** (`CitasCoperex\Models\Ventanilla.cs`)
- **Propósito**: Representa las ventanillas de atención
- **Propiedades**: Id, Numero, IdVendedor, Estado
- **Relaciones**: 
  - Muchos a uno con Vendedor
  - Uno a muchos con HorarioVentanilla

### **Vendedor** (`CitasCoperex\Models\Vendedor.cs`)
- **Propósito**: Representa a los vendedores asignados a ventanillas
- **Propiedades**: Id, Nombre, Email, Telefono
- **Relaciones**: Uno a muchos con Ventanilla

### **Horario** (`CitasCoperex\Models\Horario.cs`)
- **Propósito**: Define los horarios disponibles para citas
- **Propiedades**: Id, Fecha, HoraInicio, HoraFin
- **Tipos de datos modernos**: Utiliza `DateOnly` y `TimeOnly` de .NET 6+
- **Relaciones**: Uno a muchos con HorarioVentanilla

### **HorarioVentanilla** (`CitasCoperex\Models\HorarioVentanilla.cs`)
- **Propósito**: Tabla intermedia que relaciona horarios con ventanillas
- **Propiedades**: Id, IdHorario, IdVentanilla, Estado, FechaAsignacion
- **Relaciones**: 
  - Muchos a uno con Horario
  - Muchos a uno con Ventanilla
  - Uno a muchos con Cita

### **FormulariosGenerado** (`CitasCoperex\Models\FormulariosGenerado.cs`)
- **Propósito**: Almacena tokens únicos para formularios imprimibles
- **Propiedades**: Id, IdCita, Token (GUID), FechaCreacion, FechaExpiracion
- **Características**: Token único autogenerado, expiración configurable
- **Relaciones**: Muchos a uno con Cita

## 2. DTOs (Data Transfer Objects)

### **DTOs de Cliente** (`CitasCoperex\DTOs\ClientesDTOs\`)
- **ClienteCreateDto**: Para crear nuevos clientes con validaciones
- **ClienteReadDto**: Para lectura de datos del cliente
- **ClienteUpdateDto**: Para actualización de datos del cliente
- **Validaciones**: CUI sin guiones, formato de teléfono (8 dígitos), email válido

### **DTOs de Cita** (`CitasCoperex\DTOs\CitaDTOs\`)
- **CitaCreateDto**: Para citas con cliente existente
- **CitaCompletaCreateDto**: Para crear cliente y cita simultáneamente
- **CitaReadDto**: Lectura completa con navegación
- **CitaSimpleReadDto**: Lectura sin propiedades de navegación
- **CitaConClienteDto**: Vista combinada para retrocompatibilidad
- **Validaciones**: Confirmación de email, CUI válido, teléfono de 8 dígitos

### **DTOs de Horario** (`CitasCoperex\DTOs\HorarioDTOs\`)
- **HorarioDisponibleDto**: Muestra horarios con ventanillas disponibles
- **HorarioReadDto**: Lectura completa con HorarioVentanillas
- **HorarioSimpleReadDto**: Lectura básica sin navegación

### **DTOs de Formularios** (`CitasCoperex\DTOs\FormulariosDTO\`)
- **FormularioGeneradoCreateDto**: Para crear nuevos formularios
- **FormularioGeneradoByTokenDto**: Búsqueda y validación por token
- **Funcionalidades**: Validación de expiración, información de cita completa

## 3. Servicios (Business Logic)

### **CitaCompletaService** (`CitasCoperex\Services\CitaServices\`)
- **Funcionalidades principales**:
  - Creación transaccional de cliente y cita
  - Asignación aleatoria de ventanillas
  - Validación de tiempo de espera (24 horas entre citas)
  - Envío automático de correos a cliente y vendedor
  - Notificaciones en tiempo real via SignalR
- **Patrón**: Transacciones con rollback automático en caso de error

### **DisponibilidadHorarioService** (`CitasCoperex\Services\HorarioServices\`)
- **Funcionalidades**:
  - Cálculo dinámico de fechas disponibles
  - Verificación de ventanillas libres por horario
  - Optimización de consultas con cálculos en memoria
- **Algoritmo**: Consulta todas las ventanillas activas y resta las ocupadas

### **EmailService** (`CitasCoperex\Services\EmailService\`)
- **Tecnología**: MailKit con SMTP
- **Tipos de correos**:
  - **Cliente**: Confirmación con enlace de formulario imprimible
  - **Vendedor**: Notificación con datos completos del cliente
- **Características**: Templates HTML responsivos, manejo de errores robusto

### **FormularioGeneradoService** (`CitasCoperex\Services\FormularioServices\`)
- **Funcionalidades**:
  - Generación de tokens únicos (GUID)
  - Validación de expiración de formularios
  - Carga eager de relaciones para formularios completos

### **DisponibilidadNotificationService** (`CitasCoperex\Services\NotificationServices\`)
- **Propósito**: Notificaciones en tiempo real via SignalR
- **Eventos**:
  - Horario sin disponibilidad
  - Fecha completamente ocupada
  - Cambios en número de ventanillas disponibles

## 4. Componentes Blazor

### **WelcomePage** (`CitasCoperex\Pages\WelcomePage\`)
- **Funcionalidades**:
  - Carrusel automático de imágenes (5 segundos)
  - Navegación manual con indicadores
  - Diseño completamente responsivo
  - Overlays con logo institucional y botón de acción
- **Tecnologías**: CSS Grid, Flexbox, transiciones suaves

### **CrearCitas** (`CitasCoperex\Pages\Citas\`)
- **Flujo multi-paso**:
  1. Selección de fecha
  2. Selección de horario con disponibilidad en tiempo real
  3. Captura de datos del cliente con validaciones
  4. Confirmación y creación de cita
- **Características**: Validación en tiempo real, integración con SignalR

### **PrintForm** (`CitasCoperex\Pages\Formulario\`)
- **Propósito**: Formulario imprimible con datos de la cita
- **Características**:
  - Layout especializado para impresión
  - Validación de tokens de formulario
  - Información completa de cliente, horario y ventanilla

## 5. SignalR Hub

### **DisponibilidadHub** (`CitasCoperex\Hubs\`)
- **Funcionalidades**:
  - Gestión de grupos de conexiones
  - Notificaciones broadcast a todos los clientes
- **Métodos del cliente**:
  - `FechaNoDisponible(string fecha)`
  - `HorarioNoDisponible(int idHorario)`
  - `ActualizarVentanillasDisponibles(int idHorario, int ventanillas)`

### **IDisponibilidadClient** (`CitasCoperex\Hubs\`)
- **Propósito**: Interfaz fuertemente tipada para métodos del cliente
- **Beneficio**: IntelliSense y verificación en tiempo de compilación

## 6. Sistema de Validación de CUI

### **CuiValidator** (`CitasCoperex\Utilidades\Validators\`)
- **Funcionalidades**:
  - Validación de formato (13 dígitos)
  - Verificación de dígito verificador con algoritmo módulo 11
  - Validación de códigos de departamento y municipio de Guatemala
  - Información detallada de ubicación geográfica
- **Cobertura**: 22 departamentos con sus respectivos municipios

### **Atributos de Validación**:
- **CuiSinGuionesAttribute**: Validación completa con limpieza automática
- **CuiRequeridoAttribute**: CUI obligatorio con validación completa
- **CuiFormatoAttribute**: Solo validación de formato

### **CuiInfo** (`CitasCoperex\Utilidades\Validators\`)
- **Propiedades**: Número, dígito verificador, códigos y nombres geográficos
- **Propósito**: Información detallada del CUI para logging y depuración

## 7. Mapping Profile (AutoMapper)

### **MappingProfile** (`CitasCoperex\Mapper\`)
- **Configuraciones especiales**:
  - Mapeo automático de fechas de creación
  - Generación automática de GUIDs para tokens
  - Mapeo de propiedades de navegación complejas
  - Validación de expiración de formularios en mapeo

## 8. Patrones de Arquitectura

### **Patrones Implementados**:
1. **Repository Pattern**: A través de Entity Framework DbContext
2. **Service Layer Pattern**: Separación clara de lógica de negocio
3. **DTO Pattern**: Transferencia de datos sin exposición de modelos
4. **Dependency Injection**: Configurado en Program.cs
5. **Unit of Work**: Transacciones en CitaCompletaService
6. **Observer Pattern**: SignalR para notificaciones en tiempo real

### **Principios SOLID**:
- **SRP**: Cada servicio tiene una responsabilidad específica
- **OCP**: Interfaces permiten extensión sin modificación
- **LSP**: Implementaciones respetan contratos de interfaces
- **ISP**: Interfaces específicas por funcionalidad
- **DIP**: Dependencias sobre abstracciones, no implementaciones

## 9. Características de Tiempo Real

### **SignalR Implementation**:
- **Hub centralizado** para notificaciones de disponibilidad
- **Grupos dinámicos** para organizar conexiones
- **Notificaciones automáticas** cuando cambia la disponibilidad
- **Reconexión automática** del cliente

### **Eventos en Tiempo Real**:
1. Cuando se agota disponibilidad de un horario
2. Cuando una fecha completa se llena
3. Cuando cambia el número de ventanillas disponibles

## 10. Flujo de Negocio Principal

### **Proceso de Creación de Cita**:
1. **Validación inicial**: Verificar que el cliente pueda crear nueva cita (24h)
2. **Selección de horario**: Mostrar solo horarios con disponibilidad
3. **Asignación de ventanilla**: Algoritmo aleatorio entre ventanillas libres
4. **Transacción completa**: Cliente → Cita → Formulario
5. **Notificaciones**: Correos a cliente y vendedor
6. **Actualización en tiempo real**: SignalR a todos los clientes conectados

### **Validaciones de Negocio**:
- Un cliente no puede crear citas con menos de 24 horas de diferencia
- Solo se pueden asignar ventanillas con vendedores activos
- Los formularios tienen fecha de expiración configurable
- Validación completa del CUI guatemalteco

## 11. Configuración y Dependencias

### **Tecnologías Principales**:
- **.NET 8** con Blazor Server
- **Entity Framework Core** con SQL Server
- **AutoMapper** para mapeo objeto-objeto
- **MailKit** para envío de correos
- **SignalR** para tiempo real
- **Bootstrap** y CSS custom para UI

### **Servicios Registrados** (`Program.cs`):
- Todos los servicios como Scoped para manejo de estado por request
- DbContext con connection string configurable
- SignalR Hub para notificaciones
- AutoMapper con profile personalizado

## 12. Diagrama de Base de Datos

El sistema utiliza las siguientes entidades principales con sus relaciones:

```
FormulariosGenerados
├── Id (PK)
├── IdCita (FK)
├── Token (GUID)
├── FechaCreacion
└── FechaExpiracion

Citas
├── Id (PK)
├── IdCliente (FK)
├── IdHorarioVentanilla (FK)
├── FechaCreacion
├── Estado
└── Observaciones

Cliente
├── Id (PK)
├── Nombre
├── Telefono
├── Email
├── CUI
├── FechaRegistro
└── Estado

HorarioVentanilla
├── Id (PK)
├── IdHorario (FK)
├── IdVentanilla (FK)
├── Estado
└── FechaAsignacion

Horarios
├── Id (PK)
├── Fecha
├── HoraInicio
└── HoraFin

Ventanillas
├── Id (PK)
├── Numero
├── IdVendedor (FK)
└── Estado

Vendedor
├── Id (PK)
├── Nombre
├── Email
└── Telefono
```

Este sistema representa una implementación robusta y escalable para gestión de citas, con énfasis en la experiencia del usuario, validaciones de negocio estrictas, y notificaciones en tiempo real para mantener la información actualizada en todos los clientes conectados.

---
*Documentación generada automáticamente - Sistema CitasCoperex v1.0*