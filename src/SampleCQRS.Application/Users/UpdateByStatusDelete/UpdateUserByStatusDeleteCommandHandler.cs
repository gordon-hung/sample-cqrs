using SampleCQRS.Application.Abstractions.Messaging;
using SampleCQRS.Core.Users;
using SampleCQRS.Core.Users.Models;

namespace SampleCQRS.Application.Users.UpdateByStatusDelete;
internal class UpdateUserByStatusDeleteCommandHandler(
	TimeProvider timeProvider,
	IUserRepository userRepository) : ICommandHandler<UpdateUserByStatusDeleteCommand>
{
	public async Task Handle(UpdateUserByStatusDeleteCommand command, CancellationToken cancellationToken)
	{
		var user = await userRepository.GetByUsernameAsync(command.Username, cancellationToken).ConfigureAwait(false)
			?? throw new ArgumentException($"User with username '{command.Username}' does not exist.", nameof(command.Username));


		if (user.Status == UserStatus.Deleted)
		{
			throw new InvalidOperationException($"User with username '{command.Username}' is already deleted.");
		}

		var operationAt = timeProvider.GetUtcNow();

		await userRepository.DeleteAsync(
			parameter: new DeleteParameter(
				Code: user.Code,
				OperationAt: operationAt),
			cancellationToken: cancellationToken)
			.ConfigureAwait(false);
	}
}