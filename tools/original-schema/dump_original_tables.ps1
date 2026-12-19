# Read-only dump of the original POS catalog into a SQL Server 2012 CREATE script.
# Never writes to the original database. Does not copy table data.
param(
    [string]$Server = '.\SQLEXPRESS',
    [string]$OriginalDatabase = 'HDPOSsmartV2.2026.11.12',
    [string]$OutFile = $(Join-Path $PSScriptRoot '..\..\Infrastructure\Data\Migrations\0014_original_tables.sql'),
    [switch]$StripPrefixes,
    [switch]$DropPrefixedFirst
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Data

function Quote-Ident([string]$name) {
    return '[' + ($name -replace ']', ']]') + ']'
}

function Convert-TableName([string]$name) {
    if (-not $StripPrefixes) { return $name }
    if ($name.StartsWith('tbl_DYN_')) { return $name.Substring(8) }
    if ($name.StartsWith('tbl_OM_')) { return 'OM_' + $name.Substring(7) }
    return $name
}

function Convert-ObjectName([string]$name) {
    if (-not $StripPrefixes) { return $name }
    return ($name -replace 'tbl_DYN_', '' -replace 'tbl_OM_', 'OM_')
}

function Format-Type($typeName, $maxLength, $precision, $scale) {
    switch ($typeName) {
        'varchar' { if ($maxLength -eq -1) { return 'varchar(max)' } else { return "varchar($maxLength)" } }
        'char' { return "char($maxLength)" }
        'nvarchar' { if ($maxLength -eq -1) { return 'nvarchar(max)' } else { return "nvarchar($([int]($maxLength / 2)))" } }
        'nchar' { return "nchar($([int]($maxLength / 2)))" }
        'varbinary' { if ($maxLength -eq -1) { return 'varbinary(max)' } else { return "varbinary($maxLength)" } }
        'binary' { return "binary($maxLength)" }
        'decimal' { return "decimal($precision,$scale)" }
        'numeric' { return "numeric($precision,$scale)" }
        'float' { if ($precision -eq 53) { return 'float' } else { return "float($precision)" } }
        'real' { return 'real' }
        'datetime2' { return "datetime2($scale)" }
        'time' { return "time($scale)" }
        'datetimeoffset' { return "datetimeoffset($scale)" }
        default { return $typeName }
    }
}

function Invoke-Rows($connection, $sql) {
    $cmd = $connection.CreateCommand()
    $text = [string]$sql
    $cmd.CommandText = $text
    $cmd.CommandTimeout = 120
    $reader = $cmd.ExecuteReader()
    $table = New-Object System.Data.DataTable
    $table.Load($reader)
    $reader.Close()
    $cmd.Dispose()
    return ,$table
}

$conn = New-Object System.Data.SqlClient.SqlConnection
$conn.ConnectionString = "Server=$Server;Database=$OriginalDatabase;Integrated Security=True;TrustServerCertificate=True;ApplicationIntent=ReadOnly"
$conn.Open()
try {
    $tables = Invoke-Rows $conn @"
SELECT t.object_id, t.name
FROM sys.tables t
WHERE t.is_ms_shipped = 0
ORDER BY t.name
"@

    $columns = Invoke-Rows $conn @"
SELECT c.object_id, c.column_id, c.name, ty.name AS type_name, c.max_length, c.precision, c.scale,
       c.is_nullable, dc.name AS default_name, dc.definition AS default_definition
FROM sys.columns c
INNER JOIN sys.tables t ON t.object_id = c.object_id
INNER JOIN sys.types ty ON ty.user_type_id = c.user_type_id
LEFT JOIN sys.default_constraints dc ON dc.object_id = c.default_object_id
WHERE t.is_ms_shipped = 0
ORDER BY c.object_id, c.column_id
"@

    $pks = Invoke-Rows $conn @"
SELECT i.object_id, i.name AS pk_name, c.name AS column_name, ic.key_ordinal, ic.is_descending_key
FROM sys.indexes i
INNER JOIN sys.tables t ON t.object_id = i.object_id
INNER JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
INNER JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
WHERE t.is_ms_shipped = 0 AND i.is_primary_key = 1 AND ic.is_included_column = 0
ORDER BY i.object_id, ic.key_ordinal
"@

    $indexes = Invoke-Rows $conn @"
SELECT i.object_id, i.index_id, i.name AS index_name, i.is_unique, i.type_desc
FROM sys.indexes i
INNER JOIN sys.tables t ON t.object_id = i.object_id
WHERE t.is_ms_shipped = 0 AND i.index_id > 0 AND i.is_primary_key = 0 AND i.is_hypothetical = 0
ORDER BY i.object_id, i.index_id
"@

    $indexCols = Invoke-Rows $conn @"
SELECT ic.object_id, ic.index_id, c.name AS column_name, ic.key_ordinal, ic.is_descending_key, ic.is_included_column, ic.index_column_id
FROM sys.index_columns ic
INNER JOIN sys.indexes i ON i.object_id = ic.object_id AND i.index_id = ic.index_id
INNER JOIN sys.tables t ON t.object_id = ic.object_id
INNER JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
WHERE t.is_ms_shipped = 0 AND i.index_id > 0 AND i.is_primary_key = 0
ORDER BY ic.object_id, ic.index_id, ic.is_included_column, ic.key_ordinal, ic.index_column_id
"@
}
finally {
    $conn.Close()
}

$colsByTable = @{}
foreach ($row in $columns.Rows) {
    $id = [int]$row.object_id
    if (-not $colsByTable.ContainsKey($id)) { $colsByTable[$id] = New-Object System.Collections.Generic.List[object] }
    $colsByTable[$id].Add($row)
}

$pkByTable = @{}
$pkNameByTable = @{}
foreach ($row in $pks.Rows) {
    $id = [int]$row.object_id
    if (-not $pkByTable.ContainsKey($id)) {
        $pkByTable[$id] = New-Object System.Collections.Generic.List[object]
        $pkNameByTable[$id] = [string]$row.pk_name
    }
    $pkByTable[$id].Add($row)
}

$idxByTable = @{}
foreach ($row in $indexes.Rows) {
    $id = [int]$row.object_id
    if (-not $idxByTable.ContainsKey($id)) { $idxByTable[$id] = New-Object System.Collections.Generic.List[object] }
    $idxByTable[$id].Add($row)
}

$idxColsByKey = @{}
foreach ($row in $indexCols.Rows) {
    $key = "$([int]$row.object_id):$([int]$row.index_id)"
    if (-not $idxColsByKey.ContainsKey($key)) { $idxColsByKey[$key] = New-Object System.Collections.Generic.List[object] }
    $idxColsByKey[$key].Add($row)
}

$sb = New-Object System.Text.StringBuilder
[void]$sb.AppendLine('-- SmartPOS original catalog tables (schema only, empty).')
[void]$sb.AppendLine('-- Source catalog read-only. SQL Server 2012 safe. No original store data is copied.')
if ($StripPrefixes) {
    [void]$sb.AppendLine('-- Table names drop tbl_DYN_ (tbl_OM_* become OM_*). Existing SmartPOS tables with the same name are kept.')
}
else {
    [void]$sb.AppendLine('-- Original prefixed names. These tables sit beside the SmartPOS app tables from migrations 0001-0013.')
}
[void]$sb.AppendLine('-- The app still reads and writes the SmartPOS tables from migrations 0001-0013.')
[void]$sb.AppendLine('')

if ($DropPrefixedFirst) {
    [void]$sb.AppendLine('-- Remove prefixed copies created by the first 0014 script.')
    foreach ($table in $tables.Rows) {
        $prefixed = [string]$table.name
        [void]$sb.AppendLine("IF OBJECT_ID(N'dbo.$prefixed', N'U') IS NOT NULL DROP TABLE dbo.$(Quote-Ident $prefixed);")
    }
    [void]$sb.AppendLine('GO')
    [void]$sb.AppendLine('')
}

$tableCount = 0
$indexCount = 0
foreach ($table in $tables.Rows) {
    $objectId = [int]$table.object_id
    $origName = [string]$table.name
    $tableName = Convert-TableName $origName
    $quotedTable = Quote-Ident $tableName
    $tableCount++

    [void]$sb.AppendLine("IF OBJECT_ID(N'dbo.$tableName', N'U') IS NULL")
    [void]$sb.AppendLine('BEGIN')
    [void]$sb.AppendLine("    CREATE TABLE dbo.$quotedTable")
    [void]$sb.AppendLine('    (')

    $colLines = New-Object System.Collections.Generic.List[string]
    foreach ($col in $colsByTable[$objectId]) {
        $typeSql = Format-Type ([string]$col.type_name) ([int]$col.max_length) ([int]$col.precision) ([int]$col.scale)
        $nullSql = if ([bool]$col.is_nullable) { 'NULL' } else { 'NOT NULL' }
        $line = "        $(Quote-Ident ([string]$col.name)) $typeSql $nullSql"
        if ($col.default_name -isnot [DBNull] -and $col.default_definition -isnot [DBNull]) {
            $line += " CONSTRAINT $(Quote-Ident (Convert-ObjectName ([string]$col.default_name))) DEFAULT $($col.default_definition)"
        }
        $colLines.Add($line)
    }

    if ($pkByTable.ContainsKey($objectId)) {
        $pkParts = foreach ($pk in $pkByTable[$objectId]) {
            $dir = if ([bool]$pk.is_descending_key) { 'DESC' } else { 'ASC' }
            "$(Quote-Ident ([string]$pk.column_name)) $dir"
        }
        $colLines.Add("        CONSTRAINT $(Quote-Ident (Convert-ObjectName $pkNameByTable[$objectId])) PRIMARY KEY CLUSTERED ($($pkParts -join ', '))")
    }

    for ($i = 0; $i -lt $colLines.Count; $i++) {
        $suffix = if ($i -lt $colLines.Count - 1) { ',' } else { '' }
        [void]$sb.AppendLine($colLines[$i] + $suffix)
    }

    [void]$sb.AppendLine('    );')

    if ($idxByTable.ContainsKey($objectId)) {
        foreach ($idx in $idxByTable[$objectId]) {
            $indexId = [int]$idx.index_id
            $indexName = Convert-ObjectName ([string]$idx.index_name)
            $key = "$objectId`:$indexId"
            $keys = New-Object System.Collections.Generic.List[string]
            $included = New-Object System.Collections.Generic.List[string]
            foreach ($ic in $idxColsByKey[$key]) {
                if ([bool]$ic.is_included_column) {
                    $included.Add((Quote-Ident ([string]$ic.column_name)))
                }
                else {
                    $dir = if ([bool]$ic.is_descending_key) { 'DESC' } else { 'ASC' }
                    $keys.Add("$(Quote-Ident ([string]$ic.column_name)) $dir")
                }
            }
            $unique = if ([bool]$idx.is_unique) { 'UNIQUE ' } else { '' }
            $typeSql = if ([string]$idx.type_desc -eq 'CLUSTERED') { 'CLUSTERED' } else { 'NONCLUSTERED' }
            [void]$sb.AppendLine("    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.$tableName') AND name = N'$($indexName.Replace("'", "''"))')")
            [void]$sb.AppendLine("        CREATE $($unique)$typeSql INDEX $(Quote-Ident $indexName) ON dbo.$quotedTable ($($keys -join ', '))" + $(if ($included.Count -gt 0) { " INCLUDE ($($included -join ', '))" } else { '' }) + ';')
            $indexCount++
        }
    }

    [void]$sb.AppendLine('END')
    [void]$sb.AppendLine('GO')
    [void]$sb.AppendLine('')
}

$outPath = [System.IO.Path]::GetFullPath($OutFile)
$outDir = Split-Path $outPath -Parent
if (-not (Test-Path $outDir)) { New-Item -ItemType Directory -Path $outDir | Out-Null }
[System.IO.File]::WriteAllText($outPath, $sb.ToString(), (New-Object System.Text.UTF8Encoding $false))

Write-Host "Wrote $tableCount tables and $indexCount indexes to $outPath"
Write-Host ("Bytes=" + (Get-Item $outPath).Length)
