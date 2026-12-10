$assets = Join-Path $PSScriptRoot "assets"
$zip = Join-Path $PSScriptRoot "dietitian.zip"

Remove-Item $zip -Force -ErrorAction Ignore
Compress-Archive -Path (Join-Path $assets "*") -DestinationPath $zip
