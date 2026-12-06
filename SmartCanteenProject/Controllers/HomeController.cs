
using Microsoft.AspNetCore.Mvc;
using SmartCanteenProject.Models;
using MySql.Data.MySqlClient;

namespace SmartCanteenProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly Database _database;

        public HomeController(Database database)
        {
            _database = database;
        }

        public IActionResult Index()
        {
            List<MenuItem> menus = new List<MenuItem>();

            using var connection = _database.GetConnection();
            connection.Open();

            string query = @"
                SELECT 
                    mi.menu_id,
                    mi.category_id,
                    mi.menu_name,
                    mi.price,
                    c.category_name
                FROM menuitems mi
                INNER JOIN categories c
                    ON mi.category_id = c.category_id
                ORDER BY mi.menu_id DESC";

            using var command = new MySqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                menus.Add(new MenuItem
                {
                    MenuId = reader.GetInt32("menu_id"),
                    CategoryId = reader.GetInt32("category_id"),
                    MenuName = reader.GetString("menu_name"),
                    Price = reader.GetDecimal("price"),
                    CategoryName = reader.GetString("category_name")
                });
            }

            return View(menus);
        }
    }
}
