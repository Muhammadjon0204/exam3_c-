using System;

namespace Domain.Entities;

public class Orders
{

    public int Id { get; set; }
    public int Customer_id { get; set; }
    public int Product_id { get; set; }
    public DateTime Order_date { get; set; }
    public int Quantity { get; set; }
    public decimal Total_Ptice { get; set; }
    public string Status { get; set; } = string.Empty;

}
