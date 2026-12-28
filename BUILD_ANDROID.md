# Compilar para Android

Última APK verificada — Unity593/Builds/Android/Project593-20261227-205824.apk
44 846 295 bytes. SHA-256 74428EBF50EED7E57E42C2D63E1AB685AB026E55A4851972BF333B88581321B8
Firma de depuración válida v2. Unity devolvió 0 en Unity593/android-20261227-205803.log. Build de desarrollo para pruebas, fuera de Git. Conservar APK anteriores, en especial la base 202935, incompatible en red con la actual.

## Entorno
Unity 6000.7.1f1 y URP 17.7.0. Android Build Support del editor con SDK 34/36/37.0, build-tools 36.0.0, NDK r27c, OpenJDK 17.0.21.1 y Gradle 9.3.1. IL2CPP ARM64, minSdk 26, targetSdk 36, horizontal, Input Manager clásico, ec.j3ffry.project593. Permiso INTERNET para los sockets LAN.

## Ejecución local
Desde la raíz Git en PowerShell y sin otro editor usando Unity593
~~~powershell
.\Compilar.ps1
~~~
El script usa una letra libre temporal para evitar MAX_PATH y la libera al salir. Llama a Unity con -batchmode -quit -projectPath <unidad>\Unity593 -buildTarget Android -executeMethod Arranque593.Ejecutar -logFile <registro>. Verifica modelos, abre la escena, ejecuta las pruebas y genera una APK fechada. Revisar PRUEBA 593 OK, Build Finished y APK generada en Unity593/android-*.log. No reutilizar las rutas P: del registro una vez liberada la unidad.

## Comprobación de la APK
~~~powershell
$a='C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Data\PlaybackEngines\AndroidPlayer'
$env:JAVA_HOME="$a\OpenJDK"
$apk=(Get-ChildItem .\Unity593\Builds\Android\*.apk | Sort-Object LastWriteTime -Descending | Select-Object -First 1).FullName
& "$a\SDK\build-tools\36.0.0\apksigner.bat" verify --verbose $apk
& "$a\SDK\build-tools\36.0.0\aapt.exe" dump badging $apk
& "$a\SDK\platform-tools\adb.exe" devices
~~~
En GitHub, la APK se adjunta a [v0.1.0-android.1](https://github.com/J3ffry1/PROJECT_593/releases/tag/v0.1.0-android.1). La carpeta Builds sigue excluida del historial.
0.2.0, Android versionCode 2. Instalar la misma versión en toda la sala.
