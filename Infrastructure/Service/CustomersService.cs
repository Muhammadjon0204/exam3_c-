using System;
using Domain.Entities;
using Infrastructure.Interface;
using Npgsql;

namespace Infrastructure.Service;

public class CustomersService : ICustomerService
{
    private const string connectionString = "Host = localhost ; Database = ecomerce ; Username = postgres ; Port = 5432 ; Password = mai2026";

    public List<Customers> GetCustomerBetweenDate(DateTime start_date, DateTime end_date)
    {
        List<Customers> customers = new List<Customers>();
        var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        string sql = @"select * from customers where registration_date>@start_date and registration_date<@end_date";
        var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("start_date", start_date);
        command.Parameters.AddWithValue("end_date", end_date);
        var reader = command.ExecuteReader();
        while (reader.Read())
        {
            customers.Add(
                new Customers
                {
                    Id = reader.GetInt32(0),
                    First_Name = reader.GetString(1),
                    Last_Name = reader.GetString(2),
                    Email = reader.GetString(3),
                    Phone = reader.GetString(4),
                    Address = reader.GetString(5),
                    Registration_Date = reader.GetDateTime(6)
                }
            );
        }
        return customers;
    }


    public Customers GetMostOrderedCustomer()
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();

        string sql = @"
            SELECT c.*, COUNT(o.id) as total_orders
            FROM customers c
            JOIN orders o ON c.id = o.customer_id
            GROUP BY c.id
            ORDER BY total_orders DESC
            LIMIT 1";

        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        return new Customers
        {
            Id = reader.GetInt32(0),
            First_Name = reader.GetString(1),
            Last_Name = reader.GetString(2),
            Email = reader.GetString(3),
            Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
            Address = reader.IsDBNull(5) ? null : reader.GetString(5),
            Registration_Date = reader.GetDateTime(6)
        };



    }
}
