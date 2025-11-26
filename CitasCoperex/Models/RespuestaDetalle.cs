using System;
using System.Collections.Generic;

namespace CitasCoperex.Models;

public partial class RespuestaDetalle
{
    public int IdRespuestaDetalle { get; set; }

    public int IdRespuestaEncuesta { get; set; }

    public int IdPregunta { get; set; }

    public int? ValorNumerico { get; set; }

    public string? ValorTexto { get; set; }

    public int? IdOpcion { get; set; }

    public DateTime? FechaRespuesta { get; set; }

    public virtual OpcionRespuestum? IdOpcionNavigation { get; set; }

    public virtual Preguntum IdPreguntaNavigation { get; set; } = null!;

    public virtual RespuestaEncuestum IdRespuestaEncuestaNavigation { get; set; } = null!;

    public virtual ICollection<RespuestaMultiple> RespuestaMultiples { get; set; } = new List<RespuestaMultiple>();
}
