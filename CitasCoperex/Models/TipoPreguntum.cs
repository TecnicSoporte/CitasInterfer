using System;
using System.Collections.Generic;

namespace CitasCoperex.Models;

public partial class TipoPreguntum
{
    public int IdTipoPregunta { get; set; }

    public string? NombreTipoPregunta { get; set; }

    public string? Descripcion { get; set; }

    public bool? RequiereOpciones { get; set; }

    public bool? PermiteMultiple { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Preguntum> Pregunta { get; set; } = new List<Preguntum>();
}
