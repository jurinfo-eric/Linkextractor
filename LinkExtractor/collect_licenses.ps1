$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$assets = Get-Content 'obj/project.assets.json' -Raw | ConvertFrom-Json
$sb = New-Object System.Text.StringBuilder
[void]$sb.AppendLine('Licenties en kennisgevingen van externe componenten')
foreach ($lib in $assets.libraries.PSObject.Properties) {
 if ($lib.Value.type -ne 'package') { continue }
 $dir = $null
 foreach ($folder in $assets.packageFolders.PSObject.Properties.Name) {
  $candidate = Join-Path $folder $lib.Value.path
  if (Test-Path $candidate) { $dir = $candidate; break }
 }
 if (!$dir) { throw "Pakket niet gevonden: $($lib.Name)" }
 [void]$sb.AppendLine("`r`n===== $($lib.Name) =====")
 $spec = Get-ChildItem $dir -Filter *.nuspec | Select-Object -First 1
 if ($spec) {
  [xml]$xml = Get-Content $spec.FullName -Raw
  $meta = $xml.package.metadata
  foreach ($field in @('authors','copyright','license','licenseUrl','projectUrl')) {
   $node = $meta.SelectSingleNode("*[local-name()='$field']")
   if ($node) { [void]$sb.AppendLine("${field}: $($node.InnerText)") }
  }
  $license = $meta.SelectSingleNode("*[local-name()='license']")
  if ($license -and $license.GetAttribute('type') -eq 'file') {
   $lp = Join-Path $dir $license.InnerText
   if (!(Test-Path $lp)) { throw "Licentiebestand ontbreekt: $lp" }
   [void]$sb.AppendLine((Get-Content $lp -Raw))
  }
 }
 Get-ChildItem $dir -Recurse -File | Where-Object { $_.Name -match '^(license|licence|notice|thirdpartynotices|third-party-notices|copyright)([._-].*)?$' -and $_.Extension -notin @('.dll','.exe') } | ForEach-Object {
  [void]$sb.AppendLine("`r`n--- $($_.Name) ---")
  [void]$sb.AppendLine((Get-Content $_.FullName -Raw))
 }
}
[void]$sb.AppendLine("`r`n===== Apache License 2.0 =====")
[void]$sb.AppendLine((Get-Content 'Apache-2.0.txt' -Raw))
[void]$sb.AppendLine("`r`n===== MIT License (standard text; copyright holders listed above) =====")
[void]$sb.AppendLine((Get-Content 'MIT.txt' -Raw))
[IO.File]::WriteAllText((Join-Path $PSScriptRoot 'ThirdPartyLicenses.txt'),$sb.ToString(),(New-Object System.Text.UTF8Encoding($false)))
