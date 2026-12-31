using Catalogue.Domaine.Enums;
using Microsoft.AspNetCore.Mvc;

namespace CommercePlatform.Api.Extensions
{
    public static class ResultExtensions
    {
        /// <summary>
        /// This class is an extension of every class inherits from ControllerBase and ToProblem() is a 
        /// method who map the result error into http response, to let the controller mush cleaner with 
        /// out repeating the the map logique in every entrypoint
        /// </summary>
        /// <returns>
        /// Wrap the error in problem details with status code title and error type
        /// </returns>
        public static ActionResult ToProblem(this ControllerBase controller, Error error)
        {
            var statusCode = error.Type switch
            {
                ErrorType.Validation => StatusCodes.Status422UnprocessableEntity,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError
            };

            return controller.Problem(title: error.Message, type: error.Code, statusCode: statusCode);
        }
    }
}
