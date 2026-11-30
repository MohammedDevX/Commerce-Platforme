using System.Collections.Immutable;

namespace Catalogue.Application.Common.Files
{
    public sealed record FileSignatureDefinition(
        string Extension,
        ImmutableArray<byte> Signature,
        int offset = 0
        )
    {
    }
}
