using Meitou.Data.Fcs;
using static Meitou.Data.Fcs.FcsRecordType;

static partial class Sinoria {
    const string Mod="Meitou Kitsune", Dir="mod/"+Mod+"/", RaceId="1-Meitou Kitsune.mod";
    const string Katana="476-gamedata.base", Edge="1070-gamedata.base", Med="1359-gamedata.base", Food="42337-changes_otto.mod";
    static string Id(int n)=>SinoriaIds.Id(n);
    static void Link(FcsRecord r,string key,string target,int count=0,int weight=0,int extra=0){
        if(!r.References.TryGetValue(key,out var list)) r.References[key]=list=[];
        list.Add(new(target,count,weight,extra));
    }
    static void Body(FcsRecord person,string name,int face,int hair,float hue,float saturation,float brightness){
        var body=new FcsFile{NextId=2};
        var b=new FcsRecord{StringId="1--INGAME",Name="default",RecordType=CharacterAppearance,Flags=16};
        body.Records.Add(b);
        b.Bools["sex female"]=true;
        b.Ints["Age"]=name=="Kiria"?46:22;
        b.Strings["head"]=$"{face}-Meitou Kitsune.mod";
        b.Strings["hair style"]=$"{hair}-Meitou Kitsune.mod";
        b.Strings["idle stance"]="idle_stand_relax";
        b.Strings["beard"]="";
        b.Vector3S["Skin Tone"]=new(.82f,.62f,.48f);
        b.Floats["Hair Colour"]=hue;
        b.Floats["Hair Saturation"]=saturation;
        b.Floats["Hair Brightness"]=brightness;
        b.Floats["Height"]=100;
        Link(b,"race",RaceId);
        FcsWriter.WriteFile(body,Dir+name+".bod2");
        person.Filenames["body"]="./mods/"+Mod+"/"+name+".bod2";
    }

    public static void Build(FcsFile file){
        Directory.CreateDirectory(Dir+"leveldata");
        foreach(var f in Directory.GetFiles("Sinoria/leveldata"))
            File.Copy(f,Dir+"leveldata/"+Path.GetFileName(f),true);
        FcsRecord Add(int index,FcsRecordType type,string name){
            var r=new FcsRecord{StringId=Id(index),RecordType=type,Flags=16,Name=name};
            file.Records.Add(r);
            file.NextId=Math.Max(file.NextId,SinoriaIds.Offset+index+1);
            return r;
        }
        var faction=Add(1,Faction,"Custodios de Sinoria");
        faction.Ints["default relation"]=0;
        faction.Ints["business relations"]=-5;
        faction.Ints["enemy classification"]=-10;
        faction.Ints["fundamental type"]=4;
        faction.Ints["max prosperity"]=1000;
        faction.Ints["doors lock level"]=55;
        faction.Ints["containers lock level"]=70;
        faction.Ints["lock level random"]=10;
        faction.Floats["emotion fade rate"]=1;
        faction.Floats["effect of anger"]=.2f;
        faction.Floats["effect of happy"]=.2f;
        int[] quality={0,0,0,65,30,5};
        for(int g=0;g<quality.Length;g++) faction.Ints["armors "+g]=quality[g];
        Link(faction,"races",RaceId,100);
        var town=Add(2,Town,"Sinoria");
        town.Bools["is public"]=true;
        town.Ints["type"]=3;
        town.Ints["num centrepoints"]=4;
        town.Floats["size radius"]=350;
        town.Floats["town radius mult"]=1.2f; // Includes the new houses west of the gate.
        town.Floats["no-foliage range"]=100;
        town.Strings["unexplored name"]="Aldea";
        Link(town,"faction",faction.StringId);

        // The single centre and its buildings were placed in Hidden Forest.
        var grove=Add(92,Town,"Santuario de las Nueve Colas");
        grove.Ints["type"]=9; // Point of interest
        grove.Ints["num centrepoints"]=1;
        grove.Floats["town radius mult"]=.8f; // 350 units
        grove.Floats["no-foliage range"]=45;
        grove.Bools["is secret"]=true;
        grove.Bools["is public"]=true;
        grove.Strings["unexplored name"]="Claro del bosque";
        Link(grove,"faction",faction.StringId);

        // Each conversation has a reserved ID range so edits cannot renumber other trees.
        FcsRecord Talk(int n,string title,string speech,bool hire=false){
            var root=Add(n,Dialogue,title);
            root.Bools["monologue"]=true;
            root.Floats["chance temporary"]=root.Floats["chance permanent"]=100;
            if(hire){
                var check=Add(n+9,DialogAction,"DIALOG_ACTION");
                check.Ints["condition name"]=77;
                check.Ints["tag"]=-1;
                check.Ints["who"]=check.Ints["compare by"]=0;
                Link(root,"conditions",check.StringId,1);
            }
            return Line(root,n+1,speech);
        }
        FcsRecord Line(FcsRecord parentLine,int n,string text,bool reply=false,int action=0){
            var line=Add(n,DialogueLine,"DIALOGUE_LINE");
            line.Floats["chance temporary"]=line.Floats["chance permanent"]=100;
            line.Ints["speaker"]=reply?1:0;
            line.Strings["text0"]=text;
            Link(parentLine,"lines",line.StringId);
            if(action!=0){
                var effect=Add(n+1,DialogAction,"DIALOG_ACTION");
                effect.Ints["action name"]=action;
                Link(line,"effects",effect.StringId,action==18?1:0);
            }
            return line;
        }
        // Extend vanilla word swaps with a single race-specific line each.
        // MERACE refers to the speaker. The two RACENAME tokens refer to the listener.
        foreach(var (token,record,n,filter) in new[]{
            ("RACENAME","43338-rebirth.mod",1400,"target race"),
            ("RACENAMEHIVE","47132-Dialogue.mod",1401,"target race"),
            ("MERACE","57758-rebirth.mod",1402,"my race")}){
            var swap=new FcsRecord{StringId=record,Name=token,RecordType=WordSwaps,Flags=17};
            file.Records.Add(swap);
            var label=Line(swap,n,"Kitsune");
            Link(label,filter,RaceId);
            label.Ints["score bonus"]=10;
        }
        var gate=Talk(100,"Sinoria · Camino","Alto. ¿Qué te trae a Sinoria?");
        Line(Line(gate,102,"Busco una buena katana.",true),103,"Sigue la muralla hasta la casa en forma de L. Si oyes un generador, te has pasado. Allí no entres.");
        Line(Line(gate,104,"Dicen que llegasteis por mar.",true),105,"También dicen que las murallas tienen oídos. Entra si vienes a comerciar.");
        Line(gate,106,"Ya me iba.",true);
        var local=Talk(110,"Sinoria · Vecinos","Si te pierdes, pregunta en la taberna. Aquí preferimos saber quién llama antes de abrir.");
        local.Strings["text1"]="¿Has oído ese zumbido? No te acerques al taller. La última vez que un viajero tocó los cables nos quedamos dos noches sin luz.";
        local.Strings["text2"]="Los mercaderes del sur cuentan historias de una isla. ¿La nuestra? Yo no he dicho eso.";
        var queen=Talk(120,"Kiria · El pacto","Soy Kiria. En esta casa se reciben visitas por invitación. Te concedo una pregunta.");
        Line(Line(queen,122,"¿De dónde viene el acero de Sinoria?",true),123,"Te diré lo que le dije al último señor que envió espías. Mis hijas venden las hojas. Los hornos se quedan aquí.");
        Line(Line(queen,124,"¿Qué hay al norte?",true),125,"Viento, sal y tumbas sin nombre. No pongas a prueba mi hospitalidad.");
        var temple=Line(Line(queen,1500,"Quisiera hacer una ofrenda al santuario.",true),1501,
            "Enciendes una lámpara por quien falta y dejas un cuenco para quien llegue. Así lo hacíamos en la isla. ¿Qué quieres ofrecer?");
        var enough=Add(1502,DialogAction,"DIALOG_ACTION");
        enough.Ints["condition name"]=enough.Ints["compare by"]=2;
        enough.Ints["who"]=0;
        enough.Ints["tag"]=-1;
        var donation=Add(1503,DialogAction,"DIALOG_ACTION");
        donation.Ints["action name"]=8;
        foreach(var (n,cats,rep,pledge,thanks) in new[]{
            (1504,1000,2,"1.000 cats para el aceite de las lámparas.","Esta noche habrá una luz en la ventana que da al camino. Gracias."),
            (1506,5000,10,"5.000 cats para dar de comer a los viajeros.","Fumika podrá volver a llenar la despensa. Siéntate a nuestra mesa cuando quieras."),
            (1508,15000,30,"15.000 cats para reparar el techo del santuario.","Mi madre talló las vigas que trajimos del norte. Me alegra poder salvarlas antes de las lluvias. Sinoria te lo agradecerá.")}){
            var promise=Line(temple,n,pledge,true);
            var receipt=Line(promise,n+1,thanks);
            foreach(var node in new[]{promise,receipt})Link(node,"conditions",enough.StringId,cats);
            Link(receipt,"effects",donation.StringId,cats);
            Link(receipt,"change relations",faction.StringId,rep);
        }
        Line(temple,1510,"Volveré otro día.",true);
        Line(queen,1511,"Gracias por recibirme, matriarca.",true);

        // Use the gate guards' existing sight and talk events. The Meitou filter checks
        // the visitor, not the entire party via vanilla's race retargeting.
        var holy=new FcsRecord{StringId="17088-Dialogue.mod",Name="Holy Nation Gate Guard",RecordType=DialoguePackage,Flags=17};
        file.Records.Add(holy);
        FcsRecord GateEvent(int n,int ev){
            var root=Add(n,Dialogue,"Okran · Las puertas y el zorro");
            root.Floats["chance temporary"]=root.Floats["chance permanent"]=100;
            root.Ints["score bonus"]=80;
            Link(root,"my faction","1083-gamedata.base");
            Link(holy,"dialogs",root.StringId,ev);
            return root;
        }
        Talk(1700,"Okran · Intrusa","¡Tú, la de las orejas de zorro! No veo a tu custodio. Busca a un hombre humano de tu escuadra o sal de aquí.");
        Talk(1702,"Okran · Último aviso","¡Último aviso, Kitsune! ¡Abandona la ciudad o trae a tu custodio! A la próxima desenvaino.");
        Talk(1704,"Okran · A las armas","¡Se acabó la paciencia! ¡Guardias, a por la intrusa!");
        var sight=GateEvent(1520,3);
        sight.Ints["repetition limit"]=6; // Avoid repeated walk-ups for each member of a group.
        var challenge=GateEvent(1521,1);
        var halt=Line(sight,1522,"¡Alto, bestia tentadora! ¡Ni un paso más sin un hombre humano que responda por ti!",false,2);
        halt.Strings["text1"]="¡Esas colas! Detente, criatura de Narko. ¿Dónde está tu custodio?";
        var cleared=Line(sight,1524,"Hermano, mantén a esa Kitsune a tu lado. No dejes que tiente a los fieles.");
        var deny=Line(challenge,1525,"Las bestias tentadoras no cruzan estas puertas solas. Trae a un hombre humano de tu escuadra. Quiero verlo aquí, en pie y capaz de responder por ti.");
        Line(Line(deny,1526,"Entendido. Nos retiramos.",true),1527,"Que así sea. No quiero tener que desenvainar.");
        var reason=Line(Line(deny,1528,"¿Qué mal he hecho?",true),1529,"El zorro habla con voz dulce y lleva a los hombres lejos de la luz de Okran. Mis órdenes son claras.");
        Link(reason,"lines",Id(1526));
        Line(Line(deny,1530,"Voy a pasar por la fuerza. [Atacar]",true),1531,"¡A las armas! ¡Proteged la puerta!",false,55);
        Link(reason,"lines",Id(1530));
        var pass=Line(challenge,1533,"Veo que un hermano responde por ti. Puedes pasar, Kitsune. Las leyes de Okran siguen vigentes.");
        Line(pass,1534,"Seguiremos juntos.",true);
        // Without the plugin these new lines must stay unavailable.
        foreach(var node in new[]{halt,cleared,deny,pass})Link(node,"is character",Id(6));

        void Trade(int n,string title,string greeting,string choice){
            var intro=Talk(n,title,greeting);
            Line(intro,n+2,choice,true,1);
            Line(Line(intro,n+4,"¿Y si pago por los planos?",true),n+5,"Guarda los cats. Si insistes tendré que llamar a la guardia.");
            Line(intro,n+6,"Otra vez será.",true);
        }
        Trade(130,"Afilado","Deja la funda en el mostrador. Puedes probar el equilibrio de una hoja. La puerta del fondo se queda cerrada.","Enséñame las katanas y el equipo.");
        Trade(140,"Taberna","Agua, comida y cama. Si esperas que la bebida nos suelte la lengua, vas a gastar una fortuna.","¿Qué hay para el camino?");
        Trade(150,"Clínica","Entra despacio. Si traes sangre en la ropa, más vale que sea tuya.","Necesito suministros médicos.");
        Trade(180,"Hikari · El Ojo del Zorro","Apunta al suelo y deja la cuerda suelta. Si vienes de fuera, te enseñaré las ballestas una por una.","Quiero ver las ballestas y los virotes.");
        Trade(190,"Sora · Prótesis","¿Brazo o pierna? Puedo ajustar el encaje. Si buscas las herramientas de la matriarca, te equivocaste de puerta.","Enséñame las prótesis y los kits de reparación.");
        Trade(200,"Rin · La casa de las sombras","Has subido sin hacer ruido. Bien. Aquí puedes comprar equipo. Lo que oigas en la torre se queda en la torre.","Necesito equipo shinobi.");
        Trade(210,"Emi · Provisiones","Avisa antes de abrir un saco. Todavía recuerdo al último viajero que quiso contar el arroz a solas.","Quiero comprar provisiones.");
        Talk(220,"Turno de muralla","Deja la rampa libre. Desde aquí un amigo y un caníbal se parecen demasiado al caer la tarde.");
        var ren=file.Records.Single(r=>r.StringId==Id(131));
        Line(Line(ren,1604,"¿Qué llevas en esas cajas tan largas?",true),1605,
            "Hojas de katana, listas para montar. En las Ciudades Unidas las visten de seda y oro. En Squin les ponen una tira de cuero y pagan mejor. Si buscas comida para el viaje, ve a ver a Emi.");
        var emi=file.Records.Single(r=>r.StringId==Id(211));
        Line(Line(emi,1608,"¿A dónde lleváis los fardos sellados?",true),1609,
            "A Sho-Battai, si hay prisa. Si los animales aguantan, seguimos hasta Squin. Te pagarían bien por llevar unos cuantos. Eso sí, guarda algo para comer aparte.");
        var inari=Talk(160,"Christina · El mapa de Kiria","¿Te queda agua? Toma, bebe de la mía. Soy Christina Di Inari, de la casa noble de Sinoria. Busco compañía para recorrer Kenshi. ¿Hacia dónde vas?",true);
        Line(Line(inari,162,"Ven con tu escolta. Hay sitio para las cuatro.",true),163,"¡Trato hecho! Kaede, Misaki, Chihaya, nos vamos. Si Kiria pregunta por su mapa, dile que lo he sacado a pasear.",false,18);
        // Each question can be answered even if its guard is absent or unconscious.
        void Question(int id,int guard,string question,string comment,string answer){
            var ask=Line(inari,id,question,true);
            var find=Line(ask,id+1,"");
            find.Bools["interjection"]=true;
            find.Ints["speaker"]=3+guard-30;
            find.Ints["score bonus"]=10;
            Link(find,"is character",Id(guard));
            var aside=Line(find,id+2,comment);
            aside.Ints["speaker"]=find.Ints["speaker"];
            var reply=Line(ask,id+3,answer);
            Link(aside,"lines",reply.StringId);
            foreach(int option in new[]{162,630,610,620,167})
                if(option!=id)Link(reply,"lines",Id(option));
        }
        Question(630,30,"¿Qué hace una noble buscando caravana?",
            "Su señoría ha salido por la ventana. Por tercera vez. La puerta estaba abierta.",
            "Kaede apuesta a que algún día me rompo una pierna. De pequeña me sentaban junto a Kiria a escuchar a los mercaderes. Siempre se iban justo cuando la historia se ponía buena. Esta vez voy con ellos.");
        Question(610,31,"¿Qué quieres ver en Kenshi?",
            "Lleva meses preguntando por una ciudad sobre una laguna. Ya ha aprendido a nadar. Más o menos.",
            "¡Flats Lagoon! Quiero cruzar sus pasarelas, cenar pescado y ver el sol salir del agua. Y para no volver a perder la bolsa de cats, me la ato a la cola.");
        Question(620,32,"¿Y tu escolta está de acuerdo con el viaje?",
            "Le juramos a Kiria que volvería entera. Se nos olvidó preguntar para cuándo.",
            "Hicimos un pacto. Cualquiera puede pedir que paremos, nadie se queda atrás y yo hago mi turno de guardia. Me toca el amanecer. Elegí primero.");
        Line(Line(inari,167,"Hoy no puedo llevaros.",true),168,"Entonces llévate el agua. Ya me devolverás la cantimplora cuando vuelvas a pasar por Sinoria.");
        var recruit=Talk(170,"Sinoria · Reclutas","Busco una caravana con la que salir de Sinoria. Puedo hacer guardia y cuidar de mi equipo. De los talleres no voy a hablar.",true);
        Line(Line(recruit,172,"Me sirve. Únete a mi grupo.",true),173,"De acuerdo. Déjame avisar en casa y nos vamos.",false,18);
        Line(recruit,175,"Ahora mismo no tengo sitio.",true);

        var healerTalk=Talk(240,"Sinoria · Miko de camino","Soy Hotaru. Sé entablillar una pierna y cerrar una herida. Me vendría bien una caravana que me lleve adonde hagan falta mis manos.",true);
        Line(Line(healerTalk,242,"Nos vendría bien una sanadora. Ven con nosotros.",true),243,"Voy por mi bolsa. Y tú, no apoyes tanto el peso en ese pie.",false,18);
        Line(healerTalk,245,"Hoy no tenemos sitio.",true);
        Talk(230,"Miko · Las mareas","Puedes encender un farol por quien hayas perdido. Deja las armas fuera del altar.");
        // The more specific opening wins. Keep the trade and recruitment actions shared.
        foreach(var (n,text) in new (int,string)[]{
            (100,"¡Por fin una cara de casa! Pasa, que a estas horas ya estará listo el arroz."),
            (110,"Ven, hazme sitio a la sombra. Cuéntame cómo les va a los nuestros allá fuera."),
            (120,"Acércate al fuego. Aquí no hace falta levantar la voz para que te escuche. ¿Qué te inquieta?"),
            (130,"Ven, prueba esta empuñadura. Siempre guardo las hojas más ligeras para los nuestros."),
            (140,"¡Mira quién viene! Te he guardado un sitio junto al fogón. ¿Qué te pongo?"),
            (150,"Ven aquí, déjame verte. Ya sabes que conmigo no hace falta hacerse el valiente."),
            (160,"¡Ven, que te he guardado sitio! Soy Christina Di Inari. En casa me llaman «mi señora». Tú llámame Christina, que si se enteran de que quiero recorrer Kenshi me organizan un desfile."),
            (170,"¿Sales de viaje? Me gustaría escuchar una voz de casa al otro lado del desierto. ¿Hay sitio para mí?"),
            (180,"¡Qué alegría verte! Ven al patio y probamos juntas la tensión de las cuerdas."),
            (190,"Pasa, tengo el banco libre. Vamos a dejar ese encaje como si fuera parte de ti."),
            (200,"Te reconocí por el paso en la escalera. Pasa, en esta torre siempre hay sitio para los nuestros."),
            (210,"¡Llegas a tiempo! Las miko acaban de traer ropa del santuario. ¿Quieres verla?"),
            (240,"¡Qué alegría ver a alguien de casa! Traigo vendas del santuario y sitio en la bolsa para unas cuantas más. ¿Me llevas?"),
            (220,"¡Buen viaje de vuelta! Desde aquí te he visto llegar antes que nadie."),
            (230,"Ven a encender un farol conmigo. Uno por los que cruzamos y otro por los que quedaron en la isla.")
        }){
            var warm=Line(file.Records.Single(r=>r.StringId==Id(n)),n+300,text);
            Link(warm,"target race",RaceId);
            warm.Ints["score bonus"]=10;
            if(n==100){
                Line(Line(warm,402,"¿Dónde está la forja?",true),403,"Sigue el muro hasta la casa en forma de L. Dale recuerdos a Ren.");
                Line(Line(warm,404,"¿Aún soñáis con el mar?",true),405,"Cada noche. A veces me despierto con el sabor de la sal en los labios.");
                Link(warm,"lines",Id(106));
            }else if(n==120){
                Link(warm,"lines",Id(1500));
                Link(warm,"lines",Id(1511));
                Line(Line(warm,422,"¿Por qué no vendemos los planos?",true),423,"Una hoja nos da de comer. Un horno en manos de nuestros enemigos podría costarnos la aldea.");
                Line(Line(warm,424,"¿Recuerdas la isla?",true),425,"Cierro los ojos y todavía veo los faroles del puerto. Algún día te contaré sus nombres.");
            }else if(n==160){
                warm.References["lines"]=[..inari.References["lines"]];
            }else if(n is >=130 and <=210 or 240){
                Link(warm,"lines",Id(n+2));
                if(n==130)Link(warm,"lines",Id(1604));
                if(n==210)Link(warm,"lines",Id(1608));
                Link(warm,"lines",Id(n+(n is 170 or 240?5:6)));
            }
        }

        FcsRecord Person(int n,string name,bool woman,int role,int skill,int talk,string coat="2154-gamedata.base"){
            var r=Add(n,Character,name);
            r.Bools["named"]=false;
            r.Bools["unique"]=n is 5 or 6 or 30 or 31 or 32 or 90 or 93;
            r.Bools["is trader"]=role==3;
            r.Ints["female chance"]=woman?100:0;
            r.Ints["NPC class"]=role;
            r.Ints["combat stats"]=skill;
            r.Ints["stealth stats"]=skill;
            r.Ints["strength"]=Math.Max(10,skill*2/3);
            r.Ints["armour grade"]=skill>=50?4:n==6||skill>=30?3:2;
            r.Ints["stats randomise"]=r.Bools["unique"]?0:3;
            r.Ints["money max"]=300;
            Link(r,"race",RaceId,100);
            if(talk!=0) Link(r,"dialogue",Id(talk));
            int outfit=n==6?21:n is 79 or 80 or 81?18:0;
            if(outfit!=0)coat=$"{outfit}-Meitou Kitsune.mod";
            foreach(string item in new[]{coat,outfit!=0?$"{outfit+1}-Meitou Kitsune.mod":n==5?"51662-Newwworld.mod":"2159-gamedata.base","557-gamedata.base"})
                Link(r,"clothing",item,1,100);
            if(outfit!=0)Link(r,"clothing","25-Meitou Kitsune.mod",1,100);
            Link(r,"weapons",n==6||skill>=25?Katana:"1020-gamedata.base",1,0,100);
            Link(r,"weapon level",n==6||skill>=30?Edge:"1057-gamedata.base",100);
            Link(r,"inventory",Med,1);
            Link(r,"inventory",Food,n is 6 or 30 or 31 or 32?3:1);
            return r;
        }
        Person(3,"Takeshi",false,2,48,100);
        var kiria=Person(5,"Kiria",true,5,65,120,"51663-Newwworld.mod");
        kiria.Floats["faction importance"]=1;
        Body(kiria,"Kiria",12,14,1,87,76);
        var christina=Person(6,"Christina Di Inari",true,9,20,160);
        var kind=Add(600,Personality,"Christina y Ran · Warm/Kind");
        kind.Ints["tags always0"]=11;
        Link(christina,"personality",kind.StringId);
        var preset=FcsReader.ReadFile("Sinoria/presets/Christina.bod2");
        var face=preset.Records.Single();
        face.Floats["big_eyes"]=.11f;
        face.Floats["up_chin"]=.06f;
        face.Floats["wide_cheeks"]+=.04f;
        FcsWriter.WriteFile(preset,Dir+"Christina.bod2");
        christina.Filenames["body"]="./mods/"+Mod+"/Christina.bod2";
        Person(79,"Fumika",true,4,24,230);
        Person(80,"Koharu",true,4,18,230);
        Person(7,"Ren",false,3,40,130,"2151-gamedata.base");
        Person(8,"Yuna",true,3,22,140,"2165-gamedata.base");
        var doctor=Person(9,"Chiyo",true,3,18,150,"1168-gamedata.base");
        Link(doctor,"stats","14470-rebirth.mod");
        Person(10,"Haru",false,4,15,110,"1168-gamedata.base");
        Person(11,"Suzu",true,4,18,110,"1168-gamedata.base");
        Person(12,"Mio",true,4,15,110,"1168-gamedata.base");
        Person(13,"Riku",false,4,15,110,"1168-gamedata.base");
        Person(14,"Akio",false,4,19,110,"2165-gamedata.base");
        Person(15,"Saki",true,9,12,170);
        Person(16,"Kenji",false,9,14,170);
        Person(17,"Nao",true,9,10,170);
        var healer=Person(81,"Hotaru",true,9,9,240);
        var scout=Person(82,"Kanna",true,9,13,170);
        var smith=Person(83,"Souta",false,9,12,170);
        void Skills(FcsRecord person,int id,params (string name,int value)[] abilities){
            var stats=Add(id,Stats,person.Name+" · Oficio");
            int combat=person.Ints["combat stats"];
            foreach(string field in new[]{"strength","attack","defence","katana","dexterity","toughness2","athletics"})
                stats.Floats[field]=combat;
            foreach(var (field,value) in abilities)stats.Floats[field]=value;
            Link(person,"stats",stats.StringId,0,100);
            person.Ints["stats randomise"]=0;
        }
        Skills(healer,87,("medic",55),("athletics",22),("science",15));
        healer.References.Remove("inventory");
        Link(healer,"inventory",Med,3);
        Link(healer,"inventory","1436-gamedata.base",2);
        Link(healer,"inventory",Food,1);
        Skills(scout,88,("athletics",32),("stealth",28),("perception",23));
        Skills(smith,89,("weapon smith",30),("engineer",20),("strength",17));
        Person(18,"Daichi",false,2,46,100);
        Person(19,"Ayame",true,2,44,100);
        Person(20,"Hiroshi",false,2,48,100);
        Person(21,"Kaori",true,2,51,100);
        Person(22,"Isamu",false,2,54,100);
        Person(23,"Rei",true,2,55,100);
        Person(24,"Yuto",false,2,46,100);
        Person(25,"Tsubaki",true,2,42,100);
        Person(26,"Makoto",false,2,43,100);
        Person(27,"Shiori",true,2,39,100);
        Person(28,"Minato",false,2,40,100);
        Person(29,"Hina",true,4,14,110,"1168-gamedata.base");
        // Keep the standard player dialogue alongside personal first aid lines.
        void Companion(FcsRecord person,int id,string tending,string thanks){
            var package=Add(id,DialoguePackage,person.Name+" · En ruta");
            Link(package,"inheritsFrom","5369-gamedata.base");
            Link(person,"dialogue package player",package.StringId);
            foreach(var (ev,offset,text) in new[]{(18,1,tending),(21,3,thanks)}){
                var root=Add(id+offset,Dialogue,person.Name+" · "+ev);
                root.Bools["monologue"]=true;
                root.Ints["repetition limit"]=2;
                root.Ints["score bonus"]=8;
                root.Floats["chance temporary"]=root.Floats["chance permanent"]=100;
                Line(root,id+offset+1,text);
                Link(package,"dialogs",root.StringId,ev);
            }
        }
        Companion(christina,640,"Dame la mano. Aprieta cuanto quieras. Si me haces chillar, quedará entre nosotros.","Gracias. Cuando volvamos a Sinoria te invito a cenar. Y esta vez pago yo, palabra de noble.");
        Companion(Person(30,"Kaede",true,2,35,0),650,"Presiona aquí. Yo sujeto la venda y vigilo el camino.","Buen vendaje. Me encargo de la primera guardia.");
        Companion(Person(31,"Misaki",true,2,35,0),660,"Mírame. Vamos a contar hasta tres. Uno… Ya está.","Qué alivio. Por un momento pensé que iba a tener que coserme yo misma.");
        Companion(Person(32,"Chihaya",true,2,35,0),670,"Aguanta. Si rompes otra camisa me vas a dejar sin vendas.","Gracias. Todavía me queda un brazo para hacer trampas a los dados.");
        Person(33,"Yui",true,4,14,110,"1168-gamedata.base");

        Person(62,"Hikari",true,3,42,180,"2165-gamedata.base");
        Person(63,"Sora",true,3,30,190,"1168-gamedata.base");
        Person(64,"Rin",true,3,55,200,"2151-gamedata.base");
        Person(65,"Emi",true,3,24,210,"1168-gamedata.base");
        Person(66,"Jin",false,2,58,110,"2151-gamedata.base");
        Person(67,"Maki",true,2,50,110,"2151-gamedata.base");
        Person(68,"Itsuki",false,2,46,100);
        var trained=Add(69,Stats,"Sinoria · Artillería");
        foreach(var (key,value) in new[]{("turrets",70),("perception",65),("ff",70),("bow",55),("dexterity",55),
            ("attack",36),("defence",42),("strength",32),("toughness2",38),("athletics",50),("katana",42),("medic",24)})
            trained.Floats[key]=value;
        foreach(var (id,name,female) in new[]{(70,"Aoi",true),(71,"Ryota",false),(72,"Natsumi",true),(73,"Shun",false)}){
            var gunner=Person(id,name,female,2,40,220,"2151-gamedata.base");
            Link(gunner,"stats",trained.StringId);
            Link(gunner,"clothing","2168-gamedata.base",1,100);
        }
        var bows=Add(74,VendorList,"Sinoria · Ballestas y virotes");
        bows.Ints["items count"]=80;
        foreach(var bow in new[]{"66290-Newwworld.mod","65870-rebirth.mod","53643-rebirth.mod","66169-Newwworld.mod","95764-rebirth.mod","66534-Newwworld.mod"})
            Link(bows,"crossbows",bow,60);
        foreach(var ammo in new[]{"96000-Newwworld.mod","95781-rebirth.mod","95872-Newwworld.mod","96014-rebirth.mod"})
            Link(bows,"items",ammo,130);
        foreach(var armor in new[]{"2168-gamedata.base","55395-rebirth.mod","2214-gamedata.base"})
            Link(bows,"clothing",armor,25);
        var supplies=Add(75,VendorList,"Sinoria · Almacén");
        foreach(int id in new[]{18,19,21,22,25}) Link(supplies,"clothing",$"{id}-Meitou Kitsune.mod",100);
        supplies.Ints["items count"]=60;
        foreach(var item in new[]{Food,"1016-gamedata.base","42334-changes_otto.mod","584-gamedata.base","2292-gamedata.base",
                    "56645-rebirth.mod","43404-changes_otto.mod","580-gamedata.base","42159-gamedata.base","515-gamedata.base"})
            Link(supplies,"items",item,100);
        var stealth=Add(76,VendorList,"Sinoria · Sombras");
        stealth.Ints["items count"]=40;
        foreach(var armor in new[]{"2154-gamedata.base","2151-gamedata.base","2214-gamedata.base","2194-gamedata.base","577-gamedata.base","18029-small_changes_otto.mod"})
            Link(stealth,"clothing",armor,100);
        Link(stealth,"containers","1288-gamedata.base",110);
        Link(stealth,"containers","46036-rebirth.mod",110);
        Link(stealth,"weapons","924-gamedata.base",80);
        Link(stealth,"weapon manufacturers",Edge,100);
        var blades=Add(40,VendorList,"Sinoria · Hojas de exportación");
        blades.Ints["items count"]=60;
        foreach(var (weapon,w) in new[]{(Katana,100),("923-gamedata.base",55),("1020-gamedata.base",35),("922-gamedata.base",25)})
            Link(blades,"weapons",weapon,w);
        Link(blades,"weapon manufacturers",Edge,100);
        foreach(var armor in new[]{"2154-gamedata.base","2151-gamedata.base","2159-gamedata.base","2214-gamedata.base","577-gamedata.base"})
            Link(blades,"clothing",armor,20);
        var clinic=Add(41,VendorList,"Sinoria · Botica");
        clinic.Ints["items count"]=45;
        foreach(string item in new[]{Med,"1436-gamedata.base","515-gamedata.base","582-gamedata.base"}) Link(clinic,"items",item,100);

        FcsRecord Group(int n,string name,string ai,params int[] people){
            var r=Add(n,SquadTemplate,name);
            r.Bools["dont multiply"]=true;
            r.Ints["force speed"]=3;
            r.Floats["buy mult"]=1;
            r.Floats["vendors refresh time"]=24;
            Link(r,"faction",faction.StringId);
            Link(r,"AI packages",ai);
            if(people.Length>0) Link(r,"leader",Id(people[0]),1);
            foreach(int member in people.Skip(1)) Link(r,"squad",Id(member),1);
            return r;
        }
        void Home(FcsRecord group,string building,string layout,int designation,int priority,bool open,string? stock=null,int funds=0,int quantity=1,FcsRecord? site=null){
            group.Bools["public day"]=open;
            group.Ints["building designation"]=designation;
            group.Strings["building name"]=group.Name;
            group.Strings["layout interior"]=layout;
            Link(group,"building",building);
            Link(site??town,"residents",group.StringId,quantity,priority);
            if(stock!=null){
                Link(group,"vendors",stock,100);
                group.Ints["vendors fill total amount"]=funds>0?60:15;
            }
            if(funds>0){
                group.Bools["is trader"]=true;
                group.Ints["vendor money"]=funds;
            }
        }
        Home(Group(4,"Cuartel de Sinoria","3110-gamedata.base",3,18,19),"4028-TwoStorey.mod","Barracks",2,4,false);
        Home(Group(42,"Casa de Kiria","54308-rebirth.mod",5,22,23),"727-gamedata.base","Noble House",9,5,false,"43391-rebirth.mod");
        var bar=Group(43,"La Grulla de Sal","3108-gamedata.base",8,27);
        bar.Bools["public night"]=bar.Bools["public beds"]=true;
        bar.Ints["bed usage cost"]=100;
        Home(bar,"1111-gamedata.base","Bar",3,5,true,"1973-gamedata.base",35000);
        var forge=Group(44,"Forja de las Mareas","2824-gamedata.base",7,25,26);
        Home(forge,"4014-TwoStorey.mod","Weapon Shop",1,5,true,blades.StringId,100000);
        void Exports(FcsRecord shop,int list,int item,string name){
            var cargo=Add(list,VendorList,name);
            cargo.Ints["items count"]=12;
            Link(cargo,"items",Id(item),100);
            Link(shop,"vendors",cargo.StringId,20);
            shop.Ints["vendors fill total amount"]=72;
        }
        Exports(forge,1607,1606,"Sinoria · Hojas de exportación en caja");
        Home(Group(45,"Clínica de Chiyo","14472-rebirth.mod",9,28),"3384-TwoStorey.mod","Hospital",4,4,true,clinic.StringId,40000);
        const string shack="4092-TwoStorey.mod";
        var welcome=Talk(1300,"Ran · Un sitio junto al fuego","Pasa. Deja las botas junto al fuego, que hay barro hasta en las hebillas. ¿Quieres té? El primer cuenco suele saber un poco a humo.");
        welcome.Strings["text1"]="Has llegado justo a tiempo. Iba a guardar el arroz. Acerca ese taburete, que la pata corta va del lado de la pared.";
        var ranRoot=file.Records.Single(r=>r.StringId==Id(1300));
        var familiar=Line(ranRoot,1302,"Christina Di Inari. ¿Cuántas veces te he dicho que no cruces ese puente cuando llueve? ...Ven aquí, pequeña. Déjame verte.");
        // Vanilla checks the NPC for "is character", so the private branch stays closed
        // unless Meitou verifies the actual player character in Escort.RanVisit.
        Link(familiar,"is character",Id(6));
        familiar.Ints["score bonus"]=100;
        var boots=Line(Line(familiar,1303,"¿Cómo sabías que era yo?",true),1304,"Por los pasos. Tres ligeros y uno arrastrando el pie. De niña caminabas así cuando escondías algo en la bota.");
        Line(Line(boots,1305,"Esta vez es una piedra.",true),1306,"La última vez también. Y a la piedra le salieron patas y se comió todas mis hojas de té.");
        Line(Line(boots,1307,"Te he traído un regalo.",true),1308,"Ay, Christina. Si vuelve a ser un cangrejo, esta vez le buscas casa tú.");
        var fear=Line(Line(familiar,1309,"Ran... ¿y si Kiria tenía razón y no estoy preparada?",true),1310,"La noche antes de zarpar, Kiria me pidió que le enseñara a hacer un nudo. Lo había hecho mil veces. Solo quería que le sostuviera las manos un rato.");
        Line(Line(fear,1311,"Nunca me contó eso.",true),1312,"Me hizo prometer que guardaría el secreto. Y aquí me tienes, traicionando a la matriarca por una taza de té.");
        Line(Line(fear,1313,"¿Puedes quedarte conmigo un rato?",true),1314,"Dame las manos, pequeña. Tenemos toda la tarde.");
        Line(Line(familiar,1315,"Las chicas siguen llamándome «mi señora».",true),1316,"Kaede te llama así cuando se enfada. Misaki, cuando te va a coser una herida. Si te lo dice Chihaya, revisa la bolsa.");
        Line(Line(familiar,1317,"Tenía ganas de verte. Eso es todo.",true),1318,"Pues has venido al sitio justo. Hoy puedes dejar que otra persona se preocupe por la cena.");

        var tails=Line(Line(welcome,1320,"Perdona que mire. ¿Son nueve?",true),1321,"Nueve. Puedes contarlas, pero procura no pisar la de la izquierda. Hay alguien durmiendo debajo.");
        Line(Line(tails,1322,"¿Quién?",true),1323,"Una gatita que se cree dueña del santuario. Tiene dos colas, una oreja mellada y una opinión muy firme sobre a qué hora se cena.");
        Line(Line(tails,1324,"¿Y cómo haces para dormir?",true),1325,"En invierno, estupendamente. En verano me levanto antes de que salga el sol y voy a tumbarme sobre las losas frías.");
        var blade=Line(Line(welcome,1326,"¿No te da miedo vivir sola entre caníbales?",true),1327,"¿Ves esas seis lanzas que sostienen el alero? Llegaron juntas una mañana. Por suerte, sus dueños corrieron más deprisa de lo que yo quería perseguirlos.");
        Line(Line(blade,1328,"¿Podrías enseñarme a luchar así?",true),1329,"Afloja el pulgar. Así. Si aprietas tanto la empuñadura, hasta yo puedo ver cuándo vas a cortar. Ahora prueba otra vez, despacio.");
        Line(Line(blade,1330,"¿Por qué los dejaste ir?",true),1331,"Había un herido en el camino. Tenía las dos manos ocupadas sujetándole la tripa. Aún me escribe de vez en cuando.");
        var tea=Line(Line(welcome,1332,"¿Por qué hay un cuenco al otro lado de la puerta?",true),1333,"Una vieja amiga tiene la costumbre de aparecer justo donde termina una cosa y empieza otra. Entre el bosque y el claro. Entre la noche y el día.");
        Line(Line(tea,1334,"¿Y entre la casa y el camino?",true),1335,"Exacto. Aunque últimamente sospecho que lo que la trae hasta aquí es el olor del tofu frito.");
        Line(Line(welcome,1336,"¿Conoces Sinoria?",true),1337,"Conozco el sonido de cada martillo de su forja. Busca Darkfinger, al norte. Si vas a ver a Kiria, dile que su tetera sigue aquí y que tendrá que venir a buscarla.");
        var travel=Line(welcome,1340,"¿Te vendrías de viaje con nosotros?",true);
        var regular=Line(travel,1341,"Me gustaría. Tendría que dejar pagados los víveres y el cuidado del santuario. Con 100.000 cats podría irme hoy mismo.");
        var reduced=Line(travel,1342,"¿Con Christina por el camino? Kiria y yo acordamos pagar a medias si llegaba este día. Con 50.000 cats basta. Y de la cena me encargo yo.");
        Link(reduced,"is character",Id(6));
        reduced.Ints["score bonus"]=100;
        var ranFunds=Add(1343,DialogAction,"DIALOG_ACTION");
        ranFunds.Ints["condition name"]=2;
        ranFunds.Ints["compare by"]=2;
        ranFunds.Ints["who"]=0;
        ranFunds.Ints["tag"]=-1;
        var ranFee=Add(1344,DialogAction,"DIALOG_ACTION");
        ranFee.Ints["action name"]=8;
        foreach(var (proposal,n,cost,label) in new[]{(regular,1345,100000,"100.000"),(reduced,1350,50000,"50.000")}){
            var agree=Line(proposal,n,$"Aquí tienes los {label} cats. Vamos.",true);
            var hired=Line(agree,n+1,"Dame un momento para apagar el fuego. ...Ya está. ¿Quién lleva el mapa?",false,18);
            foreach(var node in new[]{agree,hired})Link(node,"conditions",ranFunds.StringId,cost);
            Link(hired,"effects",ranFee.StringId,cost);
            Line(proposal,n+3,"Volveré en otro momento.",true);
        }
        Line(Line(welcome,1338,"Gracias por el té. Debo irme.",true),1339,"Espera. Llevas una correa de la mochila torcida. ...Ya está. Que el camino te trate bien.");
        Link(familiar,"lines",Id(1320));
        Link(familiar,"lines",Id(1340));
        Link(familiar,"lines",Id(1338));

        var ran=Person(93,"Ran",true,4,78,1300,"2189-gamedata.base");
        Link(ran,"personality",kind.StringId);
        Skills(ran,95,("attack",78),("defence",84),("katana",84),("dexterity",82),
            ("strength",62),("toughness2",74),("athletics",76),("dodge",72),("unarmed",68),
            ("medic",80),("perception",80),("cooking",85),("science",80));
        ran.Ints["strength"]=62;
        ran.Ints["stealth stats"]=70;
        var ranBody=FcsReader.ReadFile("Sinoria/presets/Ran.bod2");
        var look=ranBody.Records.Single();
        look.Ints.Remove("kenshiorigins:origin");
        // Refine only Ran's installed preset, on top of Sumire's shared pose weights.
        look.Floats["inari_smile"]=.76f;
        look.Floats["tiltup_brow"]=.53f;
        look.Floats["narrow_eyes"]=.35f;
        look.Floats["big_eyes"]=-.16f;
        look.Floats["tiltup_eyes"]=-.18f;
        look.Floats["high_brows"]=.04f;
        look.Floats["wide_cheeks"]=.11f;
        look.Floats["wide_mouth"]=-.04f;
        look.Floats["big_mouth"]=-.08f;
        look.Floats["underbite"]=.04f;
        look.Floats["up_chin"]=-.14f;
        look.Floats["narrow_jaw"]=-.10f;
        if(!look.Bools["sex female"] || look.Strings["hair style"]!="27-Meitou Kitsune.mod" ||
            look.References["race"].Single().TargetStringId!=RaceId)throw new InvalidDataException("Ran preset");
        look.Strings["head"]="31-Meitou Kitsune.mod";
        look.Strings["hair style"]="28-Meitou Kitsune.mod";
        FcsWriter.WriteFile(ranBody,Dir+"Ran.bod2");
        ran.Filenames["body"]="./mods/"+Mod+"/Ran.bod2";
        Home(Group(94,"Casa de Ran","3107-gamedata.base",93),shack,"Residential Small",9,5,true,
            "42076-rebirth.mod",site:grove);
        Home(Group(46,"Central eléctrica","3107-gamedata.base",14),shack,"Power Station",6,5,false,"42080-rebirth.mod");
        Home(Group(78,"Casa de las miko","3107-gamedata.base",79,80),shack,"Residential Small",9,1,false,"42076-rebirth.mod");
        Home(Group(47,"Casa del Sauce","3107-gamedata.base",10,11),shack,"Residential Small",9,2,false,"42076-rebirth.mod");
        Home(Group(48,"Casa del Pino","3107-gamedata.base",12,13),shack,"Residential Small",9,2,false,"42076-rebirth.mod");
        // With equal handle serials Meitou sorts key 28 before 5. Reserve the new house first.
        Home(Group(49,"Casa del Cerezo","3107-gamedata.base",29,33),"3384-TwoStorey.mod","Residential Small",9,5,false,"42076-rebirth.mod");
        var ranger=Group(50,"El Ojo del Zorro","2824-gamedata.base",62,68);
        ranger.Ints["crossbow levels"]=4;
        Home(ranger,"3809-TwoStorey.mod","General Shop",1,5,true,bows.StringId,80000);
        ranger.Ints["vendors fill total amount"]=80;
        var workshop=Group(56,"Prótesis de Sora","3108-gamedata.base",63);
        workshop.Ints["robotics levels"]=4;
        workshop.Bools["public night"]=true;
        Home(workshop,shack,"Robotics Shop",1,4,true,"95829-__december17.mod",90000);
        Link(workshop,"vendors","64678-rebirth.mod",25);
        var guild=Group(57,"Guarida shinobi","1533939-rebirth.mod",64,66,67);
        guild.Bools["public night"]=true;
        Home(guild,"4104-D-TwoStorey.mod","Thieves",8,5,true,stealth.StringId,65000);
        var store=Group(58,"Almacén de la Bahía","2824-gamedata.base",65);
        Home(store,"56171-Newwworld.mod","General Shop",1,4,true,supplies.StringId,40000);
        Exports(store,1601,1600,"Sinoria · Bastimentos de exportación");
        // Keep the ordinary patrol and give only Squad2 a round-the-clock turret duty.
        var duty=Add(77,AiPackage,"Sinoria · Defensa de la puerta");
        Link(duty,"inherits from","52279-rebirth.mod");
        Link(duty,"Squad2 AI Goals","5219-gamedata.base",0,24,120);
        Link(duty,"Squad2 AI Goals","2826-gamedata.base",0,24,30);
        var watch=Group(51,"Guardia de la puerta",duty.StringId,20,21,24);
        foreach(int id in new[]{70,71,72,73}) Link(watch,"squad2",Id(id),1);
        watch.Bools["regenerates"]=true;
        Home(watch,"3006-Walls.mod","",0,4,true);
        foreach(var (id,member) in new[]{(52,6),(53,15),(54,16),(55,17),(84,81),(85,82),(86,83)}){
            var guest=Group(id,"Viajeros de Sinoria "+id,"14499-gamedata.base");
            if(member==6) Escort(guest);
            else Link(guest,"squad",Id(member),1);
            Link(town,"bar squads",guest.StringId,1,100);
        }
        // Merge one bar squad into The Hub, retaining vanilla inhabitants and other mods.
        var hub=new FcsRecord{StringId=RoadLine.Hub,Name="The Hub",RecordType=Town,Flags=17};
        file.Records.Add(hub);
        var lost=Group(91,"Mikoto · La última caravana","14499-gamedata.base");
        Link(lost,"squad",Id(90),1);
        Link(hub,"bar squads",lost.StringId,1,100);
        var mikoto=Person(90,"Mikoto",true,9,14,1200);
        var traveller=FcsReader.ReadFile("Sinoria/presets/Mikoto.bod2");
        var appearance=traveller.Records.Single();
        appearance.Ints.Remove("kenshiorigins:origin");
        appearance.Floats.Remove("kenshiorigins:origin");
        FcsWriter.WriteFile(traveller,Dir+"Mikoto.bod2");
        mikoto.Filenames["body"]="./mods/"+Mod+"/Mikoto.bod2";
        var hello=Talk(1200,"Mikoto · El camino de vuelta","¿También buscas la caravana de la campana rota? Soy Mikoto. Me dormí un rato y al despertar solo quedaban las marcas de las ruedas. Llevo tres días en The Hub.");
        var kin=Line(file.Records.Single(r=>r.StringId==Id(1200)),1202,"¡Esas orejas! Por un momento creí que había vuelto a Sinoria. Soy Mikoto. Perdí mi caravana y ahora no sé ni por qué puerta entré en The Hub.");
        Link(kin,"target race",RaceId);
        kin.Ints["score bonus"]=10;
        var home=Line(Line(hello,1203,"¿De dónde vienes?",true),1204,"De Sinoria. Aquí todos preguntan por nuestras katanas. A mí me basta con oír las campanillas del santuario para saber que estoy en casa.");
        var route=Line(Line(hello,1205,"¿Cómo encuentro Sinoria?",true),1206,"Desde The Hub, al norte. Mucho más allá de las tierras de la Nación Sagrada. Busca Darkfinger en el mapa, la lengua de tierra que se adentra en el mar.");
        Link(home,"lines",Id(1205));
        Line(Line(route,1207,"¿Y cuando llegue a Darkfinger?",true),1208,"Busca un torii rojo entre los muros, junto a un santuario de piedra y metal. Si ves humo, mira bien antes de acercarte. Los caníbales también encienden hogueras.");
        var offer=Line(Line(hello,1209,"¿Quieres viajar con nosotros?",true),1210,"Sí, pero le debo al tabernero la cama, la comida y una ventana. Te cuento lo de la ventana por el camino. Si cubres los 6.000 cats, mi espada es tuya.");
        Link(route,"lines",Id(1209));
        var accept=Line(offer,1211,"Pago los 6.000 cats. Ven con nosotros.",true);
        var funds=Add(1212,DialogAction,"DIALOG_ACTION");
        funds.Ints["condition name"]=2;
        funds.Ints["compare by"]=2;
        funds.Ints["who"]=0;
        funds.Ints["tag"]=-1;
        var space=Add(1213,DialogAction,"DIALOG_ACTION");
        space.Ints["condition name"]=77;
        space.Ints["compare by"]=space.Ints["who"]=0;
        space.Ints["tag"]=-1;
        var join=Line(accept,1214,"¡Trato hecho! Y antes de que preguntes... la ventana ya estaba medio rota.",false,18);
        foreach(var node in new[]{accept,join}){
            Link(node,"conditions",funds.StringId,6000);
            Link(node,"conditions",space.StringId,1);
        }
        // Charge after the fast join, so a rejected recruitment cannot take money.
        var fee=Add(1216,DialogAction,"DIALOG_ACTION");
        fee.Ints["action name"]=8;
        Link(join,"effects",fee.StringId,6000);
        Line(Line(offer,1217,"Tendré que volver más tarde.",true),1218,"Aquí estaré. Voy a ver si me descuentan algo por barrer los cristales.");
        Line(hello,1219,"Buena suerte, Mikoto.",true);
        kin.References["lines"]=[..hello.References["lines"]];

        var party=Add(60,SquadTemplate,"Christina y su escolta");
        party.Bools["dont multiply"]=true;
        Escort(party);
        void Escort(FcsRecord squad){
            Link(squad,"leader",christina.StringId,1);
            foreach(int guard in new[]{30,31,32}) Link(squad,"squad",Id(guard),1);
        }
        var start=Add(61,NewGameStartoff,"Sinoria · Las hojas del norte");
        start.Strings["description"]="Eres Christina Di Inari, aliada de los Custodios de Sinoria. Los tuyos cruzaron el mar desde una isla del norte. Kiria te confía a Kaede, Misaki y Chihaya y una bolsa de cats para abrir una ruta comercial. Vende las katanas. Guarda el secreto de la forja.";
        start.Strings["difficulty"]="Fácil";
        start.Strings["style"]="Comercio y exploración";
        start.Ints["money"]=30000;
        Link(start,"squad",party.StringId);
        Link(start,"town",town.StringId);
        Link(start,"force race",RaceId);
        Link(start,"faction relations",faction.StringId,75);
        foreach(var scene in RoadLine.All){
            var root=Add(scene.Id,Dialogue,"Christina · "+scene.Scene+" "+scene.Id);
            root.Bools["monologue"]=true;
            root.Floats["chance permanent"]=root.Floats["chance temporary"]=100;
            root.Ints["repetition limit"]=2; // Six game hours, including return visits to the Lagoon.
            Link(root,"is character",Id(scene.Speaker));
            var first=Line(root,scene.Id+1,scene.First);
            var reply=Line(first,scene.Id+2,scene.Reply,true);
            Line(reply,scene.Id+3,scene.Last);
        }
        foreach(var alert in RoadLine.Alerts){
            var root=Add(alert.Id,Dialogue,"Sinoria · Alerta "+alert.Id);
            root.Bools["monologue"]=true;
            root.Floats["chance permanent"]=root.Floats["chance temporary"]=100;
            var line=Line(root,alert.Id+1,alert.A);
            line.Strings["text1"]=alert.B;
        }
        if(file.Records.DistinctBy(r=>r.StringId).Count()!=file.Records.Count) throw new InvalidDataException("Duplicate Sinoria ID");

    }
}
