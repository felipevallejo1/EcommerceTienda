using System;
using System.Collections.Generic;

namespace DataModel.Dtos;
public partial class ProductDto
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
    public string Category { get; set; } = null!;
    public decimal Price { get; set; }

    public virtual ICollection<OrderDetailDto> OrderDetails { get; set; } = new List<OrderDetailDto>();
}
