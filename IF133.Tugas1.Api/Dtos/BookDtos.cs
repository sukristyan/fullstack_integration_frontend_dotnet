using System.ComponentModel.DataAnnotations;

namespace IF133.Tugas1.Api.Dtos;

// Kontrak request untuk POST /api/books
public class BookCreateDto
{
    [Required(ErrorMessage = "Title wajib diisi.")]
    [StringLength(200, ErrorMessage = "Title maksimal 200 karakter.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Author wajib diisi.")]
    [StringLength(100, ErrorMessage = "Author maksimal 100 karakter.")]
    public string Author { get; set; } = string.Empty;

    [Required(ErrorMessage = "ISBN wajib diisi.")]
    [RegularExpression(@"^(\d{10}|\d{13})$", ErrorMessage = "ISBN harus 10 atau 13 digit angka.")]
    public string ISBN { get; set; } = string.Empty;

    [Range(1000, 2100, ErrorMessage = "Year harus antara 1000 dan 2100.")]
    public int Year { get; set; }
}

// Kontrak request untuk PUT /api/books/{id} (sama dengan create, dipisah agar bisa berkembang sendiri)
public class BookUpdateDto : BookCreateDto
{
}

// Kontrak response: hanya field yang memang boleh dilihat client
public class BookResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int Year { get; set; }
}
