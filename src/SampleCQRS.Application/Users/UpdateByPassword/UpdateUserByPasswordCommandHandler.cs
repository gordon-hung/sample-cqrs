using SampleCQRS.Application.Abstractions.Messaging;
using SampleCQRS.Core.Users;
using SampleCQRS.Core.Users.Models;
using SampleCQRS.SharedKernel;

namespace SampleCQRS.Application.Users.UpdateByPassword;
internal class UpdateUserByPasswordCommandHandler(
	TimeProvider timeProvider,
	IPasswordHasher passwordHasher,
	IUserRepository userRepository) : ICommandHandler<UpdateUserByPasswordCommand>
{
	public async Task Handle(UpdateUserByPasswordCommand command, CancellationToken cancellationToken)
	{
		var user = await userRepository.GetByUsernameAsync(command.Username, cancellationToken).ConfigureAwait(false)
			?? throw new ArgumentException($"User with username '{command.Username}' does not exist.", nameof(command.Username));

		var passwordHash = passwordHasher.HashPassword(command.Password);

		var operationAt = timeProvider.GetUtcNow();

		await userRepository.UpdateByPasswordAsync(
			parameter: new UpdatedByPasswordParameter(
				Code: user.Code,
				Password: passwordHash,
				OperationAt: operationAt),
			cancellationToken: cancellationToken)
			.ConfigureAwait(false);
	}
}