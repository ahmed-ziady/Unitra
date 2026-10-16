namespace Unitra.Application.Abstractions.Identity
{
    public interface ICurrentUser
    {
        Guid? UserId { get; }
        string? Email { get; }
        string? PhoneNumber { get; }
        IReadOnlyList<string> Roles { get; }
        bool IsAuthenticated { get; }
    }
}
