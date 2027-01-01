using Application.DTOs;
using Domain.Entities;

namespace Application.Common.Mappings;

/// <summary>
/// Turns users into the objects that the API sends out
/// </summary>
public static class UserMappings
{
    /// <summary>
    /// Only copies what the user may see, so the password hash and the refresh token never leave the API
    /// </summary>
    public static UserProfileDto ToDto(this ApplicationUser user) => new()
    {
        Id = user.Id,
        // Identity allows empty values here, but every Savory user has a name and an email
        UserName = user.UserName!,
        Email = user.Email!,
        AvatarColor = user.AvatarColor
    };
}
