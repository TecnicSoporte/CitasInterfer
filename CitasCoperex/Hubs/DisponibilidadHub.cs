using Microsoft.AspNetCore.SignalR;

namespace CitasCoperex.Hubs
{
    /// <summary>
    /// Hub de SignalR para comunicación en tiempo real sobre cambios de disponibilidad de horarios y ventanillas.
    /// Permite notificar instantáneamente a todos los clientes conectados cuando cambia la disponibilidad del sistema.
    /// </summary>
    /// <remarks>
    /// Este Hub se utiliza para:
    /// - Notificar en tiempo real cuando fechas completas se quedan sin disponibilidad
    /// - Informar cuando horarios específicos agotan todas sus ventanillas
    /// - Actualizar contadores de ventanillas disponibles en tiempo real
    /// - Mantener sincronizadas las interfaces de usuario con el estado actual del sistema
    ///
    /// Arquitectura SignalR:
    /// - Hereda de Hub&lt;IDisponibilidadClient&gt; para comunicación type-safe
    /// - IDisponibilidadClient define los métodos que pueden invocarse en los clientes
    /// - Permite agrupación de conexiones para notificaciones dirigidas
    /// - Gestión automática de conexiones y desconexiones
    ///
    /// Integración con el sistema:
    /// - DisponibilidadNotificationService usa este Hub para enviar notificaciones
    /// - CitaCompletaService dispara notificaciones después de crear citas exitosamente
    /// - Se invoca automáticamente cuando cambia la disponibilidad del sistema
    /// - Mantiene actualizadas las interfaces sin necesidad de polling
    ///
    /// Casos de uso principales:
    /// - Sistema de citas en tiempo real donde múltiples usuarios consultan disponibilidad
    /// - Prevenir conflictos cuando varios usuarios intentan reservar el mismo horario
    /// - Actualizar automáticamente calendarios y listas de horarios disponibles
    /// - Mejorar experiencia de usuario con información instantánea y precisa
    ///
    /// Configuración requerida:
    /// - Debe registrarse en Program.cs con builder.Services.AddSignalR()
    /// - Endpoint configurado en app.MapHub&lt;DisponibilidadHub&gt;("/DisponibilidadHub")
    /// - Clientes JavaScript/Blazor deben conectarse al endpoint para recibir notificaciones
    /// - IDisponibilidadNotificationService inyectado donde se requieran notificaciones
    ///
    /// Beneficios del tiempo real:
    /// - Eliminación de información desactualizada en interfaces de usuario
    /// - Reducción de intentos fallidos de creación de citas
    /// - Mejor coordinación entre múltiples usuarios concurrentes
    /// - Experiencia de usuario fluida y responsiva
    ///
    /// Consideraciones de rendimiento:
    /// - Uso de grupos para notificaciones dirigidas cuando sea apropiado
    /// - Limpieza automática de conexiones al desconectar
    /// - Notificaciones eficientes solo cuando realmente cambia la disponibilidad
    /// - Compatible con escalamiento horizontal usando backplane de Redis si es necesario
    /// </remarks>
    public class DisponibilidadHub : Hub<IDisponibilidadClient>
    {
        /// <summary>
        /// Añade la conexión actual a un grupo específico para recibir notificaciones dirigidas.
        /// </summary>
        /// <param name="groupName">Nombre del grupo al cual unirse (ej: "fecha-2024-03-15" o "horario-123")</param>
        /// <returns>Task que representa la operación asíncrona de unirse al grupo</returns>
        /// <remarks>
        /// Este método permite organizar las conexiones en grupos para enviar notificaciones específicas.
        ///
        /// Usos de agrupación:
        /// - Agrupar por fecha: Solo notificar a usuarios viendo una fecha específica
        /// - Agrupar por horario: Notificar cambios de ventanillas disponibles solo a interesados
        /// - Agrupar por página: Diferentes notificaciones según la vista actual del usuario
        /// - Optimización: Evitar enviar notificaciones irrelevantes a todos los clientes
        ///
        /// Ejemplos de nombres de grupo:
        /// - "fecha-2024-03-15": Usuarios viendo disponibilidad del 15 de marzo
        /// - "horario-123": Usuarios consultando el horario específico con ID 123
        /// - "calendarioGeneral": Usuarios en la vista general de calendario
        /// - "admin": Personal administrativo que necesita todas las notificaciones
        ///
        /// Ventajas de la agrupación:
        /// - Reduce tráfico de red enviando solo notificaciones relevantes
        /// - Mejora rendimiento del servidor al no procesar conexiones innecesarias
        /// - Permite experiencias personalizadas según el contexto del usuario
        /// - Facilita debugging y monitoreo de notificaciones específicas
        ///
        /// Gestión automática:
        /// - SignalR gestiona automáticamente la membresía de grupos
        /// - Las conexiones se remueven automáticamente de todos los grupos al desconectar
        /// - Es seguro llamar múltiples veces con el mismo grupo (no duplica membresía)
        /// - Operación idempotente: no causa errores si ya está en el grupo
        ///
        /// Consideraciones de uso:
        /// - Llamar desde el cliente JavaScript/Blazor: await connection.invoke("JoinGroup", "fecha-2024-03-15")
        /// - Útil para vistas específicas donde solo interesan ciertos cambios
        /// - Puede combinarse con notificaciones globales usando Clients.All
        /// </remarks>
        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }

        /// <summary>
        /// Remueve la conexión actual de un grupo específico para dejar de recibir sus notificaciones.
        /// </summary>
        /// <param name="groupName">Nombre del grupo del cual salirse</param>
        /// <returns>Task que representa la operación asíncrona de salir del grupo</returns>
        /// <remarks>
        /// Este método permite que los clientes dejen de recibir notificaciones de grupos específicos.
        ///
        /// Casos de uso típicos:
        /// - Usuario navega de una fecha a otra: Sale del grupo de la fecha anterior
        /// - Usuario cambia de vista: Sale del grupo de horarios específicos
        /// - Usuario cierra una sección específica de la aplicación
        /// - Optimización: Reducir notificaciones innecesarias cuando cambia el contexto
        ///
        /// Gestión automática vs manual:
        /// - Automática: SignalR remueve de todos los grupos al desconectar
        /// - Manual: Usar este método para optimizar durante la sesión activa
        /// - Recomendado: Salir de grupos cuando el usuario navega a contextos diferentes
        /// - Opcional: Para aplicaciones simples, la limpieza automática puede ser suficiente
        ///
        /// Ejemplos de uso desde el cliente:
        /// - await connection.invoke("LeaveGroup", "fecha-2024-03-15")
        /// - Útil en navegación SPA donde las vistas cambian dinámicamente
        /// - Importante en aplicaciones con múltiples secciones de disponibilidad
        ///
        /// Beneficios operativos:
        /// - Reduce carga del servidor al no enviar notificaciones irrelevantes
        /// - Mejora experiencia de usuario evitando notificaciones confusas
        /// - Facilita debugging al tener grupos más precisos y relevantes
        /// - Permite mejor monitoreo de patrones de uso por grupo
        ///
        /// Operación segura:
        /// - No causa errores si la conexión no estaba en el grupo
        /// - Operación idempotente: puede llamarse múltiples veces sin efectos adversos
        /// - No afecta otros grupos en los que pueda estar la conexión
        /// </remarks>
        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        }

        /// <summary>
        /// Maneja la desconexión de clientes, realizando limpieza automática de recursos.
        /// </summary>
        /// <param name="exception">Excepción que causó la desconexión, o null si fue desconexión normal</param>
        /// <returns>Task que representa la operación asíncrona de limpieza</returns>
        /// <remarks>
        /// Este método se invoca automáticamente cuando un cliente se desconecta del Hub.
        ///
        /// Limpieza automática realizada:
        /// - SignalR remueve automáticamente la conexión de todos los grupos
        /// - Se liberan recursos asociados con la conexión específica
        /// - Se actualiza la lista interna de conexiones activas
        /// - Se limpia cualquier estado temporal asociado con la conexión
        ///
        /// Tipos de desconexión:
        /// - Normal: Usuario cierra navegador, navega fuera de la página, o cierra aplicación
        /// - Por timeout: Conexión perdida por problemas de red o inactividad prolongada
        /// - Por error: Problemas del servidor, excepciones no manejadas, o fallos de conectividad
        /// - Programática: Aplicación cliente llama explícitamente a disconnect()
        ///
        /// Logging y monitoreo:
        /// - Exception != null indica desconexión problemática que puede requerir atención
        /// - Exception == null indica desconexión limpia y normal
        /// - Útil para estadísticas de conexiones y diagnóstico de problemas
        /// - Puede expandirse para logging detallado si se requiere
        ///
        /// Comportamiento base:
        /// - await base.OnDisconnectedAsync(exception) ejecuta la lógica base de SignalR
        /// - Es crítico llamar el método base para limpieza apropiada
        /// - La limpieza base incluye actualización de contadores internos y liberación de memoria
        ///
        /// Extensibilidad futura:
        /// - Punto de extensión para agregar lógica personalizada de limpieza
        /// - Lugar apropiado para logging, métricas, o notificaciones de administración
        /// - Puede usarse para tracking de sesiones o análisis de patrones de uso
        ///
        /// Consideraciones de rendimiento:
        /// - Operación crítica para prevenir memory leaks
        /// - Debe ser eficiente para no afectar otras conexiones activas
        /// - La limpieza automática de grupos es especialmente importante para escalabilidad
        /// </remarks>
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            // Limpiar grupos al desconectar
            await base.OnDisconnectedAsync(exception);
        }
    }
}
