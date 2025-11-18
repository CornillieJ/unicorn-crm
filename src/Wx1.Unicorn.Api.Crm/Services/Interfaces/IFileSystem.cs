namespace Wx1.Unicorn.Api.Crm.Services.Interfaces;

public interface IFileSystem
{
    Stream Create(string path);
    bool Exists(string path);
    void Delete(string path);
    Stream OpenRead(string path);
}
