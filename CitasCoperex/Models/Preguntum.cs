using System;
using System.Collections.Generic;

namespace CitasCoperex.Models;

public partial class Preguntum
{
    public int IdPregunta { get; set; }

    public int? IdEncuesta { get; set; }

    public int? IdTipoPregunta { get; set; }

    public string? TextoPregunta { get; set; }

    public bool? Activa { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public int? OrdenPregunta { get; set; }

    public bool? EsCondicional { get; set; }

    public int? PreguntaDestinoSalto { get; set; }

    public virtual Encuestum? IdEncuestaNavigation { get; set; }

    public virtual TipoPreguntum? IdTipoPreguntaNavigation { get; set; }

    public virtual ICollection<OpcionRespuestum> OpcionRespuesta { get; set; } = new List<OpcionRespuestum>();

    public virtual ICollection<OpcionRespuestaCondicion> OpcionRespuestaCondicions { get; set; } = new List<OpcionRespuestaCondicion>();

    public virtual ICollection<RespuestaDetalle> RespuestaDetalles { get; set; } = new List<RespuestaDetalle>();
}
