namespace Catalogue.Application.Common.IO
{
    public class StreamHeaderReader
    {

        public static async Task<ReadOnlyMemory<byte>> ReadPrefixAsync(Stream content, CancellationToken ct = default)
        {
            var headerBuffer = new byte[12];
            int bytesRead = 0;

            if (content.CanRead)
            {
                long originalPosition = content.CanSeek ? content.Position : 0;

                content.Position = 0;
                try
                {
                    await content.ReadExactlyAsync(headerBuffer.AsMemory(0, headerBuffer.Length), ct);
                    bytesRead = headerBuffer.Length;
                }
                catch (EndOfStreamException)
                {
                    bytesRead = 0;
                }
                finally
                {
                    if (content.CanSeek)
                        content.Position = originalPosition;
                }

            }

            ReadOnlyMemory<byte> header = headerBuffer.AsMemory(0, bytesRead);

            return header;
        }
    }
}
