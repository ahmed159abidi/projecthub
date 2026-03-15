-- WARNING: Table Article_Prix_Achat has no primary key defined!
-- Procedures with WHERE clause will not be generated properly.
 
USE [GestComDB];

GO



SET ANSI_NULLS ON

GO



SET QUOTED_IDENTIFIER ON

GO



IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = 'ps_ApiParamArticle_Article_Prix_Achat_i')

BEGIN

	DROP PROCEDURE [dbo].[ps_ApiParamArticle_Article_Prix_Achat_i]

END

GO



-- ===================================================================
-- Autheur      : Sofiane KARRAY
-- Date Creation : 12/03/2026

-- Description : Ajouter Article_Prix_AchatCore

-- ===================================================================



CREATE PROCEDURE [dbo].[ps_ApiParamArticle_Article_Prix_Achat_i]

  ()

AS

BEGIN

	INSERT INTO [dbo].[Article_Prix_Achat]

        ()

    VALUES

		();

	SELECT @@ROWCOUNT as [Rows Affected];

END

GO



IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = 'ps_ApiParamArticle_Article_Prix_Achat_u')

BEGIN

	DROP PROCEDURE [dbo].[ps_ApiParamArticle_Article_Prix_Achat_u]

END

GO



-- ===================================================================
-- Autheur      : Sofiane KARRAY
-- Date Creation : 12/03/2026

-- Description : Modifier Article_Prix_AchatCore

-- ===================================================================



CREATE PROCEDURE [dbo].[ps_ApiParamArticle_Article_Prix_Achat_u]

  ()

AS

BEGIN

	UPDATE [dbo].[Article_Prix_Achat]

	SET 

	

	SELECT @@ROWCOUNT as [Rows Affected];

END

GO



IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = 'ps_ApiParamArticle_Article_Prix_Achat_d')

BEGIN

	DROP PROCEDURE [dbo].[ps_ApiParamArticle_Article_Prix_Achat_d]

END

GO



-- ===================================================================
-- Autheur      : Sofiane KARRAY
-- Date Creation : 12/03/2026

-- Description : Supprimer Article_Prix_AchatCore

-- ===================================================================



CREATE PROCEDURE [dbo].[ps_ApiParamArticle_Article_Prix_Achat_d]

  ()

AS

BEGIN

	DELETE FROM [dbo].[Article_Prix_Achat] 

	SELECT @@ROWCOUNT as [Rows Affected];

END

GO



IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = 'ps_ApiParamArticle_Article_Prix_Achat_d_ParCondition')

BEGIN

	DROP PROCEDURE [dbo].[ps_ApiParamArticle_Article_Prix_Achat_d_ParCondition]

END

GO



-- ===================================================================
-- Autheur      : Sofiane KARRAY
-- Date Creation : 12/03/2026

-- Description : Supprimer Article_Prix_AchatCore Par Condition

-- ===================================================================



CREATE PROCEDURE [dbo].[ps_ApiParamArticle_Article_Prix_Achat_d_ParCondition]

    (@CritereRecherche nvarchar(MAX))

AS

BEGIN

    DECLARE @Sql nvarchar(MAX)

    SET @Sql = N'

		DELETE FROM [dbo].[Article_Prix_Achat]

        WHERE ' + @CritereRecherche

    EXEC sp_executesql @Sql

	SELECT @@ROWCOUNT as [Rows Affected];

END

GO



IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = 'ps_ApiParamArticle_Article_Prix_Achat_s_Par')

BEGIN

	DROP PROCEDURE [dbo].[ps_ApiParamArticle_Article_Prix_Achat_s_Par]

END

GO



-- ===================================================================
-- Autheur      : Sofiane KARRAY
-- Date Creation : 12/03/2026

-- Description : Obtenir Article_Prix_AchatCore Par 

-- ===================================================================



CREATE PROCEDURE [dbo].[ps_ApiParamArticle_Article_Prix_Achat_s_Par]

  ()

AS

BEGIN

    SELECT 

	FROM [dbo].[Article_Prix_Achat] 

END

GO



IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = 'ps_ApiParamArticle_Article_Prix_Achat_s_Liste')

BEGIN

	DROP PROCEDURE [dbo].[ps_ApiParamArticle_Article_Prix_Achat_s_Liste]

END

GO



-- ===================================================================
-- Autheur      : Sofiane KARRAY
-- Date Creation : 12/03/2026

-- Description : Liste Article_Prix_Achat

-- ===================================================================



CREATE PROCEDURE [dbo].[ps_ApiParamArticle_Article_Prix_Achat_s_Liste]

AS

BEGIN

    SELECT 

	FROM [dbo].[Article_Prix_Achat]

END

GO



IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = 'ps_ApiParamArticle_Article_Prix_Achat_s_Liste_ParCondition')

BEGIN

	DROP PROCEDURE [dbo].[ps_ApiParamArticle_Article_Prix_Achat_s_Liste_ParCondition]

END

GO



-- ===================================================================
-- Autheur      : Sofiane KARRAY
-- Date Creation : 12/03/2026

-- Description : Liste Article_Prix_Achat Par Condition

-- ===================================================================



CREATE PROCEDURE [dbo].[ps_ApiParamArticle_Article_Prix_Achat_s_Liste_ParCondition]

  (@Condition nvarchar(MAX))

AS

BEGIN

    DECLARE @Sql nvarchar(MAX)

    SET @Sql = N' SELECT 

	FROM [dbo].[Article_Prix_Achat] WHERE ' + @Condition

    EXEC sp_executesql @Sql

	SELECT @@ROWCOUNT as [Rows Affected];

END

GO



IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = 'ps_ApiParamArticle_Article_Prix_Achat_s_Liste_Page')

BEGIN

	DROP PROCEDURE [dbo].[ps_ApiParamArticle_Article_Prix_Achat_s_Liste_Page]

END

GO



-- ===================================================================
-- Autheur      : Sofiane KARRAY
-- Date Creation : 12/03/2026

-- Description : Liste Article_Prix_Achat Par Page

-- ===================================================================



CREATE PROCEDURE [dbo].[ps_ApiParamArticle_Article_Prix_Achat_s_Liste_Page]

    (@PageNumero int, @PageTaille int)

AS

BEGIN

    -- RÃ©sultat 1 : donnÃ©es paginÃ©es

    SELECT 

    FROM [dbo].[Article_Prix_Achat]

    ORDER BY (SELECT NULL)

    OFFSET (@PageNumero - 1) * @PageTaille ROWS

    FETCH NEXT @PageTaille ROWS ONLY;

    -- RÃ©sultat 2 : nombre total d'enregistrements

    SELECT COUNT(*) FROM [dbo].[Article_Prix_Achat];

END

GO



IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = 'ps_ApiParamArticle_Article_Prix_Achat_s_Liste_ParCondition_Page')

BEGIN

	DROP PROCEDURE [dbo].[ps_ApiParamArticle_Article_Prix_Achat_s_Liste_ParCondition_Page]

END

GO



-- ===================================================================
-- Autheur      : Sofiane KARRAY
-- Date Creation : 12/03/2026

-- Description : Liste Article_Prix_Achat Par Condition et Par Page

-- ===================================================================



CREATE PROCEDURE [dbo].[ps_ApiParamArticle_Article_Prix_Achat_s_Liste_ParCondition_Page]

    (@Condition nvarchar(MAX), @PageNumero int, @PageTaille int)

AS

BEGIN

    DECLARE @Sql      nvarchar(MAX)

    DECLARE @SqlCount nvarchar(MAX)

    -- RÃ©sultat 1 : donnÃ©es paginÃ©es avec condition

    SET @Sql = N' SELECT 

	FROM [dbo].[Article_Prix_Achat] WHERE ' + @Condition

    SET @Sql = @Sql + N' ORDER BY (SELECT NULL)

        OFFSET (' + CAST(@PageNumero - 1 AS nvarchar(10)) + N') * (' + CAST(@PageTaille AS nvarchar(10)) + N') ROWS

        FETCH NEXT ' + CAST(@PageTaille AS nvarchar(10)) + N' ROWS ONLY;'

    EXEC sp_executesql @Sql;

    -- RÃ©sultat 2 : nombre total d'enregistrements filtrÃ©s

    SET @SqlCount = N'SELECT COUNT(*) FROM [dbo].[Article_Prix_Achat] WHERE ' + @Condition

    EXEC sp_executesql @SqlCount;

END

GO



