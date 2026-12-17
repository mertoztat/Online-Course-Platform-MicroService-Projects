namespace File.API.Constants;

public static class FileConst
{
    public const long MaxFileSizeInBytes = 5 * 1024 * 1024;

    // the request is a bit bigger than the file itself (multipart boundaries), the real limit is MaxFileSizeInBytes
    public const long MaxRequestSizeInBytes = MaxFileSizeInBytes + 1024 * 1024;

    // the uploaded files are written to wwwroot/files and served by the static files middleware: {host}/files/{fileName}
    public const string StorageFolder = "files";

    public const string PublicPath = "/" + StorageFolder;

    public static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    public static readonly string[] AllowedContentTypes = ["image/jpeg", "image/png", "image/webp"];
}
