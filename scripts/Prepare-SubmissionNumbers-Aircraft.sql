SET XACT_ABORT ON;
IF DB_NAME() <> N'MS_ASSURANCE' THROW 50000, 'Executer dans MS_ASSURANCE.', 1;
BEGIN TRANSACTION;
-- Executer dans la base MS_ASSURANCE avant de deployer la nouvelle numerotation.
-- Aucun numero existant n'est modifie.
IF OBJECT_ID(N'dbo.AssurancePolicyCounters', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AssurancePolicyCounters](
        [InsurerPrefix] nvarchar(3) NOT NULL CONSTRAINT [PK_AssurancePolicyCounters] PRIMARY KEY,
        [LastValue] int NOT NULL,
        CONSTRAINT [CK_AssurancePolicyCounters_LastValue] CHECK ([LastValue] BETWEEN 0 AND 999999)
    );
END;

-- A executer dans MS_ASSURANCE avant le nouveau service si les migrations sont desactivees.
IF COL_LENGTH(N'dbo.Aeriens',N'TypeAvion') IS NULL
    ALTER TABLE [dbo].[Aeriens] ADD [TypeAvion] nvarchar(100) NULL;

COMMIT TRANSACTION;
