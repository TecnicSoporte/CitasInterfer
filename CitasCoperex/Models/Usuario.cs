using System;
using System.Collections.Generic;

namespace CitasCoperex.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string PrimerNombre { get; set; } = null!;

    public string? SegundoNombre { get; set; }

    public string PrimerApellido { get; set; } = null!;

    public string? SegundoApellido { get; set; }

    public string Correo { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? Dpi { get; set; }

    public string? Nit { get; set; }

    public int? Genero { get; set; }

    public int? EstadoCivil { get; set; }

    public DateTime? FechaNacimiento { get; set; }

    public int? Rol { get; set; }

    public virtual EstadoCivil? EstadoCivilNavigation { get; set; }

    public virtual Genero? GeneroNavigation { get; set; }

    public virtual Rol? RolNavigation { get; set; }
}
