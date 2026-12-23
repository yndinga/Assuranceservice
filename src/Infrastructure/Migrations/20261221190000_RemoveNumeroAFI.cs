using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssuranceService.Infrastructure.Migrations;

public partial class RemoveNumeroAFI : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        IF COL_LENGTH(N'dbo.Assurances', N'NumeroAFI') IS NOT NULL
        BEGIN
            IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Assurances') AND name = N'IX_Assurances_NumeroAFI')
                DROP INDEX [IX_Assurances_NumeroAFI] ON [dbo].[Assurances];
            DECLARE @constraint sysname;
            SELECT @constraint = dc.name
            FROM sys.default_constraints dc
            JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
            WHERE dc.parent_object_id = OBJECT_ID(N'dbo.Assurances') AND c.name = N'NumeroAFI';
            IF @constraint IS NOT NULL
            BEGIN
                DECLARE @dropDefault nvarchar(max) = N'ALTER TABLE [dbo].[Assurances] DROP CONSTRAINT ' + QUOTENAME(@constraint);
                EXEC sys.sp_executesql @dropDefault;
            END
            ALTER TABLE [dbo].[Assurances] DROP COLUMN [NumeroAFI];
        END
        """);

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(name: "NumeroAFI", table: "Assurances", type: "nvarchar(50)", maxLength: 50, nullable: true);
        migrationBuilder.Sql("""
            UPDATE [dbo].[Assurances]
            SET [NumeroAFI] = UPPER(CONCAT(N'AFI-', REPLACE(CONVERT(nvarchar(36), [Id]), N'-', N'')));
            """);
        migrationBuilder.AlterColumn<string>(name: "NumeroAFI", table: "Assurances", type: "nvarchar(50)", maxLength: 50,
            nullable: false, oldClrType: typeof(string), oldType: "nvarchar(50)", oldMaxLength: 50, oldNullable: true);
        migrationBuilder.CreateIndex(name: "IX_Assurances_NumeroAFI", table: "Assurances", column: "NumeroAFI", unique: true);
    }
}
