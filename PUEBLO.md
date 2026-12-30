# Sinoria · Guía privada

Los antepasados de los Custodios de Sinoria cruzaron el mar desde otra isla al norte. Sus hojas viajan lejos. Los diseños de los hornos y las cartas de navegación permanecen en manos de la matriarca. Los forasteros pueden comerciar sin pertenecer al clan.

## Cómo jugar

Activa **Meitou Kitsune**. La aldea está en Darkfinger, junto al santuario que colocaste. Prueba primero en una partida nueva. Si la aldea ya estaba poblada en una partida anterior, sus edificios y habitantes pueden conservar el estado guardado. Haz una copia antes de probar una importación.

- **Sinoria · Las hojas del norte** empieza en la aldea con Christina Di Inari, Kaede, Misaki y Chihaya. El grupo recibe 30.000 cats y empieza con relación +75 con los Custodios (aliados). Kiria acepta donaciones al santuario de cualquier visitante que pueda hablar con ella.
- En otro inicio puedes buscar a Christina entre los viajeros de la taberna. Al reclutarla en Meitou se unen también las guardias de su escolta que sigan vivas y en su grupo. Deja cuatro plazas libres en tu facción si viajan juntas. Saki, Kenji, Nao, Hotaru, Kanna y Souta son reclutas comunes con nombres fijos y sin coste.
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
| Small Shack | Casa de las miko | Fumika y Koharu |
| Dos Small Shacks | Casas del Sauce y del Pino | Haru, Suzu, Mio y Riku |
| Storm House nueva | Casa del Cerezo | Hina y Yui |
| Y-House | El Ojo del Zorro, ballestas y virotes | Hikari e Itsuki |
| Watchtower | Guarida y tienda de equipo shinobi | Rin, Jin y Maki |
| Small Shack | Prótesis y material de reparación | Sora |
| Storm House Lagoon nueva | Almacén de la Bahía, tienda general | Emi |
| Defensive Gate II | Guardia de la puerta | Hiroshi, Kaori y Yuto |
| Cuatro torretas de arpón | Artillería de la puerta | Aoi, Ryota, Natsumi y Shun |
| Santuario de Inari | Plaza ceremonial | Sin residentes |

Emi vende los bastimentos en el Almacén de la Bahía. Ren vende cajas de hojas afiladas en la Forja de las Mareas. Ambos reponen su mercancía de exportación cada 24 horas para las rutas a las Ciudades Unidas y al Reino Shek. Ren también ofrece katanas, katanas sin guarda, wakizashis y nodachis con fabricante Edgewalkers, además de armaduras. El inventario se sortea. Las reservas de referencia son 100.000 cats para la forja, 40.000 para la clínica y 35.000 para el bar. El juego puede variar estas cantidades hasta un 40 %. La reposición está configurada cada 24 horas. Las tiendas no ofrecen los planos de la forja.

### Ampliación 0.8.1

Los dos invernaderos originales se retiraron de la zona 28.7. El pueblo incluye las nuevas casas del lado oeste hasta un radio de 1.125 unidades. De las dos chozas libres en 0.8.1, una se reserva ahora para las miko. Los artilleros pertenecen al segundo grupo de la guardia y buscan torretas libres. Mantén despejadas las dos rampas.

Para continuar editando, entra desde una partida nueva. Una partida en la que usaste el editor de Meitou puede volver a aplicar colocaciones antiguas al cargarla. Evita usar Save Mod desde esa sesión si reaparecen los edificios retirados.

## Cómo editar el pueblo

1. Guarda una copia de la carpeta instalada completa fuera de `mods`. En FCS marca **Meitou Kitsune** como activo y carga sus dependencias. En **TOWN** busca Sinoria. Conserva el identificador del pueblo que usa el mapa.
2. Para añadir vecinos crea un **CHARACTER** y un **SQUAD_TEMPLATE**. Asigna la facción, los miembros y un paquete de IA. Añade el grupo a `residents` en el pueblo para una casa o a `bar squads` para viajeros. Para una vivienda elige un tipo de edificio existente y un `layout interior` compatible. Cambiar un interior vanilla compartido puede afectar a otras ciudades.
3. Para ampliar el mapa usa Shift+F12 en Kenshi clásico, con Meitou Kitsune como destino. Construye desde **Buildings** dentro del radio ya colocado. Guarda con **Save Mod**. No añadas un segundo marcador. Comprueba el acceso y vuelve a probar desde una partida nueva.
4. En el proyecto, `Sinoria.cs` genera los registros y los cuerpos. `Sinoria/leveldata/` conserva las zonas originales. Si editas el mapa instalado, incorpora esos archivos al proyecto antes de crear otro paquete y comprueba que las zonas nuevas estén en `Sinoria/leveldata/`. Si editas registros directamente en FCS, conserva el .mod por separado y traslada los cambios al generador. El ZIP se crea desde el proyecto.

## La bienvenida a los nuestros · 0.9.0

Las catorce conversaciones tienen una apertura para Kitsune con prioridad superior y otra para viajeros. El filtro `target race` también puede reconocer a una Kitsune del mismo escuadrón que el interlocutor perciba. Esta regla pertenece al FCS y funciona sin instalar otro complemento de C#. Conserva las restricciones de acceso a las casas privadas y los precios habituales.

Fumika y Koharu viven en una choza y visten de marfil y bermellón. Emi puede ofrecer las dos prendas por separado según el inventario del día. Emi también vende el kosode y el hakama azules de Christina y la máscara ceremonial. Christina conserva su equipo inicial.

## El mapa de Kiria · 0.9.3

Christina Di Inari creció en la casa noble de Sinoria, escuchando a los mercaderes junto a Kiria. Ahora quiere recorrer Kenshi por su cuenta. Su primera ilusión es ver amanecer en Flats Lagoon. En la taberna ofrece agua incluso a quien decide seguir sin ella.

Las tres preguntas de la taberna son opcionales. Kaede recuerda las escapadas de Christina, Misaki cuenta sus progresos en el agua y Chihaya explica el juramento que hicieron a Kiria. Puedes contratarlas de inmediato o después de cualquiera de las respuestas. Si una guardia no puede intervenir, Christina continúa la conversación.

## Por los caminos de Kenshi · 0.9.4

En el inicio de Sinoria, Christina conversa con Kaede, Misaki y Chihaya. El grupo comenta el camino, las ciudades y lo que sucede en Sinoria. Hay seis conversaciones especiales al ver esclavistas o personas esclavizadas. En Flats Lagoon cada guardia tiene una respuesta diferente. En The Hub interviene Kaede y en World's End, Misaki.

En otros inicios hay seis charlas adicionales. Antes del reclutamiento, Christina puede hablar con un visitante del jugador en Sinoria. Después, puede conversar con otro integrante humanoide de su escuadrón ajeno a la escolta. La réplica de ese compañero es automática y no supone una decisión de juego.

Las conversaciones requieren que las dos personas estén cerca, despiertas y fuera de combate. Una llegada puede provocar una conversación tras 36 minutos de juego de silencio. En ruta, dentro de la misma zona, tienen que transcurrir tres horas de juego y el grupo debe haberse desplazado al menos 450 unidades. Ante visitantes, la espera entre saludos es de seis horas. Si el grupo permanece en el mismo lugar, puede volver a conversar tras seis horas. Cada diálogo, incluidos los de Flats Lagoon, puede volver a aparecer después de seis horas de juego. Los comentarios sobre esclavistas y personas esclavizadas se espacian al menos tres horas entre sí. La pausa general se calcula por sesión y los límites individuales usan la memoria de diálogo del juego.

## Las voces de la escolta · 0.10.0

Las guardias tienen doce conversaciones nuevas entre ellas. Al entrar en combate puede gritar una de las cuatro. Si una queda inconsciente, una compañera consciente del mismo escuadrón puede avisar por su nombre en un radio de 180 unidades. Son avisos de voz y no cambian las órdenes de rescate o primeros auxilios.

Los seis reclutas comunes son Saki, Kenji, Nao, Hotaru, Kanna y Souta. Hotaru es una miko con Medicina 55, tres botiquines avanzados y dos juegos de férulas avanzadas. Kanna está especializada en atletismo y sigilo. Souta es aprendiz de forja. Se unen de uno en uno y no forman parte del grupo de Christina. Una aldea ya generada puede conservar el elenco anterior.

## La campana rota · 0.11.0

En The Hub, busca a Mikoto entre los viajeros de la taberna. Puedes preguntarle por su hogar, la ruta y las señales del santuario. No hace falta contratarla para obtener las pistas. Si tienes una plaza y 6.000 cats, puedes pagar su deuda y llevarla contigo. Es única e independiente de los seis reclutas de Sinoria.

Christina, Fumika, Koharu y Hotaru reciben la máscara de Sinoria al generarse. Las partidas que ya guardaron el equipo de estos personajes o la población de The Hub pueden conservar su estado anterior. Prueba en una partida nueva antes de considerar una importación.

## Santuario de las Nueve Colas · 0.13.0

En Hidden Forest, el punto de interés secreto `10092-Meitou Kitsune.mod` pertenece a los Custodios de Sinoria. El marcador está colocado. La zona 24.14 conserva el Santuario de Inari, la Small Shack y la Watchtower. No añadas otro centro.

Ran es la única residente. Su casa recibe visitas durante el día y usa el interior de Kenshi `Residential Small`, con dos camas, un cofre, una mesa, tres taburetes, alfombras, estanterías y luces. La torre permanece sin guarnición. El generador usa `Sinoria/presets/Ran.bod2` y retira la asignación de Origins de la copia instalada. El preset original conserva todos sus campos.

Los registros de la antigua aldea usan ahora el identificador local más 10.000 en Meitou Kitsune. La raíz de Sinoria es 10002, Ran es 10093 y su hogar es 10094. La partida de construcción puede conservar un marcador anterior, así que comprueba el mapa en una partida nueva.

## Ran · 0.15.0

Ran tiene personalidad Warm/Kind. Sus valores base son defensa 84, katanas 84, destreza 82, ataque 78, medicina 80, esquiva 72, dureza 74, artes marciales 68 y fuerza 62. Reclutarla cuesta 100.000 cats. En Meitou, la línea 11342 ofrece el precio de 50.000 si habla Christina o si está viva en la misma escuadra y a 180 unidades o menos de Ran. El saludo privado sigue reservado a Christina.

En Meitou, el filtro de la línea 11302 comprueba que hablen Ran y Christina, con Christina bajo control del jugador. El saludo general funciona por FCS. El diálogo privado usa el complemento de Meitou. El rostro 31 parte de Sumire con ojos ámbar y los ajustes del preset. El peinado 28 es exclusivo de Ran.
