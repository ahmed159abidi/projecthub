/*
==============================================================================
  Config_CliniPro.sql
  Fichier de configuration centralisé — à exécuter EN PREMIER.

  Ce script crée (si elle n'existe pas) la table [dbo].[SoftPro_GenerationConfig]
  et y insère toutes les valeurs de configuration via un MERGE.
  Les scripts de génération liront directement depuis cette table —
  aucun mode SQLCMD requis.

  UTILISATION :
    1. Mettre à jour UNIQUEMENT la section "*** SECTION UTILISATEUR ***".
    2. Exécuter ce script UNE FOIS avant tout script de génération.
    3. Exécuter ensuite le ou les scripts de génération souhaités.

  NOUVEAUTÉ : Gestion automatique des dossiers étendus (modules)
    - @FolderExtended : nom du dossier/module (ex: 'Prestation')
    - S'il est renseigné, il est automatiquement ajouté aux namespaces
    - S'il est vide, les namespaces restent sans ce niveau supplémentaire

  DÉRIVATION AUTOMATIQUE depuis ObjectName (ex: 'Article_Prix_AchatCore') :
    InstanceName          → 'article_Prix_AchatCore'       (1ère lettre en minuscule)
    ClassName_Repository  → 'Article_Prix_AchatCoreRepository'
    ClassName_Business    → 'Article_Prix_AchatCoreBusiness'
    ClassName_Mapper      → 'Article_Prix_AchatCoreMapper'
    InterfaceName_Repo    → 'IArticle_Prix_AchatCoreRepository'
    InterfaceName_Bus     → 'IArticle_Prix_AchatCoreBusiness'
==============================================================================
*/

-- ============================================================
-- Création de la table de configuration (si elle n'existe pas)
-- ============================================================
IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.TABLES 
    WHERE TABLE_NAME   = 'SoftPro_GenerationConfig' 
      AND TABLE_SCHEMA = 'dbo'
)
BEGIN
    CREATE TABLE [dbo].[SoftPro_GenerationConfig]
    (
        [ConfigKey]   nvarchar(200) NOT NULL,
        [ConfigValue] nvarchar(500) NOT NULL,
        CONSTRAINT PK_SoftPro_GenerationConfig PRIMARY KEY ([ConfigKey])
    )
    PRINT '>> Table [dbo].[SoftPro_GenerationConfig] créée.'
END
ELSE
    PRINT '>> Table [dbo].[SoftPro_GenerationConfig] existante — mise à jour des valeurs.'

-- ============================================================
-- *** SECTION UTILISATEUR — Seule section à modifier ***
-- ============================================================

-- Section 1 : Paramètres SQL
DECLARE @DBName     nvarchar(100) = N'SaasProjectManagement'
DECLARE @TableName  nvarchar(100) = N'Societe'

-- Section 2 : Nom de l'objet métier de base — TOUT est dérivé de là
--             Convention : NomTable + 'Core'  (ex: 'Article_Prix_AchatCore')
DECLARE @ObjectName nvarchar(100) = N'SocieteCore'

-- Section 3 : Racine du namespace et dossier étendu (NOUVEAU)
--             @RootNamespace   : préfixe racine de votre projet (ex: 'CliniPro.Core')
--             @FolderExtended  : nom du dossier/module (ex: 'Prestation') - laisser vide si aucun
DECLARE @RootNamespace   nvarchar(100) = N'GestCom.Core'      -- À adapter selon votre projet
DECLARE @FolderExtended  nvarchar(100) = N''         -- Exemple : 'Prestation' (vide si aucun)

-- Section 4 : Nom de l'API (pour filtrer les procédures stockées)
DECLARE @ApiName nvarchar(100) = N'ApiParamArticle'

-- Section 5 : Route du contrôleur (URL de base pour l'API)
DECLARE @ControllerRouteName nvarchar(100) = N'article-prix-achat'

-- ============================================================
-- DÉRIVATION AUTOMATIQUE — Ne pas modifier cette section
-- ============================================================

-- InstanceName : première lettre en minuscule, reste identique
DECLARE @InstanceName nvarchar(100) =
    LOWER(SUBSTRING(@ObjectName, 1, 1)) + SUBSTRING(@ObjectName, 2, LEN(@ObjectName) - 1)

-- ClassNames : ObjectName + suffixe de couche
DECLARE @ClassName_Repository nvarchar(100) = @ObjectName + N'Repository'
DECLARE @ClassName_Business   nvarchar(100) = @ObjectName + N'Business'
DECLARE @ClassName_Mapper     nvarchar(100) = @ObjectName + N'Mapper'

-- InterfaceNames : 'I' + ObjectName + suffixe de couche
DECLARE @InterfaceName_Repository nvarchar(100) = N'I' + @ObjectName + N'Repository'
DECLARE @InterfaceName_Business   nvarchar(100) = N'I' + @ObjectName + N'Business'

-- ============================================================
-- Construction des namespaces avec prise en compte du dossier étendu
-- ============================================================

-- Base commune : RootNamespace.ApiName
DECLARE @BaseNamespace nvarchar(200) = @RootNamespace + '.' + @ApiName

-- Partie dossier étendu (ajoutée seulement si non vide)
DECLARE @FolderPart    nvarchar(200) = CASE 
                                          WHEN @FolderExtended IS NOT NULL AND @FolderExtended <> '' 
                                          THEN '.' + @FolderExtended 
                                          ELSE '' 
                                       END

-- ============================================================
-- Chemins pour les directives "using" (fichiers de domaine, etc.)
-- ============================================================

-- Modèles de domaine (inclut le dossier étendu)
DECLARE @ModelsPath              nvarchar(200) = @BaseNamespace + '.Domain.Models' + @FolderPart

-- Modèles communs (toujours sans dossier étendu - indépendant du module)
DECLARE @ModelsPathCommun        nvarchar(200) = @BaseNamespace + '.Domain.Models.Commun'

-- Interfaces Repository (inclut le dossier étendu)
DECLARE @InterfaceRepositoryPath nvarchar(200) = @BaseNamespace + '.Domain.Interfaces' + @FolderPart + '.Repository'

-- Interfaces Business (inclut le dossier étendu)  
DECLARE @InterfaceBusinessPath   nvarchar(200) = @BaseNamespace + '.Domain.Interfaces' + @FolderPart + '.Business'

-- Classes techniques (toujours sans dossier étendu)
DECLARE @DapperClassPath         nvarchar(200) = @BaseNamespace + '.Infrastructure.Dapper'
DECLARE @ExtensionsPath          nvarchar(200) = @BaseNamespace + '.Infrastructure.Extensions'

-- ============================================================
-- Namespaces de sortie par couche (pour les fichiers générés)
-- ============================================================

-- Domain Models (inclut le dossier étendu)
DECLARE @NameSpace_Classes             nvarchar(200) = @BaseNamespace + '.Domain.Models' + @FolderPart

-- Business Interface (inclut le dossier étendu)
DECLARE @NameSpace_BusinessInterface   nvarchar(200) = @BaseNamespace + '.Domain.Interfaces' + @FolderPart + '.Business'

-- Repository Interface (inclut le dossier étendu)
DECLARE @NameSpace_RepositoryInterface nvarchar(200) = @BaseNamespace + '.Domain.Interfaces' + @FolderPart + '.Repository'

-- Application Business Layer (inclut le dossier étendu)
DECLARE @NameSpace_Business            nvarchar(200) = @BaseNamespace + '.Application' + @FolderPart

-- Infrastructure Repository (inclut le dossier étendu)
DECLARE @NameSpace_Repository          nvarchar(200) = @BaseNamespace + '.Infrastructure' + @FolderPart

-- Infrastructure Mapper (inclut le dossier étendu)
DECLARE @NameSpace_Mapper              nvarchar(200) = @BaseNamespace + '.Infrastructure' + @FolderPart

-- Infrastructure Constants (inclut le dossier étendu)
DECLARE @NameSpace_Constantes          nvarchar(200) = @BaseNamespace + '.Infrastructure' + @FolderPart

-- WebApi Controllers (inclut le dossier étendu)
DECLARE @NameSpace_Controller          nvarchar(200) = @BaseNamespace + '.WebApi.Controllers' + @FolderPart

-- ============================================================
-- Vérification et validation des paramètres
-- ============================================================
IF @RootNamespace IS NULL OR @RootNamespace = ''
BEGIN
    RAISERROR('ERREUR : @RootNamespace ne peut pas être vide.', 16, 1)
    RETURN
END

IF @ApiName IS NULL OR @ApiName = ''
BEGIN
    RAISERROR('ERREUR : @ApiName ne peut pas être vide.', 16, 1)
    RETURN
END

IF @ObjectName IS NULL OR @ObjectName = ''
BEGIN
    RAISERROR('ERREUR : @ObjectName ne peut pas être vide.', 16, 1)
    RETURN
END

-- ============================================================
-- Alimentation de la table via MERGE
-- ============================================================
DECLARE @Config TABLE ([ConfigKey] nvarchar(200), [ConfigValue] nvarchar(500))

INSERT INTO @Config ([ConfigKey], [ConfigValue]) VALUES

-- Section 1 : SQL
('DBName',                    @DBName),
('TableName',                 @TableName),

-- Section 2 : Artefacts de base (dérivés automatiquement)
('ObjectName',                @ObjectName),
('InstanceName',              @InstanceName),

-- Section 3 : Noms par couche (dérivés automatiquement)
('ClassName_Repository',      @ClassName_Repository),
('ClassName_Business',        @ClassName_Business),
('ClassName_Mapper',          @ClassName_Mapper),
('InterfaceName_Repository',  @InterfaceName_Repository),
('InterfaceName_Business',    @InterfaceName_Business),

-- Section 4 : Paramètres de namespace (racine et dossier étendu)
('RootNamespace',             @RootNamespace),
('ApiName',                   @ApiName),
('FolderExtended',            @FolderExtended),

-- Section 5 : Chemins pour les directives "using"
('ModelsPath',                @ModelsPath),
('ModelsPathCommun',          @ModelsPathCommun),
('InterfaceRepositoryPath',   @InterfaceRepositoryPath),
('InterfaceBusinessPath',     @InterfaceBusinessPath),
('DapperClassPath',           @DapperClassPath),
('ExtensionsPath',            @ExtensionsPath),

-- Section 6 : Namespaces de sortie par couche
('NameSpace_Classes',              @NameSpace_Classes),
('NameSpace_BusinessInterface',    @NameSpace_BusinessInterface),
('NameSpace_RepositoryInterface',  @NameSpace_RepositoryInterface),
('NameSpace_Business',             @NameSpace_Business),
('NameSpace_Repository',           @NameSpace_Repository),
('NameSpace_Mapper',               @NameSpace_Mapper),
('NameSpace_Constantes',           @NameSpace_Constantes),
('NameSpace_Controller',           @NameSpace_Controller),

-- Section 7 : Contrôleur
('ControllerRouteName',       @ControllerRouteName)

-- MERGE : insert ou update par clé
MERGE [dbo].[SoftPro_GenerationConfig] AS target
USING @Config AS source ON target.[ConfigKey] = source.[ConfigKey]
WHEN MATCHED THEN
    UPDATE SET target.[ConfigValue] = source.[ConfigValue]
WHEN NOT MATCHED THEN
    INSERT ([ConfigKey], [ConfigValue]) VALUES (source.[ConfigKey], source.[ConfigValue]);

-- ============================================================
-- Confirmation et aperçu des valeurs dérivées
-- ============================================================
PRINT '>> ─────────────────────────────────────────────────'
PRINT '>> Configuration chargée avec succès.'
PRINT '>> ─────────────────────────────────────────────────'
PRINT '>> PARAMÈTRES UTILISATEUR :'
PRINT '>> RootNamespace           : ' + @RootNamespace
PRINT '>> ApiName                 : ' + @ApiName
PRINT '>> FolderExtended          : ' + ISNULL(@FolderExtended, '(vide)')
PRINT '>> ObjectName              : ' + @ObjectName
PRINT '>> ─────────────────────────────────────────────────'
PRINT '>> VALEURS DÉRIVÉES :'
PRINT '>> InstanceName            : ' + @InstanceName
PRINT '>> ClassName_Repository    : ' + @ClassName_Repository
PRINT '>> ClassName_Business      : ' + @ClassName_Business
PRINT '>> ClassName_Mapper        : ' + @ClassName_Mapper
PRINT '>> InterfaceName_Repo      : ' + @InterfaceName_Repository
PRINT '>> InterfaceName_Bus       : ' + @InterfaceName_Business
PRINT '>> ─────────────────────────────────────────────────'
PRINT '>> NAMESPACES GÉNÉRÉS :'
PRINT '>> NameSpace_Classes       : ' + @NameSpace_Classes
PRINT '>> NameSpace_Business      : ' + @NameSpace_Business
PRINT '>> NameSpace_Repository    : ' + @NameSpace_Repository
PRINT '>> NameSpace_Controller    : ' + @NameSpace_Controller
PRINT '>> ─────────────────────────────────────────────────'
PRINT '>> Vous pouvez maintenant exécuter les scripts de génération.'

-- ============================================================
-- Aperçu complet de la configuration stockée
-- ============================================================
SELECT [ConfigKey], [ConfigValue]
FROM   [dbo].[SoftPro_GenerationConfig]
ORDER BY [ConfigKey]