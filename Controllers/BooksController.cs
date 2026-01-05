using BookStoreApi.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private static List<Book> books = new List<Book>
        {
             new Book
    {
        Id = 1,
        Title = "Beyond The Horizon",
        Author = "Unknown",
        Price = 500,
        ImageUrl = "assets/images/book1.jpg"
    },
    new Book
    {
        Id = 2,
        Title = "Mystery Of The Stars",
        Author = "Unknown",
        Price = 450,
        ImageUrl = "assets/images/book2.jpg"
    },
    new Book
    {
        Id = 3,
        Title = "The Silent Path",
        Author = "Unknown",
        Price = 520,
        ImageUrl = "assets/images/book3.jpg"
    },
    new Book
    {
        Id = 4,
        Title = "Hukr's Combo",
        Author = "S.hukr",
        Price = 480,
        ImageUrl = "assets/images/book4.jfif"
    },
      new Book
    {
        Id = 5,
        Title = "Fajar And Noor",
        Author = "S.hukr",
        Price = 380,
        ImageUrl = "assets/images/book5.jfif"
    },
        new Book
    {
        Id = 6,
        Title = "Umar Ibn Al-khattab ",
        Author = "Dr.Ali Muhammad",
        Price = 680,
        ImageUrl = "assets/images/book6.jfif"
    },
      new Book
    {
        Id = 7,
        Title = "Women's Diary",
        Author = "Unknown",
        Price = 380,
        ImageUrl = "assets/images/book7.jfif"
    },
      new Book
    {
        Id = 8,
        Title = "The Power Of Dua",
        Author = "Unknown",
        Price = 350,
        ImageUrl = "assets/images/book8.jfif"
    },
      new Book
    {
        Id = 9,
        Title = "Tawakkul",
        Author = "Unknown",
        Price = 480,
        ImageUrl = "assets/images/book9.jfif"
    },
      new Book
    {
        Id = 10,
        Title = "Manifestation",
        Author = "Unknown",
        Price = 480,
        ImageUrl = "assets/images/book10.jfif"
    },
      new Book
    {
        Id = 11,
        Title = "When Healing Feels Like Magic",
        Author = "Hina Khan",
        Price = 580,
        ImageUrl = "assets/images/book11.jfif"
    },
      new Book
    {
        Id = 12,
        Title = "To You",
        Author = "Al-Rabi",
        Price = 480,
        ImageUrl = "assets/images/book12.jfif"
    },


        };
        [HttpGet]
        public IActionResult GetAllBooks()
        {
            return Ok(books);
        }
        [HttpGet("{id}")]
        public IActionResult GetBookById(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }
        [HttpPost]
        public IActionResult AddBook(Book book)
        {
            book.Id = books.Max(b => b.Id) + 1;
            books.Add(book);

            return CreatedAtAction(
                nameof(GetBookById),
                new { id = book.Id },
                book
            );
        }
        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, Book updatedBook)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if(book == null)
            {
                return NotFound();
            }
            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            book.Price = updatedBook.Price;
            return Ok(book);
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if(book == null)
            {
                return NotFound();
            }
            books.Remove(book);
            return NoContent();
        }

    }
}
