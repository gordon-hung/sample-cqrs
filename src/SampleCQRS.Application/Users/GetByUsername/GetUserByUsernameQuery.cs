using SampleCQRS.Application.Abstractions.Messaging;

namespace SampleCQRS.Application.Users.GetByUsername;
public record GetUserByUsernameQuery(string Username) : IQuery<GetUserByUsernameResponse?>;
