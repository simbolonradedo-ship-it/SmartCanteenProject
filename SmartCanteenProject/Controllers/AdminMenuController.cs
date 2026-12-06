
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using SmartCanteenProject.Models;

namespace SmartCanteenProject.Controllers
{
    public class AdminMenuController : Controller
    {
        private readonly Database _database;

        public AdminMenuController(Database database)
        {
            _database = database;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("IsAdmin") == "true";
        }

        [Route("AdminMenu")]
        public IActionResult Index()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Admin");
            }

            List<MenuItem> menus = new List<MenuItem>();
            List<(int Id, string Name)> categories = new List<(int, string)>();

            using var connection = _database.GetConnection();
            connection.Open();

            string categoryQuery = @"
                SELECT category_id, category_name
                FROM categories
                ORDER BY category_name";

            using (var categoryCommand = new MySqlCommand(categoryQuery, connection))
            using (var categoryReader = categoryCommand.ExecuteReader())
            {
                while (categoryReader.Read())
                {
                    categories.Add((
                        categoryReader.GetInt32("category_id"),
                        categoryReader.GetString("category_name")
                    ));
                }
            }

            string menuQuery = @"
                SELECT m.menu_id, m.category_id, m.menu_name,
                       m.price, c.category_name
                FROM menuitems m
                INNER JOIN categories c
                    ON m.category_id = c.category_id
                ORDER BY m.menu_id DESC";

            using (var menuCommand = new MySqlCommand(menuQuery, connection))
            using (var reader = menuCommand.ExecuteReader())
            {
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
            }

            ViewBag.Categories = categories;

            return View(menus);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(string menuName, decimal price, int categoryId)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Admin");

            if (string.IsNullOrWhiteSpace(menuName) || price <= 0 || categoryId <= 0)
            {
                TempData["Message"] = "Lengkapi nama menu, harga, dan kategori dengan benar.";
                return RedirectToAction("Index");
            }

            using var connection = _database.GetConnection();
            connection.Open();

            string query = @"
                INSERT INTO menuitems (menu_name, price, category_id)
                VALUES (@name, @price, @categoryId)";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@name", menuName.Trim());
            command.Parameters.AddWithValue("@price", price);
            command.Parameters.AddWithValue("@categoryId", categoryId);

            command.ExecuteNonQuery();

            TempData["Message"] = "Menu berhasil ditambahkan.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(int menuId, string menuName, decimal price, int categoryId)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Admin");

            if (string.IsNullOrWhiteSpace(menuName) || price <= 0 || categoryId <= 0)
            {
                TempData["Message"] = "Data menu tidak valid.";
                return RedirectToAction("Index");
            }

            using var connection = _database.GetConnection();
            connection.Open();

            string query = @"
                UPDATE menuitems
                SET menu_name = @name,
                    price = @price,
                    category_id = @categoryId
                WHERE menu_id = @menuId";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@name", menuName.Trim());
            command.Parameters.AddWithValue("@price", price);
            command.Parameters.AddWithValue("@categoryId", categoryId);
            command.Parameters.AddWithValue("@menuId", menuId);

            int result = command.ExecuteNonQuery();

            TempData["Message"] = result > 0
                ? "Menu berhasil diperbarui."
                : "Menu tidak ditemukan.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int menuId)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Admin");

            using var connection = _database.GetConnection();
            connection.Open();

            string checkQuery = @"
                SELECT COUNT(*)
                FROM orderdetails
                WHERE menu_id = @menuId";

            using var checkCommand = new MySqlCommand(checkQuery, connection);
            checkCommand.Parameters.AddWithValue("@menuId", menuId);

            int usedCount = Convert.ToInt32(checkCommand.ExecuteScalar());

            if (usedCount > 0)
            {
                TempData["Message"] =
                    "Menu tidak dapat dihapus karena sudah digunakan dalam pesanan.";
                return RedirectToAction("Index");
            }

            string deleteQuery = @"
                DELETE FROM menuitems
                WHERE menu_id = @menuId";

            using var deleteCommand = new MySqlCommand(deleteQuery, connection);
            deleteCommand.Parameters.AddWithValue("@menuId", menuId);

            int result = deleteCommand.ExecuteNonQuery();

            TempData["Message"] = result > 0
                ? "Menu berhasil dihapus."
                : "Menu tidak ditemukan.";

            return RedirectToAction("Index");
        }
    }
}
