using System;
using System.Collections.Generic;

namespace CarShopWebsiteProject.Models;

public partial class Transaction
{
    public int TransactionId { get; set; }

    public int? RepairId { get; set; }

    public string? PaymentMethod { get; set; }

    public decimal? TotalAmount { get; set; }

    public DateOnly? PaymentDate { get; set; }

    public string? ServiceNumber { get; set; }

    public string? RoutingNumber { get; set; }

    public string? CustomerName { get; set; }

    public virtual Repair? Repair { get; set; }
}
