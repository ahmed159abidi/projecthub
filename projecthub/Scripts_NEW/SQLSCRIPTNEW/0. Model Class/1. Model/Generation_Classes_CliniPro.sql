/*
==============================================================================
  Generation_Classes_CliniPro.sql
  Génération des classes de modèle (Domain Models).

  PRÉREQUIS : Exécuter Config_CliniPro.sql au préalable.
  Aucun mode SQLCMD requis — la configuration est lue depuis
  [dbo].[SoftPro_GenerationConfig].
==============================================================================
*/

-- ============================================================
-- Chargement de la configuration depuis la table centrale
-- ============================================================
DECLARE @DBName         nvarchar(100)
DECLARE @TableName      nvarchar(100)
DECLARE @NameSpace      nvarchar(200)
DECLARE @ObjectName     nvarchar(100)

SELECT @DBName      = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'DBName'
SELECT @TableName   = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'TableName'
SELECT @NameSpace   = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'NameSpace_Classes'
SELECT @ObjectName  = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'ObjectName'

-- ============================================================
-- Variables internes (curseur)
-- ============================================================
DECLARE @ColumnName     nvarchar(100)
DECLARE @DataType       nvarchar(30)
DECLARE @Nullable       nvarchar(10)
DECLARE @CSharpDataType nvarchar(30)
DECLARE @MaxLength      int
DECLARE @Precision      int
DECLARE @Scale          int

-- ============================================================
-- Génération de la classe
-- ============================================================
DECLARE TableCol CURSOR FOR 
SELECT 
    c.COLUMN_NAME, 
    c.DATA_TYPE, 
    c.IS_NULLABLE,
    c.CHARACTER_MAXIMUM_LENGTH,
    c.NUMERIC_PRECISION,
    c.NUMERIC_SCALE,
    CASE c.DATA_TYPE
        WHEN 'int'              THEN 'int'
        WHEN 'uniqueidentifier' THEN 'Guid'
        WHEN 'bit'              THEN 'bool'
        WHEN 'nvarchar'         THEN 'string'
        WHEN 'varchar'          THEN 'string'
        WHEN 'text'             THEN 'string'
        WHEN 'ntext'            THEN 'string'
        WHEN 'char'             THEN 'string'
        WHEN 'nchar'            THEN 'string'
        WHEN 'decimal'          THEN 'decimal'
        WHEN 'numeric'          THEN 'decimal'
        WHEN 'float'            THEN 'double'
        WHEN 'real'             THEN 'float'
        WHEN 'money'            THEN 'decimal'
        WHEN 'smallmoney'       THEN 'decimal'
        WHEN 'bigint'           THEN 'long'
        WHEN 'smallint'         THEN 'short'
        WHEN 'tinyint'          THEN 'byte'
        WHEN 'date'             THEN 'DateTime'
        WHEN 'datetime'         THEN 'DateTime'
        WHEN 'datetime2'        THEN 'DateTime'
        WHEN 'smalldatetime'    THEN 'DateTime'
        WHEN 'datetimeoffset'   THEN 'DateTimeOffset'
        WHEN 'time'             THEN 'TimeOnly'
        WHEN 'timestamp'        THEN 'byte[]'
        WHEN 'rowversion'       THEN 'byte[]'
        WHEN 'varbinary'        THEN 'byte[]'
        WHEN 'binary'           THEN 'byte[]'
        WHEN 'image'            THEN 'byte[]'
        ELSE c.DATA_TYPE
    END AS CSHARP_DATA_TYPE
FROM INFORMATION_SCHEMA.Columns c 
INNER JOIN INFORMATION_SCHEMA.Tables t 
    ON c.TABLE_NAME = t.TABLE_NAME
WHERE t.Table_Catalog = @DBName
    AND t.TABLE_TYPE  = 'BASE TABLE'
    AND t.TABLE_NAME  = @TableName
ORDER BY c.ORDINAL_POSITION

-- En-tête de la classe
PRINT N'namespace ' + @NameSpace + CHAR(13) + CHAR(10)
PRINT N'{' + CHAR(13) + CHAR(10)
PRINT N'    public class ' + @ObjectName + CHAR(13) + CHAR(10)
PRINT N'    {' + CHAR(13) + CHAR(10)

OPEN TableCol
FETCH NEXT FROM TableCol INTO @ColumnName, @DataType, @Nullable, @MaxLength, @Precision, @Scale, @CSharpDataType
WHILE @@FETCH_STATUS = 0
BEGIN
    -- Types valeur nullable
    IF @Nullable = 'YES' 
        AND @CSharpDataType NOT IN ('string', 'byte[]')
        AND @CSharpDataType NOT LIKE '%?'
        SET @CSharpDataType = @CSharpDataType + '?'

    -- DataAnnotation longueur string
    IF @CSharpDataType = 'string' AND @MaxLength > 0 AND @MaxLength <> -1
        PRINT N'        [MaxLength(' + CAST(@MaxLength AS nvarchar(10)) + N')]' + CHAR(13) + CHAR(10)

    -- Commentaire varbinary(max)
    IF @DataType = 'varbinary' AND @MaxLength = -1
        PRINT N'        // varbinary(max)' + CHAR(13) + CHAR(10)

    PRINT N'        public ' + @CSharpDataType + ' ' + @ColumnName + ' { get; set; }' + CHAR(13) + CHAR(10)

    FETCH NEXT FROM TableCol INTO @ColumnName, @DataType, @Nullable, @MaxLength, @Precision, @Scale, @CSharpDataType
END
CLOSE TableCol
DEALLOCATE TableCol

PRINT N'    }' + CHAR(13) + CHAR(10)
PRINT N'}' + CHAR(13) + CHAR(10)
