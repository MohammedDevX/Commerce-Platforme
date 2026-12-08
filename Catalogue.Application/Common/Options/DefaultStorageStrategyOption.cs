namespace Catalogue.Application.Common.Options
{
    public sealed class DefaultStorageStrategyOption
    {
        public const string SectionName = "DefaultStorageStrategy";

        public string Strategy { get; set; } = string.Empty;
    }
}
