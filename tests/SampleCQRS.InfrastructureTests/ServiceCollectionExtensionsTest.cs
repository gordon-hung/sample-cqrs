using CorrelationId.Abstractions;
using SampleCQRS.Core.Users;
using SampleCQRS.Infrastructure;
using SampleCQRS.Infrastructure.DependencyInjection;
using SampleCQRS.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace SampleCQRS.InfrastructureTests;

public class ServiceCollectionExtensionsTest
{
	[Fact]
	public void AddInfrastructure_RegistersTheImplementations()
	{
		using var provider = new ServiceCollection()
			.AddLogging()
			.AddInfrastructure((_, options) => options.UseInMemoryDatabase(nameof(ServiceCollectionExtensionsTest)))
			.BuildServiceProvider();
		using var scope = provider.CreateScope();

		Assert.IsType<UserRepository>(scope.ServiceProvider.GetRequiredService<IUserRepository>());
		Assert.IsType<UserCodeGenerator>(provider.GetRequiredService<IUserCodeGenerator>());
		Assert.IsType<PasswordHasher>(provider.GetRequiredService<IPasswordHasher>());
		Assert.IsType<SequentialGuidGenerator>(provider.GetRequiredService<ISequentialGuidGenerator>());
		Assert.IsType<CustomCorrelationIdProvider>(provider.GetRequiredService<ICorrelationIdProvider>());
	}
}
