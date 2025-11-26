using System;
using System.Collections.Generic;

namespace CitasCoperex.Models;

public partial class ControlCitasVendedore
{
    public int NumeroCita { get; set; }

    public DateOnly FechaCita { get; set; }

    public TimeOnly HoraInicio { get; set; }

    public TimeOnly HoraFin { get; set; }

    public string NombreCliente { get; set; } = null!;

    public string? TelefonoCliente { get; set; }

    public string? EmailCliente { get; set; }

    public string? Cui { get; set; }

    public string NombreVendedor { get; set; } = null!;

    public string? ImprimirFormulario { get; set; }
}
