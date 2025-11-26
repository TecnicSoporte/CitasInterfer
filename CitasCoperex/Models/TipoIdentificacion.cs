using System;
using System.Collections.Generic;

namespace CitasCoperex.Models;

public partial class TipoIdentificacion
{
    public int IdTipoIdentificacion { get; set; }

    public string? NombreIdentificacion { get; set; }

    public string? DescripcionIdentificacion { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<RespuestaEncuestum> RespuestaEncuesta { get; set; } = new List<RespuestaEncuestum>();
}
