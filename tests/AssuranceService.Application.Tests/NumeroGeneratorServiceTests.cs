using AssuranceService.Application.Common;
using AssuranceService.Application.Services;
using AssuranceService.Domain.Models;
using Moq;
using Xunit;

namespace AssuranceService.Application.Tests;

public class NumeroGeneratorServiceTests
{
    [Fact]
    public async Task SubmissionUsesTheInsurerShortCodeAndSubmissionTime()
    {
        var repository = new Mock<IAssuranceRepository>();
        var partenaires = new Mock<IPartenaireService>();
        partenaires.Setup(p => p.GetOrganisationAsync("SEG2600001BZV"))
            .ReturnsAsync(new OrganisationDto { Code="SEG2600001BZV", Sigle="AAC" });
        var assurance = new Assurance { Id=Guid.NewGuid(), Partenaire="SEG2600001BZV" };
        var submitted = new DateTime(2026,9,11,23,30,0,DateTimeKind.Utc);
        await new NumeroGeneratorService(repository.Object, partenaires.Object)
            .AssignNumbersOnSubmissionAsync(assurance, submitted, default);
        repository.Verify(r => r.AssignNumbersAndSaveAsync(assurance,"AAC",submitted,default), Times.Once);
        repository.Verify(r => r.GetAllAsync(), Times.Never);
        Assert.Equal("120926", AssurancePolicyNumber.SubmissionDate(submitted));
    }

    [Fact]
    public async Task ResubmissionPreservesExistingNumberWithoutNewInsurerLookup()
    {
        var repository = new Mock<IAssuranceRepository>();
        var partenaires = new Mock<IPartenaireService>(MockBehavior.Strict);
        var assurance = new Assurance { Id=Guid.NewGuid(), Partenaire="SEG-CHANGED", NoPolice="AAC000001120926" };
        var submitted = DateTime.UtcNow;
        await new NumeroGeneratorService(repository.Object, partenaires.Object)
            .AssignNumbersOnSubmissionAsync(assurance,submitted,default);
        repository.Verify(r => r.AssignNumbersAndSaveAsync(assurance,null,submitted,default),Times.Once);
        Assert.Equal("AAC000001120926",assurance.NoPolice);
    }

    [Fact]
    public async Task MissingShortCodeDoesNotUseSEGAsAnInsurerPrefix()
    {
        var repository = new Mock<IAssuranceRepository>();
        var partenaires = new Mock<IPartenaireService>();
        var assurance = new Assurance { Id=Guid.NewGuid(), Partenaire="SEG2600001BZV" };
        await Assert.ThrowsAsync<InvalidOperationException>(() => new NumeroGeneratorService(repository.Object,partenaires.Object)
            .AssignNumbersOnSubmissionAsync(assurance,DateTime.UtcNow,default));
        repository.Verify(r => r.AssignNumbersAndSaveAsync(It.IsAny<Assurance>(),It.IsAny<string>(),It.IsAny<DateTime>(),It.IsAny<CancellationToken>()),Times.Never);
    }

    [Theory]
    [InlineData("aac","AAC")]
    [InlineData("AMC","AMC")]
    public async Task DirectLegacyInsurerCodesRemainSupported(string input,string expected)
    {
        var repository = new Mock<IAssuranceRepository>();
        var assurance = new Assurance { Id=Guid.NewGuid(),Partenaire=input };
        var submitted=DateTime.UtcNow;
        await new NumeroGeneratorService(repository.Object,Mock.Of<IPartenaireService>())
            .AssignNumbersOnSubmissionAsync(assurance,submitted,default);
        repository.Verify(r=>r.AssignNumbersAndSaveAsync(assurance,expected,submitted,default),Times.Once);
    }

    [Theory]
    [InlineData("aac assurances")]
    [InlineData("SEG2600001BZV")]
    [InlineData("AA")]
    public void PrefixIsNeverInventedByTruncatingAnOrganisationNameOrCode(string input) =>
        Assert.Throws<InvalidOperationException>(()=>AssurancePolicyNumber.Prefix(input));
}
