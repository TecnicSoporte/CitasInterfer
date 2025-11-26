using System;
using System.Collections.Generic;

namespace CitasCoperex.Models;

public partial class RespuestaMultiple
{
    public int IdRespuestaMultiple { get; set; }

    public int IdRespuestaDetalle { get; set; }

    public int IdOpcion { get; set; }

    public virtual OpcionRespuestum IdOpcionNavigation { get; set; } = null!;

    public virtual RespuestaDetalle IdRespuestaDetalleNavigation { get; set; } = null!;
}
