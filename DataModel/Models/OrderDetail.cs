using System;
using System.Collections.Generic;

namespace DataModel.Models;
public class OrderDetail
{
    public int Id { get; set; }

    public int CustomerOrderId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public virtual CustomerOrder CustomerOrder { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}