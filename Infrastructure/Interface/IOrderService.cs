using System;
using Domain.Entities;

namespace Infrastructure.Interface;

public interface IOrderService
{

List<Orders> GetOrdersMoreAvgPrice();
List<Orders> GetOrdersOfCustomer(int customerId);
List<Orders> GetOrdersWithNewStatus();
 List<CustomerOrderSummary> GetOrderCounts();

}
