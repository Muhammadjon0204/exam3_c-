using System;
using Domain.Entities;
using Npgsql;

namespace Infrastructure.Service;

public class ProductStatisticService
{
    private const string connectionString = "Host = localhost ; Database = ecomerce ; Username = postgres ; Port = 5432 ; Password = mai2026";

    public List<ProductStatistic> GetProductStats()
    {
        var stats = new List<ProductStatistic>();

        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();

        string sql = @"
            SELECT 
                p.name,
                p.category,
                COUNT(o.id) as orders_count,
                COALESCE(SUM(o.quantity), 0) as total_sold,
                COALESCE(SUM(o.total_price), 0) as revenue
            FROM products p
            LEFT JOIN orders o ON p.id = o.product_id
            GROUP BY p.id, p.name, p.category
            ORDER BY revenue DESC";

        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            stats.Add(new ProductStatistic
            {
                ProductName = reader.GetString(0),
                Category = reader.IsDBNull(1) ? null : reader.GetString(1),
                OrdersCount = reader.GetInt32(2),
                TotalSold = reader.GetInt32(3),
                Revenue = reader.GetDecimal(4)
            });
        }

        return stats;
    }

}
