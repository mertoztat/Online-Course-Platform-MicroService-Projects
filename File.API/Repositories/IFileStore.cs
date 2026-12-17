namespace File.API.Repositories;

// writes, checks and deletes the files; the handlers don't know where the files are stored
public interface IFileStore
{
    Task SaveAsync(string fileName, Stream content, CancellationToken cancellationToken);

    bool Exists(string fileName);

    void Delete(string fileName);
}
