using System;
using System.Collections.Generic;

namespace StoreFront2.Data.Entities;

public partial class Order
{
    public int Id { get; set; }

    public int Customerid { get; set; }

    public DateTime Createdonutc { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<Orderproduct> Orderproducts { get; set; } = new List<Orderproduct>();
}
