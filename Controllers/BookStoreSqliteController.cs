using BookStoreApi.DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using BookStoreApi.Model;
//using Microsoft.AspNetCore.Authorization;

namespace BookStoreApi.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class BookStoreSqliteController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List <Book>> GetBooks()
        {
            List<Book> books = new();
            using var conn = Database.GetConnection();
            string query = "SELECT Id, Title, Author, Price, ImageUrl FROM Books";
            using var cmd = new SqliteCommand(query, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                books.Add(new Book
                {
                    Id = reader.GetInt32(0),
                   Title = reader.GetString(1),
                    Author = reader.GetString(2),
                    Price = reader.GetDecimal(3),
                    ImageUrl = reader.IsDBNull(4) ? null : reader.
                   GetString(4)
                });
            }
            return Ok(books);
        }
        [HttpGet("{id}")]
        public ActionResult<Book> GetBook(int id)
        {
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText =
                @"SELECT Id, Title, Author, Price, ImageUrl
                  FROM Books WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", id);
            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return NotFound();

            return Ok(new Book
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Author = reader.GetString(2),
                Price = reader.GetDecimal(3),
                ImageUrl = reader.IsDBNull(4) ? null : reader.GetString(4)
            });
        }
        [HttpPost]
        public IActionResult AddBook(Book book)
        {
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText =
            @"INSERT INTO Books (Title, Author, Price, ImageUrl)
          VALUES ($title,$author,$price,$image)";

            cmd.Parameters.AddWithValue("$title", book.Title);
            cmd.Parameters.AddWithValue("$author", book.Author);
            cmd.Parameters.AddWithValue("$price", book.Price);
            cmd.Parameters.AddWithValue("$image", book.ImageUrl);

            cmd.ExecuteNonQuery();

            return Created("", book);
        }
        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, Book book)
        {
            if (id != book.Id)
                return BadRequest();

            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText =
            @"UPDATE Books
          SET Title=$title, Author=$author, Price=$price, ImageUrl=$image
          WHERE Id=$id";

            cmd.Parameters.AddWithValue("$id", book.Id);
            cmd.Parameters.AddWithValue("$title", book.Title);
            cmd.Parameters.AddWithValue("$author", book.Author);
            cmd.Parameters.AddWithValue("$price", book.Price);
            cmd.Parameters.AddWithValue("$image", book.ImageUrl);

            int rows = cmd.ExecuteNonQuery();

            if (rows == 0)
                return NotFound();

            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            using var conn = Database.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"DELETE FROM Books WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", id);

            int rows = cmd.ExecuteNonQuery();

            if (rows == 0)
                return NotFound();

            return NoContent();
        }

    }
}
