using FinalDataLayerLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalDataLayerLibrary.Services.Implementations
{
    public class BookService : IBookService
    {
        private readonly AppDbContext _context;

        public BookService(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(FinalBook book) // Метод добаления книги
        {
            await _context.Book.AddAsync(book);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string id) // Метод удаления книги
        {
            var book = await _context.Book.FindAsync(id);
            if (book is not null)
            {
                _context.Book.Remove(book);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<FinalBook>> GetAllBookAsync() // Метод получения книг
        {
            return await _context.Book.ToListAsync();
        }

        public async Task<FinalBook> GetBookByIdAsync(string id) // Метод получения книг по номеру
        {
            return await _context.Book.FindAsync(id);
        }

        public async Task UpdateAsync(string id, FinalBook updatedBook) // Метод обновления книги
        {
            var book = _context.Book.Find(id);
            if (book is not null)
            {
                book.Author = updatedBook.Author;
                book.SKU = updatedBook.SKU;
                book.InStock = updatedBook.InStock;
                book.Category = updatedBook.Category;
                book.ProductDescription = updatedBook.ProductDescription;
                book.Manufacturer = updatedBook.Manufacturer;
                book.Unit = updatedBook.Unit;
                book.Price = updatedBook.Price;
                book.Name = updatedBook.Name;
                book.Photo = updatedBook.Photo;
                await _context.SaveChangesAsync();
            }
        }
    }
}
