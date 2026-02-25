using System;

namespace Domain.Entities;

public class CustomerOrderSummary
{

    public string FirstName {get; set;} = string.Empty;
    public string LastName {get; set;} = string.Empty;
    public string Email {get; set;} = string.Empty;
    public int OrdersCount {get; set;} 
    public decimal TotalSpent {get; set;} 
}
