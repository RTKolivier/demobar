using System;
using System.Collections.Generic;

namespace demobar.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public DateOnly? OrderDate { get; set; }

    public DateOnly? OrderDelivery { get; set; }

    public int? OrderPvz { get; set; }

    public int? OrderUser { get; set; }

    public int? OrderCode { get; set; }

    public int? OrderStatus { get; set; }

    public virtual Pvz? OrderPvzNavigation { get; set; }

    public virtual Status? OrderStatusNavigation { get; set; }

    public virtual User? OrderUserNavigation { get; set; }
}
