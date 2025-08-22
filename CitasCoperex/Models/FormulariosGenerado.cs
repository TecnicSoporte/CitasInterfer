using System;
using System.Collections.Generic;

namespace CitasCoperex.Models;

public partial class FormulariosGenerado
{
    public int Id { get; set; }

    public int IdCita { get; set; }

    public Guid Token { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaExpiracion { get; set; }

    public virtual Cita IdCitaNavigation { get; set; } = null!;
}
