# Sinoria · Guía privada

Los antepasados de los Custodios de Sinoria cruzaron el mar desde otra isla al norte. Sus hojas viajan lejos. Los diseños de los hornos y las cartas de navegación permanecen en manos de la matriarca. Los forasteros pueden comerciar sin pertenecer al clan.

## Cómo jugar

Activa **Meitou Kitsune** y después **Meitou Kitsune Village**. La aldea está en Darkfinger, junto al santuario que colocaste. Prueba primero en una partida nueva. Si la aldea ya estaba poblada en una partida anterior, sus edificios y habitantes pueden conservar el estado guardado. Haz una copia antes de probar una importación.

- **Sinoria · Las hojas del norte** empieza en la aldea con Christina Di Inari, Kaito, Misaki y Hayato. El grupo recibe 30.000 cats y empieza con relación +35 con los Custodios.
- En otro inicio puedes buscar a Christina entre los viajeros de la taberna. Usa el mismo registro único que en el inicio propio. Puede desplazarse por el pueblo. Saki, Kenji y Nao son reclutas comunes con nombres fijos y sin coste. Los cuatro requieren espacio en tu grupo.
- **Kiria** es la matriarca de cabello largo rojo. Su residencia es privada. Los Custodios son neutrales por defecto y recelan de las preguntas sobre la isla y los planos.

## Edificios y habitantes

| Edificio | Uso | Habitantes |
|---|---|---|
| Outpost s-III | Casa noble | Kiria, Isamu y Rei |
| Outpost s-IV | La Grulla de Sal, bar con camas | Yuna y Shiori |
| L-House | Forja de las Mareas | Ren, Tsubaki y Makoto |
| Storm House | Clínica | Chiyo y Minato |
| Longhouse | Cuartel | Takeshi, Daichi y Ayame |
| Small Shack | Central eléctrica | Akio |
| Dos Small Shacks | Casas del Sauce y del Pino | Haru, Suzu, Mio y Riku |
| Dos Storm House Lagoon | Cultivos hidropónicos de cáñamo del interior vanilla | Hina y Yui |
| Defensive Gate II | Guardia de la puerta | Hiroshi, Kaori y Yuto |
| Santuario de Inari | Plaza ceremonial | Sin residentes |

Ren ofrece katanas, katanas sin guarda, wakizashis y nodachis con fabricante Edgewalkers, además de armaduras. El inventario se sortea. Las reservas de referencia son 100.000 cats para la forja, 40.000 para la clínica y 35.000 para el bar. El juego puede variar estas cantidades hasta un 40 %. La reposición está configurada cada 24 horas. Las tiendas no ofrecen los planos de la forja.

## Cómo editar el pueblo

1. Guarda una copia de la carpeta instalada completa fuera de `mods`. En FCS marca **Meitou Kitsune Village** como activo y carga sus dependencias. En **TOWN** busca Sinoria. Conserva el identificador del pueblo que usa el mapa.
2. Para añadir vecinos crea un **CHARACTER** y un **SQUAD_TEMPLATE**. Asigna la facción, los miembros y un paquete de IA. Añade el grupo a `residents` en el pueblo para una casa o a `bar squads` para viajeros. Para una vivienda elige un tipo de edificio existente y un `layout interior` compatible. Cambiar un interior vanilla compartido puede afectar a otras ciudades.
3. Para ampliar el mapa usa Shift+F12 en Kenshi clásico, con el complemento como destino. Construye desde **Buildings** dentro del radio ya colocado. Guarda con **Save Mod**. No añadas un segundo marcador. Comprueba el acceso y vuelve a probar desde una partida nueva.
4. En el proyecto, `Sinoria.cs` genera los registros y los cuerpos. `Sinoria/leveldata/` conserva las zonas originales. Si editas el mapa instalado, incorpora esos archivos al proyecto antes de crear otro paquete y revisa la lista de zonas de `package.py` y `deploy.py`. Si editas registros directamente en FCS, conserva el .mod por separado y traslada los cambios al generador. El ZIP se crea desde el proyecto.
