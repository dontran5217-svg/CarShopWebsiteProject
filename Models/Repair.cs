using System;
using System.Collections.Generic;

namespace CarShopWebsiteProject.Models;

public partial class Repair
{
    public int RepairId { get; set; }

    public int? VehicleId { get; set; }

    public int? EmployeeId { get; set; }

    public int? ServiceId { get; set; }

    public string? Status { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? CompletionDate { get; set; }

    public virtual Employee? Employee { get; set; }

    public virtual Service? Service { get; set; }

    public virtual Transaction? Transaction { get; set; }

    public virtual Vehicle? Vehicle { get; set; }
}
