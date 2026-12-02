namespace SpaceEngineers.Persistence.Views;

internal static class ViewDefinitions
{
    // Component order is not persisted; rowid (insertion order) is used to match CriticalComponentIndex.
    public const string BlockComponents = """
        CREATE VIEW IF NOT EXISTS vw_BlockComponents AS
        SELECT cb.Id AS BlockId,
               cb.DisplayName AS BlockName,
               cb.SubTypeId AS BlockSubTypeId,
               cb.CubeSize,
               pi.Id AS ComponentId,
               pi.DisplayName AS ComponentName,
               li.Quantity,
               CASE WHEN li.Position = cb.CriticalComponentIndex THEN 1 ELSE 0 END AS IsCritical
        FROM (SELECT Id, CubeBlockId, ComponentId, Quantity,
                     ROW_NUMBER() OVER (PARTITION BY CubeBlockId ORDER BY rowid) - 1 AS Position
              FROM PhysicalItemListItems
              WHERE CubeBlockId IS NOT NULL) li
        JOIN CubeBlocks cb ON cb.Id = li.CubeBlockId
        JOIN PhysicalItems pi ON pi.Id = li.ComponentId;
        """;

    public const string BlueprintRecipes = """
        CREATE VIEW IF NOT EXISTS vw_BlueprintRecipes AS
        SELECT b.Id AS BlueprintId, b.DisplayName AS BlueprintName, b.SubTypeId AS BlueprintSubTypeId,
               b.BaseProductionTimeInSeconds, 'Input' AS Direction,
               pi.Id AS ItemId, pi.DisplayName AS ItemName, pi.TypeId AS ItemTypeId, li.Quantity
        FROM Blueprints b
        JOIN PhysicalItemListItems li ON li.PrerequisiteBlueprintId = b.Id
        JOIN PhysicalItems pi ON pi.Id = li.ComponentId
        UNION ALL
        SELECT b.Id, b.DisplayName, b.SubTypeId,
               b.BaseProductionTimeInSeconds, 'Output',
               pi.Id, pi.DisplayName, pi.TypeId, li.Quantity
        FROM Blueprints b
        JOIN PhysicalItemListItems li ON li.ResultBlueprintId = b.Id
        JOIN PhysicalItems pi ON pi.Id = li.ComponentId;
        """;

    public const string ProducerBlueprints = """
        CREATE VIEW IF NOT EXISTS vw_ProducerBlueprints AS
        SELECT cb.Id AS ProducerId, cb.DisplayName AS ProducerName, cb.CubeSize,
               cb.RefineSpeed, cb.MaterialEfficiency,
               b.Id AS BlueprintId, b.DisplayName AS BlueprintName, b.BaseProductionTimeInSeconds,
               pi.Id AS OutputItemId, pi.DisplayName AS OutputItemName, li.Quantity AS OutputQuantity
        FROM ProductionCubeBlockBlueprints j
        JOIN CubeBlocks cb ON cb.Id = j.ProductionCubeBlockId
        JOIN Blueprints b ON b.Id = j.BlueprintId
        JOIN PhysicalItemListItems li ON li.ResultBlueprintId = b.Id
        JOIN PhysicalItems pi ON pi.Id = li.ComponentId;
        """;

    public const string BlockTotals = """
        CREATE VIEW IF NOT EXISTS vw_BlockTotals AS
        SELECT cb.Id AS BlockId, cb.DisplayName AS BlockName, cb.SubTypeId, cb.CubeSize,
               cb.PCU, cb.BuildTimeSeconds,
               COUNT(li.Id) AS DistinctComponents,
               CAST(COALESCE(SUM(CAST(li.Quantity AS REAL)), 0) AS REAL) AS TotalComponentCount,
               CAST(COALESCE(SUM(CAST(li.Quantity AS REAL) * CAST(pi.Mass AS REAL)), 0) AS REAL) AS TotalMass,
               CAST(COALESCE(SUM(CAST(li.Quantity AS REAL) * CAST(pi.Volume AS REAL)), 0) AS REAL) AS TotalVolume
        FROM CubeBlocks cb
        LEFT JOIN PhysicalItemListItems li ON li.CubeBlockId = cb.Id
        LEFT JOIN PhysicalItems pi ON pi.Id = li.ComponentId
        GROUP BY cb.Id, cb.DisplayName, cb.SubTypeId, cb.CubeSize, cb.PCU, cb.BuildTimeSeconds;
        """;

    public const string ComponentToIngot = """
        CREATE VIEW IF NOT EXISTS vw_ComponentToIngot AS
        SELECT oi.Id AS ComponentId, oi.DisplayName AS ComponentName, oi.TypeId AS ComponentTypeId,
               b.Id AS BlueprintId, b.DisplayName AS BlueprintName,
               CAST(r.Quantity AS REAL) AS OutputQuantity,
               ii.Id AS IngredientId, ii.DisplayName AS IngredientName, ii.TypeId AS IngredientTypeId,
               CAST(p.Quantity AS REAL) AS IngredientQuantity,
               CAST(p.Quantity AS REAL) / CAST(r.Quantity AS REAL) AS IngredientPerUnit
        FROM Blueprints b
        JOIN PhysicalItemListItems r ON r.ResultBlueprintId = b.Id
        JOIN PhysicalItems oi ON oi.Id = r.ComponentId
        JOIN PhysicalItemListItems p ON p.PrerequisiteBlueprintId = b.Id
        JOIN PhysicalItems ii ON ii.Id = p.ComponentId;
        """;

    public const string ItemUsage = """
        CREATE VIEW IF NOT EXISTS vw_ItemUsage AS
        SELECT pi.Id AS ItemId, pi.DisplayName AS ItemName, pi.TypeId, pi.SubTypeId,
               (SELECT COUNT(DISTINCT li.CubeBlockId) FROM PhysicalItemListItems li
                 WHERE li.ComponentId = pi.Id AND li.CubeBlockId IS NOT NULL) AS UsedInBlocks,
               (SELECT COUNT(DISTINCT li.PrerequisiteBlueprintId) FROM PhysicalItemListItems li
                 WHERE li.ComponentId = pi.Id AND li.PrerequisiteBlueprintId IS NOT NULL) AS UsedAsInputInBlueprints,
               (SELECT COUNT(DISTINCT li.ResultBlueprintId) FROM PhysicalItemListItems li
                 WHERE li.ComponentId = pi.Id AND li.ResultBlueprintId IS NOT NULL) AS ProducedByBlueprints
        FROM PhysicalItems pi;
        """;

    public static readonly IReadOnlyList<string> All =
    [
        BlockComponents,
        BlueprintRecipes,
        ProducerBlueprints,
        BlockTotals,
        ComponentToIngot,
        ItemUsage
    ];
}
