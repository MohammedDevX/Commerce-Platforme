using Catalogue.Application.Common.Options;
using Microsoft.Extensions.Options;
using System.Collections.Frozen;

namespace Catalogue.Application.Common.Files
{
    public sealed class FileSignatureDefinitions
    {
        private readonly SignatureSegment _jpgSegment = new(0, [0xFF, 0xD8, 0xFF]);
        private readonly FrozenDictionary<string, FileSignatureDefinition> _definitions;

        public FileSignatureDefinitions()
        {
            FileSignatureDefinition[] definitions = [
                new(".jpg", [_jpgSegment]),
                new(".webp", [
                    new(0, [(byte)'R', (byte)'I', (byte)'F', (byte)'F']),
                    new(8, [(byte)'W', (byte)'E', (byte)'B', (byte)'P'])
                ])
            ];

            _definitions = definitions.ToFrozenDictionary(d => d.Extension);
        }

        public bool TryGetSignatureDefinition(
            string extension, 
            out FileSignatureDefinition? definition) => _definitions.TryGetValue(extension, out definition);
    }
}
