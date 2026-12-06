
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using SmartCanteenProject.Models;
using System.ComponentModel.DataAnnotations;

namespace SmartCanteenProject.Controllers
{
    [ApiController]
    [Route("api/menu")]
    public class MenuApiController : ControllerBase
    {
        private readonly Database _database;

        public MenuApiController(Database database)
        {
            _database = database;
        }

        // GET: api/menu
        // Mengambil semua daftar menu
        [HttpGet]
        public IActionResult GetAll()
        {
            var menus = new List<object>();

            using var connection = _database.GetConnection();
            connection.Open();

            string query = @"
                SELECT m.menu_id, m.menu_name, m.price,
                       m.category_id, c.category_name
                FROM menuitems m
                INNER JOIN categories c
                    ON m.category_id = c.category_id
                ORDER BY m.menu_id";

            using var command = new MySqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                menus.Add(new
                {
                    menuId = reader.GetInt32("menu_id"),
                    menuName = reader.GetString("menu_name"),
                    price = reader.GetDecimal("price"),
                    categoryId = reader.GetInt32("category_id"),
                    categoryName = reader.GetString("category_name")
                });
            }

            return Ok(menus);
        }

        // GET: api/menu/1
        // Mengambil satu menu berdasarkan ID
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            using var connection = _database.GetConnection();
            connection.Open();

            string query = @"
                SELECT m.menu_id, m.menu_name, m.price,
                       m.category_id, c.category_name
                FROM menuitems m
                INNER JOIN categories c
                    ON m.category_id = c.category_id
                WHERE m.menu_id = @id";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            if (!reader.Read())
            {
                return NotFound(new
                {
                    message = "Menu tidak ditemukan."
                });
            }

            var menu = new
            {
                menuId = reader.GetInt32("menu_id"),
                menuName = reader.GetString("menu_name"),
                price = reader.GetDecimal("price"),
                categoryId = reader.GetInt32("category_id"),
                categoryName = reader.GetString("category_name")
            };

            return Ok(menu);
        }

        // POST: api/menu
        // Menambahkan menu baru
        [HttpPost]
        public IActionResult Create([FromBody] MenuRequest request)
        {
            using var connection = _database.GetConnection();
            connection.Open();

            string query = @"
                INSERT INTO menuitems
                    (menu_name, price, category_id)
                VALUES
                    (@name, @price, @categoryId)";

            using var command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@name", request.MenuName);
            command.Parameters.AddWithValue("@price", request.Price);
            command.Parameters.AddWithValue("@categoryId", request.CategoryId);

            command.ExecuteNonQuery();

            int newId = (int)command.LastInsertedId;

            return CreatedAtAction(
                nameof(GetById),
                new { id = newId },
                new
                {
                    menuId = newId,
                    menuName = request.MenuName,
                    price = request.Price,
                    categoryId = request.CategoryId,
                    message = "Menu berhasil ditambahkan."
                });
        }

        // PUT: api/menu/1
        // Mengubah menu berdasarkan ID
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] MenuRequest request)
        {
            using var connection = _database.GetConnection();
            connection.Open();

            string checkQuery =
                "SELECT COUNT(*) FROM menuitems WHERE menu_id = @id";

            using var checkCommand =
                new MySqlCommand(checkQuery, connection);

            checkCommand.Parameters.AddWithValue("@id", id);

            int exists = Convert.ToInt32(checkCommand.ExecuteScalar());

            if (exists == 0)
            {
                return NotFound(new
                {
                    message = "Menu tidak ditemukan."
                });
            }

            string query = @"
                UPDATE menuitems
                SET menu_name = @name,
                    price = @price,
                    category_id = @categoryId
                WHERE menu_id = @id";

            using var command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@name", request.MenuName);
            command.Parameters.AddWithValue("@price", request.Price);
            command.Parameters.AddWithValue("@categoryId", request.CategoryId);

            command.ExecuteNonQuery();

            return Ok(new
            {
                message = "Menu berhasil diperbarui."
            });
        }

        // DELETE: api/menu/1
        // Menghapus menu berdasarkan ID
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            using var connection = _database.GetConnection();
            connection.Open();

            string checkQuery =
                "SELECT COUNT(*) FROM menuitems WHERE menu_id = @id";

            using var checkCommand =
                new MySqlCommand(checkQuery, connection);

            checkCommand.Parameters.AddWithValue("@id", id);

            int exists = Convert.ToInt32(checkCommand.ExecuteScalar());

            if (exists == 0)
            {
                return NotFound(new
                {
                    message = "Menu tidak ditemukan."
                });
            }

            // Periksa apakah menu pernah digunakan dalam pesanan
            string orderQuery =
                "SELECT COUNT(*) FROM orderdetails WHERE menu_id = @id";

            using var orderCommand =
                new MySqlCommand(orderQuery, connection);

            orderCommand.Parameters.AddWithValue("@id", id);

            int used = Convert.ToInt32(orderCommand.ExecuteScalar());

            if (used > 0)
            {
                return Conflict(new
                {
                    message = "Menu tidak dapat dihapus karena sudah digunakan dalam pesanan."
                });
            }

            string deleteQuery =
                "DELETE FROM menuitems WHERE menu_id = @id";

            using var deleteCommand =
                new MySqlCommand(deleteQuery, connection);

            deleteCommand.Parameters.AddWithValue("@id", id);
            deleteCommand.ExecuteNonQuery();

            return Ok(new
            {
                message = "Menu berhasil dihapus."
            });
        }
    }

    // Data yang diterima saat POST dan PUT
    public class MenuRequest
    {
        [Required]
        public string MenuName { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal Price { get; set; }

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }
    }
}
