namespace SampleCQRS.InfrastructureTests;
public class SequentialGuidGeneratorTest
{
	[Fact]
	public async Task NewId()
	{
		var sut = new SampleCQRS.Infrastructure.SequentialGuidGenerator();
		using var tokenSource = new CancellationTokenSource();
		var guid = await sut.NewIdAsync(tokenSource.Token);
		Assert.NotEqual(Guid.Empty, guid);
	}
}
