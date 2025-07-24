using System;
using System.Collections.Generic;

namespace DataModel.Dtos;
public class CustomerDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
    public virtual ICollection<CustomerOrderDto> CustomerOrders { get; set; } = new List<CustomerOrderDto>();
}
