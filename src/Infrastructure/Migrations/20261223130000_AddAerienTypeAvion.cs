using AssuranceService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace AssuranceService.Infrastructure.Migrations;
[DbContext(typeof(AssuranceDbContext))]
[Migration("20261223130000_AddAerienTypeAvion")]
public class AddAerienTypeAvion : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("IF COL_LENGTH(N'dbo.Aeriens',N'TypeAvion') IS NULL ALTER TABLE [dbo].[Aeriens] ADD [TypeAvion] nvarchar(100) NULL;");
    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropColumn(name:"TypeAvion",table:"Aeriens");
}
