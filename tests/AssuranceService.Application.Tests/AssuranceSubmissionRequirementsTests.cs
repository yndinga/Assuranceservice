using AssuranceService.Domain.Models;
using AssuranceService.Application.Assurances.Commands;
using AssuranceService.Application.Common;
using MassTransit;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
namespace AssuranceService.Application.Tests;
public class AssuranceSubmissionRequirementsTests
{
    private static Assurance Valid()=>new() {Id=Guid.NewGuid(),Etat="42",ImportateurNom="Test",Partenaire="AAC",TypeContrat="VOYAGE",DureeJours=30,GarantieId=Guid.NewGuid(),ModeDeTransport="AR",Voyage=new Voyage {Aerien=new Aerien {AeroportEmbarquementCode="PNR"}}};
    [Theory]
    [InlineData("importateur")][InlineData("assureur")][InlineData("contrat")][InlineData("duree")][InlineData("garantie")][InlineData("mode")][InlineData("embarquement")]
    public void MissingRequiredDataBlocksSubmission(string field)
    {
        var a=Valid();
        switch(field) {
            case "importateur":a.ImportateurNom=" ";break;
            case "assureur":a.Partenaire=null;break;
            case "contrat":a.TypeContrat="";break;
            case "duree":a.DureeJours=0;break;
            case "garantie":a.GarantieId=Guid.Empty;break;
            case "mode":a.ModeDeTransport="MULTI";break;
            case "embarquement":a.Voyage=null;break;
        }
        Assert.Throws<InvalidOperationException>(()=>AssuranceSubmissionRequirements.Validate(a));
    }
    [Fact]
    public void CompleteDataPasses()=>AssuranceSubmissionRequirements.Validate(Valid());
    [Fact]
    public async Task NoAttachmentBlocksBeforeNumberingAndVisaCreation()
    {
        var a=Valid();var repo=new Mock<IAssuranceRepository>();repo.Setup(r=>r.GetByIdAsync(a.Id)).ReturnsAsync(a);
        var numbers=new Mock<INumeroGeneratorService>(MockBehavior.Strict);
        var handler=new SubmitAssuranceHandler(repo.Object,Mock.Of<IDocumentRepository>(),Mock.Of<IPrimeRepository>(),Mock.Of<IPublishEndpoint>(),NullLogger<SubmitAssuranceHandler>.Instance,Mock.Of<IDeclarationDossierClient>(),numbers.Object);
        var e=await Assert.ThrowsAsync<InvalidOperationException>(()=>handler.Handle(new SubmitAssuranceCommand {AssuranceId=a.Id},default));
        Assert.Contains("fichier joint",e.Message);Assert.Equal("42",a.Etat);
        numbers.VerifyNoOtherCalls();repo.Verify(r=>r.AddVisaAssuranceAsync(It.IsAny<VisaAssurance>()),Times.Never);
    }
}
