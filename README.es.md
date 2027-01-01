# BrickCode Studio Win11

Un editor para el LEGO RCX, el Scout, el **Spybot** y el **NXT**, para **Windows 10 y 11**, con
editores de bloques de **Pybricks** para el **EV3**, el **BOOST Move Hub**, el
hub **SPIKE Essential**, el **Technic Hub**, el hub **SPIKE Prime**, el hub **Robot Inventor** y el **City Hub**,
y bloques para el hub **WeDo 2.0**. Escribe un
programa, pulsa **F5**, y se compila, se descarga y se ejecuta en el ladrillo:
`nqc.exe` para RCX, Scout y Spybot, `nbc.exe` y una herramienta USB para el NXT. Los
editores de Pybricks envían sus programas desde Chrome o Edge, por USB o Bluetooth.

Esta es la versión para Windows de [BrickCode Studio](https://github.com/JimBolanos/brickcode-studio-apple-linux),
con la misma interfaz y los mismos editores visuales de bloques. Trae todo lo que necesita: los compiladores, los firmwares del RCX, las librerías
USB y el driver de la torre.

> Continúa a [rcx-tower-gui](https://github.com/JimBolanos/rcx-tower-gui), la versión
> anterior de la misma idea.

![BrickCode Studio en Windows: elige el ladrillo](docs/screenshot-home-en.png)

![La pantalla de código, escribiendo NQC para el RCX](docs/screenshot-nqc-en.png)

¿Prefieres arrastrar bloques a escribir? **Archivo → Editor de bloques…** lo abre en
Chrome o Edge (en tu navegador predeterminado si no está ninguno). Escribe NQC para
el RCX y el Scout, o NXC cuando el ladrillo es el NXT. Con el modelo en `Spy` abre los
bloques propios del Spybot.

![El editor visual de bloques, escribiendo NQC](docs/screenshot-blocks-en.png)

El botón **BLOQUES** de la barra inferior primero pregunta qué editor quieres:

![El menú BLOQUES](docs/screenshot-blocks-menu-en.png)

## Spybot

La tarjeta **SPYBOT** abre la pantalla de código con el modelo `Spy` y un programa
inicial para sus dos motores (`OUT_B` izquierdo, `OUT_A` derecho), y tiene su
propio editor de bloques: motores y movimiento, las luces delanteras y sus
animaciones, la luz trasera, sus sonidos, el sensor de tacto y el de luz. Usa la
misma torre infrarroja que el RCX. Aún no se ha probado con un Spybot real.

![Editor de bloques del Spybot](docs/screenshot-blocks-spy-en.png)

## Editores de bloques Pybricks

La tarjeta **EV3** y las seis de los hubs abren un editor de bloques que escribe
Python de Pybricks y lo envía solo al ladrillo:

| Tarjeta | Se conecta por |
| --- | --- |
| EV3 (Pybricks 4) | Cable USB o Bluetooth |
| BOOST Move Hub, SPIKE Essential, Technic Hub, SPIKE Prime, Robot Inventor, City Hub | Bluetooth |

1. Instala el **firmware de Pybricks** en el ladrillo, una sola vez, con el
   instalador de Pybricks en [code.pybricks.com](https://code.pybricks.com).
   **BrickCode Studio no lo instala, no lo modifica ni lo distribuye.**
2. Haz clic en la tarjeta. La página abre en **Chrome**, o en **Edge** si no está
   Chrome; otros navegadores no llegan al ladrillo.
3. Enciende el ladrillo, pulsa **Connect hub** (EV3: **USB** o **Bluetooth**) y
   luego **Run on hub** / **Run on EV3**, o F5.

No hace falta driver ni Python para esto: Zadig es solo para la torre y, a veces,
el NXT. La guía completa, con una sección por ladrillo, está en la
[guía de usuario](https://github.com/JimBolanos/brickcode-studio-apple-linux/blob/main/docs/USER_GUIDE.es.md#12-pybricks-el-ev3-y-los-hubs-powered-up).

> **Nuevo en la 2.12.0:** **Watch**: los sensores y motores en vivo, para el RCX, el NXT,
> los hubs, el EV3 y el WeDo 2.0. Dibujos nuevos del RCX y el NXT.
>
> **Nuevo en la 2.11.0:** las tarjetas **WeDo 2.0** y **City Hub**, doce en INICIO.
>
> **Nuevo en la 2.10.1:** la torre USB y el NXT en **Windows en ARM**, con un script
> (`driver\arm-driver.bat`), y corregido el archivo que se quedaba abierto al
> cambiar entre el RCX y el NXT.
>
> **Nuevo en la 2.10.0:** **Datalog** es también un botón en la barra de la consola,
> con los botones para guardar al lado.
>
> **Nuevo en la 2.9.1:** **Descargar** y **Ejecutar** vuelven a funcionar con la torre
> USB, y **Firmware…** tiene su propia ventana: no hay que buscar el archivo.
>
> **Nuevo en la 2.9.0:** **pestañas** en el editor, que vuelven la próxima vez, y
> **Guardar texto…** para el registro de datos, junto a **Guardar CSV…**.
>
> **Nuevo en la 2.8.0:** una pantalla de código nueva con el estilo del Dashboard,
> igual en todas las plataformas, y un icono nuevo.
>
> **Nuevo en la 2.7.0:** **Registro del NXT** guarda los archivos `.csv` que tu
> programa grabó en el NXT, y **Guardar en el computador…** del Explorador NXT
> guarda cualquier archivo. Se probó con un NXT simulado, todavía no con uno real.
>
> **Nuevo en la 2.6.3:** los editores de bloques usan ahora Blockly 13.5.1.
>
> **Nuevo en la 2.6.2:** los **My Blocks con entradas** vuelven a funcionar en
> todos los editores de bloques, y en los de Pybricks un My Block puede cambiar
> una variable del programa.
>
> **Nuevo en la 2.6.1:** **Guardar registro…** escribe lo que grabó el RCX en un
> archivo CSV, y el registro por la torre USB ya no muestra el contador de entradas
> como si fuera un valor.
>
> **Nuevo en la 2.6.0:** el Spybot y el hub SPIKE Essential, y diez tarjetas en
> INICIO, con un botón **EN / ES** en la esquina. Ninguno de los dos se ha probado todavía con el ladrillo real. Los
> editores de los hubs se han probado con hubs simulados; el del EV3, con un EV3 real.

![Editor de bloques Pybricks para el EV3](docs/screenshot-blocks-pybricks-en.png)

<p>
<img src="docs/screenshot-blocks-inventor-en.png" width="49%" alt="Editor del Robot Inventor">
<img src="docs/screenshot-blocks-spike-en.png" width="49%" alt="Editor del SPIKE Prime">
</p>
<p>
<img src="docs/screenshot-blocks-technic-en.png" width="49%" alt="Editor del Technic Hub">
<img src="docs/screenshot-blocks-boost-en.png" width="49%" alt="Editor del BOOST Move Hub">
</p>
<p>
<img src="docs/screenshot-blocks-essential-en.png" width="49%" alt="Editor del SPIKE Essential">
<img src="docs/screenshot-blocks-city-en.png" width="49%" alt="Editor del City Hub">
</p>

El hub **SPIKE Essential** tiene dos puertos, **A y B**, para motores y sensores,
y su editor trae bloques para la matriz de colores de 3×3 del set.

## WeDo 2.0

El hub WeDo 2.0 no puede usar Pybricks. Su tarjeta abre un editor de bloques que
corre el programa **en el computador** y maneja el hub por Bluetooth, en Chrome o
Edge. No se instala firmware: pulsa el botón verde del hub, **Connect hub**,
luego **Run**, y deja la página abierta.

![Editor de bloques del WeDo 2.0](docs/screenshot-blocks-wedo-en.png)

Los motores y sensores de otros sets (SPIKE, Robot Inventor, BOOST) gastan más
energía que las piezas WeDo: usa pilas nuevas. Lo que se ha probado en un hub
real, desde una Mac, está en
[las notas de WeDo](https://github.com/JimBolanos/brickcode-studio-apple-linux/tree/main/wedo).

### Hecho sobre Pybricks

Estos editores no existirían sin **[Pybricks](https://pybricks.com)**, de
**Laurens Valk**, **David Lechner** y toda la comunidad de Pybricks. El firmware
es de ellos y también su instalación; los editores usan su protocolo, su API de
Python y su **mpy-cross** (todo MIT, © The Pybricks Authors). BrickCode Studio no
tiene afiliación ni respaldo de Pybricks.

---

## Move Hub y tren DUPLO (beta)

Dos tarjetas de la rama `beta`. **Ninguna se ha probado todavía con hardware
real**, ni en Windows ni en otro sistema. Las dos se abren en Chrome o Edge y
usan Bluetooth; el hub conserva el firmware de LEGO.

- **MOVE**: bloques para el Technic Move Hub de LEGO (42176, 42214, 42239), con
  **Watch** para sus tres motores y sensores.
  [Notas](https://github.com/JimBolanos/brickcode-studio-apple-linux/tree/beta/movehub).
- **DUPLO**: velocidad, parada, sonidos, luz y sensores del tren DUPLO 10874.
  Los trenes nuevos 10427 y 10428 no funcionan.
  [Notas](https://github.com/JimBolanos/brickcode-studio-apple-linux/tree/beta/duplo).

Cómo manejar el Move Hub se lo debemos a **Daniele Benedettelli** y su
[TechnicMoveHub](https://github.com/DanieleBenedettelli/TechnicMoveHub).

## Bloques HiTechnic y mindsensors (beta)

En la rama `beta` los editores de bloques traen sensores y controladores de otras
marcas. **Todavía no se han probado con los aparatos reales.**

- **NXT** y **EV3**: categorías **HiTechnic** y **mindsensors**
  ([notas del NXT](https://github.com/JimBolanos/brickcode-studio-apple-linux/tree/beta/blocks), [notas del EV3](https://github.com/JimBolanos/brickcode-studio-apple-linux/tree/beta/pybricks)).
- **SPIKE Prime** y **Robot Inventor**: categoría **mindsensors**.

Guías paso a paso de los bloques mindsensors (PDF):
[EV3](https://github.com/JimBolanos/brickcode-studio-apple-linux/blob/beta/docs/guides/mindsensors-ev3-es.pdf), [NXT](https://github.com/JimBolanos/brickcode-studio-apple-linux/blob/beta/docs/guides/mindsensors-nxt-es.pdf),
[SPIKE y Robot Inventor](https://github.com/JimBolanos/brickcode-studio-apple-linux/blob/beta/docs/guides/mindsensors-spike-es.pdf).

<p>
<img src="docs/screenshot-sensors-nxt-en.png" width="32%" alt="Bloques mindsensors para el NXT">
<img src="docs/screenshot-sensors-ev3-en.png" width="32%" alt="Bloques mindsensors para el EV3">
<img src="docs/screenshot-sensors-spike-en.png" width="32%" alt="Bloques mindsensors para el hub SPIKE Prime">
</p>

## Watch: los puertos, en vivo

**Watch** muestra en vivo lo que hay en cada puerto, con los puertos donde están en
el ladrillo: el RCX y el NXT desde **Herramientas**, los hubs y el WeDo 2.0 desde sus
editores de bloques. Se ha probado en Windows con ladrillos reales: el NXT, el RCX,
el WeDo 2.0 y los editores Pybricks, aunque no con todos los hubs. Estas imágenes
usan ladrillos simulados.

<p>
<img src="docs/screenshot-watch-nxt-en.png" width="56%" alt="Watch en el NXT">
<img src="docs/screenshot-watch-rcx-en.png" width="43%" alt="Watch en el RCX">
</p>
<p>
<img src="docs/screenshot-watch-hub-en.png" width="69%" alt="Watch en el hub SPIKE Prime">
<img src="docs/screenshot-watch-wedo-en.png" width="29%" alt="Watch en el WeDo 2.0">
</p>

## Windows en ARM

Probado en **Windows 11 ARM en una máquina virtual UTM**: con la torre USB y un
RCX (probar el ladrillo, descargar y ejecutar), y con un NXT por USB (datos del
ladrillo, compilar, subir y ejecutar). No se ha probado en un PC ARM físico
(portátiles Snapdragon y similares), ni con las herramientas de archivos y
pantalla del NXT, el registro de datos o los hubs Bluetooth. Si los pruebas,
cuéntanos cómo te fue.

Allí cambian dos cosas:

1. **Python:** instala **Windows installer (64-bit)** de
   [python.org](https://www.python.org/downloads/windows/), no el ARM64.
   El libusb de esta carpeta es x64 y no carga en un Python ARM64.
2. **Driver USB:** Zadig no funciona en ARM. Conecta la torre o el NXT y haz doble
   clic en `driver\arm-driver.bat`. Les pone el driver WinUSB que
   Windows ya trae. Si falla, los pasos a mano están en
   [`driver/LEEME-driver.txt`](package/BrickCodeStudio/driver/LEEME-driver.txt).

---

## Hace falta la torre infrarroja de LEGO

El RCX, el Scout y el Spybot **no tienen cable de datos**. El ladrillo no trae puerto USB ni
nunca lo tuvo. Todo — tu programa, el firmware, los comandos del control remoto —
viaja como **luz infrarroja**, igual que el control de un televisor.

Así que la torre no es un accesorio, es la única entrada:

```
   tu PC  ──USB──▶  torre IR de LEGO  ))) infrarrojo (((  ▶  RCX / Scout
```

Sin ella, este editor escribe y compila NQC perfectamente, pero nada llega nunca al
ladrillo.

### Las dos torres

| | Torre USB | Torre serial |
|---|---|---|
| Pieza LEGO | `x431c01` | `9713` |
| Venía en los sets | 3804, 9786, 9794 | 9719, 9785, 9790, 9793 |
| Conector | USB | serial DE-9 |
| Alimentación | del propio USB | **necesita una pila de 9 V** |
| ID USB | `0694:0001` | — |
| En Windows 10/11 | necesita el driver libusbK (Zadig, va incluido) | funciona como siempre |
| En esta app | `nqc` compila, `rcx_tool.py` envía | `nqc` hace todo |

La USB es la común en el mercado de segunda mano y es para la que está preparado este
paquete. Si tienes la serial, sirve un adaptador USB-a-serial; escribe su puerto COM en
**Puerto de la torre** dentro de Ajustes y la app usará `nqc` para todo.

### Para que el ladrillo responda

- Enciende el RCX — la pantalla tiene que mostrar algo.
- Apunta la **ventanita infrarroja** del ladrillo a la de la torre, a unos 10–25 cm.
- Que queden de frente. El infrarrojo es direccional y rebota en las paredes.
- Evita el sol directo o un fluorescente justo encima; los dos tapan la señal.
- Pilas nuevas en el ladrillo. Un RCX cansado contesta el ping y luego falla a la
  mitad de subir el firmware.

Pulsa **Probar ladrillo** en la app para comprobar todo esto antes de culpar al
software.

---

## Cómo usarlo

Llévate la carpeta [`package/BrickCodeStudio`](package/BrickCodeStudio) completa — ahí
está todo: el editor, `nqc.exe`, los firmwares del RCX, pyusb, libusb y el instalador
del driver. Lo único que pones tú es **Python 3 desde la Microsoft Store** (en ARM, mira [Windows en ARM](#windows-en-arm)).

1. Conecta la torre USB infrarroja.
2. Instala el driver de la torre: `driver\zadig-2.9.exe`, siguiendo
   [`driver/LEEME-driver.txt`](package/BrickCodeStudio/driver/LEEME-driver.txt).
3. Abre `BrickCodeStudio.exe`.
4. Pulsa **Probar herramientas** — debe encontrar nqc.exe, python, rcx_tool.py,
   libusb-1.0.dll y pyusb.
5. Pulsa **Probar ladrillo** con el RCX encendido y apuntando a la torre.

No instala nada, y no escribe fuera de
`%APPDATA%\BrickCodeStudio\settings.txt`, donde recuerda el tamaño de la ventana,
el idioma, el tema, el modelo, el puerto de la torre y los archivos que estaban
abiertos.

Si solo quieres el editor, `dist/BrickCodeStudio.exe` es el .exe pelado; pon
`nqc.exe` a su lado.

## Sobre la torre USB en Windows 10 y 11

`nqc` abre la torre como `\\.\LEGOTOWER1` — el driver propio de LEGO, que nunca se
firmó para Windows 10 ni 11 de 64 bits. Así que **nqc por sí solo no puede descargar
al ladrillo en un Windows moderno**, hagas lo que hagas.

La salida, la que encontró [beckmx](https://github.com/beckmx/lego-tower-rcx), es
asignarle a la torre el driver **libusbK** con Zadig y hablarle desde Python. Por eso
en esta versión:

- **nqc.exe compila** — esa parte está intacta y funciona perfecto.
- **`rcx_tool.py` lleva el programa al ladrillo** a través de libusbK.

Los dos los maneja la app; tú nunca escribes ninguno de los dos comandos. pyusb va
incluido, así que no hay que hacer `pip install`.

**Con torre serial nada de esto aplica.** Escribe el puerto (`COM1`, por ejemplo) en
**Puerto de la torre** dentro de Ajustes y la app usa `nqc` para todo, directamente.

## Drivers: cuál, para qué ladrillo

Solo dos cosas de esta página necesitan driver, y necesitan drivers **distintos**.
Confundirlos es la forma habitual de que algo salga mal.

| Dispositivo | ID USB | Driver que necesita | Qué hacer |
|---|---|---|---|
| **Torre USB del RCX / Scout** | `0694:0001` | **libusbK** | Corre Zadig una vez, solo sobre la torre (pasos en [`driver/LEEME-driver.txt`](package/BrickCodeStudio/driver/LEEME-driver.txt)). |
| **NXT** | `0694:0002` | **WinUSB** (o cualquiera compatible con libusb) | Normalmente **nada**: si NXT-G, NXT-Scratch, BricxCC o el software de LEGO ya funcionan en el PC, el NXT ya tiene lo que necesita. Déjalo tal cual. |
| **EV3** y los **hubs con Pybricks** | — | ninguno | Se programan desde el navegador (Pybricks). La app en sí nunca les habla. |
| **Torre serial** | — | ninguno | Escribe su puerto `COM` en **Puerto de la torre** dentro de Ajustes. |

Reglas para que Zadig no haga daño:

1. **Conecta el dispositivo primero, abre Zadig después.** Zadig solo lista lo que está conectado.
2. **Ejecuta Zadig como administrador** y marca **Options → List All Devices**.
3. **Mira el ID USB antes de pulsar Install.** Para la torre debe decir `0694 0001`.
   Si dice otra cosa, vas a reemplazar el driver de otro dispositivo. Cierra Zadig.
4. **Un dispositivo a la vez.** Nunca pongas "Replace Driver" al NXT si también usas
   NXT-G o NXT-Scratch: necesitan el driver que el NXT ya tiene, y cambiarlo puede
   romperlos. Esta app no te lo pide.
5. Cuando Zadig diga *instalado correctamente*, **desconecta la torre y vuelve a
   conectarla** (en el mismo puerto) antes de probar.

### Si algo falla

| Lo que ves | Por qué | Solución |
|---|---|---|
| **Detectar** no encuentra la torre | Se conectó después de abrir la app, o Windows no terminó de cargar el driver | Conéctala, espera unos segundos y pulsa **Detectar** otra vez. Si sigue sin salir: desconecta, vuelve a conectar en el mismo puerto y **Detectar**. |
| Zadig no lista la torre | **List All Devices** está apagado, o la torre no está conectada | Márcalo; desconecta y reconecta la torre. |
| Probar ladrillo dice que no puede abrir la torre | La torre aún no tiene libusbK | Repite los pasos de Zadig; confirma `0694 0001` y **libusbK**. |
| NXT: **`Operation not supported or implemented on this platform`** | Windows dejó el USB del NXT en un estado viejo, a menudo por conectarlo mientras otro programa lo tenía abierto | **Desconecta el NXT y vuelve a conectarlo en el mismo puerto**, espera unos segundos y pulsa el botón otra vez. El driver no tiene nada malo. |
| El NXT funciona una vez y luego no responde | **Explorador NXT** o **Pantalla NXT** siguen abiertos y retienen el USB | Cierra esas ventanas y prueba de nuevo. Solo una cosa puede hablar con el NXT a la vez. |
| El NXT no aparece | BricxCC, NXT-G o NXT-Scratch lo tienen abierto | Ciérralos. En el Administrador de dispositivos comprueba que no esté en *Otros dispositivos* con una marca amarilla: eso significa que no tiene driver, y solo entonces la respuesta es Zadig (WinUSB). |
| **Probar herramientas** dice `python: NO se encontró` | Falta Python 3 | Instálalo desde la Microsoft Store. |
| **Probar herramientas** dice que falta `libusb-1.0.dll` o `pyusb` | El exe se movió fuera de su carpeta | Ábrelo desde dentro de `package\BrickCodeStudio`, con los archivos a su lado. |
| Zadig dijo *instalado* pero nada cambió | El dispositivo no se re-enumeró | Desconéctalo y vuelve a conectarlo; como último recurso, reinicia Windows. |
| Quieres devolver la torre a como estaba | | Administrador de dispositivos → desinstalar el dispositivo con **Eliminar el software de controlador** marcado → reconectar. Esta app volverá a necesitar Zadig. En Windows de 64 bits esto no hace que BricxCC ni `nqc -Susb` vuelvan a verla: el driver de LEGO nunca se firmó para 64 bits. |

Un buen orden cuando algo raro pasa: cierra los otros programas de LEGO → desconecta →
espera cinco segundos → conecta (mismo puerto) → pulsa **Probar herramientas** y luego
**Probar ladrillo**.

## La ventana

**Barra inferior** — **INICIO**, **CÓDIGO**, **BLOQUES** y **ACERCA DE**. INICIO es
donde eliges el ladrillo: RCX, Scout, Spybot, NXT, EV3 y WeDo 2.0 arriba; BOOST, City,
Essential, Technic, SPIKE e Inventor abajo. BLOQUES abre un menú pequeño para elegir el editor de bloques. Las
demás partes de abajo pertenecen a CÓDIGO.

**Barra superior** — la casita vuelve al Dashboard; una pestaña por programa (haz clic
en la del frente para Nuevo / Abrir / Guardar / Guardar como / los editores de bloques /
Inicio / Acerca de); `+` para una pestaña nueva; y `NQC · RCX / Scout` o `NXC · NXT`.
Cada pestaña recuerda su lenguaje; **×** la cierra y antes pregunta si hay cambios sin
guardar. Las pestañas con archivo vuelven la próxima vez.

**Editor** — resaltado de NQC y números de línea. Cuando `nqc` reporta un error, la
línea queda marcada y el editor se desplaza hasta ella. Encima flotan tres botones
redondos:

- **Estado del ladrillo** — si la torre RCX o el NXT están conectados.
- **Herramientas** — Control remoto, VLL, Watch, Registro de datos, Firmware, Probar ladrillo,
  Probar herramientas, y en el ladrillo Ejecutar programa, Borrar ladrillo, IR cerca e
  IR lejos.
- **Ajustes** — modelo (`-T`), tema del editor, idioma, archivo de firmware, puerto de
  la torre, apagado automático, y una caja de argumentos libres para `nqc` con historial
  con las flechas arriba/abajo.

**Firmware** — el RCX lo pierde si se queda sin pilas. **Herramientas → Firmware…**
ofrece los archivos que trae la app (`firm0328.lgo` para RCX 2.0, `firm0309.lgo`
para RCX 1.0, u otro) y muestra el avance.

**Consola** — todo lo que imprime `nqc`, debajo del comando que lo produjo. Empieza
abierta; el botón `>_` la cierra.

**Barra inferior del código** — **Código / Bloques**, la ranura de programa, y
**Descargar**, **Detener** y **Ejecutar (F5)**.

**Watch** — **Watch** (RCX) o **NXT Watch** en Herramientas muestra en vivo lo que hay
en cada puerto: motores y sensores, donde están en el ladrillo. El ladrillo no sabe qué
sensor tiene conectado, así que se elige en la lista de su puerto; **como está** lee con
lo que ya esté puesto. Lee el RCX por la torre USB (no por una serial, y no el Scout ni
el Spybot) y el NXT por su cable, mientras no corra un programa en el NXT. Probado en
Windows con un NXT y un RCX reales.

**Registro de datos** — con el RCX elegido es el botón **Datalog**, junto a **Limpiar**,
y también está en Herramientas. Púlsalo con el RCX frente a la torre y la consola muestra lo
que tu programa grabó con `AddToDatalog`, un valor por línea (`Sensor 1: 45`).
Después, **Guardar CSV…**, que aparece al lado, lo escribe en un archivo CSV
(`entry,source,number,value`) que abren Excel, LibreOffice o Google Sheets, y
**Guardar texto…** escribe líneas simples, el formato de `nqc -datalog_full` y BricxCC.
Los temporizadores cuentan en décimas de segundo y el reloj en minutos. Probado en Windows
con un RCX real y la torre USB.

![El registro de datos y los botones para guardarlo](docs/screenshot-datalog-es.png)

Con el NXT elegido, el editor escribe NXC, **USB** toma el lugar de la ranura de
programa, y las herramientas son las del NXT: Explorador NXT, Pantalla NXT, NXT Watch,
Registro del NXT, Detener programa, Probar ladrillo y Probar herramientas.

![Modo NXT](docs/screenshot-nxt-en.png)

| Claro | Oscuro |
|---|---|
| ![Ajustes, claro](docs/screenshot-settings-en.png) | ![Ajustes, oscuro](docs/screenshot-settings-dark-en.png) |

## Qué ejecuta cada botón

| Botón | Torre USB (libusbK) | Torre serial (puerto COM) |
|---|---|---|
| Ejecutar (F5) | `nqc -T<m> -O prog.rcx prog.nqc` → `rcx_tool download prog.rcx <ranura>` → `rcx_tool run <ranura>` | `nqc -T<m> -S<puerto> -pgm <ranura> -d prog.nqc -run` |
| Descargar | lo mismo, sin el último paso | `nqc -T<m> -S<puerto> -pgm <ranura> -d prog.nqc` |
| Ejecutar (utilidades) | `rcx_tool run <ranura>` | `nqc -T<m> -pgm <ranura> -run` |
| Borrar ladrillo | `rcx_tool clear <ranura>` | `nqc -T<m> -pgm <ranura> -clear` |
| Registro de datos | `rcx_tool datalog` | `nqc -T<m> -datalog_full` |
| IR cerca / lejos | `rcx_tool near` / `far` | `nqc -T<m> -near` / `-far` |
| Enviar firmware | `rcx_tool firmware <archivo.lgo>` | `nqc -T<m> -firmware <archivo.lgo>` |
| Apagado automático | `rcx_tool sleep <minutos>` | `nqc -T<m> -sleep <minutos>` |
| Control remoto | `rcx_tool remote <máscara>` | `nqc -T<m> -raw1 D2<máscara>` |
| Probar ladrillo | `rcx_tool ping` | `nqc -T<m> -near` |
| Detectar | `rcx_tool tower` | lee `RCX_PORT` |

La caja libre de `nqc`, abajo en el panel de ajustes, siempre va directo a `nqc`, con
historial con las flechas arriba/abajo.

### El rcx_tool.py de este paquete está parcheado

Es el de [beckmx](https://github.com/beckmx/lego-tower-rcx), con dos cambios:

- **El opcode para elegir la ranura estaba mal.** Enviaba `0x51`, que es *PlaySound*;
  el opcode de Select Program es `0x91`. Por eso descargar a una ranura distinta de la
  1 nunca llegaba a donde debía. Corregido.
- Se añadieron los comandos que necesita la interfaz: `run`, `stop`, `clear`, `near`,
  `far`, `sleep`, `battery`, `datalog` y `remote`. Todos los opcodes salen del código
  de nqc (`rcxlib/RCX_Constants.h`).

Desde la 2.6.1, `datalog` lee la entrada de longitud aparte de los datos, pide el
registro de diez en diez y escribe las mismas líneas que `nqc -datalog_full`.

[`package/patch_rcx_tool.py`](package/patch_rcx_tool.py) aplica esos cambios sobre una
copia limpia, así se ve exactamente qué se tocó.

## Idiomas

Inglés y español, con **EN / ES** en INICIO o en Ajustes — toda la
interfaz, los mensajes de la consola y los diálogos. Los editores de bloques están
en inglés.

![Español, oscuro](docs/screenshot-settings-dark-es.png)

## Versiones nuevas

Al abrir, la app le pregunta a GitHub cuál es el último release. Si hay uno más
nuevo, aparece **Versión X disponible** en la esquina superior izquierda de
INICIO; **Buscar actualizaciones**, en Acerca de, vuelve a preguntar cuando
quieras. Los dos solo abren la página de descarga: no se descarga ni se instala
nada solo. La consulta no lleva nada sobre ti ni sobre tus programas (GitHub ve
tu dirección IP, como en cualquier visita), y sin conexión la app simplemente no
dice nada.

## Actualizar

Tus programas son archivos tuyos y los ajustes quedan en `%APPDATA%\BrickCodeStudio`.
No hay que instalar de nuevo el controlador de la torre.

1. Cierra BrickCode Studio.
2. Descarga `BrickCodeStudio-Windows-completo.zip` de la
   [versión más reciente](https://github.com/JimBolanos/brickcode-studio-win11/releases/latest).
3. Descomprímelo y reemplaza tu carpeta `BrickCodeStudio` por la nueva. Si
   guardaste programas dentro de esa carpeta, sácalos antes.
4. Abre `BrickCodeStudio.exe`. **Acerca de** muestra la versión nueva.

Si clonaste el repositorio, `git pull` trae la versión nueva.

## Desinstalar

No hay instalador, así que no hay nada que ejecutar. Cierra el programa y:

1. Borra la carpeta `BrickCodeStudio` que descomprimiste. Si lo compilaste desde
   este repositorio, el programa está dentro de tu copia del repositorio.
2. Borra el acceso directo del escritorio y tus ajustes, en PowerShell:

```powershell
Remove-Item "$([Environment]::GetFolderPath('Desktop'))\BrickCode Studio.lnk" -ErrorAction SilentlyContinue
Remove-Item "$env:APPDATA\BrickCodeStudio" -Recurse -ErrorAction SilentlyContinue
```

Tus programas `.nqc` y `.nxc` se quedan, salvo que los hayas guardado dentro de esa carpeta.
Los drivers de la torre y del ladrillo son aparte y siguen instalados.

## Compilar desde el código

```
build.bat
```

Usa el compilador de C# que viene con el .NET Framework, así que no hay nada que
instalar. El código está en `src/`; los archivos principales:

| Archivo | Qué contiene |
|---|---|
| `Core.cs` | constantes, traducciones, paleta, ayudas de dibujo, el icono |
| `Controls.cs` | botones, campos, desplegables, tarjetas, el editor, la consola |
| `Chrome.cs` | pestañas de archivos, barra de estado, consola |
| `CodeScreen.cs` | las barras de la pantalla de código y los paneles sobre el editor |
| `Panels.cs` | panel de ajustes, ventana del control remoto, Acerca de |
| `Main.cs` | distribución, acciones y el lanzador de nqc |
| `Tabs.cs` | un editor por pestaña: abrir, cerrar, recuperar |
| `Firmware.cs` | la ventana del firmware del RCX |
| `Update.cs` | la consulta de versiones nuevas (pruebas en `test\`) |

El icono se dibuja por código con GDI+, portado del original en cairo, así que es el
mismo ladrillo en todos los tamaños.

`build.bat` también refresca `package\BrickCodeStudio\BrickCodeStudio.exe`, la copia
que va dentro de la carpeta lista para usar. La 2.1.2 salió con esa copia una
compilación por detrás de su propio código; ahora ya no se puede desfasar.

Para armar el zip que va en un release:

```
package.bat
```

Comprime `package\BrickCodeStudio` completa, y se niega a hacerlo si algún archivo de
`src\` es más nuevo que el exe empaquetado.

## Agradecimientos

Gracias a **Dave Baum**, creador de NQC.

Gracias a **John Hansen**, creador de NXC y de su compilador, nbc.

Gracias a **Laurens Valk, David Lechner y toda la comunidad de Pybricks**.

Gracias a **Daniele Benedettelli** (Danny's LAB): su [TechnicMoveHub](https://github.com/DanieleBenedettelli/TechnicMoveHub) mostró cómo manejar el Technic Move Hub. Gracias también a **khymerao** ([technic-move-hub-web](https://github.com/khymerao/technic-move-hub-web)).

Gracias a **Nathan Kellenicki**: las órdenes del tren DUPLO están documentadas en su [node-poweredup](https://github.com/nathankellenicki/node-poweredup).

## Acerca de

![Acerca de](docs/screenshot-about-en.png)

---

Licencia MIT · © 2026 Jim Bolaños · [github.com/JimBolanos](https://github.com/JimBolanos) · [Rebrickable](https://rebrickable.com/users/jimbolanos/)

Proyecto independiente — sin afiliación ni respaldo del Grupo LEGO.
LEGO y MINDSTORMS son marcas registradas del Grupo LEGO.
Pybricks, su firmware, su protocolo y mpy-cross son © The Pybricks Authors, licencia MIT.
