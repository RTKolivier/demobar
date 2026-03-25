using System;
using System.Collections.Generic;

namespace demobar.Models;

public partial class Tovarname
{
    public int TovarnameId { get; set; }

    public string? TovarnameName { get; set; }

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}
