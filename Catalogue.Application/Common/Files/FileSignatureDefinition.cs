using System.Collections.Immutable;

namespace Catalogue.Application.Common.Files
{
    public sealed record FileSignatureDefinition(
        string Extension, // File extension like .jpg
        /*
         * Non changeable array of SignatureSegment in majority cases the file going to have only one 
         * Segment like .jpg or .jpeg files [0xFF, 0xD8, 0xFF], but in .webp case the file has two segments
         * [RIFF] and [WEBP] so that's why we have an array of SignatureSegment
         */
        ImmutableArray<SignatureSegment> Segments
        )
    {
        /* 
         * Here if on .webp case we have two segments like we already said, [RIFF] in offset 0 + length = 4,
         *  and [WEBP] in offset = 8 + length = 4, so we get the max is 8 + 4 = 12 bytes is the min header
         *  length required
         */
        public readonly int RequiredHeaderLength = Segments.IsDefaultOrEmpty ? 0 :
            Segments.Max(s => s.Offset + s.Bytes.Length);

        /// <summary>
        /// We extract the magic bytes from the header base on Segments and verify if the buffers are equals
        /// so we delegated the magic bytes matching to FileDefinitionSignature class and remove the if else
        /// from FileSignatureValidator
        /// </summary>
        /// <param name="header"></param>
        public bool Match(ReadOnlySpan<byte> header)
        {
            if (header.Length < RequiredHeaderLength)
                return false;

            foreach (var item in Segments)
            {
                var slice = header.Slice(item.Offset, item.Bytes.Length);
                if (!slice.SequenceEqual(item.Bytes.AsSpan()))
                    return false;
            }

            return true;
        }
    }
}
