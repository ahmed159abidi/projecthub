/*
==============================================================================
  Generation_Mapper_CliniPro.sql
  Génération des classes Mapper (paramètres Dapper).

  PRÉREQUIS : Exécuter Config_CliniPro.sql au préalable.
  Aucun mode SQLCMD requis — la configuration est lue depuis
  [dbo].[SoftPro_GenerationConfig].
==============================================================================
*/

-- ============================================================
-- Chargement de la configuration depuis la table centrale
-- ============================================================
DECLARE @DBName       nvarchar(100)
DECLARE @TableName    nvarchar(100)
DECLARE @NameSpace    nvarchar(200)
DECLARE @ModelsPath   nvarchar(200)
DECLARE @ObjectName   nvarchar(100)
DECLARE @InstanceName nvarchar(100)
DECLARE @ClassName    nvarchar(100)

SELECT @DBName       = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'DBName'
SELECT @TableName    = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'TableName'
SELECT @NameSpace    = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'NameSpace_Mapper'
SELECT @ModelsPath   = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'ModelsPath'
SELECT @ObjectName   = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'ObjectName'
SELECT @InstanceName = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'InstanceName'
SELECT @ClassName    = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'ClassName_Mapper'

-- ============================================================
-- Variable interne (curseur)
-- ============================================================
DECLARE @ColumnName nvarchar(100)

-- ============================================================
-- Génération du Mapper
-- ============================================================
PRINT N'using ' + @ModelsPath + ';' + CHAR(13) + CHAR(10)
PRINT CHAR(13) + CHAR(10)
PRINT N'namespace ' + @NameSpace + CHAR(13) + CHAR(10)
PRINT N'{' + CHAR(13) + CHAR(10)

PRINT N'    public static class ' + @ClassName + CHAR(13) + CHAR(10)
PRINT N'    {' + CHAR(13) + CHAR(10)

-- Récupération des colonnes de la table
DECLARE TableCol CURSOR FOR 
SELECT c.COLUMN_NAME
FROM INFORMATION_SCHEMA.Columns c 
INNER JOIN INFORMATION_SCHEMA.Tables t 
    ON c.TABLE_NAME    = t.TABLE_NAME 
    AND c.TABLE_CATALOG = t.TABLE_CATALOG
WHERE t.Table_Catalog = @DBName
    AND t.TABLE_TYPE  = 'BASE TABLE'
    AND t.TABLE_NAME  = @TableName
ORDER BY c.ORDINAL_POSITION

-- Méthode GetParameters
PRINT N'        public static object GetParameters(' + @ObjectName + ' ' + @InstanceName + ')' + CHAR(13) + CHAR(10)
PRINT N'        {' + CHAR(13) + CHAR(10)
PRINT N'            return new' + CHAR(13) + CHAR(10)
PRINT N'            {' + CHAR(13) + CHAR(10)

OPEN TableCol
FETCH NEXT FROM TableCol INTO @ColumnName
WHILE @@FETCH_STATUS = 0
BEGIN
    PRINT N'                ' + @InstanceName + '.' + @ColumnName + ',' + CHAR(13) + CHAR(10)
    FETCH NEXT FROM TableCol INTO @ColumnName
END
CLOSE TableCol
DEALLOCATE TableCol

PRINT N'            };' + CHAR(13) + CHAR(10)
PRINT N'        }' + CHAR(13) + CHAR(10)

PRINT N'    }' + CHAR(13) + CHAR(10)
PRINT N'}' + CHAR(13) + CHAR(10)
