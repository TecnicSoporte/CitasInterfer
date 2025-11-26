using System.Security.Cryptography;
using System.Text;
using CitasCoperex.Models;
using CitasCoperex.Services.UsuarioServices;
using Microsoft.EntityFrameworkCore;

namespace CitasCoperex.Services.UsuarioServices
{
    public class SUsuarioServices : IUsuarioService
    {
        private readonly IDbContextFactory<CitasCoperexContext> _contextFactory;
        private readonly SemaphoreSlim _semaphore = new(1, 1);

        public SUsuarioServices(IDbContextFactory<CitasCoperexContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        #region Métodos de Hash de Contraseña - CONSISTENTES CON LOGIN SERVICE

        /// <summary>
        /// Hashea una contraseña usando SHA256
        /// </summary>
        private string HashPassword(string password)
        {
            try
            {
                Console.WriteLine($"🔧 UsuarioService - Hasheando contraseña");

                if (string.IsNullOrEmpty(password))
                {
                    Console.WriteLine("❌ UsuarioService - Password vacío o null");
                    return string.Empty;
                }

                using var sha256 = SHA256.Create();
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                var result = Convert.ToBase64String(hash);

                Console.WriteLine($"✅ UsuarioService - Contraseña hasheada correctamente");
                Console.WriteLine($"🔍 UsuarioService - Hash length: {result.Length}");

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ UsuarioService - Error al hashear contraseña: {ex.Message}");
                return string.Empty;
            }
        }

        /// <summary>
        /// Verifica si una contraseña coincide con el hash
        /// </summary>
        private bool VerifyPassword(string plainTextPassword, string hashedPassword)
        {
            try
            {
                Console.WriteLine($"🔍 UsuarioService - Verificando contraseña");

                if (string.IsNullOrEmpty(plainTextPassword) || string.IsNullOrEmpty(hashedPassword))
                {
                    Console.WriteLine($"❌ UsuarioService - Valores vacíos detectados");
                    return false;
                }

                var hashOfInput = HashPassword(plainTextPassword);
                var isMatch = string.Equals(hashOfInput, hashedPassword, StringComparison.Ordinal);

                Console.WriteLine($"🔍 UsuarioService - Contraseñas coinciden: {isMatch}");
                return isMatch;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ UsuarioService - Error al verificar contraseña: {ex.Message}");
                return false;
            }
        }

        #endregion

        #region Métodos Principales CRUD

        public async Task<(List<Usuario> usuarios, int totalCount)> GetPaginatedAsync(
            int pageNumber,
            int pageSize,
            string searchTerm = "",
            bool sortAscending = true,
            string sortBy = "PrimerNombre",
            bool mostrarInactivos = false,
            int? rolId = null,
            int? generoId = null,
            int? estadoCivilId = null)
        {
            await _semaphore.WaitAsync();

            try
            {
                using var context = await _contextFactory.CreateDbContextAsync();

                // Query base con navegaciones
                IQueryable<Usuario> query = context.Usuarios
                    .Include(u => u.GeneroNavigation)
                    .Include(u => u.EstadoCivilNavigation)
                    .Include(u => u.RolNavigation);

                // Aplicar búsqueda
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    var searchLower = searchTerm.ToLower();
                    query = query.Where(u =>
                        (u.PrimerNombre != null && EF.Functions.Like(u.PrimerNombre.ToLower(), $"%{searchLower}%")) ||
                        (u.SegundoNombre != null && EF.Functions.Like(u.SegundoNombre.ToLower(), $"%{searchLower}%")) ||
                        (u.PrimerApellido != null && EF.Functions.Like(u.PrimerApellido.ToLower(), $"%{searchLower}%")) ||
                        (u.SegundoApellido != null && EF.Functions.Like(u.SegundoApellido.ToLower(), $"%{searchLower}%")) ||
                        (u.Correo != null && EF.Functions.Like(u.Correo.ToLower(), $"%{searchLower}%")) ||
                        (u.Dpi != null && EF.Functions.Like(u.Dpi, $"%{searchTerm}%")));
                }

                // Aplicar filtros adicionales
                if (rolId.HasValue)
                    query = query.Where(u => u.Rol == rolId.Value);

                if (generoId.HasValue)
                    query = query.Where(u => u.Genero == generoId.Value);

                if (estadoCivilId.HasValue)
                    query = query.Where(u => u.EstadoCivil == estadoCivilId.Value);

                // Aplicar ordenamiento
                query = sortBy.ToLower() switch
                {
                    "primernombre" => sortAscending ? query.OrderBy(u => u.PrimerNombre) : query.OrderByDescending(u => u.PrimerNombre),
                    "primerapellido" => sortAscending ? query.OrderBy(u => u.PrimerApellido) : query.OrderByDescending(u => u.PrimerApellido),
                    "correo" => sortAscending ? query.OrderBy(u => u.Correo) : query.OrderByDescending(u => u.Correo),
                    "fechanacimiento" => sortAscending ? query.OrderBy(u => u.FechaNacimiento) : query.OrderByDescending(u => u.FechaNacimiento),
                    "idusuario" => sortAscending ? query.OrderBy(u => u.IdUsuario) : query.OrderByDescending(u => u.IdUsuario),
                    _ => sortAscending ?
                        query.OrderBy(u => u.PrimerNombre).ThenBy(u => u.PrimerApellido) :
                        query.OrderByDescending(u => u.PrimerNombre).ThenByDescending(u => u.PrimerApellido)
                };

                // Obtener el total
                var totalCount = await query.AsNoTracking().CountAsync();

                // Obtener los datos paginados
                var usuarios = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .AsNoTracking()
                    .ToListAsync();

                Console.WriteLine($"GetPaginatedAsync - Página: {pageNumber}, Tamaño: {pageSize}");
                Console.WriteLine($"GetPaginatedAsync - Retornando {usuarios.Count} usuarios de {totalCount} total");

                return (usuarios, totalCount);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetPaginatedAsync: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return (new List<Usuario>(), 0);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> AddAsync(Usuario usuario)
        {
            await _semaphore.WaitAsync();

            try
            {
                if (usuario == null)
                {
                    Console.WriteLine("AddAsync - Usuario es null");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(usuario.PrimerNombre))
                {
                    Console.WriteLine("AddAsync - PrimerNombre es requerido");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(usuario.Correo))
                {
                    Console.WriteLine("AddAsync - Correo es requerido");
                    return false;
                }

                using var context = await _contextFactory.CreateDbContextAsync();

                // Verificar correo único
                var correoExists = await context.Usuarios.AsNoTracking().AnyAsync(u => u.Correo == usuario.Correo);
                if (correoExists)
                {
                    Console.WriteLine($"AddAsync - Correo ya existe: {usuario.Correo}");
                    return false;
                }

                // Verificar DPI único si se proporciona
                if (!string.IsNullOrEmpty(usuario.Dpi))
                {
                    var dpiExists = await context.Usuarios.AsNoTracking().AnyAsync(u => u.Dpi == usuario.Dpi);
                    if (dpiExists)
                    {
                        Console.WriteLine($"AddAsync - DPI ya existe: {usuario.Dpi}");
                        return false;
                    }
                }

                // 🔒 HASHEAR LA CONTRASEÑA ANTES DE GUARDAR
                if (!string.IsNullOrEmpty(usuario.Password))
                {
                    Console.WriteLine($"🔒 UsuarioService - Hasheando contraseña para nuevo usuario: {usuario.Correo}");
                    var originalPassword = usuario.Password;
                    usuario.Password = HashPassword(usuario.Password);

                    Console.WriteLine($"✅ UsuarioService - Contraseña hasheada correctamente");
                }
                else
                {
                    Console.WriteLine("⚠️ UsuarioService - No se proporcionó contraseña para el nuevo usuario");
                    return false;
                }

                context.Usuarios.Add(usuario);
                var result = await context.SaveChangesAsync();

                Console.WriteLine($"AddAsync - Usuario agregado: {result > 0}, ID: {usuario.IdUsuario}");

                // Limpiar cache después de agregar
                if (result > 0)
                {
                    ClearCache();
                }

                return result > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AddAsync: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return false;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> UpdateAsync(Usuario usuario)
        {
            await _semaphore.WaitAsync();

            try
            {
                if (usuario == null)
                {
                    Console.WriteLine("UpdateAsync - Usuario es null");
                    return false;
                }

                using var context = await _contextFactory.CreateDbContextAsync();

                // 🔥 CARGAR CON TRACKING (sin AsNoTracking)
                var existingUsuario = await context.Usuarios
                    .FirstOrDefaultAsync(u => u.IdUsuario == usuario.IdUsuario);

                if (existingUsuario == null)
                {
                    Console.WriteLine($"UpdateAsync - Usuario no encontrado: {usuario.IdUsuario}");
                    return false;
                }

                // Verificar correo único (excluyendo el usuario actual)
                if (!string.IsNullOrEmpty(usuario.Correo))
                {
                    var correoExists = await context.Usuarios
                        .AsNoTracking()
                        .AnyAsync(u => u.Correo == usuario.Correo && u.IdUsuario != usuario.IdUsuario);

                    if (correoExists)
                    {
                        Console.WriteLine($"UpdateAsync - Correo ya existe: {usuario.Correo}");
                        return false;
                    }
                }

                // Verificar DPI único (excluyendo el usuario actual)
                if (!string.IsNullOrEmpty(usuario.Dpi))
                {
                    var dpiExists = await context.Usuarios
                        .AsNoTracking()
                        .AnyAsync(u => u.Dpi == usuario.Dpi && u.IdUsuario != usuario.IdUsuario);

                    if (dpiExists)
                    {
                        Console.WriteLine($"UpdateAsync - DPI ya existe: {usuario.Dpi}");
                        return false;
                    }
                }

                // 🔄 ACTUALIZAR TODAS LAS PROPIEDADES MANUALMENTE
                existingUsuario.PrimerNombre = usuario.PrimerNombre;
                existingUsuario.SegundoNombre = usuario.SegundoNombre;
                existingUsuario.PrimerApellido = usuario.PrimerApellido;
                existingUsuario.SegundoApellido = usuario.SegundoApellido;
                existingUsuario.Correo = usuario.Correo;
                existingUsuario.Dpi = usuario.Dpi;
                existingUsuario.Nit = usuario.Nit;
                existingUsuario.Genero = usuario.Genero;
                existingUsuario.EstadoCivil = usuario.EstadoCivil;
                existingUsuario.FechaNacimiento = usuario.FechaNacimiento;
                existingUsuario.Rol = usuario.Rol;

                // 🔒 MANEJAR LA CONTRASEÑA
                if (!string.IsNullOrEmpty(usuario.Password))
                {
                    // Si se proporciona una nueva contraseña, hashearla
                    Console.WriteLine($"🔒 UsuarioService - Actualizando contraseña para usuario: {usuario.Correo}");
                    existingUsuario.Password = HashPassword(usuario.Password);
                    Console.WriteLine($"✅ UsuarioService - Nueva contraseña hasheada correctamente");
                }
                else
                {
                    // Si no se proporciona contraseña, mantener la existente (no hacer nada)
                    Console.WriteLine($"🔒 UsuarioService - Manteniendo contraseña existente para usuario: {usuario.Correo}");
                }

                // 💾 GUARDAR CAMBIOS (EF ya está rastreando existingUsuario)
                var result = await context.SaveChangesAsync();

                Console.WriteLine($"UpdateAsync - Usuario actualizado: {result > 0}, ID: {usuario.IdUsuario}");
                Console.WriteLine($"📝 Valores actualizados - Género: {existingUsuario.Genero}, Estado Civil: {existingUsuario.EstadoCivil}, Rol: {existingUsuario.Rol}");

                // Limpiar cache después de actualizar
                if (result > 0)
                {
                    ClearCache();
                }

                return result > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UpdateAsync: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return false;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> DeleteAsync(int idUsuario)
        {
            await _semaphore.WaitAsync();

            try
            {
                using var context = await _contextFactory.CreateDbContextAsync();

                var usuario = await context.Usuarios
                    .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

                if (usuario == null)
                {
                    Console.WriteLine($"DeleteAsync - Usuario no encontrado: {idUsuario}");
                    return false;
                }

                // Hard delete (si no existe campo Activo en el modelo)
                context.Usuarios.Remove(usuario);
                var result = await context.SaveChangesAsync();

                Console.WriteLine($"DeleteAsync - Usuario eliminado: {result > 0}, ID: {idUsuario}");

                // Limpiar cache después de eliminar
                if (result > 0)
                {
                    ClearCache();
                }

                return result > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in DeleteAsync: {ex.Message}");
                return false;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        #endregion

        #region Métodos de Consulta

        public async Task<List<Usuario>> GetAllAsync()
        {
            try
            {
                using var context = await _contextFactory.CreateDbContextAsync();

                var usuarios = await context.Usuarios
                    .Include(u => u.GeneroNavigation)
                    .Include(u => u.EstadoCivilNavigation)
                    .Include(u => u.RolNavigation)
                    .AsNoTracking()
                    .OrderBy(u => u.PrimerNombre)
                    .ThenBy(u => u.PrimerApellido)
                    .ToListAsync();

                Console.WriteLine($"GetAllAsync - Retornando {usuarios.Count} usuarios");
                return usuarios;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAllAsync: {ex.Message}");
                return new List<Usuario>();
            }
        }

        public async Task<Usuario?> GetByIdAsync(int idUsuario)
        {
            try
            {
                using var context = await _contextFactory.CreateDbContextAsync();

                var usuario = await context.Usuarios
                    .Include(u => u.GeneroNavigation)
                    .Include(u => u.EstadoCivilNavigation)
                    .Include(u => u.RolNavigation)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

                Console.WriteLine($"GetByIdAsync - Usuario encontrado: {usuario != null}, ID: {idUsuario}");
                return usuario;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetByIdAsync: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Usuario>> GetActiveAsync()
        {
            try
            {
                using var context = await _contextFactory.CreateDbContextAsync();

                var usuarios = await context.Usuarios
                    .Include(u => u.GeneroNavigation)
                    .Include(u => u.EstadoCivilNavigation)
                    .Include(u => u.RolNavigation)
                    .AsNoTracking()
                    .OrderBy(u => u.PrimerNombre)
                    .ThenBy(u => u.PrimerApellido)
                    .ToListAsync();

                Console.WriteLine($"GetActiveAsync - Retornando {usuarios.Count} usuarios");
                return usuarios;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetActiveAsync: {ex.Message}");
                return new List<Usuario>();
            }
        }

        public async Task<List<Usuario>> GetByRolAsync(int idRol)
        {
            try
            {
                using var context = await _contextFactory.CreateDbContextAsync();

                var usuarios = await context.Usuarios
                    .Where(u => u.Rol == idRol)
                    .Include(u => u.RolNavigation)
                    .Include(u => u.GeneroNavigation)
                    .Include(u => u.EstadoCivilNavigation)
                    .AsNoTracking()
                    .OrderBy(u => u.PrimerNombre)
                    .ThenBy(u => u.PrimerApellido)
                    .ToListAsync();

                Console.WriteLine($"GetByRolAsync - Retornando {usuarios.Count} usuarios con rol {idRol}");
                return usuarios;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetByRolAsync: {ex.Message}");
                return new List<Usuario>();
            }
        }

        public async Task<List<Usuario>> SearchAsync(string searchTerm)
        {
            try
            {
                if (string.IsNullOrEmpty(searchTerm))
                {
                    Console.WriteLine("SearchAsync - Término de búsqueda vacío, retornando todos los usuarios");
                    return await GetAllAsync();
                }

                using var context = await _contextFactory.CreateDbContextAsync();

                var searchLower = searchTerm.ToLower();
                var usuarios = await context.Usuarios
                    .Where(u =>
                        (u.PrimerNombre != null && EF.Functions.Like(u.PrimerNombre.ToLower(), $"%{searchLower}%")) ||
                        (u.SegundoNombre != null && EF.Functions.Like(u.SegundoNombre.ToLower(), $"%{searchLower}%")) ||
                        (u.PrimerApellido != null && EF.Functions.Like(u.PrimerApellido.ToLower(), $"%{searchLower}%")) ||
                        (u.SegundoApellido != null && EF.Functions.Like(u.SegundoApellido.ToLower(), $"%{searchLower}%")) ||
                        (u.Correo != null && EF.Functions.Like(u.Correo.ToLower(), $"%{searchLower}%")))
                    .Include(u => u.GeneroNavigation)
                    .Include(u => u.EstadoCivilNavigation)
                    .Include(u => u.RolNavigation)
                    .AsNoTracking()
                    .OrderBy(u => u.PrimerNombre)
                    .ThenBy(u => u.PrimerApellido)
                    .ToListAsync();

                Console.WriteLine($"SearchAsync - Encontrados {usuarios.Count} usuarios con término '{searchTerm}'");
                return usuarios;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in SearchAsync: {ex.Message}");
                return new List<Usuario>();
            }
        }

        #endregion

        #region Métodos de Validación

        public async Task<bool> ExistsByCorreoAsync(string correo)
        {
            try
            {
                if (string.IsNullOrEmpty(correo)) return false;

                using var context = await _contextFactory.CreateDbContextAsync();

                var exists = await context.Usuarios
                    .AsNoTracking()
                    .AnyAsync(u => u.Correo == correo);

                Console.WriteLine($"ExistsByCorreoAsync - Correo '{correo}' existe: {exists}");
                return exists;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ExistsByCorreoAsync: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> ExistsByDpiAsync(string dpi)
        {
            try
            {
                if (string.IsNullOrEmpty(dpi)) return false;

                using var context = await _contextFactory.CreateDbContextAsync();

                var exists = await context.Usuarios
                    .AsNoTracking()
                    .AnyAsync(u => u.Dpi == dpi);

                Console.WriteLine($"ExistsByDpiAsync - DPI '{dpi}' existe: {exists}");
                return exists;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ExistsByDpiAsync: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> ExistsByCorreoExcludingIdAsync(string correo, int excludeId)
        {
            try
            {
                if (string.IsNullOrEmpty(correo)) return false;

                using var context = await _contextFactory.CreateDbContextAsync();

                var exists = await context.Usuarios
                    .AsNoTracking()
                    .AnyAsync(u => u.Correo == correo && u.IdUsuario != excludeId);

                Console.WriteLine($"ExistsByCorreoExcludingIdAsync - Correo '{correo}' existe (excluyendo {excludeId}): {exists}");
                return exists;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ExistsByCorreoExcludingIdAsync: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> ExistsByDpiExcludingIdAsync(string dpi, int excludeId)
        {
            try
            {
                if (string.IsNullOrEmpty(dpi)) return false;

                using var context = await _contextFactory.CreateDbContextAsync();

                var exists = await context.Usuarios
                    .AsNoTracking()
                    .AnyAsync(u => u.Dpi == dpi && u.IdUsuario != excludeId);

                Console.WriteLine($"ExistsByDpiExcludingIdAsync - DPI '{dpi}' existe (excluyendo {excludeId}): {exists}");
                return exists;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ExistsByDpiExcludingIdAsync: {ex.Message}");
                return false;
            }
        }

        public async Task<Usuario?> GetByCorreoAsync(string correo)
        {
            try
            {
                if (string.IsNullOrEmpty(correo)) return null;

                using var context = await _contextFactory.CreateDbContextAsync();

                var usuario = await context.Usuarios
                    .Include(u => u.RolNavigation)
                    .Include(u => u.GeneroNavigation)
                    .Include(u => u.EstadoCivilNavigation)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Correo == correo);

                Console.WriteLine($"GetByCorreoAsync - Usuario encontrado por correo '{correo}': {usuario != null}");
                return usuario;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetByCorreoAsync: {ex.Message}");
                return null;
            }
        }

        #endregion

        #region Métodos de Seguridad

        public async Task<bool> ChangePasswordAsync(int idUsuario, string newPassword)
        {
            await _semaphore.WaitAsync();

            try
            {
                if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 6)
                {
                    Console.WriteLine("ChangePasswordAsync - Contraseña inválida");
                    return false;
                }

                using var context = await _contextFactory.CreateDbContextAsync();

                var usuario = await context.Usuarios
                    .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

                if (usuario == null)
                {
                    Console.WriteLine($"ChangePasswordAsync - Usuario no encontrado: {idUsuario}");
                    return false;
                }

                // 🔒 HASHEAR LA NUEVA CONTRASEÑA
                Console.WriteLine($"🔒 UsuarioService - Cambiando contraseña para usuario ID: {idUsuario}");
                usuario.Password = HashPassword(newPassword);

                var result = await context.SaveChangesAsync();
                Console.WriteLine($"✅ ChangePasswordAsync - Contraseña cambiada: {result > 0}, ID: {idUsuario}");
                return result > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ChangePasswordAsync: {ex.Message}");
                return false;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        #endregion

        #region Cache y Datos de Referencia

        private static List<Rol>? _rolesCache;
        private static List<Genero>? _generosCache;
        private static List<EstadoCivil>? _estadosCivilesCache;
        private static DateTime _lastCacheUpdate = DateTime.MinValue;
        private static readonly TimeSpan CacheExpiry = TimeSpan.FromMinutes(30);
        private static readonly SemaphoreSlim _cacheSemaphore = new(1, 1);

        public async Task<List<Rol>> GetRolesAsync()
        {
            await _cacheSemaphore.WaitAsync();

            try
            {
                if (_rolesCache != null && DateTime.Now - _lastCacheUpdate < CacheExpiry)
                {
                    Console.WriteLine("GetRolesAsync - Retornando roles desde cache");
                    return _rolesCache;
                }

                using var context = await _contextFactory.CreateDbContextAsync();

                _rolesCache = await context.Rols
                    .OrderBy(r => r.NombreRol)
                    .AsNoTracking()
                    .ToListAsync();

                _lastCacheUpdate = DateTime.Now;
                Console.WriteLine($"GetRolesAsync - Roles cargados desde BD: {_rolesCache.Count}");
                return _rolesCache;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetRolesAsync: {ex.Message}");
                return new List<Rol>();
            }
            finally
            {
                _cacheSemaphore.Release();
            }
        }

        public async Task<List<Genero>> GetGenerosAsync()
        {
            await _cacheSemaphore.WaitAsync();

            try
            {
                if (_generosCache != null && DateTime.Now - _lastCacheUpdate < CacheExpiry)
                {
                    Console.WriteLine("GetGenerosAsync - Retornando géneros desde cache");
                    return _generosCache;
                }

                using var context = await _contextFactory.CreateDbContextAsync();

                _generosCache = await context.Generos
                    .OrderBy(g => g.NombreGenero)
                    .AsNoTracking()
                    .ToListAsync();

                Console.WriteLine($"GetGenerosAsync - Géneros cargados desde BD: {_generosCache.Count}");
                return _generosCache;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetGenerosAsync: {ex.Message}");
                return new List<Genero>();
            }
            finally
            {
                _cacheSemaphore.Release();
            }
        }

        public async Task<List<EstadoCivil>> GetEstadosCivilesAsync()
        {
            await _cacheSemaphore.WaitAsync();

            try
            {
                if (_estadosCivilesCache != null && DateTime.Now - _lastCacheUpdate < CacheExpiry)
                {
                    Console.WriteLine("GetEstadosCivilesAsync - Retornando estados civiles desde cache");
                    return _estadosCivilesCache;
                }

                using var context = await _contextFactory.CreateDbContextAsync();

                _estadosCivilesCache = await context.EstadoCivils
                    .OrderBy(e => e.IdEstadoCivil)
                    .AsNoTracking()
                    .ToListAsync();

                Console.WriteLine($"GetEstadosCivilesAsync - Estados civiles cargados desde BD: {_estadosCivilesCache.Count}");
                return _estadosCivilesCache;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetEstadosCivilesAsync: {ex.Message}");
                return new List<EstadoCivil>();
            }
            finally
            {
                _cacheSemaphore.Release();
            }
        }

        public static void ClearCache()
        {
            _rolesCache = null;
            _generosCache = null;
            _estadosCivilesCache = null;
            _lastCacheUpdate = DateTime.MinValue;
            Console.WriteLine("SUsuarioServices - Cache limpiado");
        }

        #endregion

        #region Métodos de Utilidad y Estadísticas

        public async Task<int> GetTotalUsuariosAsync()
        {
            try
            {
                using var context = await _contextFactory.CreateDbContextAsync();

                var total = await context.Usuarios.AsNoTracking().CountAsync();
                Console.WriteLine($"GetTotalUsuariosAsync - Total usuarios: {total}");
                return total;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetTotalUsuariosAsync: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> GetTotalUsuariosActivosAsync()
        {
            try
            {
                using var context = await _contextFactory.CreateDbContextAsync();

                var total = await context.Usuarios.AsNoTracking().CountAsync();
                Console.WriteLine($"GetTotalUsuariosActivosAsync - Total usuarios: {total}");
                return total;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetTotalUsuariosActivosAsync: {ex.Message}");
                return 0;
            }
        }

        public async Task<Dictionary<string, int>> GetUsuariosPorRolAsync()
        {
            try
            {
                using var context = await _contextFactory.CreateDbContextAsync();

                var estadisticas = await context.Usuarios
                    .Include(u => u.RolNavigation)
                    .AsNoTracking()
                    .GroupBy(u => u.RolNavigation != null ? u.RolNavigation.NombreRol : "Sin Rol")
                    .Select(g => new { Rol = g.Key ?? "Sin Rol", Cantidad = g.Count() })
                    .ToDictionaryAsync(x => x.Rol, x => x.Cantidad);

                Console.WriteLine($"GetUsuariosPorRolAsync - Estadísticas por rol generadas: {estadisticas.Count} roles");
                return estadisticas;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetUsuariosPorRolAsync: {ex.Message}");
                return new Dictionary<string, int>();
            }
        }

        public async Task<List<Usuario>> GetUsuariosRecientesAsync(int cantidad = 10)
        {
            try
            {
                using var context = await _contextFactory.CreateDbContextAsync();

                var usuarios = await context.Usuarios
                    .Include(u => u.RolNavigation)
                    .Include(u => u.GeneroNavigation)
                    .Include(u => u.EstadoCivilNavigation)
                    .OrderByDescending(u => u.IdUsuario)
                    .Take(cantidad)
                    .AsNoTracking()
                    .ToListAsync();

                Console.WriteLine($"GetUsuariosRecientesAsync - Retornando {usuarios.Count} usuarios recientes");
                return usuarios;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetUsuariosRecientesAsync: {ex.Message}");
                return new List<Usuario>();
            }
        }

        #endregion

        #region IDisposable

        public void Dispose()
        {
            _semaphore?.Dispose();
        }

        #endregion
    }
}