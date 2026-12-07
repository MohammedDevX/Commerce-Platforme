namespace Catalogue.Application.Common.Abstractions.Storage
{
    public sealed record ImageUpload(
        Stream Content,
        string ContentType,
        string FileName,
        long FileSize,
        string FileKey
    )
    {
    }
}
