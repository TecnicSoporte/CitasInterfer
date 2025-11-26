using System;
using System.Collections.Generic;

namespace CitasCoperex.Models;

public partial class Encuestum
{
    public int IdEncuesta { get; set; }

    public string? Titulo { get; set; }

    public string? Descripcion { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public bool? Activa { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public DateTime? FechaActualiacion { get; set; }

    public virtual ICollection<Preguntum> Pregunta { get; set; } = new List<Preguntum>();

    public virtual ICollection<RespuestaEncuestum> RespuestaEncuesta { get; set; } = new List<RespuestaEncuestum>();
}
