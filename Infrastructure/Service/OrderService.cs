using System;
using Domain.Entities;
using Infrastructure.Interface;
using Npgsql;

namespace Infrastructure.Service;

public class OrderService : IOrderService
{
    private const string connectionString = "Host = localhost ; Database = ecomerce ; Username = postgres ; Port = 5432 ; Password = mai2026";

    public List<CustomerOrderSummary> GetOrderCounts()
    {
        var summaries = new List<CustomerOrderSummary>();

        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();

        string sql = @"
            SELECT c.first_name, c.last_name, c.email, COUNT(o.id) as order_count, COALESCE(SUM(o.total_price), 0) as total
            FROM customers c
            LEFT JOIN orders o ON c.id = o.customer_id
            GROUP BY c.id, c.first_name, c.last_name, c.email";

        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            summaries.Add(new CustomerOrderSummary
            {
                FirstName = reader.GetString(0),
                LastName = reader.GetString(1),
                Email = reader.GetString(2),
                OrdersCount = reader.GetInt32(3),
                TotalSpent = reader.GetDecimal(4)
            });
        }

        return summaries;
    }

    public List<Orders> GetOrdersMoreAvgPrice()
    {
        var orders = new List<Orders>();
        
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        
        string sql = @"
            SELECT o.*, c.first_name  ' '  c.last_name as customer_name, p.name as product_name
            FROM orders o
            JOIN customers c ON o.customer_id = c.id
            JOIN products p ON o.product_id = p.id
            WHERE o.total_price > (SELECT AVG(total_price) FROM orders)";
        
        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        
        while (reader.Read())
        {
            orders.Add(new Orders
            {
                Id = reader.GetInt32(0),
                Customer_id = reader.GetInt32(1),
                Product_id = reader.GetInt32(2),
                Order_date = reader.GetDateTime(3),
                Quantity = reader.GetInt32(4),
                Total_Ptice = reader.GetDecimal(5),
                Status = reader.GetString(6),
            });
        }
        
        return orders;
    }

    public List<Orders> GetOrdersOfCustomer(int customerId)
    {
         var orders = new List<Orders>();
        
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        
        string sql = @"
            SELECT o.*, p.name as product_name
            FROM orders o
            JOIN products p ON o.product_id = p.id
            WHERE o.customer_id = @id
            ORDER BY o.order_date DESC";
        
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", customerId);
        
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            orders.Add(new Orders
            {
                Id = reader.GetInt32(0),
                Customer_id = reader.GetInt32(1),
                Product_id = reader.GetInt32(2),
                Order_date = reader.GetDateTime(3),
                Quantity = reader.GetInt32(4),
                Total_Ptice = reader.GetDecimal(5),
                Status = reader.GetString(6),
            });
        }
        
        return orders;
    }

    public List<Orders> GetOrdersWithNewStatus()
    {
         var orders = new List<Orders>();
        
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        
        string sql = @"
            SELECT o.*, c.first_name  ' '  c.last_name as customer_name

Muhammadjon Qosimov, [2/25/2026 4:32 PM]
FROM orders o
            JOIN customers c ON o.customer_id = c.id
            WHERE o.status = 'новый'
            ORDER BY o.order_date";
        
        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        
        while (reader.Read())
        {
            orders.Add(new Orders
            {
                Id = reader.GetInt32(0),
                Customer_id = reader.GetInt32(1),
                Product_id = reader.GetInt32(2),
                Order_date = reader.GetDateTime(3),
                Quantity = reader.GetInt32(4),
                Total_Ptice = reader.GetDecimal(5),
                Status = reader.GetString(6),
            });
        }
        
        return orders;
    }

}
