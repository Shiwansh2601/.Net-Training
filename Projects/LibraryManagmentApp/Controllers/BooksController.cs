using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using LibraryManagmentApp.DTOs;
using LibraryManagmentApp.Services.Interfaces;

namespace LibraryManagmentApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    // GET: api/Books
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDetailsDto>>> GetAllBooks()
    {
        var books = await _bookService.GetAllBooksAsync();
        return Ok(books);
    }

    // GET: api/Books/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDetailsDto>> GetBookById(int id)
    {
        var book = await _bookService.GetBookByIdAsync(id);
        if (book == null)
        {
            return NotFound(new { message = $"Book with ID {id} not found." });
        }

        return Ok(book);
    }

    // POST: api/Books
    [HttpPost]
    public async Task<ActionResult<BookDetailsDto>> CreateBook([FromBody] BookCreateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var createdBook = await _bookService.CreateBookAsync(dto);
            // Returns HTTP 201 with a Location header pointing to GET api/Books/{id}
            return CreatedAtAction(nameof(GetBookById), new { id = createdBook.BookId }, createdBook);
        }
        catch (ArgumentException ex)
        {
            // Handles missing AuthorId or business rule violations
            return BadRequest(new { message = ex.Message });
        }
    }

    // PUT: api/Books/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateBook(int id, [FromBody] BookCreateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var updated = await _bookService.UpdateBookAsync(id, dto);
            if (!updated)
            {
                return NotFound(new { message = $"Book with ID {id} not found." });
            }

            return NoContent(); // HTTP 204
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // DELETE: api/Books/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var deleted = await _bookService.DeleteBookAsync(id);
        if (!deleted)
        {
            return NotFound(new { message = $"Book with ID {id} not found." });
        }

        return NoContent(); // HTTP 204
    }
}