$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) {
  throw "No se encontro csc.exe en $csc"
}
$src = Join-Path $PSScriptRoot "SaveDecoderPortable.cs"
$out = Join-Path $PSScriptRoot "SaveDecoderStudio.exe"
$ico = Join-Path $PSScriptRoot "app.ico"
$hdr = Join-Path $PSScriptRoot "logo-header.png"
$cscArgs = @("/nologo", "/target:winexe", "/optimize+", "/out:$out")
if (Test-Path $ico) { $cscArgs += "/win32icon:$ico"; $cscArgs += "/resource:$ico,app.ico" }
if (Test-Path $hdr) { $cscArgs += "/resource:$hdr,logo-header.png" }
$iconsDir = Join-Path $PSScriptRoot "assets\icons"
if (Test-Path $iconsDir) {
  Get-ChildItem $iconsDir -Filter "*.png" | ForEach-Object {
    $resName = "icon_" + $_.BaseName + ".png"
    $cscArgs += "/resource:$($_.FullName),$resName"
  }
}
$cscArgs += $src
& $csc @cscArgs
if ($LASTEXITCODE -ne 0) {
  throw "Error compilando SaveDecoderStudio.exe"
}
Write-Output "Compilado: $out"
