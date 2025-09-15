using System;
using System.Collections.Generic;

namespace ProduccionBackDe0.Domain.Models;

public partial class DetallesOrden
{
    public int Id { get; set; }

    public int NroOrden { get; set; }

    public int Componente { get; set; }

    public int Cantidad { get; set; }
}
