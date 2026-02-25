using System;

namespace Domain.Entities;

public class Products
{

    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
    public int Stock_Quantity { get; set; }
    public string Manufacturer { get; set; } = string.Empty;


}
