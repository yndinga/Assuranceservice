-- A executer dans MS_ASSURANCE avant le nouveau service si les migrations sont desactivees.
IF COL_LENGTH(N'dbo.Aeriens',N'TypeAvion') IS NULL
    ALTER TABLE [dbo].[Aeriens] ADD [TypeAvion] nvarchar(100) NULL;
