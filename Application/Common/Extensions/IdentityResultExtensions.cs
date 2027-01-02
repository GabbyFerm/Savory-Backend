using Application.Common.Errors;
using Application.Common.Models;
using Microsoft.AspNetCore.Identity;

namespace Application.Common.Extensions;

public static class IdentityResultExtensions
{
    /// <summary>
    /// Translates the first error from ASP.NET Identity to one of our own errors
    /// </summary>
    public static AppError ToAppError(this IdentityResult result)
    {
        var identityError = result.Errors.First();

        return identityError.Code switch
        {
            nameof(IdentityErrorDescriber.DuplicateUserName) => UserErrors.UserNameTaken,
            nameof(IdentityErrorDescriber.DuplicateEmail) => UserErrors.EmailTaken,
            nameof(IdentityErrorDescriber.InvalidUserName) => UserErrors.UserNameInvalid,
            nameof(IdentityErrorDescriber.PasswordMismatch) => UserErrors.WrongPassword,
            _ => UserErrors.NotSaved(identityError.Description)
        };
    }
}
