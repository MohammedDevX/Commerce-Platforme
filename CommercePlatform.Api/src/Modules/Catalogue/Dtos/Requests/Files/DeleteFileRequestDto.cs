namespace CommercePlatform.Api.src.Modules.Catalogue.Dtos.Requests.Uploads
{
    public sealed record DeleteFileRequestDto
    {
        public required Guid ImageId { get; init; }
    }
}
