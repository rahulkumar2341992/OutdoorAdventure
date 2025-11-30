namespace OutdoorAdventure.Application.DTOs
{
    public record RegisterUserRequest(string Name, string Email);
    public record RegisterUserResponse(Guid UserId);
}
