using Spectre.Console.Cli;

namespace SpaceEngineersRequirements.Infrastructure;

internal class TypeResolver : ITypeResolver, IDisposable
{
    private readonly IServiceProvider provider;

    public TypeResolver(IServiceProvider provider)
    {
        provider = provider ?? throw new ArgumentNullException(nameof(provider));
    }
    public void Dispose()
    {
        if (provider is IDisposable disposable)
            disposable.Dispose();
    }

    public object? Resolve(Type? type)
    {
        if (type == null)
            return null;

        return provider.GetService(type);
    }

}