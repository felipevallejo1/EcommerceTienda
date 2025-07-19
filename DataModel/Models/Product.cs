using System;
using System.Collections.Generic;

namespace DataModel.Models;
public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
    public string Category { get; set; } = null!;
    public decimal Price { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}
