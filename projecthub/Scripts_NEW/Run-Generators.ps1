param (
    [string]$Server = "localhost",
    [string]$Database = "SaasProjectManagement",
    [switch]$AllTables
)

$ErrorActionPreference = "Stop"

$scriptsDir = Join-Path $PSScriptRoot "SQLSCRIPTNEW"
$projectDir = Join-Path $PSScriptRoot "ProjectName"

# --- Validation ---
Write-Host "Validating environment..." -ForegroundColor Cyan

# Check SQL Server connection
$testConnection = sqlcmd -S $Server -d master -h -1 -W -Q "SELECT 1" 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Host "Error: Cannot connect to SQL Server '$Server'. Please ensure SQL Server is running." -ForegroundColor Red
    Write-Host "You can change server with: -Server <servername>" -ForegroundColor Yellow
    exit 1
}

if (-not (Test-Path $scriptsDir)) {
    Write-Host "Error: Cannot find SQLSCRIPTNEW directory at $scriptsDir" -ForegroundColor Red
    exit 1
}

Write-Host "Validation passed!" -ForegroundColor Green

function Get-ConfigValue($key) {
    # Using format -h -1 to remove headers, -W to trim spaces
    $val = sqlcmd -S $Server -d $Database -h -1 -W -Q "SET NOCOUNT ON; SELECT ConfigValue FROM SoftPro_GenerationConfig WHERE ConfigKey='$key'"
    if ($val -ne $null -and $val.Count -gt 0) {
        $clean = ($val | Where-Object { -not [string]::IsNullOrWhiteSpace($_) }) -join ""
        return $clean.Trim()
    }
    return ""
}

function Ensure-Dir($path) {
    if (-not (Test-Path $path)) {
        New-Item -ItemType Directory -Path $path -Force | Out-Null
    }
}

function Run-Generator($scriptPath, $outputPath) {
    Write-Host "  -> Generating: $(Split-Path $outputPath -Leaf)"
    Ensure-Dir (Split-Path $outputPath -Parent)
    
    $output = sqlcmd -S $Server -d $Database -i "$scriptPath" -b -y 0 -Y 0 -w 65535
    
    $cleanOutput = $output | Where-Object { 
        $_ -notmatch '^\s*\(\d+\s+(rows? affected|lignes? affectées?)\)\s*$' 
    }
    
    $cleanOutput | Out-File -FilePath $outputPath -Encoding UTF8
}

function Generate-ForTable($tableName) {
    Write-Host ("=" * 50)
    Write-Host "Processing Table: $tableName" -ForegroundColor Cyan
    Write-Host ("=" * 50)

    # 1. Update the Configuration in SQL Server for THIS table
    $objectName = $tableName + "Core"
    
    $updateConfigSql = @"
MERGE [dbo].[SoftPro_GenerationConfig] AS target
USING (VALUES ('TableName', '$tableName'), ('ObjectName', '$objectName')) AS source (ConfigKey, ConfigValue)
ON target.ConfigKey = source.ConfigKey
WHEN MATCHED THEN
    UPDATE SET target.ConfigValue = source.ConfigValue;
"@
    
    # Run the dynamic update statement, then Config_CliniPro.sql to recalculate derived values
    sqlcmd -S $Server -d $Database -Q $updateConfigSql -b | Out-Null
    sqlcmd -S $Server -d $Database -i "$scriptsDir\Config_CliniPro.sql" -b | Out-Null

    # 2. Re-fetch configuration to get the derived instance names
    $classNameBusiness = Get-ConfigValue "ClassName_Business"
    $classNameMapper = Get-ConfigValue "ClassName_Mapper"
    $classNameRepository = Get-ConfigValue "ClassName_Repository"
    $folderExtended = Get-ConfigValue "FolderExtended"
    
    $ext = ""
    if (-not [string]::IsNullOrWhiteSpace($folderExtended)) {
        $ext = "\$folderExtended"
    }

    # 3. Define the Map
    $map = @(
        @{ Script = "0. Model Class\1. Model\Generation_Classes_CliniPro.sql"; Output = "Domain\Models$ext\${objectName}.cs" },
        @{ Script = "0. Model Class\2. CRUD\Generation_PS_CliniPro.sql"; Output = "Infrastructure\SQL\${objectName}_PS.sql" },
        @{ Script = "1. Interface\Generation_Business_Interface_CliniPro.sql"; Output = "Domain\Interfaces$ext\Business\I${objectName}Business.cs" },
        @{ Script = "1. Interface\Generation_Repository_Interface_CliniPro.sql"; Output = "Domain\Interfaces$ext\Repository\I${objectName}Repository.cs" },
        @{ Script = "2. Business\Generation_Business_CliniPro.sql"; Output = "Application$ext\${classNameBusiness}.cs" },
        @{ Script = "3. Infrastruture\Generation_Constantes_CliniPro.sql"; Output = "Infrastructure$ext\${objectName}Constants.cs" },
        @{ Script = "3. Infrastruture\Generation_Mapper_CliniPro.sql"; Output = "Infrastructure$ext\${classNameMapper}.cs" },
        @{ Script = "3. Infrastruture\Generation_Repository_CliniPro.sql"; Output = "Infrastructure$ext\${classNameRepository}.cs" },
        @{ Script = "4. WebAPI\Generation_Controller_CliniPro.sql"; Output = "WebApi\Controllers$ext\${objectName}Controller.cs" }
    )

    # 4. Execute generators
    foreach ($item in $map) {
        $inPath = Join-Path $scriptsDir $item.Script
        $outPath = Join-Path $projectDir $item.Output
        
        if (Test-Path $inPath) {
            Run-Generator $inPath $outPath
        }
        else {
            Write-Host "Warning: Script not found - $inPath" -ForegroundColor Yellow
        }
    }
}

# --- Main Logic ---

# Ensure initial config table exists
Write-Host "Initializing configuration in database '$Database'..." -ForegroundColor Cyan
$configResult = sqlcmd -S $Server -d $Database -i "$scriptsDir\Config_CliniPro.sql" -b 2>&1

if ($LASTEXITCODE -ne 0) {
    Write-Host "Error: Failed to initialize configuration. Check if database '$Database' exists." -ForegroundColor Red
    Write-Host "Run with -Database <databasename> to specify a different database." -ForegroundColor Yellow
    exit 1
}

# Verify config table has the required entry
$tableName = Get-ConfigValue "TableName"
if ([string]::IsNullOrWhiteSpace($tableName)) {
    Write-Host "Error: No table configured. Please check Config_CliniPro.sql and set TableName." -ForegroundColor Red
    exit 1
}

Write-Host "Configuration initialized. Table: $tableName" -ForegroundColor Green

if ($AllTables) {
    Write-Host "Fetching all user tables in database: $Database..."
    # Query all base tables excluding system tables and the configuration table itself
    $query = "SET NOCOUNT ON; SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE' AND TABLE_NAME != 'SoftPro_GenerationConfig'"
    $tablesOutput = sqlcmd -S $Server -d $Database -h -1 -W -Q $query
    
    $tables = $tablesOutput | Where-Object { -not [string]::IsNullOrWhiteSpace($_) }
    
    if ($tables.Count -eq 0) {
        Write-Host "No tables found in $Database!" -ForegroundColor Yellow
        exit
    }
    
    Write-Host "Found $($tables.Count) tables. Starting batch generation..." -ForegroundColor Green
    
    foreach ($tbl in $tables) {
        $cleanTbl = $tbl.Trim()
        Generate-ForTable $cleanTbl
    }
    
}
else {
    Write-Host "Running for single table configured in Config_CliniPro.sql..."
    $singleTable = Get-ConfigValue "TableName"
    if ([string]::IsNullOrWhiteSpace($singleTable)) {
        Write-Host "Error: No table configured. Check Config_CliniPro.sql" -ForegroundColor Red
        exit
    }
    Generate-ForTable $singleTable
}

Write-Host ("=" * 50)
Write-Host "Execution Completed!" -ForegroundColor Green
