using System;
using System.Collections.Generic;

namespace CitasCoperex.Models;

public partial class EstadoCivil
{
    public int IdEstadoCivil { get; set; }

    public string NombreEstadoCivil { get; set; } = null!;

    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
