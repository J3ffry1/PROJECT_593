# PROJECT 593 · Continuidad

Abrir C:\Users\jeffr\Documents\Codex\2026-12-27\comienza-inmediatamente-el-desarrollo-de-project\outputs\PROJECT_593 en Antigravity. Es la raíz Git con origin privado en https://github.com/J3ffry1/PROJECT_593. En otro equipo usar la raíz del clon. Unity abre la subcarpeta Unity593. No volver a copiar Assets de la raíz ni regenerar el mapa o el elenco. AGENTS.md, LEEME.md y CONTINUAR_EN_CODEX.txt describen el punto de partida 04.

## Encargo
Shooter 3D gratuito optimizado para Android, WiFi local de 2 a 8 humanos, sin bots, internet obligatorio, cuentas ni compras. Personajes, ropa, pelo, armas y personalización libres. FPS y TPS, todos contra todos y duelo por equipos, autoguardado local, menú cinematográfico, animación y efectos. Conservar originales, commits locales por avance y siete documentos actualizados.

## Implementación
- Unity Hub 4.0.4, editor 6000.7.1f1, URP 17.7.0, Git 2.49, Blender 5.3 instalado. VS Code 1.151.1 detectado. vswhere solo listó SSMS. SDK 36, NDK 27.2.12479018, OpenJDK 17.0.21.1 y Gradle 9.3.1 del editor. Android IL2CPP ARM64, mínimo 26, objetivo 36, horizontal, Input Manager clásico, ec.j3ffry.project593.
- Proyecto y dependencias en Unity593/{Assets,Packages,ProjectSettings}. LaCuadra.unity, 36 materiales y 28 colisiones. Seis modelos y dos texturas del ZIP. Perfil móvil a escala 0,8 con sombras limitadas. Ver ARCHITECTURE.md.
- En Assets/Project593 se modificaron Partida593 y Editor/Arranque593. Nuevos Menu593, Arsenal593, Red593 y Pruebas593. En P593Avatars se amplió Avatar593 conservando Vestidor593. Portada animada, 10 conjuntos por personaje, 3 armas por 5 acabados, IK, sonido, destellos, HUD y red v2 con detección y respaldo IPv4, equipos sin fuego amigo y revancha. El vestidor confirma cambios con Guardar y volver. Perfil y equipamiento se guardan en PlayerPrefs.
- Compilar.ps1 en raíz acorta la ruta con subst temporal y ejecuta Arranque593.Ejecutar. No iniciar dos editores sobre el mismo proyecto. Ver BUILD_ANDROID.md. Los binarios y registros se conservan fuera de Git.
- Pruebas del editor superadas en android-20261227-204056.log. Ocho suelos, conexiones UDP en loopback hasta ocho y rechazo de la novena, atuendos, armas, equipos, cadencia, daño, reaparición, fin y revancha, materiales y 180 selecciones de vestuario.
- La APK base Project593-20261227-202935.apk abrió en el emulador 36.1 tras reintentar. Verificados menú, mapa, vestidor y sala en espera con IP. Es incompatible con red v2.


## Punto de reanudación
- Última tarea completada — corregir encuadre y agarre, recompilar y probar la versión de 9b39e12 en dos emuladores. APK final Unity593/Builds/Android/Project593-20261227-205824.apk. Firma v2 válida, 44 846 295 bytes. Registro Unity593/android-20261227-205803.log con las tres suites correctas. Ver BUILD_ANDROID.md.
- Android Emulator 36.3.10.0, imagen Android 36.1 x86_64 con traducción ARM64. Se probaron el guardado tras actualizar, menú, arsenal, unión por IPv4, lanzamiento de los dos modos, equipos, movimiento, cámaras y resultados al salir. Evidencia en Pruebas/Android. Dos AVD con igual IP requirieron un reenvío UDP temporal externo al juego. Se cerraron los AVD y el enlace. Sin prueba de dos personas en WiFi física. Ver incidencias de arranque y búsqueda en ERRORS.md.
- Siguiente tarea — validar esta APK en dos teléfonos ARM64 sin internet, con dos humanos. Probar Buscar e IP manual, intercambio de ropa y armas, bajas y reaparición de 3 s, resultados y revancha. Después probar hasta ocho, desconexión, rendimiento y animación. Ver TASKS.md (12/16 hitos). No declarar resultados físicos a partir de los AVD.
- Continuar desde git status y git log. Usar .\Compilar.ps1 si cambia el código. Conservar los archivos previos. Hacer commits locales sin publicar.
Actualización en curso 0.2.0. El propietario solicitó sensibilidad ajustable, más armas y publicación en el mismo GitHub privado. Las cuatro pruebas del editor pasaron. Falta APK, prueba AVD y versión privada.
