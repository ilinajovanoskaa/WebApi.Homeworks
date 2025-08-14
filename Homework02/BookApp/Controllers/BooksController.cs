using BookApp.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static System.Reflection.Metadata.BlobBuilder;

namespace BookApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {

        [HttpGet] 
        public ActionResult<List<Book>> GetAll()
        {
            try
            {
                return Ok(StaticDb.Books);

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet("{index}")] 
        public ActionResult<Book> GetNoteByIndex(int index)
        {
            try
            {
                if (index < 0)
                {
                    return BadRequest("The index cannot be negative");
                }
                if (index >= StaticDb.Books.Count)
                {
                    return NotFound($"There is no resource on index {index}");
                }
                return Ok(StaticDb.Books[index]);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }


        [HttpGet("filter")]
        public ActionResult<List<Book>> FilterBooksByText(string? text)
        {
            try
            {
                if (string.IsNullOrEmpty(text))
                {
                    return BadRequest("You need to send a text filter parameter.");
                }

                var filteredBooks = StaticDb.Books
                    .Where(b =>
                        b.Title.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                        b.Author.Contains(text, StringComparison.OrdinalIgnoreCase)) //StringComparison.OrdinalIgnoreCase makes the comparison case-insensitive.
                    .ToList();

                return Ok(filteredBooks);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }



        [HttpPost]
        public IActionResult CreateBook([FromBody] Book newBook)
        {
            if (newBook == null)
                return BadRequest("Book cannot be null.");

            if (string.IsNullOrWhiteSpace(newBook.Author))
                return BadRequest("Author is required.");

            if (string.IsNullOrWhiteSpace(newBook.Title))
                return BadRequest("Title is required.");

            
            if (StaticDb.Books.Any(b => b.Author.Equals(newBook.Author, System.StringComparison.OrdinalIgnoreCase)
                            && b.Title.Equals(newBook.Title, System.StringComparison.OrdinalIgnoreCase)))
            {
                return BadRequest("Book already exists.");
            }

            StaticDb.Books.Add(newBook);
            return StatusCode(201, "Book has been created.");
        }
    }

}

