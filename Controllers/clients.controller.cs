using CrudApi.Data;
using CrudApi.Models;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace CrudApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientsController : ControllerBase
    {
        private readonly Database _db = new();

        [HttpGet]
        public IActionResult GetAll()
        {
            List<Client> clients = new();
            using var conn = _db.GetConnection();
            conn.Open();

            string query = "SELECT * FROM clientes";
            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                clients.Add(new Client
                {
                    Id = reader.GetInt32("id"),
                    Nombre = reader.GetString("nombre"),
                    Email = reader["email"]?.ToString(),
                    Telefono = reader["telefono"]?.ToString()

                });
            }
            return Ok(clients);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = "SELECT * FROM clientes WHERE id = @id";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                var client = new Client
                {
                    Id = reader.GetInt32("id"),
                    Nombre = reader.GetString("nombre"),
                    Email = reader["email"]?.ToString(),
                    Telefono = reader["telefono"]?.ToString()
                };
                return Ok(client);
            }

            return NotFound(new { message = "Cliente no encontrado" });
        }

        [HttpPost]
        public IActionResult Create([FromBody] Client client)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = "INSERT INTO clientes (nombre, email, telefono) VALUES (@nombre, @email, @telefono)";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@nombre", client.Nombre);
            cmd.Parameters.AddWithValue("@email", client.Email);
            cmd.Parameters.AddWithValue("@telefono", client.Telefono);
            cmd.ExecuteNonQuery();

            return Ok(new { message = "Cliente agregado correctamente" });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Client client)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = "UPDATE clientes SET nombre=@nombre, email=@email, telefono=@telefono WHERE id=@id";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@nombre", client.Nombre);
            cmd.Parameters.AddWithValue("@email", client.Email);
            cmd.Parameters.AddWithValue("@telefono", client.Telefono);
            cmd.Parameters.AddWithValue("@id", id);
            int rows = cmd.ExecuteNonQuery();

            if (rows > 0)
                return Ok(new { message = " Cliente actualizado" });

            return NotFound(new { message = "Cliente no encontrado" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            string query = "DELETE FROM clientes WHERE id=@id";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            int rows = cmd.ExecuteNonQuery();

            if (rows > 0)
                return Ok(new { message = "Cliente eliminado" });

            return NotFound(new { message = "Cliente no encontrado" });
        }
    }
}