using System;
using System.Collections.Generic;

namespace DataModel.Models;
public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Dni { get; set; }
    public string Username { get; set; } = null!;
    public string? Cuit { get; set; }

    public virtual ICollection<CustomerOrder> CustomerOrders { get; set; } = new List<CustomerOrder>();
}
