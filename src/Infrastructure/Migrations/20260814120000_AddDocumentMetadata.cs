using AssuranceService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssuranceService.Infrastructure.Migrations;

[DbContext(typeof(AssuranceDbContext))]
[Migration("20260814120000_AddDocumentMetadata")]
public partial class AddDocumentMetadata : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF COL_LENGTH(N'dbo.Documents', N'Date') IS NULL
                ALTER TABLE [dbo].[Documents] ADD [Date] datetime2(0) NULL;
            """);

        migrationBuilder.Sql("""
            IF COL_LENGTH(N'dbo.Documents', N'Reference') IS NULL
                ALTER TABLE [dbo].[Documents] ADD [Reference] nvarchar(100) NULL;
            """);

        // SQL Server compile chaque lot avant son exécution. L'UPDATE doit donc être
        // envoyé après les ALTER TABLE qui créent les colonnes.
        migrationBuilder.Sql("""
            UPDATE [dbo].[Documents]
            SET [Date] = COALESCE([Date], [CreerLe], SYSUTCDATETIME()),
                [Reference] = COALESCE(NULLIF(LTRIM(RTRIM([Reference])), N''), CONCAT(N'DOC-', REPLACE(CONVERT(nvarchar(36), [Id]), N'-', N'')));
            """);

        migrationBuilder.Sql("""
            IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Documents]') AND name = N'Date' AND is_nullable = 1)
                ALTER TABLE [dbo].[Documents] ALTER COLUMN [Date] datetime2(0) NOT NULL;
            """);

        migrationBuilder.Sql("""
            IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Documents]') AND name = N'Reference' AND is_nullable = 1)
                ALTER TABLE [dbo].[Documents] ALTER COLUMN [Reference] nvarchar(100) NOT NULL;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "Date", table: "Documents");
        migrationBuilder.DropColumn(name: "Reference", table: "Documents");
    }
}
