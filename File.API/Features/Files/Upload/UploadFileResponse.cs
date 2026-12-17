namespace File.API.Features.Files.Upload;

// FileName is the name to use when the file is deleted, Url is the address the file is served from
public record UploadFileResponse(string FileName, string Url);
