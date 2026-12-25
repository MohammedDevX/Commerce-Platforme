using Catalogue.Domaine.Common.Results;
using Microsoft.AspNetCore.Mvc;

namespace CommercePlatform.Api.src.Modules.Catalogue
{
    public static class ResultMappingExtensions
    {
        public static ActionResult ToActionResult(this Result result)
        {
            if (result.IsSuccess)
                return new NoContentResult();

            return MapError(result.Error);
        }

        public static ActionResult<T> ToActionResult<T>(this Result<T> result)
        {
            if (result.IsSuccess)
                return new ActionResult<T>(result.Value!);

            return new ActionResult<T>(MapError(result.Error));
        }

        private static ActionResult MapError(Error error)
        {
            var payload = new { error.Code, error.Message };

            if (error.Code.EndsWith(".NotFound", StringComparison.Ordinal))
                return new NotFoundObjectResult(payload);

            if (error.Code.Contains(".Conflict", StringComparison.Ordinal) ||
                error.Code.Contains(".Already", StringComparison.Ordinal) ||
                error.Code.Contains(".Inactive", StringComparison.Ordinal) ||
                error.Code.Contains(".MaxReached", StringComparison.Ordinal) ||
                error.Code.Contains("PrimaryCannotBeDeleted", StringComparison.Ordinal))
                return new ConflictObjectResult(payload);

            return new BadRequestObjectResult(payload);
        }
    }
}
