using System;
using System.Collections.Generic;

namespace CitasCoperex.Models;

public partial class Cita
{
    public int Id { get; set; }

    public int IdCliente { get; set; }

    public int IdHorarioVentanilla { get; set; }

    public DateTime FechaCreacion { get; set; }

    public bool Estado { get; set; }

    public string? Observaciones { get; set; }

    public virtual ICollection<FormulariosGenerado> FormulariosGenerados { get; set; } = new List<FormulariosGenerado>();

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual HorarioVentanilla IdHorarioVentanillaNavigation { get; set; } = null!;
}
