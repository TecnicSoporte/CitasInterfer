using System;
using System.Collections.Generic;

namespace CitasCoperex.Models;

public partial class RespuestaEncuestum
{
    public int IdRespuestaEncuesta { get; set; }

    public int? IdEncuesta { get; set; }

    public int? IdTipoDocuementoIdentificacion { get; set; }

    public string? NumeroIdentificacion { get; set; }

    public int? EdadActual { get; set; }

    public int? IdGenero { get; set; }

    public int? IdNacionalidad { get; set; }

    public int? IdDepartamento { get; set; }

    public int? IdMunicipio { get; set; }

    public DateTime? FechaRealizacion { get; set; }

    public virtual Departamento? IdDepartamentoNavigation { get; set; }

    public virtual Encuestum? IdEncuestaNavigation { get; set; }

    public virtual Genero? IdGeneroNavigation { get; set; }

    public virtual Municipio? IdMunicipioNavigation { get; set; }

    public virtual Nacionalidad? IdNacionalidadNavigation { get; set; }

    public virtual TipoIdentificacion? IdTipoDocuementoIdentificacionNavigation { get; set; }

    public virtual ICollection<RespuestaDetalle> RespuestaDetalles { get; set; } = new List<RespuestaDetalle>();
}
