using System;
using System.Collections.Generic;

namespace demobar.Models;

public partial class Proizvoditel
{
    public int ProizvoditelId { get; set; }

    public string? ProizvoditelName { get; set; }

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}
