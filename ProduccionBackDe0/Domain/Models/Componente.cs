using System;
using System.Collections.Generic;

namespace ProduccionBackDe0.Domain.Models;

public partial class Componente
{
    public int Codigo { get; set; }

    public string Nombre { get; set; } = null!;

    public DateOnly? FechaBaja { get; set; }

    public string? MotivoBaja { get; set; }
}
