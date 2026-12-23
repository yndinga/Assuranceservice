using AssuranceService.Application.DTOs;
using AssuranceService.Application.Common;
using AssuranceService.Domain.Models;
using AssuranceService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
namespace AssuranceService.Application.Tests;
public class AircraftTypeMappingTests
{
    [Fact]
    public void AircraftTypeHasItsOwnColumnAndIsReturnedInDetail()
    {
        using var db=new AssuranceDbContext(new DbContextOptionsBuilder<AssuranceDbContext>().UseSqlServer("Server=unused;Database=SchemaChecks;Integrated Security=true;TrustServerCertificate=true").Options,Mock.Of<ICurrentUserService>());
        var property=db.Model.FindEntityType(typeof(Aerien))!.FindProperty(nameof(Aerien.TypeAvion));
        Assert.NotNull(property);Assert.Equal(100,property.GetMaxLength());
        var a=new Assurance {Voyage=new Voyage {Aerien=new Aerien {TypeAvion="Cargo"}}};
        Assert.Equal("Cargo",a.ToDetailDto().TypeAvion);
        Assert.Null(a.ToDetailDto().TypeNavire);
    }
}
