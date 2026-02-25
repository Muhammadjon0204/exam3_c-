using System;

namespace Domain.Entities;

public class Customers
{

    public int Id { get; set; }
    public string First_Name { get; set; } = string.Empty;
    public string Last_Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime Registration_Date { get; set; }
}
