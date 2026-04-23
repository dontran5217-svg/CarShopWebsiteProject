using System;
using System.Collections.Generic;

namespace CarShopWebsiteProject.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Role { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? StreetAddress { get; set; }

    public string? City { get; set; }

    public string? ZipCode { get; set; }

    public decimal? HourlyWages { get; set; }

    public string? Position { get; set; }

    public DateOnly? HireDate { get; set; }

    public string? AssignedTasks { get; set; }

    public virtual ICollection<Repair> Repairs { get; set; } = new List<Repair>();

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
}
