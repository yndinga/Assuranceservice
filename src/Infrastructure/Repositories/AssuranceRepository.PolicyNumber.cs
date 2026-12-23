using System.Data;
using AssuranceService.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AssuranceService.Infrastructure.Repositories;

public partial class AssuranceRepository
{
    public async Task AssignNumbersAndSaveAsync(Assurance assurance, string? prefix, DateTime submittedAtUtc,
        CancellationToken cancellationToken)
    {
        if (prefix is not null) prefix = AssurancePolicyNumber.Prefix(prefix);
        var date = AssurancePolicyNumber.SubmissionDate(submittedAtUtc);
        await _context.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            await using var command = _context.Database.GetDbConnection().CreateCommand();
            command.Transaction = transaction.GetDbTransaction();
            command.CommandTimeout = 30;
            command.CommandText = """
                DECLARE @lockResult int;
                EXEC @lockResult = sys.sp_getapplock @Resource=N'Assurance.NoPolice',
                    @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=15000;
                IF @lockResult < 0 THROW 50001, 'Numerotation assurance temporairement indisponible.', 1;

                DECLARE @stored nvarchar(255), @certificate nvarchar(250), @status nvarchar(50);
                SELECT @stored=NULLIF(LTRIM(RTRIM([NoPolice])), N''), @certificate=NULLIF(LTRIM(RTRIM([NumeroCert])), N''), @status=[Statut]
                FROM [dbo].[Assurances] WITH (UPDLOCK, HOLDLOCK) WHERE [Id]=@id;
                IF @status IS NULL THROW 50002, 'Assurance introuvable.', 1;
                IF @status NOT IN (N'42', N'10', N'66', N'14')
                    THROW 50003, 'Assurance deja soumise ou non modifiable ; aucun nouveau numero attribue.', 1;
                IF @stored IS NULL
                BEGIN
                        IF @prefix IS NULL THROW 50004, 'Code court assureur manquant.', 1;

                        DECLARE @last int, @historical int, @next int;
                        SELECT @last=[LastValue] FROM [dbo].[AssurancePolicyCounters] WHERE [InsurerPrefix]=@prefix;
                        SELECT @historical=MAX(TRY_CONVERT(int, SUBSTRING([NoPolice],4,6)))
                        FROM [dbo].[Assurances]
                        WHERE [NoPolice] LIKE @prefix+N'%' AND LEN([NoPolice])=15
                          AND SUBSTRING([NoPolice],4,12) NOT LIKE N'%[^0-9]%';
                        SET @next = CASE WHEN ISNULL(@historical,0)>ISNULL(@last,0)
                            THEN ISNULL(@historical,0) ELSE ISNULL(@last,0) END + 1;
                        IF @next>999999 THROW 50005, 'Compteur de cet assureur epuise ; aucun numero reutilise.', 1;
                        IF @last IS NULL
                            INSERT INTO [dbo].[AssurancePolicyCounters] ([InsurerPrefix],[LastValue]) VALUES (@prefix,@next);
                        ELSE
                            UPDATE [dbo].[AssurancePolicyCounters] SET [LastValue]=@next WHERE [InsurerPrefix]=@prefix;
                        SET @stored=@prefix+RIGHT(N'000000'+CONVERT(nvarchar(6),@next),6)+@date;
                END;
                IF @certificate IS NULL
                BEGIN
                    DECLARE @certNext int;
                    SELECT @certNext=ISNULL(MAX(TRY_CONVERT(int,LEFT([NumeroCert],6))),0)+1
                    FROM [dbo].[Assurances]
                    WHERE LEN([NumeroCert])=12 AND [NumeroCert] NOT LIKE N'%[^0-9]%';
                    IF @certNext>999999 THROW 50006, 'Compteur de certificats epuise ; aucun numero reutilise.', 1;
                    SET @certificate=RIGHT(N'000000'+CONVERT(nvarchar(6),@certNext),6)+@certificateDate;
                END;
                SELECT @stored, @certificate;
                """;
            void Parameter(string name, DbType type, object? value)
            {
                var parameter = command.CreateParameter();
                parameter.ParameterName = name;
                parameter.DbType = type;
                parameter.Value = value ?? DBNull.Value;
                command.Parameters.Add(parameter);
            }
            Parameter("@id", DbType.Guid, assurance.Id);
            Parameter("@prefix", DbType.String, prefix);
            Parameter("@date", DbType.String, date);
            Parameter("@certificateDate", DbType.String, AssurancePolicyNumber.CertificateDate(submittedAtUtc));
            await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
            {
                if (!await reader.ReadAsync(cancellationToken) || reader.IsDBNull(0) || reader.IsDBNull(1))
                    throw new InvalidOperationException("Numeros de police et certificat non attribues.");
                assurance.NoPolice = reader.GetString(0);
                assurance.NumeroCert = reader.GetString(1);
            }
            _context.Assurances.Update(assurance);
            // Both numbers, counter, assurance state and tracked visas commit or roll back together.
            await _context.SaveChangesAsync(acceptAllChangesOnSuccess: false, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            _context.ChangeTracker.AcceptAllChanges();
        });
    }
}
