using System;
using System.Collections.Generic;

namespace demobar.Models;

public partial class Tovar
{
    public string TovarArticul { get; set; } = null!;

    public int? TovarTovarname { get; set; }

    public int? TovarCost { get; set; }

    public int? TovarPostavshik { get; set; }

    public int? TovarProizvoditel { get; set; }

    public int? TovarCategory { get; set; }

    public int? TovarSale { get; set; }

    public int? TovarKolvo { get; set; }

    public string? TovarDesc { get; set; }

    public string? TovarFoto { get; set; }

    public virtual Category? TovarCategoryNavigation { get; set; }

    public virtual Postavshik? TovarPostavshikNavigation { get; set; }

    public virtual Proizvoditel? TovarProizvoditelNavigation { get; set; }

    public virtual Tovarname? TovarTovarnameNavigation { get; set; }
}
