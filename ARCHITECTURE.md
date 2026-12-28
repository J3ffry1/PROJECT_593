# Arquitectura
Unity593 es el proyecto, con URP 17.7.0. Assets en la raíz contiene el original. Arte y Blender son fuentes editables fuera del juego.
- Partida593 coordina la red UDP 29593, la cámara, el movimiento y el combate. Avatar593 arma el esqueleto y aplica materiales. Vestidor593 gestiona cinco categorías y diez conjuntos por personaje. Resources contiene Cuadra y Elenco.
- Partida593 es parcial. Red593.cs envía estados binarios con versión 2 y recibe entradas JSON. Broadcast 593?2 y respuesta 593!2. Máximo 8, caducidad 12 s. No mezclar con avance 04. El anfitrión asigna equipos por orden de entrada, valida cadencia y daño y resuelve los 30 puntos o 600 s. LAN de confianza sin autenticación.
- Menu593.cs controla portada, inventario, sala y HUD. Arsenal593.cs genera armas, acabados, retroceso, sonido y destellos. Avatar593 aplica cinemática de brazos. PlayerPrefs guarda perfil y equipamiento. Mobile_RPAsset usa escala 0,8, HDR desactivado y sombras hasta 27 m.
- Pruebas593.cs se excluye del jugador con UNITY_EDITOR. Abre sockets de prueba solo en loopback y no crea bots. La escena de compilación figura en EditorBuildSettings.
- La prueba con AVD empleó un adaptador externo local Enlace593 en work. No está en Assets ni en la APK. Los teléfonos se conectan al anfitrión directamente. El código de prueba de Unity tampoco forma parte del jugador.
Sensibilidad593.cs gestiona los dedos de movimiento, disparo y vista, los ajustes de ambos ejes en FPS/TPS y las preferencias giro593X/Y. El botón de la portada o Ajustes en partida (F2 en PC) abre el panel.
