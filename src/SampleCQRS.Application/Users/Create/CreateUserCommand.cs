using SampleCQRS.Application.Abstractions.Messaging;

namespace SampleCQRS.Application.Users.Create;
public record CreateUserCommand(
	string Username,
	string Password) : ICommand<CreateUserResponse>;
