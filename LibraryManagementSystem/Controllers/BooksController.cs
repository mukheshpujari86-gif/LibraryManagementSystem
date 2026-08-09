using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IGenericRepository<Book> _repo;
    public BooksController(IGenericRepository<Book> repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(
        await _repo.GetAllAsync()
        );
    [HttpGet("{id}")] 
    public async Task<IActionResult> Get(int id) => Ok(
        await _repo.GetByIdAsync(id)
        );
    [HttpPost] 
    public async Task<IActionResult> Create(CreateBook book) {
        var newBook = new Book {
            Title = book.Title,
            Author = book.Author,
            Year = book.Year,
            IsAvailable = book.IsAvailable
        };
        await _repo.AddAsync(newBook);
        return Ok(newBook);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Book book) {
        book.Id = id;
        await _repo.UpdateAsync(book); 
        return Ok(book); 
    }
    [HttpDelete("{id}")] 
    public async Task<IActionResult> Delete(int id) { 
        await _repo.DeleteAsync(id);
        return NoContent();
    }
}
