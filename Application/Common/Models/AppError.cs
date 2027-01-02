namespace Application.Common.Models;

/// <summary>
/// One thing that can go wrong, described both for programs and for people
/// </summary>
/// <param name="Code">Never changes, so the frontend can use it to show the message in another language</param>
/// <param name="Message">An English text, for clients that don't translate</param>
/// <param name="Type">Decides the HTTP status code</param>
public sealed record AppError(string Code, string Message, ErrorType Type = ErrorType.BadRequest)
{
    /// <summary>
    /// What the message is about, such as the name of an ingredient. The frontend puts it in its own text
    /// </summary>
    public IReadOnlyDictionary<string, object>? Values { get; init; }
}
