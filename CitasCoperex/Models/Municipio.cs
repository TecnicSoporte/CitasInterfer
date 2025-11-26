using System;
using System.Collections.Generic;

namespace CitasCoperex.Models;

public partial class Municipio
{
    public int IdMunicipio { get; set; }

    public string? NombreMunicipio { get; set; }

    public bool? Activo { get; set; }

    public int? IdDepartamento { get; set; }

    public virtual Departamento? IdDepartamentoNavigation { get; set; }

    public virtual ICollection<RespuestaEncuestum> RespuestaEncuesta { get; set; } = new List<RespuestaEncuestum>();
}
