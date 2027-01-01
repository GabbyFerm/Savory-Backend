namespace Application.Common.Models;

/// <summary>
/// Says why an operation failed. The API layer translates it to an HTTP status code
/// </summary>
public enum ErrorType
{
    /// <summary>The request can't be carried out as it was sent (400)</summary>
    BadRequest,

    /// <summary>The user isn't logged in, or the login details are wrong (401)</summary>
    Unauthorized,

    /// <summary>The user may see the thing, but isn't allowed to change it (403)</summary>
    Forbidden,

    /// <summary>The thing doesn't exist, or belongs to someone else (404)</summary>
    NotFound,

    /// <summary>The request clashes with something that exists, like a name that is taken (409)</summary>
    Conflict,

    /// <summary>The user has tried too many times and must wait (429)</summary>
    TooManyRequests
}
