using AssuranceService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AssuranceService.Infrastructure.Migrations;

[DbContext(typeof(AssuranceDbContext))]
[Migration("20261222170000_AddAssurancePolicyCounters")]
public class AddAssurancePolicyCounters : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql(AssurancePolicyCounterSchema.CreateSql);
    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropTable("AssurancePolicyCounters");
}
