using System;
using System.Collections.Generic;

namespace ProduccionBackDe0.Domain.Models;

public partial class OrdenesProduccion
{
    public int NroOrden { get; set; }

    public DateOnly Fecha { get; set; }

    public string Modelo { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public int Cantidad { get; set; }
    public ICollection<DetallesOrden> DetallesOrdens { get; set; } = new List<DetallesOrden>();
}
