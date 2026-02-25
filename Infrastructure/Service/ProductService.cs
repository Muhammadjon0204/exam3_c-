using System;
using System.Data;
using System.Data.Common;
using Domain.Entities;
using Infrastructure.Interface;
using Npgsql;

namespace Infrastructure.Service;

public class ProductService : IProductService
{
    private const string connectionString = "Host = localhost ; Database = ecomerce ; Username = postgres ; Port = 5432 ; Password = mai2026";
    public List<Products> GetProductsByCategory(string category)
    {

        List<Products> products= new List<Products>(); 
        var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        string sql = "SELECT * from products where category = @category";
        var command = new NpgsqlCommand(sql,connection);
        command.Parameters.AddWithValue("category",category);
        var reader = command.ExecuteReader();
        while (reader.Read())
        {
            products.Add(new Products{
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.GetString(2),
                Price = reader.GetDecimal(3),
                Category = reader.GetString(4),
                Stock_Quantity = reader.GetInt32(5),
                Manufacturer = reader.GetString(6)
            }
            );
        }
        return products ;
    }

    public List<Products> GetProductsOrdersStatistic()
    {
         List<Products> products= new List<Products>(); 
        var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        string sql = @"SELECT p.id, p.name , SUM(p.price)
                      from products p 
                      join orders o ON o.product_id=p.id 
                      group by p.id order by sum(p.price) desc";
        var command = new NpgsqlCommand(sql,connection);
        var reader = command.ExecuteReader();

           while (reader.Read())
        {
            products.Add(new Products{
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                   
            }
            );
        }
        return products ;
    }

    public List<string> GetUniqueMonufacturer()
    {
       var manufacturers = new List<string>();
        
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        
        string sql = "SELECT DISTINCT manufacturer FROM products WHERE manufacturer IS NOT NULL";
        using var cmd = new NpgsqlCommand(sql, conn);
        
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            manufacturers.Add(reader.GetString(0));
        }
        
        return manufacturers;
    }

}
