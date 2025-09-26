# Diagramas de Relaciones entre DTOs

Esta página muestra las relaciones y dependencias entre los diferentes DTOs del sistema CitasCoperex.

## 🏗️ Diagrama General de Relaciones

```mermaid
classDiagram
    %% DTOs de Cita
    class CitaCompletaCreateDto {
        +int IdHorario
        +string NombreCliente
        +string TelefonoCliente
        +string EmailCliente
        +string ConfirmarEmailCliente
        +string Cui
        +string Observaciones
    }

    class CitaCreateDto {
        +int IdHorarioVentanilla
        +int IdCliente
        +string Observaciones
    }

    class CitaReadDto {
        +int Id
        +int IdHorarioVentanilla
        +int IdCliente
        +DateTime FechaCreacion
        +bool Estado
        +string Observaciones
        +HorarioVentanillaReadDto HorarioVentanilla
        +ClienteReadDto Cliente
    }

    %% DTOs de Cliente
    class ClienteCreateDto {
        +string Nombre
        +string Telefono
        +string Email
        +string Cui
        +DateTime FechaRegistro
        +bool Estado
    }

    class ClienteReadDto {
        +int Id
        +string Nombre
        +string Telefono
        +string Email
        +string Cui
        +DateTime FechaRegistro
        +bool Estado
    }

    %% DTOs de HorarioVentanilla
    class HorarioVentanillaReadDto {
        +int Id
        +int IdHorario
        +int IdVentanilla
        +bool Estado
        +DateTime FechaAsignacion
        +HorarioSimpleReadDto Horario
        +VentanillaSimpleReadDto Ventanilla
        +List~CitaReadDto~ Citas
    }

    class HorarioVentanillaCreateDto {
        +int IdHorario
        +int IdVentanilla
        +bool Estado
    }

    %% DTOs de Horario
    class HorarioSimpleReadDto {
        +int Id
        +DateOnly Fecha
        +TimeOnly HoraInicio
        +TimeOnly HoraFin
    }

    class HorarioDisponibleDto {
        +int IdHorario
        +DateOnly Fecha
        +TimeOnly HoraInicio
        +TimeOnly HoraFin
        +int VentanillasDisponibles
        +List~int~ VentanillasLibres
    }

    %% DTOs de Ventanilla
    class VentanillaReadDto {
        +int Id
        +int Numero
        +bool Estado
        +int IdVendedor
        +List~HorarioVentanillaReadDto~ HorarioVentanillas
        +VendedorReadDto Vendedor
    }

    class VentanillaSimpleReadDto {
        +int Id
        +int Numero
        +bool Estado
        +int IdVendedor
    }

    %% DTOs de Vendedor
    class VendedorReadDto {
        +int Id
        +string PrimerNombre
        +string SegundoNombre
        +string PrimerApellido
        +string SegundoApellido
        +string TercerNombre
        +string Email
        +string Telefono
        +string NombreCompleto
    }

    %% DTOs de Formularios
    class FormularioGeneradoCreateDto {
        +int IdCita
        +DateTime FechaExpiracion
    }

    class FormularioGeneradoReadDto {
        +int Id
        +int IdCita
        +Guid Token
        +DateTime FechaCreacion
        +DateTime FechaExpiracion
    }

    class FormularioGeneradoByTokenDto {
        +Guid Token
        +bool EsValido
        +CitaReadDto Cita
    }

    %% Relaciones de Composición/Agregación
    CitaReadDto o-- HorarioVentanillaReadDto : contiene
    CitaReadDto o-- ClienteReadDto : contiene

    HorarioVentanillaReadDto o-- HorarioSimpleReadDto : contiene
    HorarioVentanillaReadDto o-- VentanillaSimpleReadDto : contiene
    HorarioVentanillaReadDto o-- CitaReadDto : lista de

    VentanillaReadDto o-- VendedorReadDto : contiene
    VentanillaReadDto o-- HorarioVentanillaReadDto : lista de

    FormularioGeneradoByTokenDto o-- CitaReadDto : contiene

    %% Relaciones de Creación/Transformación
    CitaCompletaCreateDto ..> ClienteCreateDto : genera
    CitaCompletaCreateDto ..> CitaCreateDto : genera
    CitaCompletaCreateDto ..> FormularioGeneradoCreateDto : genera
    ClienteCreateDto ..> ClienteReadDto : se convierte en
    CitaCreateDto ..> CitaReadDto : se convierte en
    FormularioGeneradoCreateDto ..> FormularioGeneradoReadDto : se convierte en
```

## 📋 Diagrama de Flujo de Creación de Citas

```mermaid
graph TD
    A[CitaCompletaCreateDto] --> B{Validaciones}
    B -->|✓ Válido| C[Crear ClienteCreateDto]
    B -->|✗ Inválido| Z[Error de Validación]

    C --> D[Crear Cliente en BD]
    D --> E[ClienteReadDto]

    A --> F[Buscar/Crear HorarioVentanilla]
    F --> G[HorarioVentanillaCreateDto]
    G --> H[HorarioVentanillaReadDto]

    E --> I[Crear CitaCreateDto]
    H --> I
    I --> J[Crear Cita en BD]
    J --> K[CitaReadDto completo]

    K --> L[Incluir navegaciones]
    L --> M[HorarioVentanillaReadDto con Horario y Ventanilla]
    L --> N[ClienteReadDto]

    style A fill:#e1f5fe
    style K fill:#c8e6c9
    style Z fill:#ffcdd2
```

## 🔗 Tipos de Relaciones

### **Relaciones de Composición** (Parte-Todo)
- `CitaReadDto` **contiene** `ClienteReadDto` y `HorarioVentanillaReadDto`
- `HorarioVentanillaReadDto` **contiene** `HorarioSimpleReadDto` y `VentanillaSimpleReadDto`
- `VentanillaReadDto` **contiene** `VendedorReadDto`

### **Relaciones de Agregación** (Colecciones)
- `HorarioVentanillaReadDto` **tiene lista de** `CitaReadDto`
- `VentanillaReadDto` **tiene lista de** `HorarioVentanillaReadDto`

### **Relaciones de Transformación** (Create → Read)
- `CitaCompletaCreateDto` → `ClienteCreateDto` → `ClienteReadDto`
- `CitaCompletaCreateDto` → `CitaCreateDto` → `CitaReadDto`
- `HorarioVentanillaCreateDto` → `HorarioVentanillaReadDto`

## 📊 Matriz de Dependencias

| DTO | Depende de | Usado por |
|-----|------------|-----------|
| `CitaCompletaCreateDto` | - | `CitaCompletaService` |
| `CitaCreateDto` | - | `CitaCompletaService` |
| `CitaReadDto` | `ClienteReadDto`, `HorarioVentanillaReadDto` | Respuestas API |
| `ClienteCreateDto` | - | `CitaCompletaService` |
| `ClienteReadDto` | - | `CitaReadDto` |
| `HorarioVentanillaReadDto` | `HorarioSimpleReadDto`, `VentanillaSimpleReadDto`, `CitaReadDto` | `CitaReadDto` |
| `VentanillaReadDto` | `VendedorReadDto`, `HorarioVentanillaReadDto` | - |

## 🎯 Patrones de Diseño Identificados

### **Command-Query Separation**
- **Create DTOs**: Para comandos (CitaCompletaCreateDto, ClienteCreateDto)
- **Read DTOs**: Para consultas (CitaReadDto, ClienteReadDto)

### **Composite Pattern**
- `CitaReadDto` actúa como composite conteniendo otros DTOs
- `HorarioVentanillaReadDto` también es composite

### **Factory Pattern**
- `CitaCompletaCreateDto` actúa como factory para crear múltiples entidades

## 🔄 Flujo de Datos en el Sistema

1. **Entrada**: `CitaCompletaCreateDto` (desde formulario web)
2. **Procesamiento**: Se descompone en `ClienteCreateDto` y `CitaCreateDto`
3. **Persistencia**: Se crean entidades en base de datos
4. **Salida**: `CitaReadDto` con navegaciones completas
5. **Presentación**: JSON serializado al frontend

## 💡 Consideraciones de Desarrollo

### **Para Agregar Nuevos DTOs:**
1. Seguir el patrón `[Entidad][Acción]Dto` (ej: `ClienteUpdateDto`)
2. Definir relaciones de navegación si es Read DTO
3. Agregar validaciones si es Create/Update DTO
4. Actualizar mappings en AutoMapper
5. Actualizar este diagrama

### **Para Modificar Relaciones:**
1. Verificar impacto en DTOs dependientes
2. Actualizar documentación XML
3. Regenerar documentación API