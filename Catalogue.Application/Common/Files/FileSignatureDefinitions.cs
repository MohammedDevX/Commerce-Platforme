using System.Collections.Frozen;

namespace Catalogue.Application.Common.Files
{
    /// <summary>
    /// This class is injected as singleton it contains a FrozenDictionary<string, FileSignatureDefinition>
    /// the string is the key of collection it represent the extension of file, and the value is the 
    /// file signature definition that validate the header magic bytes content in Match() method with the 
    /// current FilesSignatureDefinitions [.jpg, .webp]
    /// </summary>
    public sealed class FileSignatureDefinitions
    {
        private static readonly SignatureSegment _jpgSegment = new(0, [0xFF, 0xD8, 0xFF]); // Valid for .jpg et .jpeg
        private static readonly FrozenDictionary<string, FileSignatureDefinition> _definitions;

        static FileSignatureDefinitions()
        {
            FileSignatureDefinition[] definitions = [
                new(".jpg", [_jpgSegment]),
                new(".jpeg", [_jpgSegment]),
                new(".webp", [
                    new(0, [(byte)'R', (byte)'I', (byte)'F', (byte)'F']),
                    new(8, [(byte)'W', (byte)'E', (byte)'B', (byte)'P'])
                ])
            ];
            _definitions = definitions.ToFrozenDictionary(d => d.Extension, StringComparer.OrdinalIgnoreCase);
        }

        public bool TryGetSignatureDefinition(
            string extension, 
            out FileSignatureDefinition? definition) => _definitions.TryGetValue(extension, out definition);
    }
}
