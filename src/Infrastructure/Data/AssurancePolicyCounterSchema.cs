namespace AssuranceService.Infrastructure.Data;

public static class AssurancePolicyCounterSchema
{
    public const string CreateSql = """
        IF OBJECT_ID(N'dbo.AssurancePolicyCounters', N'U') IS NULL
        BEGIN
            CREATE TABLE [dbo].[AssurancePolicyCounters](
                [InsurerPrefix] nvarchar(3) NOT NULL CONSTRAINT [PK_AssurancePolicyCounters] PRIMARY KEY,
                [LastValue] int NOT NULL,
                CONSTRAINT [CK_AssurancePolicyCounters_LastValue] CHECK ([LastValue] BETWEEN 0 AND 999999)
            );
        END
        """;
}
