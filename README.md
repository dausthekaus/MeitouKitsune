# Meitou Kitsune 0.8.0 · uso personal

Proyecto privado. El repositorio contiene el código fuente, las pruebas y las herramientas de construcción. Los recursos derivados del juego y los paquetes instalables se generan localmente.

## Instalar desde el ZIP

Con el juego cerrado, extraer el ZIP en la carpeta `Kenshi/mods/`. Comprobar que existe `Kenshi/mods/Meitou Kitsune/Meitou Kitsune.mod`. Si se restaura una versión anterior, guardar primero la carpeta instalada fuera de `mods/` para evitar mezclar versiones.

Activar Meitou Kitsune en el lanzador. En una partida nueva sin raza forzada, elegir Human → Kitsune y seleccionar Aki, Yuki, Kaede, Sora o Inari. Probar ambos sexos, brillo, saturación, giro de la cabeza, carrera, sigilo y cascos. Evitar guardar sobre una partida anterior durante las pruebas.

Las mallas se generan localmente a partir de Kenshi. Los rostros usan las poses originales y las orejas humanas quedan reducidas. Las orejas de zorro y la cola comparten la textura y el tinte del peinado. La cola sigue la pelvis en Kenshi clásico y tiene seis segmentos animados en Meitou. Al ocultar el cabello pueden desaparecer ambas piezas. La opción sin peinado puede tener el mismo efecto. El render local aproxima materiales y luces.

## Reconstruir en Linux

Usar un clon de `MeitouClient` en `../MeitouClient` para el lector FCS y `../Dorulak` para las pruebas de Blender. Los scripts esperan Kenshi en `~/.local/share/Steam/steamapps/common/Kenshi` y los tres mods de animación indicados abajo en Steam Workshop. El componente de Meitou usa por defecto `~/.local/share/Meitou/versions/0.53.0`. La variable `MEITOU` permite elegir otra carpeta compatible.

Para reconstruir desde esta carpeta con Kenshi instalado, Python con NumPy y Pillow, .NET 10 y Blender con Kenshi IO Tools, ejecutar en orden

    python mesh.py
    python atlas.py
    blender -b --python-exit-code 1 -P shrine.py
    dotnet run
    bash runtime/build.sh
    blender -b --python-exit-code 1 -P check.py
    python package.py

El paquete y su suma SHA-256 se guardan en `artifacts/`. Para generar las vistas previas opcionales, ejecutar `python preview.py` y `python motion.py` después de las pruebas. Para instalar directamente desde el proyecto, ejecutar `python deploy.py` sin extraer el ZIP.

El proyecto usa el lector FCS de MeitouClient y las armaduras de esqueleto de Dorulak para la prueba en Blender. Ninguno es necesario para jugar. El despliegue no cambia mods.cfg.

## Cambios de la versión 0.2

Las orejas son más bajas. Los mechones interiores usan zonas claras de la textura vanilla y reciben el mismo tinte que el cabello. Kaede y Sora añaden capas largas con pesos repartidos entre cabeza y columna. Revisar posibles cruces con mochilas, hombros y armaduras. Se conservan los identificadores de raza, Aki y Yuki. Las caras guardadas mantienen sus propios valores de personalización.

## Versión 0.3

El contorno de las pupilas se forma con dos anillos de geometría interpolados sobre cada iris, conservando las texturas y las poses de los ojos. Los rasgos cambian con la selección de cabeza y los controles faciales.

Con Meitou 0.47.0 y 0.47.1, KitsuneTraits ajusta el aprendizaje de sigilo y robo al 110 %, atletismo al 115 % y dureza al 90 %. Sin el componente de código, Kenshi aplica 120 %, 120 %, 120 % y 80 % respectivamente. En ambos casos la fuerza queda al 90 %, la destreza al 110 %, la carrera pasa de 70–120 a 77–132 y cada una de las siete zonas tiene 125 puntos base. Se sustituyen las afinidades del Greenlander por las de Kitsune.

El parche integrado toma las referencias de Greenlander de Animation - Collection Pack, AnimationOverhaul e Immersive non-combat animations en ese orden. Mantener Meitou Kitsune al final de esos tres. La colección contiene referencias sin rutas de animación que otros mods pueden completar. La prueba en runtime/Verify.cs compara las rutas resueltas de ambos sexos y comprueba los multiplicadores de Kitsune y Greenlander. La reconstrucción requiere estos mods de Workshop y las bibliotecas locales de Meitou.

## Versión 0.4

Aoi y Kohaku son las caras quinta y sexta de ambos sexos en la lista local. Aoi usa un iris azul generado para la zona ocular de la textura original. Kohaku usa la tercera variante vanilla. Meitou añade ajustes de forma por cabeza sin escribir sobre los controles guardados. Los cuatro primeros rostros mantienen sus identificadores y sus valores.

En Meitou, el mod extiende el esqueleto de dibujo y reparte el peso de la cola entre la pelvis y seis huesos adicionales. La velocidad de desplazamiento y los giros regulan los resortes. La cola tiene oscilación suave en reposo. No se simulan colisiones con suelo, equipo ni personajes. Sigue formando parte del peinado. En Kenshi clásico conserva el anclaje anterior.

La prueba de runtime/MovementTest.cs usa las bibliotecas instaladas y comprueba las cuatro mallas de peinado por sexo, el esqueleto extendido, las formas nuevas y cuatro fases de movimiento. motion.py usa las matrices de esa prueba y FFmpeg con OpenH264 para generar tail.mp4. El vídeo muestra la cola aislada en una prueba de velocidad controlada. faces.png aproxima las caras en luz fija. Comprobar en partida las transiciones, la ropa, los cascos y las posturas de descanso.

## Corrección 0.4.1

El editor copiaba las capas de postura, cuello y hombros del esqueleto de 30 huesos al de 36 del dibujo. Ahora las capas se recompilan para los seis segmentos adicionales sin cambiar las originales. La prueba combina las tres capas con idle_stand_relax en cinco posiciones de los controles y verifica que las matrices sean finitas para ambos sexos.

## Versión 0.5.0

Meitou 0.53.0 añadió un parámetro a la construcción del personaje y otra forma de leer las mallas. La integración reconoce ambas firmas y comprueba si la cola ya está vinculada antes de aplicar los pesos. El compilador usa las referencias de 0.47.0 cuando están instaladas para que la misma DLL funcione en clientes anteriores. Se puede cambiar esa carpeta con `MEITOU_BASE`. Las pruebas se ejecutan con la versión indicada por `MEITOU`, por defecto 0.53.0.

Se conservan los identificadores de las caras anteriores. Las tres nuevas aparecen al final del selector femenino.

| Posición | Cara | Rasgos |
|---|---|---|
| 7 | Sumire | Joven adulta, ojos violeta, mejillas redondeadas y mentón corto |
| 8 | Hotaru | Iris dorados, pómulos marcados y mandíbula fina |
| 9 | Akane | Iris rojizos, ojos más inclinados y cejas bajas |

El color del cabello se elige aparte. Las caras usan texturas locales de Kenshi y pupilas verticales. No requieren SheeshSkins. La vista previa `faces-0.5.png` usa los valores de los rostros obtenidos por las pruebas de Meitou. Para probar la combinación de datos FCS del perfil actual con la compilación local, ejecutar `CHECK_ACTIVE=1 bash runtime/build.sh`. Esta prueba no inicia los otros complementos de código ni abre el editor gráfico.

## Versión 0.6.0 · Inari

La décima cara femenina tiene iris azules y una sonrisa asimétrica que se activa solo con ese rostro en Meitou. El quinto peinado de la raza añade ondas sueltas por delante de los hombros. El tono rubio de la vista previa es una sugerencia de color. Para generar la vista previa, ejecutar `python inari.py` tras las pruebas.

El aprendizaje Kitsune de robo pasa de +10 % a +25 %. Katanas recibe +20 %, trabajo manual −15 % y agricultura −15 %. En Kenshi clásico se aplican los pasos nativos de ±20 %. Los demás ajustes se mantienen.

## Versión 0.6.1

Inari usa el ancho y las comisuras de la boca base, con un relieve suave que define los labios. El control Sonrisa del editor femenino Kitsune empieza en cero y se puede ajustar manualmente. La expresión ya no se añade automáticamente.

## Versión 0.7.0 · Santuario de Inari

Monumento decorativo en EXTERIOR. Usa 16 materiales de construcción, 8 placas de hierro y 2 componentes eléctricos. La tecnología inicial estándar lo habilita para cualquier raza. Los inicios personalizados que omitan `_Default Start` pueden requerir un parche. Colócalo en terreno llano dentro de tu base. Fuera de ella puede fundar un puesto. El torii tiene colisiones laterales independientes. El altar y sus peldaños son decorativos.

El modelo editable, las vistas de Blender y dos ZIP separados se generan en `artifacts/`. El segundo ZIP contiene [Sinoria](PUEBLO.md), que requiere el primero y se carga después de él. El despliegue conserva las zonas existentes y comprueba si hay cambios locales en los registros antes de actualizarlos. Los ZIP se generan desde el proyecto y no incluyen ediciones hechas en la instalación.

## Versión 0.7.1 · Inari

Iris azul grisáceo en ambos motores. Meitou ajusta el tamaño, la apertura y la inclinación de los ojos solo para Inari.

## Versión 0.8.0 · Sinoria

El complemento incorpora el mapa original en Darkfinger, las dos apariencias fijas, los residentes, el comercio, el reclutamiento y el inicio «Sinoria · Las hojas del norte». Prueba en una partida nueva para que el juego asigne todos los interiores. Para verificar el contenido instalado usa `CHECK_ACTIVE=1 CHECK_INSTALLED=1 TEST_ONLY=1 bash runtime/build.sh`. Mantén ambos mods activos durante esta prueba.
