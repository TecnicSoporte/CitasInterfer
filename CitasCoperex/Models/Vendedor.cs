using System;
using System.Collections.Generic;

namespace CitasCoperex.Models;

public partial class Vendedor
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Telefono { get; set; }

    public virtual ICollection<Ventanilla> Ventanillas { get; set; } = new List<Ventanilla>();
}
