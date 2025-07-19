using System;
using System.Collections.Generic;

namespace DataModel.Dtos;
public class OrderDetailDto
{
    public int Id { get; set; }

    public int CustomerOrderId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public virtual CustomerOrderDto CustomerOrder { get; set; } = null!;

    public virtual ProductDto Product { get; set; } = null!;
}
