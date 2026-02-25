
using Domain.Entities;
using Infrastructure.Service;

CustomerOrderService cservice = new CustomerOrderService();
CustomersService customers = new CustomersService();
OrderService orders = new OrderService();
ProductService products = new ProductService();
ProductStatisticService productStatistic = new ProductStatisticService();

var customersorders1 = new List<OrderService>();
