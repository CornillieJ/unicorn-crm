using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Services.Interfaces;

public interface IFileService
{
    /// <summary>
    /// Saves a file stream to the specified relative path.
    /// </summary>
    /// <param name="documentDto">Dto containing document info</param>
    /// <param name="content">Stream of the file content to save.</param>
    /// <returns>Task representing the async operation.</returns>
    Task<ResultModel<DocumentCreateRequestModel>> SaveFileAndGetRequestModelAsync(
        DocumentDto documentDto,
        Stream content
    );

    /// <summary>
    /// Gets a read-only stream for a file at the specified relative path.
    /// </summary>
    /// <param name="relativePath">Path relative to base storage directory.</param>
    /// <returns>Stream for reading the file content.</returns>
    Task<ResultModel<Stream>> GetReadOnlyStreamAsync(string relativePath);

    /// <summary>
    /// Deletes the file at the specified relative path.
    /// </summary>
    /// <param name="relativePath">Path relative to base storage directory.</param>
    /// <returns>Task representing the async operation.</returns>
    ResultModel<bool> DeleteFile(string relativePath);
}
