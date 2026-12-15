using IF133.Tugas1.Api.Data;
using IF133.Tugas1.Api.Dtos;
using IF133.Tugas1.Api.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IF133.Tugas1.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // semua endpoint butuh token; aksi tulis dibatasi role Admin
public class BooksController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<BooksController> _logger;

    public BooksController(AppDbContext context, ILogger<BooksController> logger)
    {
        _context = context;
        _logger = logger;
    }

    private static BookResponseDto ToDto(Book b) => new()
    {
        Id = b.Id,
        Title = b.Title,
        Author = b.Author,
        ISBN = b.ISBN,
        Year = b.Year
    };

    private ObjectResult BookNotFound(int id)
    {
        _logger.LogWarning("Buku dengan id {BookId} tidak ditemukan", id);
        return Problem(statusCode: StatusCodes.Status404NotFound,
            title: "Buku tidak ditemukan.", detail: $"Buku dengan id {id} tidak ada.");
    }

    // GET /api/books
    [HttpGet]
    public async Task<ActionResult<List<BookResponseDto>>> GetAll()
    {
        var books = await _context.Books.AsNoTracking().ToListAsync();
        _logger.LogInformation("GET semua buku: {Count} data", books.Count);
        return books.Select(ToDto).ToList();
    }

    // GET /api/books/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookResponseDto>> GetById(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return BookNotFound(id);
        return ToDto(book);
    }

    // POST /api/books
    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<BookResponseDto>> Create(BookCreateDto dto)
    {
        var book = new Book
        {
            Title = dto.Title.Trim(),
            Author = dto.Author.Trim(),
            ISBN = dto.ISBN,
            Year = dto.Year
        };
        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Buku dibuat: id {BookId} oleh {User}", book.Id, User.Identity?.Name);
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, ToDto(book));
    }

    // PUT /api/books/1
    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Update(int id, BookUpdateDto dto)
    {
        var existing = await _context.Books.FindAsync(id);
        if (existing == null) return BookNotFound(id);

        existing.Title = dto.Title.Trim();
        existing.Author = dto.Author.Trim();
        existing.ISBN = dto.ISBN;
        existing.Year = dto.Year;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Buku diubah: id {BookId} oleh {User}", id, User.Identity?.Name);
        return NoContent();
    }

    // DELETE /api/books/1
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return BookNotFound(id);

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Buku dihapus: id {BookId} oleh {User}", id, User.Identity?.Name);
        return NoContent();
    }
}
