
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using SmartCanteenProject.Models;

namespace SmartCanteenProject.Controllers
{
    public class MyOrdersController : Controller
    {
        private readonly Database _database;

        public MyOrdersController(Database database)
        {
            _database = database;
        }

        public IActionResult Index()
        {
            List<Order> orders = new List<Order>();

            using var connection = _database.GetConnection();
            connection.Open();

            string query = @"
                SELECT order_id, order_date, total_amount, status
                FROM orders
                ORDER BY order_id DESC";

            using var command = new MySqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                orders.Add(new Order
                {
                    OrderId = reader.GetInt32("order_id"),
                    OrderDate = reader.GetDateTime("order_date"),
                    TotalAmount = reader.GetDecimal("total_amount"),
                    Status = reader.GetString("status")
                });
            }

            return View(orders);
        }
    }
}
