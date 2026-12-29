using SampleCQRS.Core.Users;

namespace SampleCQRS.WebApi.Models.Users;

public record GetUserByUsernameViewModel(
	string Code,
	string Username,
	UserStatus Status,
	DateTimeOffset CreatedAt,
	DateTimeOffset UpdatedAt,
	DateTimeOffset? RegisteredAt);