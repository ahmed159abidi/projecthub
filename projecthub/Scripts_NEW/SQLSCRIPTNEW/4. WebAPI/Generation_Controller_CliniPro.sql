/*
==============================================================================
  Generation_Controller_CliniPro.sql
  Génération du contrôleur WebApi.

  PRÉREQUIS : Exécuter Config_CliniPro.sql au préalable.
  Aucun mode SQLCMD requis — la configuration est lue depuis
  [dbo].[SoftPro_GenerationConfig].
==============================================================================
*/

-- ============================================================
-- Chargement de la configuration depuis la table centrale
-- ============================================================
DECLARE @DBName                nvarchar(100)
DECLARE @TableName             nvarchar(100)
DECLARE @NameSpace             nvarchar(200)
DECLARE @ModelsPath            nvarchar(200)
DECLARE @ModelsPathCommun      nvarchar(200)
DECLARE @InterfaceBusinessPath nvarchar(200)
DECLARE @ObjectName            nvarchar(100)
DECLARE @InstanceName          nvarchar(100)
DECLARE @ControllerRouteName   nvarchar(100)

SELECT @DBName                = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'DBName'
SELECT @TableName             = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'TableName'
SELECT @NameSpace             = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'NameSpace_Controller'
SELECT @ModelsPath            = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'ModelsPath'
SELECT @ModelsPathCommun      = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'ModelsPathCommun'
SELECT @InterfaceBusinessPath = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'InterfaceBusinessPath'
SELECT @ObjectName            = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'ObjectName'
SELECT @InstanceName          = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'InstanceName'
SELECT @ControllerRouteName   = [ConfigValue] FROM [dbo].[SoftPro_GenerationConfig] WHERE [ConfigKey] = 'ControllerRouteName'

-- ============================================================
-- Variables internes (curseur & clés primaires)
-- ============================================================
DECLARE @ColumnName      nvarchar(100)
DECLARE @CSarpDataType   nvarchar(30)
DECLARE @ParamName       nvarchar(100)
DECLARE @COLUMNS_PK      nvarchar(MAX) = N''
DECLARE @PARAMETERS_PK   nvarchar(MAX) = N''
DECLARE @PARAMS_PK       nvarchar(MAX) = N''
DECLARE @PARAMS_ROUTE_PK nvarchar(MAX) = N''
DECLARE @PARAMS_LIST     nvarchar(MAX) = N''
DECLARE @IsFirstParam    bit           = 1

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
ORDER BY c.ORDINAL_POSITION

OPEN TablePK
FETCH NEXT FROM TablePK INTO @ColumnName, @CSarpDataType
WHILE @@FETCH_STATUS = 0
BEGIN
    IF LEN(@COLUMNS_PK) > 0
        SET @COLUMNS_PK = @COLUMNS_PK + N'_'

    SET @COLUMNS_PK  = @COLUMNS_PK + @ColumnName
    SET @ParamName   = LOWER(SUBSTRING(@ColumnName, 1, 1)) + SUBSTRING(@ColumnName, 2, LEN(@ColumnName)-1)

    IF @IsFirstParam = 0
    BEGIN
        SET @PARAMETERS_PK = @PARAMETERS_PK + N', '
        SET @PARAMS_PK     = @PARAMS_PK     + N', '
    END

    SET @PARAMETERS_PK    = @PARAMETERS_PK    + N'[FromRoute] ' + @CSarpDataType + N' ' + @ParamName
    SET @PARAMS_PK        = @PARAMS_PK        + @ParamName
    SET @PARAMS_ROUTE_PK  = @PARAMS_ROUTE_PK  + N'/' + @ParamName + N'/{' + @ParamName + N'}'
    SET @PARAMS_LIST      = @PARAMS_LIST      + N'        /// <param name="' + @ParamName + N'"></param>' + CHAR(13) + CHAR(10)
    SET @IsFirstParam     = 0

    FETCH NEXT FROM TablePK INTO @ColumnName, @CSarpDataType
END
CLOSE TablePK
DEALLOCATE TablePK

-- ============================================================
-- Génération du contrôleur
-- ============================================================
PRINT N'using ' + @InterfaceBusinessPath + ';'  + CHAR(13) + CHAR(10)
PRINT N'using ' + @ModelsPath            + ';'  + CHAR(13) + CHAR(10)
PRINT N'using ' + @ModelsPathCommun      + ';'  + CHAR(13) + CHAR(10)
PRINT N'using Microsoft.AspNetCore.Mvc;'         + CHAR(13) + CHAR(10)
PRINT CHAR(13) + CHAR(10)
PRINT N'namespace ' + @NameSpace                 + CHAR(13) + CHAR(10)
PRINT N'{'                                        + CHAR(13) + CHAR(10)
PRINT N'    [Route("/' + @ControllerRouteName + '")]' + CHAR(13) + CHAR(10)
PRINT N'    [ApiController]'                      + CHAR(13) + CHAR(10)
PRINT N'    public class ' + LEFT(@ObjectName, LEN(@ObjectName)-4) + 'Controller : ControllerBase' + CHAR(13) + CHAR(10)
PRINT N'    {'                                    + CHAR(13) + CHAR(10)

-- Constructeur
PRINT N'        private readonly I' + @ObjectName + 'Business _' + @InstanceName + 'Business;'                                                          + CHAR(13) + CHAR(10)
PRINT N'        private readonly ILogger<' + LEFT(@ObjectName, LEN(@ObjectName)-4) + 'Controller> _logger;'                                             + CHAR(13) + CHAR(10)
PRINT CHAR(13) + CHAR(10)
PRINT N'        public ' + LEFT(@ObjectName, LEN(@ObjectName)-4) + 'Controller('                                                                        + CHAR(13) + CHAR(10)
PRINT N'            I' + @ObjectName + 'Business ' + @InstanceName + 'Business,'                                                                        + CHAR(13) + CHAR(10)
PRINT N'            ILogger<' + LEFT(@ObjectName, LEN(@ObjectName)-4) + 'Controller> logger)'                                                           + CHAR(13) + CHAR(10)
PRINT N'        {'                                                                                                                                       + CHAR(13) + CHAR(10)
PRINT N'            _' + @InstanceName + 'Business = ' + @InstanceName + 'Business;'                                                                    + CHAR(13) + CHAR(10)
PRINT N'            _logger = logger;'                                                                                                                   + CHAR(13) + CHAR(10)
PRINT N'        }'                                                                                                                                       + CHAR(13) + CHAR(10)
PRINT CHAR(13) + CHAR(10)

-- Ajouter
PRINT N'        /// <summary>'                                                                                                                           + CHAR(13) + CHAR(10)
PRINT N'        /// Ajouter ' + LEFT(@ObjectName, LEN(@ObjectName)-4) + '.'                                                                             + CHAR(13) + CHAR(10)
PRINT N'        /// </summary>'                                                                                                                          + CHAR(13) + CHAR(10)
PRINT N'        /// <param name="' + @InstanceName + '"></param>'                                                                                        + CHAR(13) + CHAR(10)
PRINT N'        /// <returns></returns>'                                                                                                                 + CHAR(13) + CHAR(10)
PRINT N'        [HttpPost("ajouter")]'                                                                                                                   + CHAR(13) + CHAR(10)
PRINT N'        public async Task<ActionResult<bool>> Ajouter' + LEFT(@ObjectName, LEN(@ObjectName)-4) + '([FromBody] ' + @ObjectName + ' ' + @InstanceName + ')' + CHAR(13) + CHAR(10)
PRINT N'        {'                                                                                                                                       + CHAR(13) + CHAR(10)
PRINT N'            var resultat = await _' + @InstanceName + 'Business.Ajouter' + LEFT(@ObjectName, LEN(@ObjectName)-4) + 'Async(' + @InstanceName + ');' + CHAR(13) + CHAR(10)
PRINT N'            return Ok(resultat);'                                                                                                                + CHAR(13) + CHAR(10)
PRINT N'        }'                                                                                                                                       + CHAR(13) + CHAR(10)
PRINT CHAR(13) + CHAR(10)

-- Modifier
PRINT N'        /// <summary>'                                                                                                                           + CHAR(13) + CHAR(10)
PRINT N'        /// Modifier ' + LEFT(@ObjectName, LEN(@ObjectName)-4) + '.'                                                                            + CHAR(13) + CHAR(10)
PRINT N'        /// </summary>'                                                                                                                          + CHAR(13) + CHAR(10)
PRINT N'        /// <param name="' + @InstanceName + '"></param>'                                                                                        + CHAR(13) + CHAR(10)
PRINT N'        /// <returns></returns>'                                                                                                                 + CHAR(13) + CHAR(10)
PRINT N'        [HttpPut("modifier")]'                                                                                                                   + CHAR(13) + CHAR(10)
PRINT N'        public async Task<ActionResult<bool>> Modifier' + LEFT(@ObjectName, LEN(@ObjectName)-4) + '([FromBody] ' + @ObjectName + ' ' + @InstanceName + ')' + CHAR(13) + CHAR(10)
PRINT N'        {'                                                                                                                                       + CHAR(13) + CHAR(10)
PRINT N'            var resultat = await _' + @InstanceName + 'Business.Modifier' + LEFT(@ObjectName, LEN(@ObjectName)-4) + 'Async(' + @InstanceName + ');' + CHAR(13) + CHAR(10)
PRINT N'            return Ok(resultat);'                                                                                                                + CHAR(13) + CHAR(10)
PRINT N'        }'                                                                                                                                       + CHAR(13) + CHAR(10)
PRINT CHAR(13) + CHAR(10)

-- Supprimer par PK
PRINT N'        /// <summary>'                                                                                                                           + CHAR(13) + CHAR(10)
PRINT N'        /// Supprimer ' + LEFT(@ObjectName, LEN(@ObjectName)-4) + '.'                                                                           + CHAR(13) + CHAR(10)
PRINT N'        /// </summary>'                                                                                                                          + CHAR(13) + CHAR(10)
PRINT @PARAMS_LIST
PRINT N'        /// <returns></returns>'                                                                                                                 + CHAR(13) + CHAR(10)
PRINT N'        [HttpDelete("supprimer' + @PARAMS_ROUTE_PK + '")]'                                                                                      + CHAR(13) + CHAR(10)
PRINT N'        public async Task<ActionResult<bool>> Supprimer' + LEFT(@ObjectName, LEN(@ObjectName)-4) + '(' + @PARAMETERS_PK + ')'                   + CHAR(13) + CHAR(10)
PRINT N'        {'                                                                                                                                       + CHAR(13) + CHAR(10)
PRINT N'            var resultat = await _' + @InstanceName + 'Business.Supprimer' + LEFT(@ObjectName, LEN(@ObjectName)-4) + 'Async(' + @PARAMS_PK + ');' + CHAR(13) + CHAR(10)
PRINT N'            return Ok(resultat);'                                                                                                                + CHAR(13) + CHAR(10)
PRINT N'        }'                                                                                                                                       + CHAR(13) + CHAR(10)
PRINT CHAR(13) + CHAR(10)

-- Supprimer par Condition
PRINT N'        /// <summary>'                                                                                                                           + CHAR(13) + CHAR(10)
PRINT N'        /// Supprimer ' + LEFT(@ObjectName, LEN(@ObjectName)-4) + ' par condition.'                                                             + CHAR(13) + CHAR(10)
PRINT N'        /// </summary>'                                                                                                                          + CHAR(13) + CHAR(10)
PRINT N'        /// <param name="critereRecherche"></param>'                                                                                             + CHAR(13) + CHAR(10)
PRINT N'        /// <returns></returns>'                                                                                                                 + CHAR(13) + CHAR(10)
PRINT N'        [HttpPost("supprimer-par-condition")]'                                                                                                   + CHAR(13) + CHAR(10)
PRINT N'        public async Task<ActionResult<bool>> Supprimer' + LEFT(@ObjectName, LEN(@ObjectName)-4) + 'ParCondition([FromBody] CritereRecherche critereRecherche)' + CHAR(13) + CHAR(10)
PRINT N'        {'                                                                                                                                       + CHAR(13) + CHAR(10)
PRINT N'            var resultat = await _' + @InstanceName + 'Business.Supprimer' + LEFT(@ObjectName, LEN(@ObjectName)-4) + 'ParConditionAsync(critereRecherche);'  + CHAR(13) + CHAR(10)
PRINT N'            return Ok(resultat);'                                                                                                                + CHAR(13) + CHAR(10)
PRINT N'        }'                                                                                                                                       + CHAR(13) + CHAR(10)
PRINT CHAR(13) + CHAR(10)

-- Obtenir par PK
PRINT N'        /// <summary>'                                                                                                                           + CHAR(13) + CHAR(10)
PRINT N'        /// Obtenir ' + LEFT(@ObjectName, LEN(@ObjectName)-4) + '.'                                                                             + CHAR(13) + CHAR(10)
PRINT N'        /// </summary>'                                                                                                                          + CHAR(13) + CHAR(10)
PRINT @PARAMS_LIST
PRINT N'        /// <returns></returns>'                                                                                                                 + CHAR(13) + CHAR(10)
PRINT N'        [HttpGet("obtenir' + @PARAMS_ROUTE_PK + '")]'                                                                                           + CHAR(13) + CHAR(10)
PRINT N'        public async Task<ActionResult<' + @ObjectName + '>> Obtenir' + LEFT(@ObjectName, LEN(@ObjectName)-4) + 'Par' + @COLUMNS_PK + '(' + @PARAMETERS_PK + ')' + CHAR(13) + CHAR(10)
PRINT N'        {'                                                                                                                                       + CHAR(13) + CHAR(10)
PRINT N'            var resultat = await _' + @InstanceName + 'Business.Obtenir' + LEFT(@ObjectName, LEN(@ObjectName)-4) + 'Par' + @COLUMNS_PK + 'Async(' + @PARAMS_PK + ');' + CHAR(13) + CHAR(10)
PRINT N'            return Ok(resultat);'                                                                                                                + CHAR(13) + CHAR(10)
PRINT N'        }'                                                                                                                                       + CHAR(13) + CHAR(10)
PRINT CHAR(13) + CHAR(10)

-- Liste complète
PRINT N'        /// <summary>'                                                                                                                           + CHAR(13) + CHAR(10)
PRINT N'        /// Liste ' + @TableName + '.'                                                                                                           + CHAR(13) + CHAR(10)
PRINT N'        /// </summary>'                                                                                                                          + CHAR(13) + CHAR(10)
PRINT N'        /// <returns></returns>'                                                                                                                 + CHAR(13) + CHAR(10)
PRINT N'        [HttpGet("liste")]'                                                                                                                      + CHAR(13) + CHAR(10)
PRINT N'        public async Task<ActionResult<List<' + @ObjectName + '>>> Liste' + @TableName + '()'                                                   + CHAR(13) + CHAR(10)
PRINT N'        {'                                                                                                                                       + CHAR(13) + CHAR(10)
PRINT N'            List<' + @ObjectName + '> resultat = await _' + @InstanceName + 'Business.Liste' + @TableName + 'Async();'                          + CHAR(13) + CHAR(10)
PRINT N'            return Ok(resultat);'                                                                                                                + CHAR(13) + CHAR(10)
PRINT N'        }'                                                                                                                                       + CHAR(13) + CHAR(10)
PRINT CHAR(13) + CHAR(10)

-- Liste par Condition
PRINT N'        /// <summary>'                                                                                                                           + CHAR(13) + CHAR(10)
PRINT N'        /// Liste ' + @TableName + ' par condition.'                                                                                             + CHAR(13) + CHAR(10)
PRINT N'        /// </summary>'                                                                                                                          + CHAR(13) + CHAR(10)
PRINT N'        /// <param name="critereRecherche"></param>'                                                                                             + CHAR(13) + CHAR(10)
PRINT N'        /// <returns></returns>'                                                                                                                 + CHAR(13) + CHAR(10)
PRINT N'        [HttpPost("liste-par-condition")]'                                                                                                       + CHAR(13) + CHAR(10)
PRINT N'        public async Task<ActionResult<List<' + @ObjectName + '>>> Liste' + @TableName + 'ParCondition([FromBody] CritereRecherche critereRecherche)' + CHAR(13) + CHAR(10)
PRINT N'        {'                                                                                                                                       + CHAR(13) + CHAR(10)
PRINT N'            List<' + @ObjectName + '> resultat = await _' + @InstanceName + 'Business.Liste' + @TableName + 'ParConditionAsync(critereRecherche);' + CHAR(13) + CHAR(10)
PRINT N'            return Ok(resultat);'                                                                                                                + CHAR(13) + CHAR(10)
PRINT N'        }'                                                                                                                                       + CHAR(13) + CHAR(10)
PRINT CHAR(13) + CHAR(10)

-- Liste par Page
PRINT N'        /// <summary>'                                                                                                                           + CHAR(13) + CHAR(10)
PRINT N'        /// Liste ' + @TableName + ' avec pagination.'                                                                                           + CHAR(13) + CHAR(10)
PRINT N'        /// </summary>'                                                                                                                          + CHAR(13) + CHAR(10)
PRINT N'        /// <param name="pageNumero">Numéro de la page (commence à 1).</param>'                                                                  + CHAR(13) + CHAR(10)
PRINT N'        /// <param name="pageTaille">Nombre d''éléments par page.</param>'                                                                       + CHAR(13) + CHAR(10)
PRINT N'        /// <returns></returns>'                                                                                                                 + CHAR(13) + CHAR(10)
PRINT N'        [HttpGet("liste-par-page/{pageNumero}/{pageTaille}")]'                                                                                   + CHAR(13) + CHAR(10)
PRINT N'        public async Task<ActionResult<ResultatPage<' + @ObjectName + '>>> Liste' + @TableName + 'ParPage([FromRoute] int pageNumero, [FromRoute] int pageTaille)' + CHAR(13) + CHAR(10)
PRINT N'        {'                                                                                                                                       + CHAR(13) + CHAR(10)
PRINT N'            var resultat = await _' + @InstanceName + 'Business.Liste' + @TableName + 'ParPageAsync(pageNumero, pageTaille);'                    + CHAR(13) + CHAR(10)
PRINT N'            return Ok(resultat);'                                                                                                                + CHAR(13) + CHAR(10)
PRINT N'        }'                                                                                                                                       + CHAR(13) + CHAR(10)
PRINT CHAR(13) + CHAR(10)

-- Liste par Condition par Page
PRINT N'        /// <summary>'                                                                                                                           + CHAR(13) + CHAR(10)
PRINT N'        /// Liste ' + @TableName + ' par condition avec pagination.'                                                                             + CHAR(13) + CHAR(10)
PRINT N'        /// </summary>'                                                                                                                          + CHAR(13) + CHAR(10)
PRINT N'        /// <param name="critereRecherche"></param>'                                                                                             + CHAR(13) + CHAR(10)
PRINT N'        /// <param name="pageNumero">Numéro de la page (commence à 1).</param>'                                                                  + CHAR(13) + CHAR(10)
PRINT N'        /// <param name="pageTaille">Nombre d''éléments par page.</param>'                                                                       + CHAR(13) + CHAR(10)
PRINT N'        /// <returns></returns>'                                                                                                                 + CHAR(13) + CHAR(10)
PRINT N'        [HttpPost("liste-par-condition-par-page/{pageNumero}/{pageTaille}")]'                                                                    + CHAR(13) + CHAR(10)
PRINT N'        public async Task<ActionResult<ResultatPage<' + @ObjectName + '>>> Liste' + @TableName + 'ParConditionParPage([FromBody] CritereRecherche critereRecherche, [FromRoute] int pageNumero, [FromRoute] int pageTaille)' + CHAR(13) + CHAR(10)
PRINT N'        {'                                                                                                                                       + CHAR(13) + CHAR(10)
PRINT N'            var resultat = await _' + @InstanceName + 'Business.Liste' + @TableName + 'ParConditionParPageAsync(critereRecherche, pageNumero, pageTaille);' + CHAR(13) + CHAR(10)
PRINT N'            return Ok(resultat);'                                                                                                                + CHAR(13) + CHAR(10)
PRINT N'        }'                                                                                                                                       + CHAR(13) + CHAR(10)

PRINT N'    }'                                                                                                                                           + CHAR(13) + CHAR(10)
PRINT N'}'                                                                                                                                               + CHAR(13) + CHAR(10)
-- ============================================================
-- Injection de dépendances (à copier dans Program.cs)
-- ============================================================
PRINT N''
PRINT N'/*'
PRINT N'    ============================================================'
PRINT N'    INJECTION DE DÉPENDANCES — copier dans Program.cs'
PRINT N'    ============================================================'
PRINT N''
PRINT N'    builder.Services.AddScoped<I' + @ObjectName + 'Business, ' + @ObjectName + 'Business>();'
PRINT N'    builder.Services.AddScoped<I' + @ObjectName + 'Repository, ' + @ObjectName + 'Repository>();'
PRINT N''
PRINT N'*/'