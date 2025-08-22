using System;
using System.Collections.Generic;

namespace CitasCoperex.Models;

public partial class Horario
{
    public int Id { get; set; }

    public DateOnly Fecha { get; set; }

    public TimeOnly HoraInicio { get; set; }

    public TimeOnly HoraFin { get; set; }

    public virtual ICollection<HorarioVentanilla> HorarioVentanillas { get; set; } = new List<HorarioVentanilla>();
}
