class DisponibilidadSignalRClient {
    constructor() {
        this.connection = null;
        this.isConnected = false;
        this.dotNetRef = null;
    }

    async iniciarConexion() {
        try {
            this.connection = new signalR.HubConnectionBuilder()
                .withUrl("/disponibilidadHub")
                .withAutomaticReconnect()
                .build();

            // Configurar manejadores de eventos
            this.connection.on("FechaNoDisponible", (fecha) => {
                if (this.dotNetRef) {
                    this.dotNetRef.invokeMethodAsync('OnFechaNoDisponible', fecha);
                }
            });

            this.connection.on("HorarioNoDisponible", (idHorario) => {
                if (this.dotNetRef) {
                    this.dotNetRef.invokeMethodAsync('OnHorarioNoDisponible', idHorario);
                }
            });

            this.connection.on("ActualizarVentanillasDisponibles", (idHorario, ventanillasDisponibles) => {
                if (this.dotNetRef) {
                    this.dotNetRef.invokeMethodAsync('OnActualizarVentanillas', idHorario, ventanillasDisponibles);
                }
            });

            await this.connection.start();
            this.isConnected = true;
            //console.log("Conexión SignalR establecida");
        } catch (error) {
            console.error("Error al conectar SignalR:", error);
            this.isConnected = false;
        }
    }

    async detenerConexion() {
        if (this.connection && this.isConnected) {
            await this.connection.stop();
            this.isConnected = false;
            //console.log("Conexión SignalR cerrada");
        }
    }

    // Método para establecer la referencia .NET
    setDotNetReference(dotNetRef) {
        this.dotNetRef = dotNetRef;
    }

    // Método para limpiar la referencia
    limpiarCallbacks() {
        this.dotNetRef = null;
    }
}

// Instancia global
window.disponibilidadSignalR = new DisponibilidadSignalRClient();