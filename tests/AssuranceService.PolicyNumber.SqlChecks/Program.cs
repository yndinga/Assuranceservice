using AssuranceService.Application.Common;
using AssuranceService.Domain.Models;
using AssuranceService.Infrastructure.Data;
using AssuranceService.Infrastructure.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

if(args.Length!=1 || !args[0].StartsWith("GuotPolicyChecks_",StringComparison.Ordinal) ||
    !Guid.TryParseExact(args[0]["GuotPolicyChecks_".Length..],"N",out _))
    throw new ArgumentException("Instance LocalDB isolee GuotPolicyChecks_<GUID N> requise.");
var name=args[0];
var options=new DbContextOptionsBuilder<AssuranceDbContext>().UseSqlServer(new SqlConnectionStringBuilder {
    DataSource=@"(localdb)\"+name,InitialCatalog=name,IntegratedSecurity=true,Encrypt=false }.ConnectionString).Options;
AssuranceDbContext Context()=>new(options,new User());
var date=new DateTime(2026,9,11,23,30,0,DateTimeKind.Utc);
void Check(bool valid,string label){if(!valid)throw new Exception(label);Console.WriteLine("PASS "+label);}
Assurance Draft(string prefix)=>new(){Id=Guid.NewGuid(),Partenaire=prefix,Etat="42",ImportateurNIU="TEST"};
async Task<string> Submit(Guid id,string? prefix)
{
    await using var db=Context();
    var a=await db.Assurances.SingleAsync(a=>a.Id==id);a.Etat=a.Etat=="66"?"68":"79";
    db.VisaAssurances.Add(new VisaAssurance {Id=Guid.NewGuid(),AssuranceId=id,Organisation=prefix??"AAC",TypePartenaire="ASSUREUR"});
    await new AssuranceRepository(db).AssignNumbersAndSaveAsync(a,prefix,date,default);
    return a.NoPolice!;
}
await using var setup=Context();
if(await setup.Database.CanConnectAsync())throw new Exception("Base deja existante ; aucune modification.");
await setup.Database.EnsureCreatedAsync();
try
{
    await setup.Database.ExecuteSqlRawAsync(AssurancePolicyCounterSchema.CreateSql);
    var oldAac=Draft("AAC");oldAac.Etat="50";oldAac.NoPolice="AAC000005120926";
    var oldAmc=Draft("AMC");oldAmc.Etat="50";oldAmc.NoPolice="AMC100017250723";
    var drafts=Enumerable.Range(0,12).Select(_=>Draft("AAC")).ToArray();
    var amc=Draft("AMC");var sun=Draft("SUN");
    setup.AddRange(oldAac,oldAmc,amc,sun);setup.AddRange(drafts);await setup.SaveChangesAsync();
    var numbers=await Task.WhenAll(drafts.Select(a=>Submit(a.Id,"AAC")));
    Check(numbers.Distinct().Count()==12,"12 soumissions paralleles sans doublon");
    string? certificateBefore;
    await using(var db=Context())
    {
        var certificates=await db.Assurances.Where(a=>drafts.Select(d=>d.Id).Contains(a.Id)).Select(a=>a.NumeroCert).ToArrayAsync();
        Check(certificates.Distinct().Count()==12 && certificates.All(n=>n is not null && n.EndsWith("260912")),"12 certificats distincts attribues au meme jour de soumission");
        certificateBefore=await db.Assurances.Where(a=>a.Id==drafts[0].Id).Select(a=>a.NumeroCert).SingleAsync();
    }
    Check(numbers.Select(n=>int.Parse(n.Substring(3,6))).Order().SequenceEqual(Enumerable.Range(6,12)),"Reprise du seul compteur AAC");
    Check(numbers.All(n=>n.EndsWith("120926")),"Date de soumission Congo");
    Check(await Submit(amc.Id,"AMC")=="AMC100018120926","Compteur AMC independant");
    Check(await Submit(sun.Id,"SUN")=="SUN000001120926","Nouvel assureur a 000001");
    await using(var db=Context()) {var a=await db.Assurances.SingleAsync(a=>a.Id==drafts[0].Id);a.Etat="66";await db.SaveChangesAsync();}
    Check(await Submit(drafts[0].Id,null)==numbers[0],"Resoumission conserve numero et date");
    await using(var db=Context())
        Check(await db.Assurances.Where(a=>a.Id==drafts[0].Id).Select(a=>a.NumeroCert).SingleAsync()==certificateBefore,"Resoumission conserve certificat");
    try{await Submit(drafts[0].Id,"AAC");throw new Exception("Double soumission acceptee");}
    catch(SqlException e) when(e.Number==50003){Console.WriteLine("PASS double soumission refusee");}
    var failed=Draft("ERR");setup.Add(failed);await setup.SaveChangesAsync();
    await using(var db=Context())
    {
        var a=await db.Assurances.SingleAsync(a=>a.Id==failed.Id);a.Etat="79";a.ImportateurNIU=new string('X',300);
        try{await new AssuranceRepository(db).AssignNumbersAndSaveAsync(a,"ERR",date,default);throw new Exception("Ecriture invalide acceptee");}
        catch(DbUpdateException){Console.WriteLine("PASS echec SQL provoque pour test rollback");}
    }
    Check(await Submit(failed.Id,"ERR")=="ERR000001120926","Rollback du compteur et de l assurance");
    var max=Draft("MAX");max.Etat="50";max.NoPolice="MAX999999120926";
    var overflow=Draft("MAX");setup.AddRange(max,overflow);await setup.SaveChangesAsync();
    try{await Submit(overflow.Id,"MAX");throw new Exception("Compteur epuise accepte");}
    catch(SqlException e) when(e.Number==50005){Console.WriteLine("PASS epuisement refuse sans reutilisation");}
    await using(var db=Context())
    {
        Check(await db.Assurances.Where(a=>a.Id==overflow.Id).Select(a=>a.NoPolice).SingleAsync()==null,"Aucune police apres epuisement");
        Check(await db.VisaAssurances.Where(v=>drafts.Select(a=>a.Id).Contains(v.AssuranceId)).AllAsync(v=>v.CreerPar=="SQL-TEST"),"Audit des visas conserve");
    }
}
finally{await setup.Database.EnsureDeletedAsync();}

sealed class User:ICurrentUserService
{
    public string UserName=>"SQL-TEST";
    public string OrganisationCode=>"TEST";
    public string OrganisationType=>"IMPORTATEUR";
}
