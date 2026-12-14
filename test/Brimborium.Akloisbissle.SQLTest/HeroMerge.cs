namespace Brimborium.Akloisbissle.SQLTest;

/// <summary>
/// [dbo].[HeroMerge]
/// </summary>
/// <param name="Source">Source - </param>
/// <param name="Filter">Filter - nvarchar(200)</param>
public partial record class HeroMerge (
    string? Source,
    string? Filter
);
