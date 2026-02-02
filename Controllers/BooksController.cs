using Backend_api.Data;
using Backend_api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        //static private List<Books> books = new List<Books>
        //    {

        //};

        private readonly DataBaseContext _context;

        public BooksController(DataBaseContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Books>>> GetBooks()
        {
            return Ok(await _context.book.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Books>> GetBookById(int id)
        {
            var book = await _context.book.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        [HttpPost]
        public async Task<ActionResult<Books>> AddBook(Books book)
        {
            if (book == null)
            {
                return BadRequest();
            }

           _context.book.Add(book);

           await _context.SaveChangesAsync();
            return CreatedAtAction(
                nameof(GetBookById),
                new { id = book.id },
                book
                );
        }

        [HttpPut("{id}")]

        public async Task<ActionResult<Books>> UpdateBook(int id, Books updatedBook)
        {
            var book = await _context.book.FindAsync(id);
            if (book == null)
            {
                return BadRequest();
            }

            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            book.Desc = updatedBook.Desc;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]

        public async Task<ActionResult<Books>> DeleteBook(int id)
        {
            var book = await _context.book.FindAsync(id);
            if (book == null)
            {
                return BadRequest();
            }

            _context.book.Remove(book);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
