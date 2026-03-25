using System;
using System.Collections.Generic;

namespace demobar.Models;

public partial class Orderinfo
{
    public int? OrderinfoOrder { get; set; }

    public string? OrderinfoArticul { get; set; }

    public int? OrderinfoEd { get; set; }

    public virtual Tovar? OrderinfoArticulNavigation { get; set; }

    public virtual Order? OrderinfoOrderNavigation { get; set; }
}
