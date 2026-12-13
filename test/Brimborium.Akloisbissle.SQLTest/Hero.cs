namespace Brimborium.Akloisbissle.SQLTest;

/// <summary>
/// [dbo].[Hero]
/// </summary>
/// <param name="Id">Id - uniqueidentifier</param>
/// <param name="Name">Name - nvarchar(200)</param>
/// <param name="Age">Age - int</param>
/// <param name="Address">Address - nvarchar(max)</param>
/// <param name="CreatedAt">CreatedAt - datetimeoffset</param>
/// <param name="CreatedBy">CreatedBy - nvarchar(100)</param>
/// <param name="ModifiedAt">ModifiedAt - datetimeoffset</param>
/// <param name="ModifiedBy">ModifiedBy - nvarchar(100)</param>
/// <param name="EntityVersion">EntityVersion - timestamp</param>
public partial record class Hero (
    global::System.Guid Id,
    string Name,
    int? Age,
    string? Address,
    global::System.DateTimeOffset CreatedAt,
    string CreatedBy,
    global::System.DateTimeOffset ModifiedAt,
    string ModifiedBy,
    long? EntityVersion
);
