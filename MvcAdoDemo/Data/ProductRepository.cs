using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using MvcAdoDemo.Models;

namespace MvcAdoDemo.Data
{
    public class ProductRepository : IProductRepository
    {
        private readonly string _conn;

        public ProductRepository(IConfiguration config)
        {
            _conn = config.GetConnectionString("DefaultConnection");
        }

        public List<Product> GetAll()
        {
            var list = new List<Product>();
            using (var conn = new SqlConnection(_conn))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, Name, Description, Price, Quantity FROM Products ORDER BY Id";
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Product
                        {
                            Id = r.GetInt32(0),
                            Name = r.GetString(1),
                            Description =  r.GetString(2),
                            Price = r.GetDecimal(3),
                            Quantity = r.GetInt32(4)
                        });
                    }
                }
            }
            return list;
        }

        public Product GetById(int id)
        {
            Product product = null;
            using (var conn = new SqlConnection(_conn))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, Name, Description, Price, Quantity FROM Products WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        product = new Product
                        {
                            Id = r.GetInt32(0),
                            Name = r.GetString(1),
                            Description = r.GetString(2),
                            Price = r.GetDecimal(3),
                            Quantity = r.GetInt32(4)
                        };
                    }
                }
            }
            return product;
        }

        public int Create(Product product)
        {
            using (var conn = new SqlConnection(_conn))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO Products (Name, Description, Price, Quantity)
                    VALUES (@name, @desc, @price, @qty);
                    SELECT SCOPE_IDENTITY();";
                cmd.Parameters.AddWithValue("@name", product.Name ?? string.Empty);
                cmd.Parameters.AddWithValue("@desc", (object)product.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@price", product.Price);
                cmd.Parameters.AddWithValue("@qty", product.Quantity);

                conn.Open();
                var idObj = cmd.ExecuteScalar();
                if (idObj == null || idObj == DBNull.Value) return 0;
                return Convert.ToInt32((decimal)idObj);
            }
        }

        public bool Update(Product product)
        {
            using (var conn = new SqlConnection(_conn))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    UPDATE Products
                    SET Name = @name, Description = @desc, Price = @price, Quantity = @qty
                    WHERE Id = @id";
                cmd.Parameters.AddWithValue("@name", product.Name ?? string.Empty);
                cmd.Parameters.AddWithValue("@desc", (object)product.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@price", product.Price);
                cmd.Parameters.AddWithValue("@qty", product.Quantity);
                cmd.Parameters.AddWithValue("@id", product.Id);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (var conn = new SqlConnection(_conn))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Products WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
