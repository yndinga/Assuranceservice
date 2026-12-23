using AssuranceService.Application.Assurances.Commands;
using AssuranceService.Application.Common;
using AssuranceService.Domain.Constants;
using AssuranceService.Domain.Models;
using MassTransit;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace AssuranceService.Application.Tests;

public class SubmitAssuranceNumberingTests
{
    [Theory]
    [InlineData("42", "79")]
    [InlineData("66", "68")]
    public async Task SubmissionAssignsNumberBeforeReturningAndPreparingTheVisa(string before, string after)
    {
        var assurance = new Assurance { Id=Guid.NewGuid(), Partenaire="AAC", Etat=before, TypePartenaire="ASSUREUR", ImportateurNom="Import Test", TypeContrat="VOYAGE", DureeJours=30, GarantieId=Guid.NewGuid(), ModeDeTransport="AR", Voyage=new Voyage {Aerien=new Aerien {AeroportEmbarquementCode="PNR"}} };
        var repository = new Mock<IAssuranceRepository>();
        repository.Setup(r=>r.GetByIdAsync(assurance.Id)).ReturnsAsync(assurance);
        var documents = new Mock<IDocumentRepository>();
        documents.Setup(d=>d.ExistsByAssuranceIdAsync(assurance.Id,default)).ReturnsAsync(true);
        var primes = new Mock<IPrimeRepository>();
        primes.Setup(p=>p.GetByAssuranceIdAsync(assurance.Id)).ReturnsAsync(new[] {new Prime()});
        var numbers = new Mock<INumeroGeneratorService>();
        numbers.Setup(n=>n.AssignNumbersOnSubmissionAsync(assurance,It.IsAny<DateTime>(),default))
            .Callback<Assurance,DateTime,CancellationToken>((a,date,_)=> {
                Assert.Equal(DateTimeKind.Utc,date.Kind);
                Assert.Equal(after,a.Etat);
                a.NoPolice="AAC000001"+AssurancePolicyNumber.SubmissionDate(date);
                a.NumeroCert="000001"+AssurancePolicyNumber.CertificateDate(date);
            }).Returns(Task.CompletedTask);
        var handler = new SubmitAssuranceHandler(repository.Object,documents.Object,primes.Object,
            Mock.Of<IPublishEndpoint>(),NullLogger<SubmitAssuranceHandler>.Instance,Mock.Of<IDeclarationDossierClient>(),numbers.Object);
        var response = await handler.Handle(new SubmitAssuranceCommand {AssuranceId=assurance.Id},default);
        Assert.StartsWith("AAC000001",response.NoPolice);
        Assert.Equal(15,response.NoPolice.Length);
        Assert.Equal(12,response.NumeroCert.Length);
        Assert.Equal(assurance.NumeroCert,response.NumeroCert);
        Assert.Equal(after,response.Statut);
        repository.Verify(r=>r.AddVisaAssuranceAsync(It.Is<VisaAssurance>(v=>v.Organisation=="AAC" && !v.VisaOK)),Times.Once);
        repository.Verify(r=>r.UpdateAsync(It.IsAny<Assurance>()),Times.Never);
        numbers.Verify(n=>n.AssignNumbersOnSubmissionAsync(assurance,It.IsAny<DateTime>(),default),Times.Once);
    }

    [Fact]
    public async Task FailedSubmissionPrerequisitesDoNotConsumeANumber()
    {
        var assurance=new Assurance {Id=Guid.NewGuid(),Etat=StatutAssuranceCodes.Elabore,Partenaire="AAC"};
        var repository=new Mock<IAssuranceRepository>();
        repository.Setup(r=>r.GetByIdAsync(assurance.Id)).ReturnsAsync(assurance);
        var numbers=new Mock<INumeroGeneratorService>(MockBehavior.Strict);
        var handler=new SubmitAssuranceHandler(repository.Object,Mock.Of<IDocumentRepository>(),Mock.Of<IPrimeRepository>(),
            Mock.Of<IPublishEndpoint>(),NullLogger<SubmitAssuranceHandler>.Instance,Mock.Of<IDeclarationDossierClient>(),numbers.Object);
        await Assert.ThrowsAsync<InvalidOperationException>(()=>handler.Handle(new SubmitAssuranceCommand {AssuranceId=assurance.Id},default));
        numbers.VerifyNoOtherCalls();
    }
}
