namespace File.API.Features.Files.Upload;

// checks the first bytes of a file: the extension and the content of an image have to agree
public static class ImageSignature
{
    public static bool Matches(string extension, ReadOnlySpan<byte> header)
    {
        return extension switch
        {
            ".jpg" or ".jpeg" => header.StartsWith(new byte[] { 0xFF, 0xD8, 0xFF }),
            ".png" => header.StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }),
            // "RIFF" + 4 size bytes + "WEBP"
            ".webp" => header.Length >= 12
                       && header[..4].SequenceEqual("RIFF"u8)
                       && header.Slice(8, 4).SequenceEqual("WEBP"u8),
            _ => false
        };
    }
}
