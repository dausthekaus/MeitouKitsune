// Keep the original local numbers in dialogue tables, separate from race and item IDs.
public static class SinoriaIds {
    public const int Offset=10000;
    public const string Ran="10093-Meitou Kitsune.mod", RanGreeting="11302-Meitou Kitsune.mod", RanDiscount="11342-Meitou Kitsune.mod";
    public static string Id(int n)=>(Offset+n)+"-Meitou Kitsune.mod";
    public const string Christina="10006-Meitou Kitsune.mod", Kaede="10030-Meitou Kitsune.mod",
        Misaki="10031-Meitou Kitsune.mod", Chihaya="10032-Meitou Kitsune.mod", Escort="10052-Meitou Kitsune.mod";
}

// Stable FCS ids. Partner 0 means a visitor or an adventurer outside the escort.
public sealed class RoadLine
{
    public readonly int Id,Partner,Speaker;
    public readonly string Scene,First,Reply,Last;
    RoadLine(int id,string scene,int partner,string first,string reply,string last,int speaker=6){
        Speaker=speaker;
        Id=id;Scene=scene;Partner=partner;First=first;Reply=reply;Last=last;
    }
    public const string Home="10002-Meitou Kitsune.mod", Lagoon="1082-gamedata.base",
        Hub="18919-Newwworld.mod", End="49386-rebirth.mod";
    public static readonly RoadLine[] All={
        new(1800,"slavers",30,"Kaede, ¿ves a esos esclavistas? Si preguntan, somos la avanzada de una escolta de cien espadas.","Mi señora, somos cuatro.","Por eso te necesito tan seria cuando lo diga."),
        new(1810,"slavers",6,"Christina, hay esclavistas cerca. Guarda el sello de tu casa.","Pensaba enseñárselo. A una noble la escuchan.","Y luego, cuando te hayas ido, ¿a quién crees que van a castigar?",30),
        new(1820,"slavers",6,"Esclavistas. Me están entrando unas ganas terribles de robar.","¿Desde cuándo necesitas una excusa, Chihaya?","Desde que lo único que quiero llevarme son las llaves.",32),
        new(1830,"slaves",31,"Misaki, ¿qué puedo poner debajo de un grillete para que no abra más la herida?","Un trozo de tela limpia. ¿Por qué te quitas la faja?","Porque la tuya tiene sangre y la mía tiene dos metros."),
        new(1840,"slaves",6,"¿Le pregunto si quiere venir con nosotras cuando se libre de esas cadenas?","Primero pregúntale cómo se llama, Misaki.","Tienes razón. Y luego me presento yo.",31),
        new(1850,"slaves",32,"Chihaya, si conseguimos quitarle los grilletes, ¿sabrías borrar sus huellas?","Con una rama. ¿Y las nuestras?","Las nuestras las dejamos bien claras. En dirección contraria."),
        new(1860,"town",30,"En casa me sentaban a la mesa antes que a ti, Kaede. ¿Alguna vez te quedaste sin cenar?","Una vez. La noche que escondiste tres bollos en la manga.","¡Eran para ti! Me quedé dormida esperándote."),
        new(1870,"town",6,"Dicen que en el Imperio te pueden encerrar por pobre.","¿Y cómo se paga la multa, Chihaya?","Me parece que acabas de descubrir el negocio.",32),
        new(1880,"town",31,"¿Cuánto cuesta que un médico mire a alguien sin un solo cat?","Si me lo preguntas a mí, nada.","Estupendo. Si preguntan en la posada, hoy somos tu escolta."),
        new(1890,"road",6,"¿Por qué sigues llevando esa katana mellada, Christina?","La forjó una aprendiz. El maestro borró su firma y puso la suya.","Dámela esta noche. Aún me acuerdo de cómo escribía su nombre.",30),
        new(1900,"road",32,"Una vez vi a un noble hacer arrodillarse a un campesino por pisar su sombra.","¿Qué hiciste?","Abrí mi sombrilla sobre el campesino. Chihaya, tendrías que haberle visto la cara."),
        new(1910,"road",6,"En la Nación Sagrada me pidieron que trajera a un hombre para que respondiera por mí.","¿A ti, Misaki? ¡Si hasta Kiria te pide permiso para levantarse cuando tiene fiebre!","Y con lo que me cuesta que me haga caso.",31),
        new(930,Home,31,"Misaki, ¿cuántas cantimploras llevas?","Cuatro. Y una quinta para quien se cruce con Christina.","Bien. Ayer regaló la mía.",30),
        new(940,Home,32,"Chihaya, ¿por qué suena tu mochila?","Son las campanillas del santuario. Dan suerte.","Devuélvelas antes de que Fumika oiga cuánta suerte tenemos.",31),
        new(950,Home,30,"¿Has traído ropa de gala, Kaede?","Sí. La misma, sin sangre.","Qué alivio. Habría sido horrible ir más elegante que tú.",32),
        new(960,"road",32,"A la izquierda de la duna. Dos huellas.","Tres, Kaede. Mira dónde arrastra el pie la última.","Bien visto. Vamos a rodearla.",30),
        new(970,"road",30,"Kaede, te sangra el talón.","Puedo andar.","Ya lo sé. Siéntate o te pongo el vendaje por encima de la bota.",31),
        new(980,"road",31,"Misaki, ¿me enseñas a nadar?","¿Por fin has perdido el miedo al agua?","No. He perdido los dados en el río.",32),
        new(990,"road",31,"Tu turno acabó hace rato, Misaki.","Estabas soñando. Por una vez parecías feliz.","Gracias. La próxima vez te despierto para que lo veas.",30),
        new(1000,"road",32,"¿Qué escribes, Chihaya?","Una carta para Kiria. ¿Cómo se escribe «incidente menor»?","Empieza por contarme qué has hecho.",31),
        new(1010,"road",30,"Cuando volvamos, ¿qué vas a hacer primero?","Dormir en una cama con cuatro patas.","¿Y si la cama tiene seis?",32),
        new(1020,"town",31,"Misaki, busca una posada con dos salidas.","¿Por si nos atacan?","Por si Chihaya encuentra una mesa de dados.",30),
        new(1030,"town",32,"Te he traído un bollo de arroz.","¿Y la otra mitad, Misaki?","El precio de guardar tu sitio en la cola.",31),
        new(1040,"town",30,"Kaede, el tabernero me ha llamado capitana.","¿Le has corregido?","Claro. Le he dicho que tú pagas.",32),
        new(700,Home,30,"Kaede, ¿has cerrado la ventana de mi cuarto?","Sí, mi señora. Esta vez salimos por la puerta.","Qué raro. Casi parece que nos han dado permiso."),
        new(710,Home,31,"¿Quién ha metido cuatro pares de calcetines en mi bolsa?","Kiria. Y hay una carta en la punta del izquierdo.","Ah. Voy a leerla antes de que me veáis llorar."),
        new(720,Home,32,"Chihaya, ¿cuánto apostaste a que me quedaba en casa?","Todo lo que tenía. Se lo debo a Misaki.","Pues habrá que encontrar trabajo por las dos."),
        new(730,"road",30,"Un momento. Hay dos caminos y en el mapa solo sale uno.","Dale la vuelta, Christina.","Ah. Hay dos caminos y en el mapa solo sale un río."),
        new(740,"road",31,"Misaki, cuando lleguemos al agua, ¿me enseñas a flotar de espaldas?","Si esta vez te quitas la katana.","Pero me dijiste que me agarrara a algo de confianza."),
        new(750,"road",32,"¿Todavía llevas los dados trucados?","Son un recuerdo de familia.","Mi anillo también lo era. Devuélvemelo."),
        new(760,"road",30,"Me toca llevar tu mochila un rato.","Puedo con ella, mi señora.","Lo sé. Por eso he tenido que esperar a que te agaches."),
        new(770,"road",31,"Esa canción que tarareas… La cantaba Kiria en el puerto.","¿Te acuerdas del final?","Se lo inventaba cada noche. Hoy te toca a ti."),
        new(780,"road",32,"Si encontráis una piedra bonita, guardádmela para Kiria.","Llevas media montaña en la bolsa.","Es que aún no sé cuál le va a gustar."),
        new(790,"town",30,"¿Qué has apuntado de este sitio, Kaede?","Salidas, pozos, puestos de guardia.","Déjame un hueco. Falta dónde hacen el mejor pan."),
        new(800,"town",31,"¿Me prestas tu capa? Quiero escuchar los cuentos de la taberna de incógnito.","Se te ven las orejas.","Diré que soy mi prima. Siempre quise tener una."),
        new(810,"town",32,"¿Compartimos una habitación?","Si prometes que esta noche no sales por la ventana.","Primero quiero ver a qué altura está."),
        new(820,Lagoon,31,"Misaki… El agua llega hasta el cielo.","Te dije que merecía la pena aprender a nadar.","Vamos al final de la pasarela. Quiero acordarme de este sitio hasta que sea vieja."),
        new(830,Lagoon,30,"Kaede, guarda el mapa. Ya estamos aquí.","¿Y ahora adónde vamos?","Hasta esa tabla de ahí. Me quiero sentar con los pies en el agua."),
        new(840,Lagoon,32,"Chihaya, ¿me sujetas la bolsa?","¿Otra vez vas a tirarte al agua?","No. Esta vez quiero invitarte a cenar pescado sin tener que bucear por los cats."),
        new(850,Hub,30,"Mira esas paredes. Aquí vivía mucha gente.","Y sigue viviendo gente. Hay humo en aquel tejado.","Entonces vamos a preguntar si les hacen falta manos."),
        new(860,End,31,"Dicen que aquí guardan libros de antes del Imperio.","Christina, solo nos queda sitio para la comida.","Podemos leer mientras comemos. Luego los devolvemos."),
        new(870,"visitor",0,"¿Vienes de lejos? Te cambio un cuenco de arroz por una historia.","¿Y si la historia es mala?","Te doy otro cuenco. Con hambre nadie cuenta bien nada."),
        new(880,"visitor",0,"Perdona, ¿qué hay al otro lado de ese camino?","Mucho polvo. ¿Por qué?","Porque cada vez que pregunto en casa me dicen que es peligroso. Tú al menos me has dicho qué llevar."),
        new(890,"visitor",0,"Hay sitio en mi mesa, si quieres descansar.","¿No te esperan esas guardias?","Llevan años esperando que termine de hacer preguntas. Ya se han sentado."),
        new(900,"company",0,"Si alguien te pregunta por mi título, ¿qué vas a decir?","¿Que eres quien lleva el agua?","¡Exacto! Y te toca beber. Hace rato que no te veo hacerlo."),
        new(910,"company",0,"¿Qué fue lo primero que hiciste al salir de casa?","Mirar atrás.","Yo también. Tres veces. La última para comprobar que no me seguía Kiria."),
        new(920,"company",0,"¿Te importa si dibujo tu cara en mi diario?","¿Para qué?","Quiero que en casa conozcan a quien me enseñó este camino. Prometo que ya dibujo mejor las narices.")
    };

    // The fallen character is the subject, never the speaker.
    public static readonly (int Id,int Speaker,int Fallen,string A,string B)[] Alerts={
        (1100,6,0,"¡Juntas! Nadie se queda atrás.","¡A mi lado! Cubrid a quien no pueda pelear."),
        (1110,30,0,"¡Cerrad filas! Yo aguanto el frente.","¡Ojo a los flancos!"),
        (1120,31,0,"¡Dejadme paso si alguien cae!","¡Espalda con espalda!"),
        (1130,32,0,"¡A ver si tan bien como gritáis sabéis parar un filo!","¡De este lado me encargo yo!"),
        (1140,30,6,"¡Christina ha caído! ¡Cubridla!","¡Inari al suelo! ¡Abridme paso!"),
        (1150,31,30,"¡Kaede! ¡Aguanta, ya voy!","¡Kaede está herida! ¡Necesito espacio!"),
        (1160,32,31,"¡Misaki ha caído! ¡Traed vendas!","¡Misaki! Vamos, que aún te debo una cena."),
        (1170,6,32,"¡Chihaya! ¡Que alguien me cubra!","¡Chihaya está herida! ¡Venid conmigo!")
    };
}
