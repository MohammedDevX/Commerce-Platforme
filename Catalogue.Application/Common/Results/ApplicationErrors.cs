namespace Catalogue.Application.Common.Results
{
    public static class ApplicationErrors
    {
        public static Error NotFound(string entity, object key) =>
            new($"{entity}.NotFound", $"{entity} with key {key} not found");

        public static Error Validation(string code, string message) =>
            new(code, message);

        public static Error Conflict(string code, string message) =>
            new(code, message);
    }
}
