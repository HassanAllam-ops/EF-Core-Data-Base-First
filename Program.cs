using EF_Core_Data_Base_First.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_Core_Data_Base_First
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Scaffold - DbContext
            //using NorthwindDbContext context = new NorthwindDbContext();
            //var products = context.Products.ToList();
            //foreach (var product in products)
            //{
            //    Console.WriteLine(product.ProductName);
            //}

            #region Note
            // Scaffold-DbContext -Connection "Server = HASSANALLAM\SQLEXPRESS;
            // Database = Northwind; Trusted_Connection = True; TrustServerCertificate = True"
            // -Provider "Microsoft.EntityFrameworkCore.SqlServer"
            // -Context "NorthwindDbContext" -ContextDir "Contexts" -OutputDir "Models"
            // -Tables Customers, Employee, Orders , Products , "Sales Totals by Amount"
            // -DataAnnotations
            #endregion
            #endregion

            #region EF Core Power Tools
            //using NorthwindDbContext context = new NorthwindDbContext();
            //var products = context.Products.ToList();
            //foreach (var product in products)
            //{
            //    Console.WriteLine(product.ProductName);
            //}
            #endregion

            #region Run SQL Row
            #region DQL [Select Statment]
            //using NorthwindDbContext context = new NorthwindDbContext();
            //var Result = context.Products.FromSqlRaw("SELECT * FROM Products Where CategoryId = 1");
            //int CatId = 1;
            ////Result = context.Products.FromSqlRaw("SELECT * FROM Products Where CategoryId = {0}", CatId);
            //Result = context.Products.FromSqlInterpolated($"SELECT * FROM Products Where CategoryId = {CatId}");
            //foreach (var product in Result)
            //{
            //    Console.WriteLine(product.ProductName);
            //} 
            #endregion

            #region DML [Update]
            //using NorthwindDbContext context = new NorthwindDbContext();
            //var Result = context.Database.ExecuteSqlRaw("UPDATE Products SET UnitPrice = UnitPrice + 1 WHERE CategoryId = 1");
            //Console.WriteLine(Result);

            //var Result = context.Database.ExecuteSqlInterpolated($"UPDATE Products SET UnitPrice = UnitPrice + 1 WHERE CategoryId = {1}");
            //Console.WriteLine(Result);
            #endregion
            #endregion


        }
    }
}
