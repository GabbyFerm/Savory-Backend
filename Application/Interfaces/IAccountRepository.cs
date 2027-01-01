using Domain.Entities;

namespace Application.Interfaces;

/// <summary>
/// Removes accounts from the database
/// </summary>
public interface IAccountRepository
{
    /// <summary>
    /// Deletes the user together with the user's recipes and own ingredients. Shared ingredients stay.
    /// Everything is deleted at once, or nothing if something goes wrong
    /// </summary>
    /// <returns>Paths to the recipe images, which are files and not stored in the database</returns>
    Task<IReadOnlyList<string>> DeleteWithContentAsync(ApplicationUser user);
}
