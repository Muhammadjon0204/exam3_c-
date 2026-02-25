using System;
using Domain.Entities;

namespace Infrastructure.Interface;

public interface ICustomerService
{
List<Customers> GetCustomerBetweenDate(DateTime start_date,DateTime end_date);
Customers GetMostOrderedCustomer();


}
