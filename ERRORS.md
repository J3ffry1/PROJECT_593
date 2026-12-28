# Incidencias
- ADB sin dispositivos. Pruebas físicas pendientes.
- run1.log muestra DirectoryNotFoundException al importar shaders de URP con rutas largas. Compilar.ps1 crea una unidad corta temporal y la libera al salir. El segundo lote importó sin repetir el error.
- UAL0010 y UAL0013 en la paleta estática de Avatar593.
- Corregidos avisos UAL de caché de materiales. Activado preBakeTriangleCollisionMesh en Cuadra.fbx.meta.
- Se evita dejar la plaza ocupada al salir normalmente. Si se pierde el aviso UDP sigue operando el límite de 12 segundos.
- El primer arranque de la APK base en el AVD 36.1 presentó “System UI isn't responding” y cierre de la actividad bajo carga. Al reintentar abrió correctamente. El emulador comparte recursos con Unity.

- V2 mostraba el título muy junto y cortaba armas largas. Corregido en Menu593 con vista giratoria independiente. La configuración AVD inicial aislaba los dos emuladores, una red por dispositivo.
- El primer arranque de los AVD bajo carga mostró avisos de System UI y system. Tras esperar se pudo jugar. No hay mediciones válidas de rendimiento en hardware físico.
- Ambos AVD informaron 10.0.2.16 incluso con WiFi virtual compartida. La búsqueda no encontró la otra sala. Prueba por IPv4 a través de un enlace UDP temporal en loopback, externo al juego. Falta validar WiFi directa y descubrimiento en teléfonos.
- Título y encuadre del arma corregidos y comprobados en la última APK. Quedan detalles de agarre y ajuste de ropa.
- La sensibilidad fija era insuficiente. Se parametrizó el giro y se conserva la función original de cada dedo durante todo el gesto. No mezclar clientes con la versión anterior de tres armas.
- En 0.2.0 el segundo AVD mostró avisos de System UI y Digital Wellbeing y luego no respondió. Sin confirmación de partida de dos AVD para red v3. No extrapolar la prueba de 0.1.0. Las cuatro suites de editor sí pasaron.
