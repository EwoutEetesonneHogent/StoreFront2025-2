using System;
using System.Collections.Generic;

namespace StoreFront2.Data.Entities;

public partial class Orderproduct
{
    public int Id { get; set; }

    public int Orderid { get; set; }

    public int Productid { get; set; }

    public int Quantity { get; set; }

    public decimal Price { get; set; }

    public string Name { get; set; } = null!;

    public virtual Order Order { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
