/*G�n�ration des proc�dures stock�es*/

--D�claration des variables

-- Chargement de la configuration depuis la table centrale
DECLARE @DBName nvarchar(100)
DECLARE @ApiName nvarchar(100)
DECLARE @ProcName nvarchar(100) = N'ps_';
DECLARE @TableName nvarchar(100)
DECLARE @ObjectName nvarchar(100)
DECLARE @AUTHOR nvarchar(50) = 'Sofiane KARRAY';

SELECT @DBName      = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'DBName';
SELECT @TableName   = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'TableName';
SELECT @ApiName     = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'ApiName';
SELECT @ObjectName  = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'ObjectName';

--D�claration des variables des curseurs
DECLARE @TableSchema varchar(100), @cTableName varchar(100), @ColumnName varchar(100);
DECLARE @DataType varchar(30), @NumericScale int, @NumericPrecision int, @CharLength int, @Nullable varchar(30);

--D�claration des variables du travail
DECLARE @LEGEND nvarchar(max);
DECLARE @PARAMETERS nvarchar(max);
DECLARE @INSERT_FIELDS nvarchar(max),@INSERT_VALUES nvarchar(max);
DECLARE @UPDATE_VALUES nvarchar(max);

DECLARE @CONDITION_PK nvarchar(500);
DECLARE @COLUMNS_PK nvarchar(500);
DECLARE @PARAMETERS_PK nvarchar(500);

--Initialisation des variables du travail
SET @PARAMETERS ='';
SET @INSERT_FIELDS ='';
SET @INSERT_VALUES ='';
SET @UPDATE_VALUES ='';

--L�gande du script
SET @LEGEND = N'-- ===================================================================' + CHAR(13) + CHAR(10) 
SET @LEGEND = @LEGEND + N'-- Autheur      : ' + @AUTHOR + CHAR(13) + CHAR(10) 
SET @LEGEND = @LEGEND + N'-- Date Creation : ' + CONVERT(nvarchar(10),GETDATE(),103) + CHAR(13) + CHAR(10) 

--R�cup�ration des colonnes de la table
DECLARE TableCol Cursor FOR 
SELECT c.TABLE_SCHEMA, c.TABLE_NAME, c.COLUMN_NAME, c.DATA_TYPE, c.NUMERIC_SCALE, c.NUMERIC_PRECISION, c.CHARACTER_MAXIMUM_LENGTH, c.IS_NULLABLE

FROM INFORMATION_SCHEMA.Columns c INNER JOIN
    INFORMATION_SCHEMA.Tables t ON c.TABLE_NAME = t.TABLE_NAME AND c.TABLE_CATALOG = t.TABLE_CATALOG
WHERE t.Table_Catalog = @DBName
    AND t.TABLE_TYPE = 'BASE TABLE'
    AND t.TABLE_NAME = @TableName
ORDER BY c.ORDINAL_POSITION

--R�cup�ration des cl�s primaires de la table
DECLARE TablePK Cursor FOR 
SELECT c.COLUMN_NAME, c.DATA_TYPE, c.CHARACTER_MAXIMUM_LENGTH 
FROM INFORMATION_SCHEMA.Columns c INNER JOIN
INFORMATION_SCHEMA.KEY_COLUMN_USAGE u ON c.TABLE_CATALOG = u.TABLE_CATALOG AND c.TABLE_NAME = u.TABLE_NAME AND c.COLUMN_NAME = u.COLUMN_NAME
WHERE OBJECTPROPERTY(OBJECT_ID(u.constraint_name), 'IsPrimaryKey') = 1 AND u.TABLE_NAME = @TableName AND u.TABLE_CATALOG = @DBName
ORDER BY c.ORDINAL_POSITION

--Pr�paration des param�tres et des champs des procedures
OPEN TableCol
FETCH NEXT FROM TableCol INTO @TableSchema, @cTableName, @ColumnName, @DataType, @NumericScale, @NumericPrecision, @CharLength, @Nullable
WHILE @@FETCH_STATUS = 0
    BEGIN
            SET @PARAMETERS=@PARAMETERS + '@' + @ColumnName + ' ' + iif(@CharLength IS NULL,@DataType + iif((@NumericScale IS NULL OR @NumericScale = 0),'','(' + CAST(@NumericPrecision AS nvarchar(5)) + ',' + CAST(@NumericScale AS nvarchar(5)) + ')'),iif(@CharLength=-1,@DataType + '(MAX)',@DataType + '(' +
                    CAST(@CharLength AS nvarchar(10)) + ')')) + IIF(@Nullable='NO',',','=null,');
		SET @INSERT_FIELDS=@INSERT_FIELDS + '[' + @ColumnName + '],';
	    SET @INSERT_VALUES=@INSERT_VALUES + '@' + @ColumnName + ',';
		SET @UPDATE_VALUES=@UPDATE_VALUES + '[' + @ColumnName + ']=@' + @ColumnName + ',';
		FETCH NEXT FROM TableCol INTO @TableSchema, @cTableName, @ColumnName, @DataType, @NumericScale, @NumericPrecision, @CharLength, @Nullable
    END;

    -- Only trim if there's content
    IF LEN(@PARAMETERS) > 0
        SET @PARAMETERS=LEFT(@PARAMETERS,LEN(@PARAMETERS)-1)
    IF LEN(@INSERT_FIELDS) > 0
        SET @INSERT_FIELDS=LEFT(@INSERT_FIELDS,LEN(@INSERT_FIELDS)-1)
    IF LEN(@INSERT_VALUES) > 0
        SET @INSERT_VALUES=LEFT(@INSERT_VALUES,LEN(@INSERT_VALUES)-1)
    IF LEN(@UPDATE_VALUES) > 0
        SET @UPDATE_VALUES=LEFT(@UPDATE_VALUES,LEN(@UPDATE_VALUES)-1)
CLOSE TableCol;
DEALLOCATE TableCol;

--Condition des cl�s primaires
OPEN TablePK
SET @CONDITION_PK = ''
SET @COLUMNS_PK = ''
SET @PARAMETERS_PK = ''
FETCH NEXT FROM TablePK INTO @ColumnName, @DataType, @CharLength
WHILE @@FETCH_STATUS = 0
    BEGIN
		IF LEN(@COLUMNS_PK) > 0
			SET @COLUMNS_PK = @COLUMNS_PK + '_'
		
		SET @COLUMNS_PK = @COLUMNS_PK + @ColumnName
		SET @PARAMETERS_PK=@PARAMETERS_PK + '@' + @ColumnName + ' ' + iif(@CharLength IS NULL,@DataType,@DataType + '(' + 
			CAST(@CharLength AS nvarchar(10)) + ')') + ',';
		IF @CONDITION_PK = ''
		BEGIN
			SET @CONDITION_PK = 'WHERE '
		END
		ELSE
		BEGIN
			SET @CONDITION_PK = @CONDITION_PK + ' AND '
		END

		SET @CONDITION_PK = @CONDITION_PK + '[' + @ColumnName + ']=@' + @ColumnName
		FETCH NEXT FROM TablePK INTO @ColumnName, @DataType, @CharLength
	END

    -- Only trim if there's content
    IF LEN(@PARAMETERS_PK) > 0
        SET @PARAMETERS_PK=LEFT(@PARAMETERS_PK,LEN(@PARAMETERS_PK)-1)
CLOSE TablePK;
DEALLOCATE TablePK;

-- Check if table has primary key
IF @CONDITION_PK = ''
BEGIN
    PRINT '-- WARNING: Table ' + @TableName + ' has no primary key defined!'
    PRINT '-- Procedures with WHERE clause will not be generated properly.'
    PRINT ''
END

--Ent�te du script

	PRINT N'USE [' + @DBName + N'];' + CHAR(13) + CHAR(10) 
	PRINT N'GO' + CHAR(13) + CHAR(10) 
	PRINT CHAR(13) + CHAR(10) 
	PRINT N'SET ANSI_NULLS ON' + CHAR(13) + CHAR(10) 
	PRINT N'GO' + CHAR(13) + CHAR(10) 
	PRINT CHAR(13) + CHAR(10) 
	PRINT N'SET QUOTED_IDENTIFIER ON' + CHAR(13) + CHAR(10) 
	PRINT N'GO' + CHAR(13) + CHAR(10) 
	PRINT CHAR(13) + CHAR(10) 

--Proc�dure d'insertion

--Soppression de la proc�dure stock�e si elle existe
    PRINT N'IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = ''' + @ProcName + @ApiName + '_' + @TableName + '_i'')' + CHAR(13) + CHAR(10);
    PRINT N'BEGIN' + CHAR(13) + CHAR(10) 
    PRINT N'	DROP PROCEDURE [dbo].[' + @ProcName + @ApiName + '_' + @TableName + '_i]' + CHAR(13) + CHAR(10);
    PRINT N'END' + CHAR(13) + CHAR(10) 
    PRINT N'GO' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 
--Cr�ation de la proc�dure stock�e
	PRINT @LEGEND;
    PRINT N'-- Description : Ajouter ' + @ObjectName + CHAR(13) + CHAR(10) 
    PRINT N'-- ===================================================================' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 
    PRINT N'CREATE PROCEDURE [dbo].[' + @ProcName + @ApiName + '_' + @TableName + '_i]' + CHAR(13) + CHAR(10);
    PRINT N'  (' + @PARAMETERS + N')' + CHAR(13) + CHAR(10);
    PRINT N'AS' + CHAR(13) + CHAR(10) 
    PRINT N'BEGIN' + CHAR(13) + CHAR(10) 
    PRINT N'	INSERT INTO [dbo].[' + @TableName + ']' + CHAR(13) + CHAR(10) 
    PRINT N'        (' + @INSERT_FIELDS + N')' + CHAR(13) + CHAR(10) 
    PRINT N'    VALUES' + CHAR(13) + CHAR(10) 
    PRINT N'		(' + @INSERT_VALUES + N');' + CHAR(13) + CHAR(10) 
    PRINT N'	SELECT @@ROWCOUNT as [Rows Affected];' + CHAR(13) + CHAR(10) 
    PRINT N'END' + CHAR(13) + CHAR(10) 
    PRINT N'GO' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 

--Proc�dure de modification

--Soppression de la proc�dure stock�e si elle existe
    PRINT N'IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = ''' + @ProcName + @ApiName + '_' + @TableName + '_u'')' + CHAR(13) + CHAR(10);
    PRINT N'BEGIN' + CHAR(13) + CHAR(10) 
    PRINT N'	DROP PROCEDURE [dbo].[' + @ProcName + @ApiName + '_' + @TableName + '_u]' + CHAR(13) + CHAR(10);
    PRINT N'END' + CHAR(13) + CHAR(10) 
    PRINT N'GO' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 
--Cr�ation de la proc�dure stock�e
    PRINT @LEGEND;
    PRINT N'-- Description : Modifier ' + @ObjectName + CHAR(13) + CHAR(10) 
    PRINT N'-- ===================================================================' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 
    PRINT N'CREATE PROCEDURE [dbo].[' + @ProcName + @ApiName + '_' + @TableName + '_u]' + CHAR(13) + CHAR(10);
    PRINT N'  (' + @PARAMETERS + N')' + CHAR(13) + CHAR(10);
    PRINT N'AS' + CHAR(13) + CHAR(10) 
    PRINT N'BEGIN' + CHAR(13) + CHAR(10) 
    PRINT N'	UPDATE [dbo].[' + @TableName + ']' + CHAR(13) + CHAR(10) 
    PRINT N'	SET ' + @UPDATE_VALUES + CHAR(13) + CHAR(10) 
 	PRINT N'	' + @CONDITION_PK + CHAR(13) + CHAR(10) 
    PRINT N'	SELECT @@ROWCOUNT as [Rows Affected];' + CHAR(13) + CHAR(10) 
    PRINT N'END' + CHAR(13) + CHAR(10) 
    PRINT N'GO' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 

--Proc�dure de suppression

--Soppression de la proc�dure stock�e si elle existe
    PRINT N'IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = ''' + @ProcName + @ApiName + '_' + @TableName + '_d'')' + CHAR(13) + CHAR(10);
    PRINT N'BEGIN' + CHAR(13) + CHAR(10) 
    PRINT N'	DROP PROCEDURE [dbo].[' + @ProcName + @ApiName + '_' + @TableName + '_d]' + CHAR(13) + CHAR(10);
    PRINT N'END' + CHAR(13) + CHAR(10) 
    PRINT N'GO' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 
--Cr�ation de la proc�dure stock�e
    PRINT @LEGEND;
    PRINT N'-- Description : Supprimer ' + @ObjectName + CHAR(13) + CHAR(10) 
    PRINT N'-- ===================================================================' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 
    PRINT N'CREATE PROCEDURE [dbo].[' + @ProcName + @ApiName + '_' + @TableName + '_d]' + CHAR(13) + CHAR(10);
    PRINT N'  (' + @PARAMETERS_PK + ')' + CHAR(13) + CHAR(10);
    PRINT N'AS' + CHAR(13) + CHAR(10) 
    PRINT N'BEGIN' + CHAR(13) + CHAR(10) 
	PRINT N'	DELETE FROM [dbo].[' + @TableName + '] ' + @CONDITION_PK + CHAR(13) + CHAR(10) 
    PRINT N'	SELECT @@ROWCOUNT as [Rows Affected];' + CHAR(13) + CHAR(10) 
    PRINT N'END' + CHAR(13) + CHAR(10) 
    PRINT N'GO' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 

--Proc�dure de suppression par condition dynamique

--Soppression de la proc�dure stock�e si elle existe
    PRINT N'IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = ''' + @ProcName + @ApiName + '_' + @TableName + '_d_ParCondition'')' + CHAR(13) + CHAR(10);
    PRINT N'BEGIN' + CHAR(13) + CHAR(10) 
    PRINT N'	DROP PROCEDURE [dbo].[' + @ProcName + @ApiName + '_' + @TableName + '_d_ParCondition]' + CHAR(13) + CHAR(10);
    PRINT N'END' + CHAR(13) + CHAR(10) 
    PRINT N'GO' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 
--Cr�ation de la proc�dure stock�e
    PRINT @LEGEND;
    PRINT N'-- Description : Supprimer ' + @ObjectName + ' Par Condition' + CHAR(13) + CHAR(10) 
    PRINT N'-- ===================================================================' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 
    PRINT N'CREATE PROCEDURE [dbo].[' + @ProcName + @ApiName + '_' + @TableName + '_d_ParCondition]' + CHAR(13) + CHAR(10);
    PRINT N'    (@CritereRecherche nvarchar(MAX))' + CHAR(13) + CHAR(10);
    PRINT N'AS' + CHAR(13) + CHAR(10) 
    PRINT N'BEGIN' + CHAR(13) + CHAR(10) 
    PRINT N'    DECLARE @Sql nvarchar(MAX)' + CHAR(13) + CHAR(10) 
    PRINT N'    SET @Sql = N''' + CHAR(13) + CHAR(10) 
	PRINT N'		DELETE FROM [dbo].[' + @TableName + ']' + CHAR(13) + CHAR(10) 
    PRINT N'        WHERE '' + @CritereRecherche' + CHAR(13) + CHAR(10) 
    PRINT N'    EXEC sp_executesql @Sql' + CHAR(13) + CHAR(10) 
    PRINT N'	SELECT @@ROWCOUNT as [Rows Affected];' + CHAR(13) + CHAR(10) 
    PRINT N'END' + CHAR(13) + CHAR(10) 
    PRINT N'GO' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 

--Proc�dure de s�lection par cl� primaire

--Soppression de la proc�dure stock�e si elle existe
    PRINT N'IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = ''' + @ProcName + @ApiName + '_' + @TableName + '_s_Par' + @COLUMNS_PK + ''')' + CHAR(13) + CHAR(10);
    PRINT N'BEGIN' + CHAR(13) + CHAR(10) 
    PRINT N'	DROP PROCEDURE [dbo].[' + @ProcName + @ApiName + '_' + @TableName + '_s_Par' + @COLUMNS_PK + ']' + CHAR(13) + CHAR(10);
    PRINT N'END' + CHAR(13) + CHAR(10) 
    PRINT N'GO' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 
--Cr�ation de la proc�dure stock�e
    PRINT @LEGEND;
    PRINT N'-- Description : Obtenir ' + @ObjectName + ' Par ' + @COLUMNS_PK + CHAR(13) + CHAR(10) 
    PRINT N'-- ===================================================================' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 
    PRINT N'CREATE PROCEDURE [dbo].[' + @ProcName + @ApiName + '_' + @TableName + '_s_Par' + @COLUMNS_PK + ']' + CHAR(13) + CHAR(10);
    PRINT N'  (' + @PARAMETERS_PK + ')' + CHAR(13) + CHAR(10);
    PRINT N'AS' + CHAR(13) + CHAR(10) 
    PRINT N'BEGIN' + CHAR(13) + CHAR(10) 
    PRINT N'    SELECT ' + @INSERT_FIELDS + CHAR(13) + CHAR(10) 
    PRINT N'	FROM [dbo].[' + @TableName + '] ' + @CONDITION_PK + CHAR(13) + CHAR(10) 
    PRINT N'END' + CHAR(13) + CHAR(10) 
    PRINT N'GO' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10)

--Proc�dure de s�lection de toute la liste

--Soppression de la proc�dure stock�e si elle existe
    PRINT N'IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = '''  + @ProcName + @ApiName + '_' + @TableName + '_s_Liste'')' + CHAR(13) + CHAR(10);
    PRINT N'BEGIN' + CHAR(13) + CHAR(10) 
    PRINT N'	DROP PROCEDURE [dbo].[' + @ProcName + @ApiName + '_' + @TableName + '_s_Liste]' + CHAR(13) + CHAR(10);
    PRINT N'END' + CHAR(13) + CHAR(10) 
    PRINT N'GO' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 
--Cr�ation de la proc�dure stock�e
    PRINT @LEGEND;
    PRINT N'-- Description : Liste ' + @TableName + CHAR(13) + CHAR(10) 
    PRINT N'-- ===================================================================' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 
    PRINT N'CREATE PROCEDURE [dbo].[' + @ProcName + @ApiName + '_' + @TableName + '_s_Liste]' + CHAR(13) + CHAR(10);
    PRINT N'AS' + CHAR(13) + CHAR(10) 
    PRINT N'BEGIN' + CHAR(13) + CHAR(10) 
    PRINT N'    SELECT ' + @INSERT_FIELDS + CHAR(13) + CHAR(10) 
    PRINT N'	FROM [dbo].[' + @TableName + ']' + CHAR(13) + CHAR(10) 
    PRINT N'END' + CHAR(13) + CHAR(10) 
    PRINT N'GO' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 

--Proc�dure de s�lection par condition dynamique

--Soppression de la proc�dure stock�e si elle existe
    PRINT N'IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = '''  + @ProcName + @ApiName + '_' + @TableName + '_s_Liste_ParCondition'')' + CHAR(13) + CHAR(10);
    PRINT N'BEGIN' + CHAR(13) + CHAR(10) 
    PRINT N'	DROP PROCEDURE [dbo].[' + @ProcName + @ApiName + '_' + @TableName + '_s_Liste_ParCondition]' + CHAR(13) + CHAR(10);
    PRINT N'END' + CHAR(13) + CHAR(10) 
    PRINT N'GO' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 
--Cr�ation de la proc�dure stock�e
    PRINT @LEGEND;
    PRINT N'-- Description : Liste ' + @TableName + ' Par Condition' + CHAR(13) + CHAR(10) 
    PRINT N'-- ===================================================================' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 
    PRINT N'CREATE PROCEDURE [dbo].[' + @ProcName + @ApiName + '_' + @TableName + '_s_Liste_ParCondition]' + CHAR(13) + CHAR(10);
    PRINT N'  (@Condition nvarchar(MAX))' + CHAR(13) + CHAR(10);
    PRINT N'AS' + CHAR(13) + CHAR(10) 
    PRINT N'BEGIN' + CHAR(13) + CHAR(10) 
    PRINT N'    DECLARE @Sql nvarchar(MAX)' + CHAR(13) + CHAR(10) 
    PRINT N'    SET @Sql = N'' SELECT ' + @INSERT_FIELDS + CHAR(13) + CHAR(10) 
    PRINT N'	FROM [dbo].[' + @TableName + '] WHERE '' + @Condition' + CHAR(13) + CHAR(10) 
    PRINT N'    EXEC sp_executesql @Sql' + CHAR(13) + CHAR(10) 
    PRINT N'	SELECT @@ROWCOUNT as [Rows Affected];' + CHAR(13) + CHAR(10) 
    PRINT N'END' + CHAR(13) + CHAR(10) 
    PRINT N'GO' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10)
--Procédure de sélection paginée (liste complète avec pagination)

--Suppression de la procédure stockée si elle existe
    PRINT N'IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = '''  + @ProcName + @ApiName + '_' + @TableName + '_s_Liste_Page'')' + CHAR(13) + CHAR(10);
    PRINT N'BEGIN' + CHAR(13) + CHAR(10) 
    PRINT N'	DROP PROCEDURE [dbo].[' + @ProcName + @ApiName + '_' + @TableName + '_s_Liste_Page]' + CHAR(13) + CHAR(10);
    PRINT N'END' + CHAR(13) + CHAR(10) 
    PRINT N'GO' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 
--Création de la procédure stockée
    PRINT @LEGEND;
    PRINT N'-- Description : Liste ' + @TableName + ' Par Page' + CHAR(13) + CHAR(10) 
    PRINT N'-- ===================================================================' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 
    PRINT N'CREATE PROCEDURE [dbo].[' + @ProcName + @ApiName + '_' + @TableName + '_s_Liste_Page]' + CHAR(13) + CHAR(10);
    PRINT N'    (@PageNumero int, @PageTaille int)' + CHAR(13) + CHAR(10);
    PRINT N'AS' + CHAR(13) + CHAR(10) 
    PRINT N'BEGIN' + CHAR(13) + CHAR(10) 
    PRINT N'    -- Résultat 1 : données paginées' + CHAR(13) + CHAR(10) 
    PRINT N'    SELECT ' + @INSERT_FIELDS + CHAR(13) + CHAR(10) 
    PRINT N'    FROM [dbo].[' + @TableName + ']' + CHAR(13) + CHAR(10) 
    PRINT N'    ORDER BY (SELECT NULL)' + CHAR(13) + CHAR(10) 
    PRINT N'    OFFSET (@PageNumero - 1) * @PageTaille ROWS' + CHAR(13) + CHAR(10) 
    PRINT N'    FETCH NEXT @PageTaille ROWS ONLY;' + CHAR(13) + CHAR(10) 
    PRINT N'    -- Résultat 2 : nombre total d''enregistrements' + CHAR(13) + CHAR(10) 
    PRINT N'    SELECT COUNT(*) FROM [dbo].[' + @TableName + '];' + CHAR(13) + CHAR(10) 
    PRINT N'END' + CHAR(13) + CHAR(10) 
    PRINT N'GO' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 

--Procédure de sélection paginée par condition dynamique

--Suppression de la procédure stockée si elle existe
    PRINT N'IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = '''  + @ProcName + @ApiName + '_' + @TableName + '_s_Liste_ParCondition_Page'')' + CHAR(13) + CHAR(10);
    PRINT N'BEGIN' + CHAR(13) + CHAR(10) 
    PRINT N'	DROP PROCEDURE [dbo].[' + @ProcName + @ApiName + '_' + @TableName + '_s_Liste_ParCondition_Page]' + CHAR(13) + CHAR(10);
    PRINT N'END' + CHAR(13) + CHAR(10) 
    PRINT N'GO' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 
--Création de la procédure stockée
    PRINT @LEGEND;
    PRINT N'-- Description : Liste ' + @TableName + ' Par Condition et Par Page' + CHAR(13) + CHAR(10) 
    PRINT N'-- ===================================================================' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10) 
    PRINT N'CREATE PROCEDURE [dbo].[' + @ProcName + @ApiName + '_' + @TableName + '_s_Liste_ParCondition_Page]' + CHAR(13) + CHAR(10);
    PRINT N'    (@Condition nvarchar(MAX), @PageNumero int, @PageTaille int)' + CHAR(13) + CHAR(10);
    PRINT N'AS' + CHAR(13) + CHAR(10) 
    PRINT N'BEGIN' + CHAR(13) + CHAR(10) 
    PRINT N'    DECLARE @Sql      nvarchar(MAX)' + CHAR(13) + CHAR(10) 
    PRINT N'    DECLARE @SqlCount nvarchar(MAX)' + CHAR(13) + CHAR(10) 
    PRINT N'    -- Résultat 1 : données paginées avec condition' + CHAR(13) + CHAR(10) 
    PRINT N'    SET @Sql = N'' SELECT ' + @INSERT_FIELDS + CHAR(13) + CHAR(10) 
    PRINT N'	FROM [dbo].[' + @TableName + '] WHERE '' + @Condition' + CHAR(13) + CHAR(10) 
    PRINT N'    SET @Sql = @Sql + N'' ORDER BY (SELECT NULL)' + CHAR(13) + CHAR(10) 
    PRINT N'        OFFSET ('' + CAST(@PageNumero - 1 AS nvarchar(10)) + N'') * ('' + CAST(@PageTaille AS nvarchar(10)) + N'') ROWS' + CHAR(13) + CHAR(10) 
    PRINT N'        FETCH NEXT '' + CAST(@PageTaille AS nvarchar(10)) + N'' ROWS ONLY;''' + CHAR(13) + CHAR(10) 
    PRINT N'    EXEC sp_executesql @Sql;' + CHAR(13) + CHAR(10) 
    PRINT N'    -- Résultat 2 : nombre total d''enregistrements filtrés' + CHAR(13) + CHAR(10) 
    PRINT N'    SET @SqlCount = N''SELECT COUNT(*) FROM [dbo].[' + @TableName + '] WHERE '' + @Condition' + CHAR(13) + CHAR(10) 
    PRINT N'    EXEC sp_executesql @SqlCount;' + CHAR(13) + CHAR(10) 
    PRINT N'END' + CHAR(13) + CHAR(10) 
    PRINT N'GO' + CHAR(13) + CHAR(10) 
    PRINT CHAR(13) + CHAR(10)
