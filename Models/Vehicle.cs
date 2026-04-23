using System;
using System.Collections.Generic;

namespace CarShopWebsiteProject.Models;

public partial class Vehicle
{
    public int VehicleId { get; set; }

    public int? CustomerId { get; set; }

    public string? Make { get; set; }

    public string? Model { get; set; }

    public int? Year { get; set; }

    public string? Vin { get; set; }

    public string? Color { get; set; }

    public string? LicensePlate { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual Customer? Customer { get; set; }

    public virtual ICollection<Repair> Repairs { get; set; } = new List<Repair>();
}
