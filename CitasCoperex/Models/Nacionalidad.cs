using System;
using System.Collections.Generic;

namespace CitasCoperex.Models;

public partial class Nacionalidad
{
    public int IdNacionalidad { get; set; }

    public string? NombrePais { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Departamento> Departamentos { get; set; } = new List<Departamento>();

    public virtual ICollection<RespuestaEncuestum> RespuestaEncuesta { get; set; } = new List<RespuestaEncuestum>();
}
