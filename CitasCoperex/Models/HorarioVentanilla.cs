using System;
using System.Collections.Generic;

namespace CitasCoperex.Models;

public partial class HorarioVentanilla
{
    public int Id { get; set; }

    public int IdHorario { get; set; }

    public int IdVentanilla { get; set; }

    public bool Estado { get; set; }

    public DateTime FechaAsignacion { get; set; }

    public virtual ICollection<Cita> Cita { get; set; } = new List<Cita>();

    public virtual Horario IdHorarioNavigation { get; set; } = null!;

    public virtual Ventanilla IdVentanillaNavigation { get; set; } = null!;
}
