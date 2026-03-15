/*
==============================================================================
  Generation_Constantes_CliniPro.sql
  Génération des constantes pour les procédures stockées.

  PRÉREQUIS : Exécuter Config_CliniPro.sql au préalable.
  Aucun mode SQLCMD requis — la configuration est lue depuis
  [dbo].[SoftPro_GenerationConfig].
==============================================================================
*/

-- ============================================================
-- Configuration
-- ============================================================
DECLARE @NameSpace nvarchar(200)
DECLARE @ApiName   nvarchar(100)

SELECT @NameSpace = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'NameSpace_Constantes'
SELECT @ApiName   = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'ApiName'

-- ============================================================
-- Variables curseur
-- ============================================================
DECLARE @ProcName      nvarchar(200)
DECLARE @TableVarPart  nvarchar(200)
DECLARE @BaseTableName nvarchar(200)
DECLARE @CurrentTable  nvarchar(200) = ''
DECLARE @VariableName  nvarchar(200)

-- ============================================================
-- En-tête C#
-- ============================================================
PRINT N'namespace ' + @NameSpace
PRINT N'{'
PRINT N'    public static class Constants'
PRINT N'    {'

-- ============================================================
-- Curseur — logique simplifiée et claire
-- ============================================================
DECLARE ProcStock CURSOR FOR

    -- We work on the suffix after ps_{ApiName}_
    -- e.g. for ps_ApiParamArticle_Article_Commission_d_ParCondition
    --      suffix = Article_Commission_d_ParCondition
    --      BaseTable = Article_Commission
    --      IsSimpleCrud = 0  (compound)
    --
    -- for ps_ApiParamArticle_Article_Commission_d
    --      suffix = Article_Commission_d
    --      BaseTable = Article_Commission
    --      IsSimpleCrud = 1  (simple _d/_i/_u)

    WITH Procs AS (
        SELECT
            name,
            -- Full suffix after ps_{ApiName}_
            SUBSTRING(name,
                CHARINDEX(@ApiName + '_', name) + LEN(@ApiName) + 1,
                LEN(name)
            ) AS Suffix
        FROM sysobjects
        WHERE  type      = 'P'
          AND  LEFT(name, 2) = 'ps'
          AND  name LIKE '%' + @ApiName + '%'
    ),
    ProcsWithBase AS (
        SELECT
            name,
            Suffix,
            -- ✅ Base table name: strip the operation suffix
            -- Simple _d / _i / _u → remove last 2 chars
            -- Compound _X_Something → find the first _d_ / _i_ / _u_ / _s_ / _p_
            CASE
                -- Simple CRUD: ends exactly in _d, _i or _u
                WHEN RIGHT(Suffix, 2) IN ('_d', '_i', '_u')
                    THEN LEFT(Suffix, LEN(Suffix) - 2)

                -- Compound: find the operation boundary (_d_ / _s_ / _i_ / _u_ / _p_)
                WHEN PATINDEX('%[_]d[_]%', Suffix) > 0 THEN LEFT(Suffix, PATINDEX('%[_]d[_]%', Suffix) - 1)
                WHEN PATINDEX('%[_]s[_]%', Suffix) > 0 THEN LEFT(Suffix, PATINDEX('%[_]s[_]%', Suffix) - 1)
                WHEN PATINDEX('%[_]i[_]%', Suffix) > 0 THEN LEFT(Suffix, PATINDEX('%[_]i[_]%', Suffix) - 1)
                WHEN PATINDEX('%[_]u[_]%', Suffix) > 0 THEN LEFT(Suffix, PATINDEX('%[_]u[_]%', Suffix) - 1)
                WHEN PATINDEX('%[_]p[_]%', Suffix) > 0 THEN LEFT(Suffix, PATINDEX('%[_]p[_]%', Suffix) - 1)
                ELSE Suffix
            END AS BaseTableName,

            -- ✅ Sort key: compound procedures (0) always before simple _d/_i/_u (1/2/3)
            CASE
                WHEN RIGHT(Suffix, 2) = '_d' THEN 1
                WHEN RIGHT(Suffix, 2) = '_i' THEN 2
                WHEN RIGHT(Suffix, 2) = '_u' THEN 3
                ELSE 0   -- compound: _d_ParCondition, _s_Liste, _s_Liste_ParCondition, _s_ParXxx
            END AS SortOp

        FROM Procs
    )
    SELECT
        name,
        Suffix       AS TableVarPart,
        BaseTableName
    FROM ProcsWithBase
    ORDER BY
        LEN(BaseTableName),   -- shorter table names first (Unite before Article, etc.)
        BaseTableName,        -- then alphabetically within same length
        SortOp,               -- compound first (0), then _d (1), _i (2), _u (3)
        Suffix                -- alphabetically within compound group

-- ============================================================
-- Génération des constantes
-- ============================================================
OPEN ProcStock
FETCH NEXT FROM ProcStock INTO @ProcName, @TableVarPart, @BaseTableName

WHILE @@FETCH_STATUS = 0
BEGIN
    -- Section header on table group change
    IF @CurrentTable <> @BaseTableName
    BEGIN
        IF @CurrentTable <> ''
            PRINT N''

        SET @CurrentTable = @BaseTableName

        PRINT N'        // ============================================================'
        PRINT N'        // ' + @BaseTableName
        PRINT N'        // ============================================================'
    END

    SET @VariableName = 'Ps_' + REPLACE(@TableVarPart, ' ', '_')
    PRINT N'        internal const string ' + @VariableName + N' = "[dbo].[' + @ProcName + N']";'

    FETCH NEXT FROM ProcStock INTO @ProcName, @TableVarPart, @BaseTableName
END

CLOSE ProcStock
DEALLOCATE ProcStock

-- ============================================================
-- Pied C#
-- ============================================================
PRINT N'    }'
PRINT N'}'