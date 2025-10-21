using System;
using System.Collections.Generic;

namespace StoreFront2.Data.Entities;

public partial class Customer
{
    public int Id { get; set; }

    public string Firstname { get; set; } = null!;

    public string Lastname { get; set; } = null!;

    public DateTime Dateofbirth { get; set; }

    public string Email { get; set; } = null!;

    public string? Tin { get; set; }

    public string? Addressline1 { get; set; }

    public string? Addressline2 { get; set; }

    public string? Addressline3 { get; set; }

    public string? Country { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
