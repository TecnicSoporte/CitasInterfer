using CitasCoperex.Models;

namespace CitasCoperex.Services.UsuarioServices
{
    public interface IUsuarioService
    {
        Task<(List<Usuario> usuarios, int totalCount)> GetPaginatedAsync(
        int pageNumber,
        int pageSize,
        string searchTerm = "",
        bool sortAscending = true,
        string sortBy = "PrimerNombre",
        bool mostrarInactivos = false,
        int? rolId = null,
        int? generoId = null,
        int? estadoCivilId = null);

        Task<bool> AddAsync(Usuario usuario);
        Task<bool> UpdateAsync(Usuario usuario);
        Task<bool> DeleteAsync(int idUsuario);

        // Métodos de consulta
        Task<List<Usuario>> GetAllAsync();
        Task<Usuario?> GetByIdAsync(int idUsuario);
        Task<List<Usuario>> GetActiveAsync();
        Task<List<Usuario>> GetByRolAsync(int idRol);
        Task<List<Usuario>> SearchAsync(string searchTerm);

        // Métodos de validación
        Task<bool> ExistsByCorreoAsync(string correo);
        Task<bool> ExistsByDpiAsync(string dpi);
        Task<bool> ExistsByCorreoExcludingIdAsync(string correo, int excludeId);
        Task<bool> ExistsByDpiExcludingIdAsync(string dpi, int excludeId);
        Task<Usuario?> GetByCorreoAsync(string correo);

        // Métodos de seguridad
        Task<bool> ChangePasswordAsync(int idUsuario, string newPassword);

        // Datos de referencia con cache
        Task<List<Rol>> GetRolesAsync();
        Task<List<Genero>> GetGenerosAsync();
        Task<List<EstadoCivil>> GetEstadosCivilesAsync();

        // Métodos de utilidad y estadísticas
        Task<int> GetTotalUsuariosAsync();
        Task<int> GetTotalUsuariosActivosAsync();
        Task<Dictionary<string, int>> GetUsuariosPorRolAsync();
        Task<List<Usuario>> GetUsuariosRecientesAsync(int cantidad = 10);

    }
}

