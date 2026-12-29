using SampleCQRS.Application.Abstractions.Messaging;

namespace SampleCQRS.Application.Users.UpdateByStatusDelete;
public record UpdateUserByStatusDeleteCommand(
	string Username) : ICommand;
