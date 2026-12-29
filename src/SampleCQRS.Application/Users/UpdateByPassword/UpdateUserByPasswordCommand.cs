using SampleCQRS.Application.Abstractions.Messaging;

namespace SampleCQRS.Application.Users.UpdateByPassword;
public record UpdateUserByPasswordCommand(
	string Username,
	string Password) : ICommand;
