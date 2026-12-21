using Application.Dtos.Book;
using Application.Interfaces;
using System.Globalization;
using System.Text;

namespace Persistence.Demo
{
    /// <summary>
    /// Sustituye a OpenLibrary en el modo demo: busca en el catálogo local y nunca sale a internet.
    /// No devuelve portadas; la interfaz dibuja una portada con CSS.
    /// </summary>
    public class DemoOpenLibraryService : IOpenLibraryService
    {
        private readonly DemoStore _s;
        public DemoOpenLibraryService(DemoStore store) => _s = store;

        public Task<BookInfoDto?> GetByWork(string workKey)
        {
            lock (_s.Sync)
            {
                var b = _s.Books.FirstOrDefault(x => x.BookWorkKey == workKey);
                return Task.FromResult(b == null ? null : ToDto(b));
            }
        }

        public Task<List<BookInfoDto>> GetBooks(string search)
        {
            var q = Normalize(search);
            lock (_s.Sync)
                return Task.FromResult(_s.Books
                    .Where(b => Normalize(b.Title).Contains(q) || Normalize(b.Author).Contains(q))
                    .Take(10).Select(ToDto).ToList());
        }

        public Task<string?> GetCover(string? id, string size) => Task.FromResult<string?>(null);

        private static BookInfoDto ToDto(Domain.Entities.BookMetadata b) => new()
        {
            Title = b.Title, Author = b.Author, FirstPublishYear = b.Year, BookWorkKey = b.BookWorkKey, CoverEditionKey = null
        };

        private static string Normalize(string? text)
        {
            var d = (text ?? "").Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in d)
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(char.ToLowerInvariant(c));
            return sb.ToString();
        }
    }
}
