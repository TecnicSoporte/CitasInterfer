using System;
using System.Collections.Generic;

namespace CitasCoperex.Models;

public partial class Ventanilla
{
    public int Id { get; set; }

    public int Numero { get; set; }

    public int? IdVendedor { get; set; }

    public bool Estado { get; set; }

    public virtual ICollection<HorarioVentanilla> HorarioVentanillas { get; set; } = new List<HorarioVentanilla>();

    public virtual Vendedor? IdVendedorNavigation { get; set; }
}
