# Incidencias
- ADB sin dispositivos. Pruebas físicas pendientes.
- run1.log muestra DirectoryNotFoundException al importar shaders de URP con rutas largas. Compilar.ps1 crea una unidad corta temporal y la libera al salir. El segundo lote importó sin repetir el error.
- UAL0010 y UAL0013 en la paleta estática de Avatar593.
- Corregidos avisos UAL de caché de materiales. Activado preBakeTriangleCollisionMesh en Cuadra.fbx.meta.
- Se evita dejar la plaza ocupada al salir normalmente. Si se pierde el aviso UDP sigue operando el límite de 12 segundos.
- El primer arranque de la APK base en el AVD 36.1 presentó “System UI isn't responding” y cierre de la actividad bajo carga. Al reintentar abrió correctamente. El emulador comparte recursos con Unity.

- V2 mostraba el título muy junto y cortaba armas largas. Corregido en Menu593 con vista giratoria independiente. La configuración AVD inicial aislaba los dos emuladores, una red por dispositivo.
