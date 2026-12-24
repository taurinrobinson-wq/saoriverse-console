param(
    [string]$ProjectRoot = "C:\saoriverse-console\Velinor-Unity",
    [string]$OutputPath = "C:\saoriverse-console\VELINOR_SCRIPT_INVENTORY.csv"
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path -LiteralPath $ProjectRoot)) {
    throw "Project not found: $ProjectRoot"
}

$ProjectRoot = (Resolve-Path -LiteralPath $ProjectRoot).Path

# Exclude generated caches, Git internals and build output.
$excludedDirs = @(
    "Library", "Temp", "Obj", "obj", "Logs",
    "Build", "Builds", ".git", ".vs", ".vscode"
)

Write-Host "Scanning C# files in $ProjectRoot"

$files = @(
    Get-ChildItem -LiteralPath $ProjectRoot -Recurse -File -Filter "*.cs" |
    Where-Object {
        $relative = $_.FullName.Substring($ProjectRoot.Length).TrimStart('\')
        $segments = $relative -split '[\\/]'
        -not @($segments | Where-Object { $_ -in $excludedDirs }).Count
    } |
    Sort-Object FullName
)

# Read source files completely, once.
$sourceIndex = @{}

foreach ($file in $files) {
    $content = [System.IO.File\]::ReadAllText($file.FullName)
    $lines = [System.IO.File\]::ReadAllLines($file.FullName)
    $relative = $file.FullName.Substring($ProjectRoot.Length).TrimStart('\')

    $sourceIndex[$file.FullName] = [PSCustomObject]@{
        Path = $relative
        Content = $content
        Lines = $lines
        File = $file
    }
}

# Inspect Unity serialized assets for MonoScript GUID references.
$serializedFiles = @(
    Get-ChildItem -LiteralPath (Join-Path $ProjectRoot "Assets") -Recurse -File |
    Where-Object { $_.Extension -in @(".unity", ".prefab", ".asset") }
)

$guidReferences = @{}

foreach ($asset in $serializedFiles) {
    $text = [System.IO.File\]::ReadAllText($asset.FullName)

    foreach ($match in [regex\]::Matches(
        $text,
        'guid:\s*([a-fA-F0-9]{32})'
    )) {
        $guid = $match.Groups[1].Value.ToLowerInvariant()

        if (-not $guidReferences.ContainsKey($guid)) {
            $guidReferences[$guid] = @()
        }

        $guidReferences[$guid] += $asset.FullName.Substring(
            $ProjectRoot.Length
        ).TrimStart('\')
    }
}

$results = foreach ($entry in $sourceIndex.Values) {
    $text = $entry.Content
    $path = $entry.Path
    $file = $entry.File

    $classMatches = [regex\]::Matches(
        $text,
        '\b(?:class|struct|interface|enum)\s+([A-Za-z_]\w*)'
    )

    $types = @(
        foreach ($match in $classMatches) {
            $match.Groups[1].Value
        }
    ) | Select-Object -Unique

    # Approximate references to types declared in other files.
    # These are candidates for review, not verified dependencies.
    $referencedFiles = @(
        foreach ($other in $sourceIndex.Values) {
            if ($other.Path -eq $path) { continue }

            foreach ($type in $types) {
                if ($other.Content -match ("\b" + [regex\]::Escape($type) + "\b")) {
                    $other.Path
                    break
                }
            }
        }
    ) | Select-Object -Unique

    $metaPath = $file.FullName + ".meta"
    $guid = ""
    $assetRefs = @()

    if (Test-Path -LiteralPath $metaPath) {
        $metaText = [System.IO.File\]::ReadAllText($metaPath)
        $guidMatch = [regex\]::Match(
            $metaText,
            '(?m)^guid:\s*([a-fA-F0-9]{32})'
        )

        if ($guidMatch.Success) {
            $guid = $guidMatch.Groups[1].Value.ToLowerInvariant()

            if ($guidReferences.ContainsKey($guid)) {
                $assetRefs = @($guidReferences[$guid] | Select-Object -Unique)
            }
        }
    }

    $category = if ($path -match '(^|[\\/])Editor([\\/]|$)') {
        "Editor"
    } elseif ($path -match '(^|[\\/])(Testing|Tests)([\\/]|$)') {
        "Testing"
    } elseif ($path -match 'Spine|ThirdParty|Plugins') {
        "Possible third-party"
    } else {
        "Project/runtime - verify"
    }

    [PSCustomObject]@{
        File = $path
        Category = $category
        PhysicalLineCount = $entry.Lines.Count
        SHA256 = (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash
        DeclaredTypes = ($types -join "; ")
        MonoScriptGuid = $guid
        SerializedReferenceCount = $assetRefs.Count
        SerializedReferences = ($assetRefs -join "; ")
        CodeReferenceFileCount = $referencedFiles.Count
        CodeReferenceFiles = ($referencedFiles -join "; ")
        HasAwake = $text -match '\bAwake\s*\('
        HasOnEnable = $text -match '\bOnEnable\s*\('
        HasStart = $text -match '\bStart\s*\('
        HasUpdate = $text -match '\bUpdate\s*\('
        HasOnDisable = $text -match '\bOnDisable\s*\('
        HasOnDestroy = $text -match '\bOnDestroy\s*\('
        HasStaticFields = $text -match '\bstatic\s+(?:readonly\s+?[\w<>,\[\]\s]+\s+\w+\s*[;=]')
        HasRuntimeInitialize = $text -match 'RuntimeInitializeOnLoadMethod'
        HasEditorInitialize = $text -match 'InitializeOnLoad'
        HasDontDestroyOnLoad = $text -match '\bDontDestroyOnLoad\s*\('
        HasEvents = $text -match '\bevent\b|UnityEvent|Action<'
        HasResourcesLoad = $text -match 'Resources\.Load'
        HasObjectSearch = $text -match 'FindObject|FindAnyObject|FindFirstObject|FindObjectsByType'
        HasFileIO = $text -match '\bFile\.(Read|Write|Append|\bDirectory\.')
        ReviewStatus = "NOT REVIEWED"
        DependencyStatus = "UNVERIFIED"
    }
}

$results = @($results | Sort-Object File)

$results | Export-Csv -LiteralPath $OutputPath -NoTypeInformation -Encoding UTF8

Write-Host ""
Write-Host "AUDIT INVENTORY COMPLETE"
Write-Host "C# files: $($results.Count)"
Write-Host "Total physical lines: $(($results | Measure-Object PhysicalLineCount -Sum).Sum)"
Write-Host "Files with serialized references: $( @($results | Where-Object SerializedReferenceCount -gt 0).Count )"
Write-Host "Files with runtime initialization: $( @($results | Where-Object HasRuntimeInitialize).Count )"
Write-Host "Files using DontDestroyOnLoad: $( @($results | Where-Object HasDontDestroyOnLoad).Count )"
Write-Host "Output: $OutputPath"
Write-Host ""
Write-Host "All source files remain unchanged."