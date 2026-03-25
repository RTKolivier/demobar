using System;
using System.Collections.Generic;

namespace demobar.Models;

public partial class Postavshik
{
    public int PostavshikId { get; set; }

    public string? PostavshikName { get; set; }

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}
