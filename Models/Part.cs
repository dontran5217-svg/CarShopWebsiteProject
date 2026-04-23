using System;
using System.Collections.Generic;

namespace CarShopWebsiteProject.Models;

public partial class Part
{
    public int PartId { get; set; }

    public string? PartName { get; set; }

    public int? Quantity { get; set; }

    public decimal? Price { get; set; }

    public string? Supplier { get; set; }
}
