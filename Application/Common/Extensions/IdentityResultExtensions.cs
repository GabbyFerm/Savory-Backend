using Application.Common.Models;
using Microsoft.AspNetCore.Identity;

namespace Application.Common.Extensions;

public static class IdentityResultExtensions
{
    /// <summary>
    /// A taken username or email is a conflict. Everything else is a bad request, such as a weak password
    /// </summary>
    public static ErrorType GetErrorType(this IdentityResult result)
    {
        var isDuplicate = result.Errors.Any(error =>
            error.Code is nameof(IdentityErrorDescriber.DuplicateUserName)
                or nameof(IdentityErrorDescriber.DuplicateEmail));

        return isDuplicate ? ErrorType.Conflict : ErrorType.BadRequest;
    }
}
