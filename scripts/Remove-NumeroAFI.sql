-- MS_ASSURANCE : suppression du champ technique NumeroAFI uniquement.
-- Executer dans la base assurance cible apres sauvegarde, avec la nouvelle version du service.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF COL_LENGTH(N'dbo.Assurances', N'NumeroAFI') IS NOT NULL
BEGIN
    IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Assurances') AND name = N'IX_Assurances_NumeroAFI')
        DROP INDEX [IX_Assurances_NumeroAFI] ON [dbo].[Assurances];
    DECLARE @constraint sysname;
    SELECT @constraint = dc.name
    FROM sys.default_constraints dc
    JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
    WHERE dc.parent_object_id = OBJECT_ID(N'dbo.Assurances') AND c.name = N'NumeroAFI';
    IF @constraint IS NOT NULL
    BEGIN
        DECLARE @dropDefault nvarchar(max) = N'ALTER TABLE [dbo].[Assurances] DROP CONSTRAINT ' + QUOTENAME(@constraint);
        EXEC sys.sp_executesql @dropDefault;
    END
    ALTER TABLE [dbo].[Assurances] DROP COLUMN [NumeroAFI];
END
COMMIT TRANSACTION;
