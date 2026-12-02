namespace Catalogue.Infrastructure.Options
{
    public sealed class MinioStorageOptions
    {
        const string SectionName = "MinioImageStorage";

        public string Endpoint { get; set; } = string.Empty;
        public string AccessKey { get; set; } = string.Empty;
        public string SecretKey { get; set; } = string.Empty;
        public string BucketName { get; set; } = string.Empty;
        public bool UseSSL { get; set; }
    }
}
