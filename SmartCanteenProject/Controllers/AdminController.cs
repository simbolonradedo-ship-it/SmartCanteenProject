
using Microsoft.AspNetCore.Mvc;
using SmartCanteenProject.Models;
using MySql.Data.MySqlClient;

namespace SmartCanteenProject.Controllers
{
    public class AdminController : Controller
    {
        private readonly Database _database;

        public AdminController(Database database)
        {
            _database = database;
        }

        [Route("Admin")]
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true")
            {
                return RedirectToAction("Login");
            }

            List<Order> orders = new List<Order>();

            using var connection = _database.GetConnection();
            connection.Open();

            string query = "SELECT order_id, order_date, total_amount, status FROM orders ORDER BY order_id DESC";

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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int orderId, string status)
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true")
            {
                return RedirectToAction("Login");
            }

            if (status != "Pending" && status != "Completed")
            {
                return RedirectToAction("Index");
            }

            using var connection = _database.GetConnection();
            connection.Open();

            string query = "UPDATE orders SET status = @status WHERE order_id = @id";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@status", status);
            command.Parameters.AddWithValue("@id", orderId);

            command.ExecuteNonQuery();

            TempData["Message"] = "Status pesanan berhasil diperbarui.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteOrder(int orderId)
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true")
            {
                return RedirectToAction("Login");
            }

            using var connection = _database.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                string checkQuery = @"
                    SELECT status
                    FROM orders
                    WHERE order_id = @id";

                string orderStatus;

                using (var checkCommand = new MySqlCommand(checkQuery, connection, transaction))
                {
                    checkCommand.Parameters.AddWithValue("@id", orderId);

                    object result = checkCommand.ExecuteScalar();

                    if (result == null)
                    {
                        transaction.Rollback();
                        TempData["Message"] = "Pesanan tidak ditemukan.";
                        return RedirectToAction("Index");
                    }

                    orderStatus = result.ToString();
                }

                if (orderStatus != "Completed")
                {
                    transaction.Rollback();
                    TempData["Message"] = "Hanya pesanan berstatus Completed yang dapat dihapus.";
                    return RedirectToAction("Index");
                }

                string deleteDetailsQuery = @"
                    DELETE FROM orderdetails
                    WHERE order_id = @id";

                using (var detailsCommand = new MySqlCommand(deleteDetailsQuery, connection, transaction))
                {
                    detailsCommand.Parameters.AddWithValue("@id", orderId);
                    detailsCommand.ExecuteNonQuery();
                }

                string deleteOrderQuery = @"
                    DELETE FROM orders
                    WHERE order_id = @id";

                using (var orderCommand = new MySqlCommand(deleteOrderQuery, connection, transaction))
                {
                    orderCommand.Parameters.AddWithValue("@id", orderId);
                    orderCommand.ExecuteNonQuery();
                }

                transaction.Commit();

                TempData["Message"] = "Pesanan Completed berhasil dihapus.";
            }
            catch
            {
                transaction.Rollback();
                TempData["Message"] = "Gagal menghapus pesanan. Silakan coba kembali.";
            }

            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true")
            {
                return RedirectToAction("Login");
            }

            List<OrderDetail> details = new List<OrderDetail>();

            using var connection = _database.GetConnection();
            connection.Open();

            string query = @"
                SELECT od.detail_id, od.menu_id, mi.menu_name,
                       od.quantity, od.subtotal
                FROM orderdetails od
                JOIN menuitems mi ON od.menu_id = mi.menu_id
                WHERE od.order_id = @id";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                details.Add(new OrderDetail
                {
                    DetailId = reader.GetInt32("detail_id"),
                    MenuId = reader.GetInt32("menu_id"),
                    MenuName = reader.GetString("menu_name"),
                    Quantity = reader.GetInt32("quantity"),
                    Subtotal = reader.GetDecimal("subtotal")
                });
            }

            ViewBag.OrderId = id;

            return View(details);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (username == "admin" && password == "admin123")
            {
                HttpContext.Session.SetString("IsAdmin", "true");
                return RedirectToAction("Index");
            }

            ViewBag.Error = "Username atau password salah.";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("IsAdmin");
            return RedirectToAction("Login");
        }
    }
}
