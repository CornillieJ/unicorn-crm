using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Pm.Services.Interfaces;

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
    /// Checks if the path is an external url
    /// </summary>
    /// <param name="path">path as stored in db</param>
    /// <returns>true if external url</returns>
    bool IsExternalUrl(string path);

    /// <summary>
    /// Gets a stream from a web url
    /// </summary>
    /// <param name="url">Url that points to the resource</param>
    /// <returns>Stream for reading the file content</returns>
    public Task<ResultModel<Stream>> GetStreamFromWebAsync(string url);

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
