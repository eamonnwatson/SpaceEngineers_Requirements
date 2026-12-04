using SpaceEngineers.Data.Entities;

namespace SpaceEngineers.Data.Shared;

public static class RefineryYield
{
    public const int MaxYieldModules = 4;

    // Each yield module multiplies refinery effectiveness by 2^(1/8); four modules give ~+41.4%.
    public static readonly decimal YieldModuleMultiplierPerModule = (decimal)Math.Pow(2, 1d / 8d);

    public static decimal GetModuleMultiplier(int yieldModules)
    {
        var modules = Math.Clamp(yieldModules, 0, MaxYieldModules);
        return (decimal)Math.Pow(2, modules / 8d);
    }

    public static decimal GetEfficiency(ProductionCubeBlock refinery, int yieldModules)
    {
        var baseEfficiency = refinery.MaterialEfficiency <= 0 ? 1m : refinery.MaterialEfficiency;
        return baseEfficiency * GetModuleMultiplier(yieldModules);
    }
}
