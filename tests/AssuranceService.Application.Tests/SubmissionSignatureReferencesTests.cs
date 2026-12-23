using AssuranceService.Application.Assurances.Commands;
using AssuranceService.Application.Common;
using AssuranceService.Domain.Models;
using MassTransit;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
namespace AssuranceService.Application.Tests;
public class SubmissionSignatureReferencesTests
{
    [Fact]
    public async Task SignaturePreservesBothSubmissionNumbers()
    {
        var a = new Assurance { Id=Guid.NewGuid(), Etat="79", Partenaire="AAC", NoPolice="AAC000001120926", NumeroCert="000001260912", DureeJours=30 };
        a.Visas.Add(new VisaAssurance { Id=Guid.NewGuid(), AssuranceId=a.Id, TypePartenaire="ASSUREUR", Organisation="AAC" });
        var repository=new Mock<IAssuranceRepository>();
        repository.Setup(r=>r.GetByIdAsync(a.Id)).ReturnsAsync(a);
        var numbers=new Mock<INumeroGeneratorService>(MockBehavior.Strict);
        var handler=new SignerAssuranceHandler(repository.Object,numbers.Object,Mock.Of<IPublishEndpoint>(),NullLogger<SignerAssuranceHandler>.Instance,Mock.Of<ICurrentUserService>());
        await handler.Handle(new SignerAssuranceCommand {AssuranceId=a.Id,Organisation="AAC",TypePartenaire="ASSUREUR",Decision="50"},default);
        Assert.Equal("AAC000001120926",a.NoPolice);
        Assert.Equal("000001260912",a.NumeroCert);
        Assert.Equal("50",a.Etat);
        numbers.VerifyNoOtherCalls();
    }
    [Fact]
    public void BothDatesUseTheSameCongoSubmissionDay()
    {
        var date=new DateTime(2026,9,11,23,30,0,DateTimeKind.Utc);
        Assert.Equal("120926",AssurancePolicyNumber.SubmissionDate(date));
        Assert.Equal("260912",AssurancePolicyNumber.CertificateDate(date));
    }
}
