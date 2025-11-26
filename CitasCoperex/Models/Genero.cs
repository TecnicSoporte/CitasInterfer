using System;
using System.Collections.Generic;

namespace CitasCoperex.Models;

public partial class Genero
{
    public int IdGenero { get; set; }

    public string? NombreGenero { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<RespuestaEncuestum> RespuestaEncuesta { get; set; } = new List<RespuestaEncuestum>();

    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
