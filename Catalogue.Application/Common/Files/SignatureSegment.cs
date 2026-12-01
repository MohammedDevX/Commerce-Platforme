using System.Collections.Immutable;

namespace Catalogue.Application.Common.Files
{
    public sealed record SignatureSegment(int Offset, ImmutableArray<byte> Bytes)
    {
    }
}
