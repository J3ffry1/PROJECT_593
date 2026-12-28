param([string]$Editor='C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe',
      [string]$Metodo='Arranque593.Ejecutar')
$ErrorActionPreference='Stop'
$proyecto=Join-Path $PSScriptRoot 'Unity593'
if(Test-Path "$proyecto\Temp\UnityLockfile"){throw 'El proyecto está en uso. Verificar la sesión de Unity.'}
$unidad= @('P:','Q:','R:','T:','U:') | Where-Object { -not [IO.Directory]::Exists("$_\") } | Select-Object -First 1
if(!$unidad){throw 'No se encontró unidad temporal libre'}
subst.exe $unidad $PSScriptRoot
if($LASTEXITCODE -ne 0){throw 'Falló la asignación temporal'}
try{
 $log=Join-Path $proyecto ("android-"+(Get-Date -Format yyyyMMdd-HHmmss)+'.log')
 $argsUnity="-batchmode -quit -projectPath `"$unidad\Unity593`" -buildTarget Android -executeMethod $Metodo -logFile `"$log`""
 Write-Output $log
 $proc=Start-Process -FilePath $Editor -WindowStyle Hidden -ArgumentList $argsUnity -PassThru -Wait
 if($proc.ExitCode -ne 0){throw "Error $($proc.ExitCode). Revisar $log"}
 if($Metodo -eq 'Arranque593.Ejecutar'){
  $match=Select-String -Path $log -SimpleMatch 'APK generada:'|Select-Object -Last 1
  if(!$match){throw "No se confirmó la creación de APK. Ver $log"}
  $apk=($match.Line -replace '^.*APK generada:','').Trim().Replace($unidad,$PSScriptRoot)
  Get-Item -LiteralPath $apk | Select-Object FullName,Length
 }
}finally{subst.exe $unidad /D}

