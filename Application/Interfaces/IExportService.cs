using Application.Common.Result;

namespace Application.Interfaces
{
    public interface IExportService
    {
        Task<Result<string>> GenerateHtmlExport(string username, string filter, string theme = "bookroot", DateTime? from = null, DateTime? to = null);
    }
}
