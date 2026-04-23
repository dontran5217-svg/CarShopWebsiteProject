using System;
using System.Collections.Generic;

namespace CarShopWebsiteProject.Models;

public partial class Service
{
    public int ServiceId { get; set; }

    public string? ServiceName { get; set; }

    public string? Description { get; set; }

    public decimal? LaborCost { get; set; }

    public DateTime? ScheduledDate { get; set; }

    public int? TechnicianId { get; set; }

    public virtual ICollection<Repair> Repairs { get; set; } = new List<Repair>();

    public virtual Employee? Technician { get; set; }
}
