using System;

namespace Domain.Entities;

public class ProductStatistic
{

    public string ProductName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int OrdersCount { get; set; }
    public int TotalSold { get; set; }
    public decimal Revenue { get; set; }

}
