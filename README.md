# Capturas

[Español](#español) · [English](#english)

![Capturas: modo noche y modo día / night and day modes](docs/barra.png)

## Español

Una barra pequeña, siempre encima, que guarda la pantalla completa con un clic o una tecla. Para Windows 10 (2004 o posterior) y 11. Ocupa 41 KB y no se instala.

1. [Descarga Capturas para Windows](./Capturas_Windows.zip) y descomprime el ZIP en una carpeta donde puedas escribir.
2. Abre `Capturas.exe`.
3. Pulsa la **cámara** o **Ctrl+Alt+S**.

Las capturas son PNG con la fecha y la hora en el nombre. Se guardan en `Imágenes\Capturas` hasta que elijas otra carpeta.

| Dónde | Clic izquierdo | Clic derecho |
|---|---|---|
| Cámara | Captura el monitor donde está la barra | Ajustes: atajo, carpeta, contador, modo, idioma y arranque |
| Carpeta | Abre la carpeta | Cambiarla o volver a la anterior |
| Icono junto al reloj | Muestra la barra | Capturar, carpeta, atajo y cerrar |

- **Modo noche y día, en español e inglés.** Se cambian con clic derecho en la cámara y quedan guardados.
- Puede **arrancar con Windows**, directamente junto al reloj. Viene desactivado; se cambia con clic derecho en la cámara.
- No ocupa la barra de tareas: solo aparece junto al reloj.
- La barra no sale en las capturas ni quita el foco a lo que estás usando.
- El atajo captura el monitor donde está el ratón, también con la barra minimizada.
- Con la barra minimizada, un aviso pequeño y sin sonido confirma cada captura. Un clic en él abre la carpeta.
- **Mejor una tecla sola, como F1 o F8.** Así puedes capturar mientras te desplazas con la rueda apretada. Con Ctrl o Alt, el navegador corta el desplazamiento.

**Privacidad:** no usa Internet. Para el atajo escucha el teclado solo mientras está abierta: compara cada tecla con la tuya y no guarda ninguna. Por eso, y porque no está firmada, un antivirus podría avisar; el código completo es [un solo archivo](Capturas.cs).

**Límites:** los vídeos protegidos salen en negro.

**Compilar:** ejecuta `Compilar.cmd`; usa el compilador que ya trae Windows. `Compilar.cmd pruebas` ejecuta también las 40 pruebas, que hacen capturas de tu pantalla y las dejan en `pruebas\prueba`.

## English

A small always-on-top bar that saves the full screen with one click or one key. For Windows 10 (2004 or later) and 11. 41 KB, no installation.

1. [Download Capturas for Windows](./Capturas_Windows.zip) and extract the ZIP to a folder you can write to.
2. Run `Capturas.exe`.
3. Click the **camera** or press **Ctrl+Alt+S**.

Screenshots are PNG files named with date and time. They go to `Pictures\Capturas` until you choose another folder.

- Left-click the camera to capture, right-click it for settings (shortcut, folder, counter).
- Left-click the folder to open it, right-click to change it.
- The minimize button sends the bar to the notification area. The shortcut keeps working there.
- **Night and day modes, in Spanish and English.** Right-click the camera to switch; your choice is remembered.
- It can **start with Windows**, straight in the notification area. Off by default; right-click the camera to switch it.
- It stays out of the taskbar and shows only in the notification area.
- The bar never appears in screenshots and never takes focus.
- While the bar is minimized, a small silent notice confirms each screenshot. Click it to open the folder.
- A single key such as F1 or F8 works best: browsers stop middle-button scrolling when they receive Ctrl or Alt.

**Privacy:** no Internet access. While open, it listens to the keyboard only to match your shortcut and stores no keys. Because of that, and because it is unsigned, antivirus software may warn you. The full source is [a single file](Capturas.cs).

**Limits:** protected video is captured as black.

**Build:** run `Compilar.cmd`, which uses the compiler included with Windows. `Compilar.cmd pruebas` also runs the 40 tests, which capture your screen into `pruebas\prueba`.

## Licencia / License

[PolyForm Noncommercial 1.0.0](LICENSE). Puedes usar, modificar y compartir Capturas sin fines comerciales, conservando la línea `Required Notice` que nombra a Sax.

You may use, change and share Capturas for noncommercial purposes, keeping the `Required Notice` line that credits Sax.

SHA-256 (ZIP): `ecb1223141a0e81a28f2d6eb93f0bdc2717805634fb509838e29d9147b9b404d`
