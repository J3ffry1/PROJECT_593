# Android
Unity 6000.7.1f1 con SDK 34/36/37.0, build-tools 36.0.0, NDK r27c y OpenJDK 17.0.21.1 integrados. Entrada Arranque593.Ejecutar. Destino Unity593/Builds/Android.
Desde la raíz en PowerShell, con el proyecto cerrado
```powershell
$editor='C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe'
$project=(Resolve-Path .\Unity593).Path
Start-Process -FilePath $editor -WindowStyle Hidden -ArgumentList "-batchmode -quit -projectPath `"$project`" -buildTarget Android -executeMethod Arranque593.Ejecutar -logFile `"$project\android.log`"" -Wait
```
API 26 a 36, IL2CPP ARM64, ec.j3ffry.project593, horizontal, Input Manager clásico. Git ignora Builds y cachés.
Preferir .\Compilar.ps1 desde la raíz para evitar rutas largas. Registra Unity593/android-*.log y espera al editor.
Arranque593.Ejecutar valida recursos y escena, ejecuta Partida593.VerificarLAN y compila si supera sus aserciones. Buscar PRUEBA 593 OK en el registro.
Primera APK base conservada en Unity593/Builds/Android/Project593-20261227-202935.apk. No compatible en red con la segunda versión.

El segundo lote confirmó el acceso corto P:/Unity593. Tres comprobaciones PRUEBA 593 OK en android-20261227-204056.log.
