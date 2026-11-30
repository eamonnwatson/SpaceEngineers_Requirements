using Microsoft.Extensions.DependencyInjection;
using Spectre.Console.Cli;

namespace SpaceEngineersRequirements.Infrastructure;

internal sealed class TypeResolver : ITypeResolver, IDisposable
{
	private readonly ServiceProvider provider;
	private readonly IServiceScope scope;

	public TypeResolver(ServiceProvider provider)
	{
		this.provider = provider ?? throw new ArgumentNullException(nameof(provider));
		scope = provider.CreateScope();
	}

	public void Dispose()
	{
		scope.Dispose();
		provider.Dispose();
	}

	public object? Resolve(Type? type)
	{
		if (type == null)
			return null;

		return scope.ServiceProvider.GetService(type);
	}
}
