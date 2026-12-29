using SampleCQRS.Application.Abstractions.Messaging;
using SampleCQRS.Core.Users;

namespace SampleCQRS.Application.Users.GetByUsername;

internal class GetUserByUsernameQueryHandler(
	IUserRepository userRepository) : IQueryHandler<GetUserByUsernameQuery, GetUserByUsernameResponse?>
{
	public async Task<GetUserByUsernameResponse?> Handle(GetUserByUsernameQuery query, CancellationToken cancellationToken)
	{
		var userInfo = await userRepository.GetByUsernameAsync(query.Username, cancellationToken).ConfigureAwait(false);

		return userInfo == null
			? null
			: new GetUserByUsernameResponse(
				Code: userInfo.Code,
				Username: userInfo.Username,
				Status: userInfo.Status,
				CreatedAt: userInfo.CreatedAt,
				UpdatedAt: userInfo.UpdatedAt,
				RegisteredAt: userInfo.RegisteredAt);
	}
}
