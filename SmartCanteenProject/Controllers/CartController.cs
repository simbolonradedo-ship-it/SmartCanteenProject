
using Microsoft.AspNetCore.Mvc;
using SmartCanteenProject.Models;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace SmartCanteenProject.Controllers
{
    public class CartController : Controller
    {
        private const string CartSessionKey = "SmartCanteenCart";

        private List<CartItem> GetCart()
        {
            var cartJson = HttpContext.Session.GetString(CartSessionKey);

            if (string.IsNullOrEmpty(cartJson))
                return new List<CartItem>();

            return JsonSerializer.Deserialize<List<CartItem>>(cartJson)
                   ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString(
                CartSessionKey,
                JsonSerializer.Serialize(cart)
            );
        }

        public IActionResult Index()
        {
            return View(GetCart());
        }

        [HttpPost]
        public IActionResult Add(int menuId, string menuName, decimal price)
        {
            var cart = GetCart();

            var existingItem = cart.FirstOrDefault(x => x.MenuId == menuId);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    MenuId = menuId,
                    MenuName = menuName,
                    Price = price,
                    Quantity = 1
                });
            }

            SaveCart(cart);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Remove(int menuId)
        {
            var cart = GetCart();

            cart.RemoveAll(x => x.MenuId == menuId);

            SaveCart(cart);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int menuId, int quantity)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.MenuId == menuId);

            if (item != null)
            {
                if (quantity > 0)
                    item.Quantity = quantity;
                else
                    cart.Remove(item);
            }

            SaveCart(cart);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Checkout()
        {
            var cart = GetCart();

            if (cart.Count == 0)
            {
                TempData["CartMessage"] = "Keranjang masih kosong.";
                return RedirectToAction("Index");
            }

            decimal total = cart.Sum(item => item.Subtotal);

            using var connection = new Database(HttpContext.RequestServices
                .GetRequiredService<IConfiguration>()).GetConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                string orderQuery = @"
                    INSERT INTO orders (total_amount, status)
                    VALUES (@total, 'Pending');
                    SELECT LAST_INSERT_ID();";

                using var orderCommand = new MySql.Data.MySqlClient.MySqlCommand(
                    orderQuery, connection, transaction);

                orderCommand.Parameters.AddWithValue("@total", total);

                int orderId = Convert.ToInt32(orderCommand.ExecuteScalar());

                foreach (var item in cart)
                {
                    string detailQuery = @"
                        INSERT INTO orderdetails
                        (order_id, menu_id, quantity, subtotal)
                        VALUES (@orderId, @menuId, @quantity, @subtotal);";

                    using var detailCommand = new MySql.Data.MySqlClient.MySqlCommand(
                        detailQuery, connection, transaction);

                    detailCommand.Parameters.AddWithValue("@orderId", orderId);
                    detailCommand.Parameters.AddWithValue("@menuId", item.MenuId);
                    detailCommand.Parameters.AddWithValue("@quantity", item.Quantity);
                    detailCommand.Parameters.AddWithValue("@subtotal", item.Subtotal);

                    detailCommand.ExecuteNonQuery();
                }

                transaction.Commit();

                HttpContext.Session.Remove(CartSessionKey);

                TempData["CartMessage"] =
                    $"Pesanan berhasil dibuat! Nomor pesanan: {orderId}";

                return RedirectToAction("Index");
            }
            catch
            {
                transaction.Rollback();

                TempData["CartMessage"] =
                    "Checkout gagal. Silakan periksa database dan coba lagi.";

                return RedirectToAction("Index");
            }
        }

    }
}
