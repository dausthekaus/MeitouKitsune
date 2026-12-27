using Meitou.Data.Fcs;
using static Meitou.Data.Fcs.FcsRecordType;

static class Sinoria {
    const string Mod="Meitou Kitsune Village", Dir="mod/"+Mod+"/", RaceId="1-Meitou Kitsune.mod";
    const string Katana="476-gamedata.base", Edge="1070-gamedata.base", Med="1359-gamedata.base", Food="42337-changes_otto.mod";
    static string Id(int n)=>$"{n}-{Mod}.mod";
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

    public static void Build(FcsFile parent){
        Directory.CreateDirectory(Dir+"leveldata");
        foreach(var f in Directory.GetFiles("Sinoria/leveldata"))
            File.Copy(f,Dir+"leveldata/"+Path.GetFileName(f),true);
        var file=new FcsFile{Author="Meitou",Description="Sinoria · Las hojas del norte · 0.8.0",Version=2};
        file.Dependencies.AddRange(parent.Dependencies);
        file.Dependencies.Add("Meitou Kitsune.mod");
        FcsRecord Add(int index,FcsRecordType type,string name){
            var r=new FcsRecord{StringId=Id(index),RecordType=type,Flags=16,Name=name};
            file.Records.Add(r);
            file.NextId=Math.Max(file.NextId,index+1);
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
        town.Floats["town radius mult"]=1;
        town.Floats["no-foliage range"]=100;
        town.Strings["unexplored name"]="Aldea";
        Link(town,"faction",faction.StringId);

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
        void Trade(int n,string title,string greeting,string choice){
            var intro=Talk(n,title,greeting);
            Line(intro,n+2,choice,true,1);
            Line(Line(intro,n+4,"¿Y si pago por los planos?",true),n+5,"Guarda los cats. Si insistes tendré que llamar a la guardia.");
            Line(intro,n+6,"Otra vez será.",true);
        }
        Trade(130,"Afilado","Deja la funda en el mostrador. Puedes probar el equilibrio de una hoja. La puerta del fondo se queda cerrada.","Enséñame las katanas y el equipo.");
        Trade(140,"Taberna","Agua, comida y cama. Si esperas que la bebida nos suelte la lengua, vas a gastar una fortuna.","¿Qué hay para el camino?");
        Trade(150,"Clínica","Entra despacio. Si traes sangre en la ropa, más vale que sea tuya.","Necesito suministros médicos.");
        var inari=Talk(160,"Christina · La apuesta","Christina Di Inari. Y sí, he visto cómo mirabas mi katana. ¿Quieres contratar la espada o a quien la lleva?",true);
        Line(Line(inari,162,"A ti. Hay sitio en mi escuadrón.",true),163,"Trato hecho. Yo abro camino. Y si Kiria pregunta, tú intentaste detenerme.",false,18);
        Line(Line(inari,165,"¿Puedes guiarme hasta tu isla?",true),166,"Qué curioso. Siempre preguntáis por el norte antes de preguntar si sé nadar. Prueba con otra pregunta.");
        Line(inari,167,"Hoy viajo sin compañía.",true);
        var recruit=Talk(170,"Sinoria · Reclutas","Busco una caravana con la que salir de Sinoria. Puedo hacer guardia y cuidar de mi equipo. De los talleres no voy a hablar.",true);
        Line(Line(recruit,172,"Me sirve. Únete a mi grupo.",true),173,"De acuerdo. Déjame avisar en casa y nos vamos.",false,18);
        Line(recruit,175,"Ahora mismo no tengo sitio.",true);

        FcsRecord Person(int n,string name,bool woman,int role,int skill,int talk,string coat="2154-gamedata.base"){
            var r=Add(n,Character,name);
            r.Bools["named"]=false;
            r.Bools["unique"]=n is 5 or 6;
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
            foreach(string item in new[]{coat,n==5?"51662-Newwworld.mod":"2159-gamedata.base","557-gamedata.base"})
                Link(r,"clothing",item,1,100);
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
        Body(christina,"Christina",13,14,10,20,96);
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
        Person(30,"Kaito",false,2,35,0);
        Person(31,"Misaki",true,2,35,0);
        Person(32,"Hayato",false,2,35,0);
        Person(33,"Yui",true,4,14,110,"1168-gamedata.base");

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
        void Home(FcsRecord group,string building,string layout,int designation,int priority,bool open,string? stock=null,int funds=0,int quantity=1){
            group.Bools["public day"]=open;
            group.Ints["building designation"]=designation;
            group.Strings["building name"]=group.Name;
            group.Strings["layout interior"]=layout;
            Link(group,"building",building);
            Link(town,"residents",group.StringId,quantity,priority);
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
        Home(Group(44,"Forja de las Mareas","2824-gamedata.base",7,25,26),"4014-TwoStorey.mod","Weapon Shop",1,5,true,blades.StringId,100000);
        Home(Group(45,"Clínica de Chiyo","14472-rebirth.mod",9,28),"3384-TwoStorey.mod","Hospital",4,5,true,clinic.StringId,40000);
        const string shack="4092-TwoStorey.mod";
        Home(Group(46,"Central eléctrica","3107-gamedata.base",14),shack,"Power Station",6,5,false,"42080-rebirth.mod");
        Home(Group(47,"Casa del Sauce","3107-gamedata.base",10,11),shack,"Residential Small",9,2,false,"42076-rebirth.mod");
        Home(Group(48,"Casa del Pino","3107-gamedata.base",12,13),shack,"Residential Small",9,2,false,"42076-rebirth.mod");
        Home(Group(49,"Invernadero del Este","42198-rebirth.mod",29),"56171-Newwworld.mod","Hydroponic Drugs",6,3,false);
        Home(Group(50,"Invernadero del Oeste","42198-rebirth.mod",33),"56171-Newwworld.mod","Hydroponic Drugs",6,3,false);
        var watch=Group(51,"Guardia de la puerta","52279-rebirth.mod",20,21,24);
        watch.Bools["regenerates"]=true;
        Home(watch,"3006-Walls.mod","",0,4,true);
        foreach(var (id,member) in new[]{(52,6),(53,15),(54,16),(55,17)}){
            var guest=Group(id,"Viajeros de Sinoria "+id,"14499-gamedata.base");
            Link(guest,"squad",Id(member),1);
            Link(town,"bar squads",guest.StringId,1,100);
        }
        var party=Add(60,SquadTemplate,"Christina y su escolta");
        party.Bools["dont multiply"]=true;
        Link(party,"leader",christina.StringId,1);
        foreach(int guard in new[]{30,31,32}) Link(party,"squad",Id(guard),1);
        var start=Add(61,NewGameStartoff,"Sinoria · Las hojas del norte");
        start.Strings["description"]="Eres Christina Di Inari. Los tuyos cruzaron el mar desde una isla del norte. Kiria te confía tres guardias y una bolsa de cats para abrir una ruta comercial. Vende las katanas. Guarda el secreto de la forja.";
        start.Strings["difficulty"]="Fácil";
        start.Strings["style"]="Comercio y exploración";
        start.Ints["money"]=30000;
        Link(start,"squad",party.StringId);
        Link(start,"town",town.StringId);
        Link(start,"force race",RaceId);
        Link(start,"faction relations",faction.StringId,35);
        if(file.Records.DistinctBy(r=>r.StringId).Count()!=file.Records.Count) throw new InvalidDataException("Duplicate Sinoria ID");
        FcsWriter.WriteFile(file,Dir+Mod+".mod");
    }
}
