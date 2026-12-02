using Catalogue.Application.Common.Files;

namespace Catalogue.Application.Common.IO;

public class StreamHeaderReader
{
    public static async Task<ReadOnlyMemory<byte>> ReadPrefixAsync(
        Stream content,
        string fileExtension,
        FileSignatureDefinition definition,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(fileExtension))
            throw new ArgumentException("The file extension is not valid");

        ArgumentNullException.ThrowIfNull(content);
        if (!content.CanRead)
            throw new ArgumentException("Stream must be readable.", nameof(content));

        if (!content.CanSeek)
            throw new NotSupportedException(
                "Stream must support seeking to read its header without consuming its content.");

        int headerLength = definition.RequiredHeaderLength;

        var headerBuffer = new byte[headerLength];
        long originalPosition = content.Position;

        try
        {
            content.Position = 0;

            int totalBytesRead = 0;

            while (totalBytesRead < headerLength)
            {
                int bytesRead = await content.ReadAsync(
                    headerBuffer.AsMemory(totalBytesRead, headerLength - totalBytesRead),
                    ct);

                if (bytesRead == 0)
                    break;

                totalBytesRead += bytesRead;
            }

            return headerBuffer.AsMemory(0, totalBytesRead);
        }
        finally
        {
            content.Position = originalPosition;
        }
    }
}