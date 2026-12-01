param([ValidateSet('chemistry','biology')][string]$Subject,[ValidateSet('pt','en')][string]$Language)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$data = Get-Content -LiteralPath 'subject-showcases.json' -Raw -Encoding UTF8 | ConvertFrom-Json
$script = $data.$Subject.$Language
$lines = @($script.intro) + @($script.labs | ForEach-Object { $_.speech }) + @($script.closing)
$folder = "public/voiceover/$Subject-$Language-source"
New-Item -ItemType Directory -Force $folder | Out-Null
$voice = if ($Language -eq 'pt') { 'pt-BR-FranciscaNeural' } else { 'en-US-JennyNeural' }
for ($i = 0; $i -lt $lines.Count; $i++) {
  $id = '{0:D2}' -f ($i + 1)
  $target = Join-Path $folder "$id.mp3"
  uv tool run --from edge-tts edge-tts --voice $voice --rate=-5% --text $lines[$i] --write-media $target
  if ($LASTEXITCODE -ne 0) { throw "Falha ao gerar $Subject $Language $id" }
  Write-Output "$Subject $Language $id"
}
