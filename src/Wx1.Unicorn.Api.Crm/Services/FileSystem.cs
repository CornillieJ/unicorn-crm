using Wx1.Unicorn.Api.Crm.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Services;

public class FileSystem : IFileSystem
{
    public Stream Create(string path) => File.Create(path);

    public bool Exists(string path) => File.Exists(path);

    public void Delete(string path) => File.Delete(path);

    public Stream OpenRead(string path) => File.OpenRead(path);
}
