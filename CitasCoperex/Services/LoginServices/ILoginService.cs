using CitasCoperex.Models;

namespace CitasCoperex.Services.LoginServices
{
    public interface ILoginService
    {
        Task<RespuestaAutenticacion> Login(CredencialesUsuario credencialesUsuario);
        Task<RespuestaAutenticacion> RenovarToken(string email);
    }
}
