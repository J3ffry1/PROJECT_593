# PROJECT 593

Juego de disparos para Android en primera y tercera persona. Admite de 2 a 8 personas por WiFi local, sin bots, cuentas, compras ni conexión obligatoria a internet.

[Descargar la APK de prueba](https://github.com/J3ffry1/PROJECT_593/releases/tag/v0.2.0-android.1) · [Compilación](BUILD_ANDROID.md) · [Progreso](PROGRESS.md) · [Pruebas en Android](Pruebas/Android)

![Portada de PROJECT 593](Pruebas/Android/01-Portada.png)

## Jugar en la red local

Con la versión 0.2.0 (red v3) en ambos dispositivos, el anfitrión elige el modo y pulsa **Crear sala**. El resto puede pulsar **Buscar** o introducir la IPv4 del anfitrión y pulsar **Unirme**. La partida se habilita al reunir al menos dos jugadores. Usar una red de confianza con comunicación entre dispositivos por UDP 29593.

- Todos contra todos y duelo por equipos en La Cuadra.
- Seis personajes, diez conjuntos por personaje y ocho armas con cinco acabados por arma.
- Movimiento y cámara táctiles, salto, disparo y cambio de perspectiva.

## Novedades de la versión 0.2.0

Abre **Sensibilidad** en la portada o **Ajustes** durante una partida. Los dos ejes se regulan del 50 % al 400 %. El perfil Rápida viene seleccionado de inicio con giro horizontal al 200 % y vertical al 160 %. Original recupera la velocidad de la primera versión. La partida en red continúa mientras ajustas la cámara.

En **Arsenal** puedes elegir Cóndor, Colibrí, Volcán, Trueno, Marea, Lince, Quinde o Páramo. Cada arma muestra el alcance, el daño y el intervalo entre disparos. Trueno dispara siete perdigones por tiro. Los acabados se recuerdan por separado.

## Estado de las pruebas

APK de desarrollo ARM64, Android 8.0 o superior. En 0.2.0 se comprobaron [la sensibilidad y el arsenal](Pruebas/Android/0.2.0) en Android. La prueba de dos emuladores con enlace UDP local corresponde a 0.1.0. Falta repetirla con red v3. El editor comprobó ocho conexiones. Queda pendiente la validación por WiFi directa entre teléfonos físicos.

## Desarrollo

Abrir **Unity593** en Unity 6000.7.1f1 con URP 17.7.0. La carpeta Assets de la raíz conserva los originales. El código activo se encuentra en [Unity593/Assets](Unity593/Assets). Consultar [Arquitectura](ARCHITECTURE.md), [Tareas](TASKS.md) y [Continuidad](CONTINUAR_EN_ANTIGRAVITY.md).
