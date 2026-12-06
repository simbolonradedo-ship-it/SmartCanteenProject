
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using SmartCanteenProject.Models;
using System.Collections.Generic;

namespace SmartCanteenProject.Controllers
{
    public class MenuController : Controller
    {
        private readonly Database _database;

        public MenuController(Database database)
        {
            _database = database;
        }

        public IActionResult Index(string? category)
        {
            List<MenuItem> menus = new List<MenuItem>();

            using var connection = _database.GetConnection();
            connection.Open();

            string query = @"
                SELECT 
                    m.menu_id,
                    m.category_id,
                    m.menu_name,
                    m.price,
                    c.category_name
                FROM menuitems m
                INNER JOIN categories c
                ON m.category_id = c.category_id";

            if (!string.IsNullOrEmpty(category))
            {
                query += " WHERE c.category_name = @category";
            }

            query += " ORDER BY m.menu_name";

            using var command = new MySqlCommand(query, connection);

            if (!string.IsNullOrEmpty(category))
            {
                command.Parameters.AddWithValue("@category", category);
            }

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

            ViewBag.SelectedCategory = category;

            return View(menus);
        }
    }
}
