using File.API.Constants;

namespace File.API.Repositories;

// stores the files in wwwroot/files of the local disk (a volume is mounted on that folder when it runs in docker).
// "FileInfo" is used instead of "File": the root namespace of this project is also called "File"
public class LocalFileStore : IFileStore
{
    private readonly string _rootPath;

    public LocalFileStore(IWebHostEnvironment environment)
    {
        // the static files middleware only serves wwwroot when the folder exists as the application starts.
        // Without it the upload would succeed but the file could never be opened, so it is better to fail right away
        var webRootPath = environment.WebRootPath;

        if (string.IsNullOrEmpty(webRootPath) || !Directory.Exists(webRootPath))
        {
            throw new InvalidOperationException(
                "The wwwroot folder was not found, the uploaded files are served from it. " +
                $"Create it in the content root: {environment.ContentRootPath}");
        }

        _rootPath = Path.GetFullPath(Path.Combine(webRootPath, FileConst.StorageFolder));
        Directory.CreateDirectory(_rootPath);
    }

    public async Task SaveAsync(string fileName, Stream content, CancellationToken cancellationToken)
    {
        var path = GetSafePath(fileName);

        try
        {
            // CreateNew: an existing file is never overwritten
            await using var fileStream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            await content.CopyToAsync(fileStream, cancellationToken);
        }
        catch
        {
            // don't leave a half written file behind
            var partialFile = new FileInfo(path);
            if (partialFile.Exists)
            {
                partialFile.Delete();
            }

            throw;
        }
    }

    public bool Exists(string fileName)
    {
        return new FileInfo(GetSafePath(fileName)).Exists;
    }

    public void Delete(string fileName)
    {
        new FileInfo(GetSafePath(fileName)).Delete();
    }

    // a second line of defence: whatever the name is, the file has to be inside the root folder
    private string GetSafePath(string fileName)
    {
        var path = Path.GetFullPath(Path.Combine(_rootPath, fileName));

        if (!path.StartsWith(_rootPath + Path.DirectorySeparatorChar, StringComparison.Ordinal))
        {
            throw new ArgumentException("The file name is not valid", nameof(fileName));
        }

        return path;
    }
}
