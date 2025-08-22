using Microsoft.AspNetCore.SignalR;

namespace CitasCoperex.Hubs
{
    public class DisponibilidadHub : Hub<IDisponibilidadClient>
    {
        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }

        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            // Limpiar grupos al desconectar
            await base.OnDisconnectedAsync(exception);
        }
    } 
}
