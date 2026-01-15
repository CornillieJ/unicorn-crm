using FileTypeChecker;
using FileTypeChecker.Abstracts;
using MapsterMapper;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Pm.Extensions;
using Wx1.Unicorn.Api.Pm.Services.Interfaces;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Pm.Services
{
    public class FileService : IFileService
    {
        private readonly IMapper _mapper;
        private readonly IFileSystem _fileSystem;
        private const string _documentRoot = "wwwRoot/Documents";
        private readonly string _documentDirectory;

        public FileService(IMapper mapper, IFileSystem fileSystem)
        {
            _mapper = mapper;
            _fileSystem = fileSystem;
            _documentDirectory = Path.Combine(Directory.GetCurrentDirectory(), _documentRoot);
            if (!Directory.Exists(_documentDirectory))
                Directory.CreateDirectory(_documentDirectory);
        }

        public bool IsExternalUrl(string path)
        {
            return Uri.TryCreate(path, UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }

        public async Task<ResultModel<DocumentCreateRequestModel>> SaveFileAndGetRequestModelAsync(
            DocumentDto documentDto,
            Stream content
        )
        {
            if (documentDto == null || content == null || content.Length == 0)
                return ResultModel<DocumentCreateRequestModel>.Failure(
                    ErrorType.Validation,
                    "Document invalid"
                );

            try
            {
                // Reset stream position in case it was read before
                if (content.CanSeek)
                    content.Position = 0;

                if (!await FileTypeValidator.IsTypeRecognizableAsync(content))
                    return ResultModel<DocumentCreateRequestModel>.Failure(
                        ErrorType.Validation,
                        "File type not recognized"
                    );

                IFileType fileType = await FileTypeValidator.GetFileTypeAsync(content);
                string extension = fileType.Extension;

                // Create unique file name
                string fileName = $"{Guid.NewGuid()}.{extension}";
                string relativePath = Path.Combine(_documentRoot, fileName);
                string fullPath = Path.Combine(_documentDirectory, fileName);

                // Save file
                await using (var fileStream = _fileSystem.Create(fullPath))
                {
                    await content.CopyToAsync(fileStream);
                }

                var requestModel = documentDto.ToCreateRequestModel() as DocumentCreateRequestModel;
                requestModel!.DocumentUrl = relativePath;
                requestModel.ContentType = fileType.MimeType;

                return ResultModel<DocumentCreateRequestModel>.Success(requestModel);
            }
            catch (Exception ex)
            {
                return ResultModel<DocumentCreateRequestModel>.Failure(
                    ErrorType.Internal,
                    "An error occurred while saving the file"
                );
            }
        }

        public async Task<ResultModel<Stream>> GetReadOnlyStreamAsync(string relativePath)
        {
            string fullPath = GetFullPath(relativePath);
            if (string.IsNullOrWhiteSpace(relativePath) || !_fileSystem.Exists(fullPath))
                return ResultModel<Stream>.Failure(ErrorType.NotFound, "File not found");

            try
            {
                var memoryStream = new MemoryStream();
                await using (var fileStream = _fileSystem.OpenRead(fullPath))
                {
                    await fileStream.CopyToAsync(memoryStream);
                }
                memoryStream.Position = 0;

                return ResultModel<Stream>.Success(memoryStream);
            }
            catch (Exception ex)
            {
                return ResultModel<Stream>.Failure(
                    ErrorType.Internal,
                    "An error occurred while reading the file"
                );
            }
        }

        public ResultModel<bool> DeleteFile(string relativePath)
        {
            string fullPath = GetFullPath(relativePath);
            if (string.IsNullOrWhiteSpace(relativePath) || !_fileSystem.Exists(fullPath))
                return ResultModel<bool>.Failure(ErrorType.NotFound, "File not found");

            try
            {
                _fileSystem.Delete(fullPath);
                return ResultModel<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return ResultModel<bool>.Failure(
                    ErrorType.Internal,
                    "An error occurred while deleting the file"
                );
            }
        }

        public async Task<ResultModel<Stream>> GetStreamFromWebAsync(string url)
        {
            try
            {
                using var httpClient = new HttpClient();
                var response = await httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return ResultModel<Stream>.Failure(
                        ErrorType.NotFound,
                        "Remote resource not found"
                    );

                var ms = new MemoryStream();
                await (await response.Content.ReadAsStreamAsync()).CopyToAsync(ms);
                ms.Position = 0;

                return ResultModel<Stream>.Success(ms);
            }
            catch
            {
                return ResultModel<Stream>.Failure(
                    ErrorType.Internal,
                    "Could not fetch remote image"
                );
            }
        }

        private static string GetFullPath(string relativePath)
        {
            return Path.Combine(
                Directory.GetCurrentDirectory(),
                relativePath?.TrimStart('/', '\\') ?? string.Empty
            );
        }
    }
}
