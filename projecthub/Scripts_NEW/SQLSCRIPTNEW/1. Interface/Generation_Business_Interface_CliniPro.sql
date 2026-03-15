/*
==============================================================================
  Generation_Business_Interface_CliniPro.sql
  Génération des interfaces Business.

  PRÉREQUIS : Exécuter Config_CliniPro.sql au préalable.
  Aucun mode SQLCMD requis — la configuration est lue depuis
  [dbo].[SoftPro_GenerationConfig].
==============================================================================
*/

-- ============================================================
-- Chargement de la configuration depuis la table centrale
-- ============================================================
DECLARE @DBName             nvarchar(100)
DECLARE @TableName          nvarchar(100)
DECLARE @NameSpace          nvarchar(200)
DECLARE @ModelsPath         nvarchar(200)
DECLARE @ModelsPathCommun   nvarchar(200)
DECLARE @ObjectName         nvarchar(100)
DECLARE @InstanceName       nvarchar(100)
DECLARE @InterfaceName      nvarchar(100)

SELECT @DBName           = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'DBName'
SELECT @TableName        = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'TableName'
SELECT @NameSpace        = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'NameSpace_BusinessInterface'
SELECT @ModelsPath       = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'ModelsPath'
SELECT @ModelsPathCommun = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'ModelsPathCommun'
SELECT @ObjectName       = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'ObjectName'
SELECT @InstanceName     = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'InstanceName'
SELECT @InterfaceName    = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'InterfaceName_Business'

-- ============================================================
-- Variables internes (curseur & clés primaires)
-- ============================================================
DECLARE @ColumnName     nvarchar(100)
DECLARE @CSarpDataType  nvarchar(30)
DECLARE @ParamName      nvarchar(100)
DECLARE @COLUMNS_PK     nvarchar(MAX)  = N''
DECLARE @PARAMETERS_PK  nvarchar(MAX)  = N''
DECLARE @IsFirstParam   bit            = 1

-- ============================================================
-- Récupération des clés primaires
-- ============================================================
DECLARE TablePK CURSOR FOR 
SELECT c.COLUMN_NAME,
    CASE c.DATA_TYPE
        WHEN 'int'              THEN 'int'
        WHEN 'smallint'         THEN 'short'
        WHEN 'bigint'           THEN 'long'
        WHEN 'uniqueidentifier' THEN 'Guid'
        WHEN 'bit'              THEN 'bool'
        WHEN 'nvarchar'         THEN 'string'
        WHEN 'varchar'          THEN 'string'
        WHEN 'char'             THEN 'string'
        WHEN 'nchar'            THEN 'string'
        WHEN 'decimal'          THEN 'decimal'
        WHEN 'numeric'          THEN 'decimal'
        WHEN 'money'            THEN 'decimal'
        WHEN 'smallmoney'       THEN 'decimal'
        WHEN 'float'            THEN 'double'
        WHEN 'real'             THEN 'float'
        WHEN 'date'             THEN 'DateTime'
        WHEN 'datetime'         THEN 'DateTime'
        WHEN 'datetime2'        THEN 'DateTime'
        WHEN 'smalldatetime'    THEN 'DateTime'
        WHEN 'datetimeoffset'   THEN 'DateTimeOffset'
        WHEN 'time'             THEN 'TimeSpan'
        WHEN 'image'            THEN 'byte[]'
        WHEN 'varbinary'        THEN 'byte[]'
        WHEN 'binary'           THEN 'byte[]'
        ELSE c.DATA_TYPE
    END AS CSHARP_DATA_TYPE 
FROM INFORMATION_SCHEMA.Columns c 
INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE u 
    ON c.TABLE_CATALOG = u.TABLE_CATALOG 
    AND c.TABLE_NAME   = u.TABLE_NAME 
    AND c.COLUMN_NAME  = u.COLUMN_NAME
WHERE OBJECTPROPERTY(OBJECT_ID(u.constraint_name), 'IsPrimaryKey') = 1 
    AND u.TABLE_NAME    = @TableName 
    AND u.TABLE_CATALOG = @DBName
ORDER BY u.ORDINAL_POSITION

OPEN TablePK
FETCH NEXT FROM TablePK INTO @ColumnName, @CSarpDataType
WHILE @@FETCH_STATUS = 0
BEGIN
    IF LEN(@COLUMNS_PK) > 0
        SET @COLUMNS_PK = @COLUMNS_PK + N'_'
    SET @COLUMNS_PK = @COLUMNS_PK + @ColumnName

    SET @ParamName = LOWER(SUBSTRING(@ColumnName, 1, 1)) + SUBSTRING(@ColumnName, 2, LEN(@ColumnName)-1)

    IF @IsFirstParam = 0
        SET @PARAMETERS_PK = @PARAMETERS_PK + N', '

    SET @PARAMETERS_PK = @PARAMETERS_PK + @CSarpDataType + N' ' + @ParamName
    SET @IsFirstParam  = 0

    FETCH NEXT FROM TablePK INTO @ColumnName, @CSarpDataType
END
CLOSE TablePK
DEALLOCATE TablePK

-- ============================================================
-- Génération de l'interface Business
-- ============================================================
PRINT N'using ' + @ModelsPath       + ';' + CHAR(13) + CHAR(10)
PRINT N'using ' + @ModelsPathCommun + ';' + CHAR(13) + CHAR(10)
PRINT CHAR(13) + CHAR(10)
PRINT N'namespace ' + @NameSpace + CHAR(13) + CHAR(10)
PRINT N'{' + CHAR(13) + CHAR(10)

PRINT N'    public interface ' + @InterfaceName + CHAR(13) + CHAR(10)
PRINT N'    {' + CHAR(13) + CHAR(10)

PRINT N'        Task<bool> Ajouter'   + LEFT(@ObjectName, LEN(@ObjectName)-4) + 'Async(' + @ObjectName + ' ' + @InstanceName + ');'                   + CHAR(13) + CHAR(10)
PRINT N'        Task<bool> Modifier'  + LEFT(@ObjectName, LEN(@ObjectName)-4) + 'Async(' + @ObjectName + ' ' + @InstanceName + ');'                   + CHAR(13) + CHAR(10)
PRINT N'        Task<bool> Supprimer' + LEFT(@ObjectName, LEN(@ObjectName)-4) + 'Async(' + @PARAMETERS_PK + ');'                                      + CHAR(13) + CHAR(10)
PRINT N'        Task<bool> Supprimer' + LEFT(@ObjectName, LEN(@ObjectName)-4) + 'ParConditionAsync(CritereRecherche critereRecherche);'                + CHAR(13) + CHAR(10)
PRINT N'        Task<'  + @ObjectName + '> Obtenir' + LEFT(@ObjectName, LEN(@ObjectName)-4) + 'Par' + @COLUMNS_PK + 'Async(' + @PARAMETERS_PK + ');'  + CHAR(13) + CHAR(10)
PRINT N'        Task<List<' + @ObjectName + '>> Liste' + @TableName + 'Async();'                                                                       + CHAR(13) + CHAR(10)
PRINT N'        Task<List<' + @ObjectName + '>> Liste' + @TableName + 'ParConditionAsync(CritereRecherche critereRecherche);'                          + CHAR(13) + CHAR(10)
PRINT N'        Task<ResultatPage<' + @ObjectName + '>> Liste' + @TableName + 'ParPageAsync(int pageNumero, int pageTaille);'                            + CHAR(13) + CHAR(10)
PRINT N'        Task<ResultatPage<' + @ObjectName + '>> Liste' + @TableName + 'ParConditionParPageAsync(CritereRecherche critereRecherche, int pageNumero, int pageTaille);' + CHAR(13) + CHAR(10)

PRINT N'    }' + CHAR(13) + CHAR(10)
PRINT N'}' + CHAR(13) + CHAR(10)
