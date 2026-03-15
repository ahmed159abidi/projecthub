USE [SaasProjectManagement];

GO



SET ANSI_NULLS ON

GO



SET QUOTED_IDENTIFIER ON

GO



IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = 'ps_ApiParamArticle_Societe_i')

BEGIN

	DROP PROCEDURE [dbo].[ps_ApiParamArticle_Societe_i]

END

GO



-- ===================================================================
-- Autheur      : Sofiane KARRAY
-- Date Creation : 12/03/2026

-- Description : Ajouter SocieteCore

-- ===================================================================



CREATE PROCEDURE [dbo].[ps_ApiParamArticle_Societe_i]

  (@id nvarchar(50),@nom nvarchar(255),@address nvarchar(500)=null,@planAbonnement nvarchar(100)=null,@actif bit)

AS

BEGIN

	INSERT INTO [dbo].[Societe]

        ([id],[nom],[address],[planAbonnement],[actif])

    VALUES

		(@id,@nom,@address,@planAbonnement,@actif);

	SELECT @@ROWCOUNT as [Rows Affected];

END

GO



IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = 'ps_ApiParamArticle_Societe_u')

BEGIN

	DROP PROCEDURE [dbo].[ps_ApiParamArticle_Societe_u]

END

GO



-- ===================================================================
-- Autheur      : Sofiane KARRAY
-- Date Creation : 12/03/2026

-- Description : Modifier SocieteCore

-- ===================================================================



CREATE PROCEDURE [dbo].[ps_ApiParamArticle_Societe_u]

  (@id nvarchar(50),@nom nvarchar(255),@address nvarchar(500)=null,@planAbonnement nvarchar(100)=null,@actif bit)

AS

BEGIN

	UPDATE [dbo].[Societe]

	SET [id]=@id,[nom]=@nom,[address]=@address,[planAbonnement]=@planAbonnement,[actif]=@actif

	WHERE [id]=@id

	SELECT @@ROWCOUNT as [Rows Affected];

END

GO



IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = 'ps_ApiParamArticle_Societe_d')

BEGIN

	DROP PROCEDURE [dbo].[ps_ApiParamArticle_Societe_d]

END

GO



-- ===================================================================
-- Autheur      : Sofiane KARRAY
-- Date Creation : 12/03/2026

-- Description : Supprimer SocieteCore

-- ===================================================================



CREATE PROCEDURE [dbo].[ps_ApiParamArticle_Societe_d]

  (@id nvarchar(50))

AS

BEGIN

	DELETE FROM [dbo].[Societe] WHERE [id]=@id

	SELECT @@ROWCOUNT as [Rows Affected];

END

GO



IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = 'ps_ApiParamArticle_Societe_d_ParCondition')

BEGIN

	DROP PROCEDURE [dbo].[ps_ApiParamArticle_Societe_d_ParCondition]

END

GO



-- ===================================================================
-- Autheur      : Sofiane KARRAY
-- Date Creation : 12/03/2026

-- Description : Supprimer SocieteCore Par Condition

-- ===================================================================



CREATE PROCEDURE [dbo].[ps_ApiParamArticle_Societe_d_ParCondition]

    (@CritereRecherche nvarchar(MAX))

AS

BEGIN

    DECLARE @Sql nvarchar(MAX)

    SET @Sql = N'

		DELETE FROM [dbo].[Societe]

        WHERE ' + @CritereRecherche

    EXEC sp_executesql @Sql

	SELECT @@ROWCOUNT as [Rows Affected];

END

GO



IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = 'ps_ApiParamArticle_Societe_s_Parid')

BEGIN

	DROP PROCEDURE [dbo].[ps_ApiParamArticle_Societe_s_Parid]

END

GO



-- ===================================================================
-- Autheur      : Sofiane KARRAY
-- Date Creation : 12/03/2026

-- Description : Obtenir SocieteCore Par id

-- ===================================================================



CREATE PROCEDURE [dbo].[ps_ApiParamArticle_Societe_s_Parid]

  (@id nvarchar(50))

AS

BEGIN

    SELECT [id],[nom],[address],[planAbonnement],[actif]

	FROM [dbo].[Societe] WHERE [id]=@id

END

GO



IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = 'ps_ApiParamArticle_Societe_s_Liste')

BEGIN

	DROP PROCEDURE [dbo].[ps_ApiParamArticle_Societe_s_Liste]

END

GO



-- ===================================================================
-- Autheur      : Sofiane KARRAY
-- Date Creation : 12/03/2026

-- Description : Liste Societe

-- ===================================================================



CREATE PROCEDURE [dbo].[ps_ApiParamArticle_Societe_s_Liste]

AS

BEGIN

    SELECT [id],[nom],[address],[planAbonnement],[actif]

	FROM [dbo].[Societe]

END

GO



IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = 'ps_ApiParamArticle_Societe_s_Liste_ParCondition')

BEGIN

	DROP PROCEDURE [dbo].[ps_ApiParamArticle_Societe_s_Liste_ParCondition]

END

GO



-- ===================================================================
-- Autheur      : Sofiane KARRAY
-- Date Creation : 12/03/2026

-- Description : Liste Societe Par Condition

-- ===================================================================



CREATE PROCEDURE [dbo].[ps_ApiParamArticle_Societe_s_Liste_ParCondition]

  (@Condition nvarchar(MAX))

AS

BEGIN

    DECLARE @Sql nvarchar(MAX)

    SET @Sql = N' SELECT [id],[nom],[address],[planAbonnement],[actif]

	FROM [dbo].[Societe] WHERE ' + @Condition

    EXEC sp_executesql @Sql

	SELECT @@ROWCOUNT as [Rows Affected];

END

GO



IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = 'ps_ApiParamArticle_Societe_s_Liste_Page')

BEGIN

	DROP PROCEDURE [dbo].[ps_ApiParamArticle_Societe_s_Liste_Page]

END

GO



-- ===================================================================
-- Autheur      : Sofiane KARRAY
-- Date Creation : 12/03/2026

-- Description : Liste Societe Par Page

-- ===================================================================



CREATE PROCEDURE [dbo].[ps_ApiParamArticle_Societe_s_Liste_Page]

    (@PageNumero int, @PageTaille int)

AS

BEGIN

    -- RÃ©sultat 1 : donnÃ©es paginÃ©es

    SELECT [id],[nom],[address],[planAbonnement],[actif]

    FROM [dbo].[Societe]

    ORDER BY (SELECT NULL)

    OFFSET (@PageNumero - 1) * @PageTaille ROWS

    FETCH NEXT @PageTaille ROWS ONLY;

    -- RÃ©sultat 2 : nombre total d'enregistrements

    SELECT COUNT(*) FROM [dbo].[Societe];

END

GO



IF EXISTS (SELECT 1 FROM sys.procedures WHERE Name = 'ps_ApiParamArticle_Societe_s_Liste_ParCondition_Page')

BEGIN

	DROP PROCEDURE [dbo].[ps_ApiParamArticle_Societe_s_Liste_ParCondition_Page]

END

GO



-- ===================================================================
-- Autheur      : Sofiane KARRAY
-- Date Creation : 12/03/2026

-- Description : Liste Societe Par Condition et Par Page

-- ===================================================================



CREATE PROCEDURE [dbo].[ps_ApiParamArticle_Societe_s_Liste_ParCondition_Page]

    (@Condition nvarchar(MAX), @PageNumero int, @PageTaille int)

AS

BEGIN

    DECLARE @Sql      nvarchar(MAX)

    DECLARE @SqlCount nvarchar(MAX)

    -- RÃ©sultat 1 : donnÃ©es paginÃ©es avec condition

    SET @Sql = N' SELECT [id],[nom],[address],[planAbonnement],[actif]

	FROM [dbo].[Societe] WHERE ' + @Condition

    SET @Sql = @Sql + N' ORDER BY (SELECT NULL)

        OFFSET (' + CAST(@PageNumero - 1 AS nvarchar(10)) + N') * (' + CAST(@PageTaille AS nvarchar(10)) + N') ROWS

        FETCH NEXT ' + CAST(@PageTaille AS nvarchar(10)) + N' ROWS ONLY;'

    EXEC sp_executesql @Sql;

    -- RÃ©sultat 2 : nombre total d'enregistrements filtrÃ©s

    SET @SqlCount = N'SELECT COUNT(*) FROM [dbo].[Societe] WHERE ' + @Condition

    EXEC sp_executesql @SqlCount;

END

GO



