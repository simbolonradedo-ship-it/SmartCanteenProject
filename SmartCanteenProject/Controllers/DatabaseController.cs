
using Microsoft.AspNetCore.Mvc;
using SmartCanteenProject.Models;
using System;

namespace SmartCanteenProject.Controllers
{
    public class DatabaseController : Controller
    {
        private readonly Database _database;

        public DatabaseController(Database database)
        {
            _database = database;
        }

        public IActionResult Test()
        {
            try
            {
                using var connection = _database.GetConnection();
                connection.Open();

                return Content("Berhasil! Website SmartCanteen sudah terhubung ke database MySQL.");
            }
            catch (Exception ex)
            {
                return Content("Koneksi gagal: " + ex.Message);
            }
        }
    }
}
