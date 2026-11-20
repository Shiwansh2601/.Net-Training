using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using LibraryManagmentApp.DTOs;
using LibraryManagmentApp.Services.Interfaces;

namespace LibraryManagmentApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly IAuthorService _authorService;

    public AuthorsController(IAuthorService authorService)
    {
        _authorService = authorService;
    }

    // GET: api/Authors
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAllAuthors()
    {
        var authors = await _authorService.GetAllAuthorsAsync();
        return Ok(authors);
    }

    // GET: api/Authors/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthorDto>> GetAuthorById(int id)
    {
        var author = await _authorService.GetAuthorByIdAsync(id);
        if (author == null)
        {
            return NotFound(new { message = $"Author with ID {id} not found." });
        }

        return Ok(author);
    }

    // POST: api/Authors
    [HttpPost]
    public async Task<ActionResult<AuthorDto>> CreateAuthor([FromBody] AuthorDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var createdAuthor = await _authorService.CreateAuthorAsync(dto);
        return CreatedAtAction(nameof(GetAuthorById), new { id = createdAuthor.AuthorId }, createdAuthor);
    }

    // PUT: api/Authors/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAuthor(int id, [FromBody] AuthorDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var updated = await _authorService.UpdateAuthorAsync(id, dto);
        if (!updated)
        {
            return NotFound(new { message = $"Author with ID {id} not found." });
        }

        return NoContent(); // HTTP 204
    }

    // DELETE: api/Authors/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAuthor(int id)
    {
        var deleted = await _authorService.DeleteAuthorAsync(id);
        if (!deleted)
        {
            return NotFound(new { message = $"Author with ID {id} not found." });
        }

        return NoContent(); // HTTP 204
    }
}