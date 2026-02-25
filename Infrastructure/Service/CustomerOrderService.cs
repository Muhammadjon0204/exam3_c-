using System;
using Domain.Entities;
using Npgsql;

namespace Infrastructure.Service;

public class CustomerOrderService
{
    private const string connectionString = "Host = localhost ; Database = ecomerce ; Username = postgres ; Port = 5432 ; Password = mai2026";

    public List<CustomerOrderSummary> GetCustomerTotals()
    {
        var summaries = new List<CustomerOrderSummary>();

        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();

        string sql = @"
            SELECT 
                c.first_name,
                c.last_name,
                c.email,
                COUNT(o.id) as orders_count,
                COALESCE(SUM(o.total_price), 0) as total_spent
            FROM customers c
            LEFT JOIN orders o ON c.id = o.customer_id
            GROUP BY c.id, c.first_name, c.last_name, c.email
            ORDER BY total_spent DESC";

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

}
