using System;
using System.Collections.Generic;

namespace CitasCoperex.Models;

public partial class OpcionRespuestum
{
    public int IdOpcionRespuesta { get; set; }

    public int? IdPregunta { get; set; }

    public string? TextoOpcion { get; set; }

    public int? ValorNumerico { get; set; }

    public bool? Activa { get; set; }

    public virtual Preguntum? IdPreguntaNavigation { get; set; }

    public virtual ICollection<OpcionRespuestaCondicion> OpcionRespuestaCondicions { get; set; } = new List<OpcionRespuestaCondicion>();

    public virtual ICollection<RespuestaDetalle> RespuestaDetalles { get; set; } = new List<RespuestaDetalle>();

    public virtual ICollection<RespuestaMultiple> RespuestaMultiples { get; set; } = new List<RespuestaMultiple>();
}
