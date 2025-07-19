using System;
using System.Collections.Generic;
using DataModel.Dtos;

namespace DataModel.Dtos;
public partial class CustomerOrderDto
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public DateTime OrderDate { get; set; }

    public virtual CustomerDto Customer { get; set; } = null!;

    public virtual ICollection<OrderDetailDto> OrderDetails { get; set; } = new List<OrderDetailDto>();
}
