using System.Text.Json;
using AssuranceService.Application.Common;
using AssuranceService.Domain.Models;
using AssuranceService.Infrastructure.Data;
using AssuranceService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Moq;
using Xunit;

namespace AssuranceService.Application.Tests;

public class RemoveNumeroAFITests
{
    private static AssuranceDbContext Context() => new(
        new DbContextOptionsBuilder<AssuranceDbContext>()
            .UseSqlServer("Server=unused;Database=SchemaChecks;Integrated Security=true;TrustServerCertificate=true")
            .Options, Mock.Of<ICurrentUserService>());

    [Fact]
    public void CurrentSchemaAndContractDoNotExposeNumeroAFI()
    {
        using var context = Context();
        var entity = context.Model.FindEntityType(typeof(Assurance))!;
        Assert.Null(entity.FindProperty("NumeroAFI"));
        Assert.DoesNotContain("NumeroAFI", context.Database.GenerateCreateScript());
        Assert.DoesNotContain("NumeroAFI", JsonSerializer.Serialize(new Assurance()));
        Assert.Null(typeof(AssuranceService.Application.DTOs.AssuranceDto).GetProperty("NumeroAFI"));
    }

    [Fact]
    public async Task CreatingDraftPreservesBusinessReferencesWithoutGeneratingAFI()
    {
        using var context = Context();
        var assurance = await new AssuranceRepository(context).CreateAsync(new Assurance
        { NoPolice = "POLICE-TEST", NumeroCert = "CERT-TEST" });
        Assert.NotEqual(Guid.Empty, assurance.Id);
        Assert.Equal("POLICE-TEST", assurance.NoPolice);
        Assert.Equal("CERT-TEST", assurance.NumeroCert);
        Assert.Equal(EntityState.Added, context.Entry(assurance).State);
    }

    [Fact]
    public void RemovalMigrationIsDiscoverableAndDropsOnlyAFIColumn()
    {
        using var context = Context();
        var migrations = context.GetService<IMigrationsAssembly>().Migrations.Keys.Order().ToArray();
        const string target = "20261221190000_RemoveNumeroAFI";
        Assert.Contains(target, migrations);
        var previous = migrations.Last(id => string.CompareOrdinal(id, target) < 0);
        var sql = context.GetService<IMigrator>().GenerateScript(previous, target);
        Assert.Contains("DROP COLUMN [NumeroAFI]", sql);
        Assert.Contains("DROP INDEX [IX_Assurances_NumeroAFI]", sql);
        Assert.DoesNotContain("DROP TABLE", sql);
        Assert.DoesNotContain("DROP COLUMN [NoPolice]", sql);
        Assert.DoesNotContain("DROP COLUMN [NumeroCert]", sql);
    }
}
