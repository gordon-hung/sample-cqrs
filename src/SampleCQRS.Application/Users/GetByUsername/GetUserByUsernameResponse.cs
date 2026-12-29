using SampleCQRS.Core.Users;

namespace SampleCQRS.Application.Users.GetByUsername;
public record GetUserByUsernameResponse(
	string Code,
	string Username,
	UserStatus Status,
	DateTimeOffset CreatedAt,
	DateTimeOffset UpdatedAt,
	DateTimeOffset? RegisteredAt);
