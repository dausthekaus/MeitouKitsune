using Meitou.Data.Fcs;
using static Meitou.Data.Fcs.FcsRecordType;

static partial class Sinoria {
    public static void Commerce(FcsFile file,string data){
        FcsRecord Add(int n,FcsRecordType type,string name){
            var r=new FcsRecord{StringId=Id(n),Name=name,RecordType=type,Flags=16};
            file.Records.Add(r);
            file.NextId=Math.Max(file.NextId,SinoriaIds.Offset+n+1);
            return r;
        }
        FcsRecord Patch(string id,FcsRecordType type,string name){
            var r=new FcsRecord{StringId=id,Name=name,RecordType=type,Flags=17};
            file.Records.Add(r);
            return r;
        }
        const string empire="defaultEmpireFactionSID";
        foreach(var (n,faction,name,price) in new[]{
            (1602,empire,"United Cities",225),(1603,"11624-Dialogue (10).mod","Shek Kingdom",250)}){
            var culture=Add(n,ItemsCulture,"Exportaciones de Sinoria · "+name);
            Link(culture,"trade prices",Id(1600),price);
            Link(culture,"trade prices",Id(1606),faction==empire?200:250);
            Link(Patch(faction,Faction,name),"trade culture",culture.StringId);
        }

        // A low-priority greeting leaves vanilla gate searches and arrests first in line.
        var watch=Patch("9660-Dialogue.mod",DialoguePackage,"Empire Gate Guard");
        var greeting=Add(1610,Dialogue,"Ciudades Unidas · El peso de la bolsa");
        Link(watch,"dialogs",greeting.StringId,3);
        greeting.Ints["repetition limit"]=1;
        greeting.Ints["score bonus"]=-20;
        greeting.Floats["chance temporary"]=greeting.Floats["chance permanent"]=100;
        Link(greeting,"my faction",empire);
        var below=Add(1611,DialogAction,"DIALOG_ACTION");
        below.Ints["condition name"]=2;
        below.Ints["compare by"]=1;
        below.Ints["who"]=1;
        below.Ints["tag"]=-1;
        foreach(var (n,lo,hi,first,second) in new[]{
            (1612,0,1000,"¿Una Kitsune sin un cat que gastar? Aquí hasta las rarezas pagan su entrada.","Bonita cola. ¿Vas a venderla o tienes con qué pagar la cena?"),
            (1613,1000,20000,"Una Kitsune... ¿Traes fardos de Sinoria? En el barrio noble se los disputan.","Guarda esas orejas bajo el sombrero si vas al mercado. Te cobrarán el doble por curiosidad."),
            (1614,20000,0,"¡Abrid paso! Nuestra distinguida visita de Sinoria lleva una bolsa que suena a música.","Una Kitsune con semejante fortuna... Si alguien os molesta, recordad mi nombre cuando repartáis propinas.")}){
            var bark=Add(n,DialogueLine,"DIALOGUE_LINE");
            bark.Strings["text0"]=first;
            bark.Strings["text1"]=second;
            Link(greeting,"lines",bark.StringId);
            Link(bark,"target race",RaceId);
            if(lo>0)Link(bark,"conditions",Id(1502),lo);
            if(hi>0)Link(bark,"conditions",below.StringId,hi);
        }

        // Copy only the immediate responses whose money checks or payment change.
        // Keep the guard's original personality checks, arrest branches and future deal locks.
        var vanilla=FcsReader.ReadFile(data+"Dialogue.mod").Records.ToDictionary(r=>r.StringId);
        string Base(int n)=>n+"-Dialogue.mod";
        var replies=new Dictionary<int,FcsRecord>();
        foreach(var (choice,n,cost,label) in new[]{
            (6700,1620,2000,"Una cortesía de Sinoria. Discreta, como vuestro servicio."),
            (6699,1621,2000,"En Sinoria pagamos por ahorrarnos tiempo. ¿Trato hecho?"),
            (52172,1622,2000,"Ahorrémonos el registro. Os haré una oferta."),
            (52169,1623,2000,"Mi tiempo vale esto. Y volveré con otra caravana."),
            (9637,1624,2000,"Os doy una parte. Más y no me compensa el viaje."),
            (51875,1625,2000,"Dejadme seguir y compartimos el margen."),
            (52458,1626,2500,"Ajustemos el primer pago. Os conviene que vuelva."),
            (52504,1627,3000,"Por la primera vez, algo menos. Luego ya hablaremos."),
            (53955,1628,500,"¿Pobre? Mirad el sello de mi bolsa. Tomad una muestra."),
            (53968,1629,500,"De donde vengo a esto lo llamamos una propina.")}){
            var source=vanilla[Base(choice)];
            var counter=Add(n,DialogueLine,"DIALOGUE_LINE");
            counter.Ints["speaker"]=1;
            int price=cost*3/4;
            counter.Strings["text0"]=$"[Kitsune · Regatear] {label} ({price} cats)";
            Link(counter,"target race",RaceId);
            Link(counter,"my faction",empire);
            Link(counter,"conditions",Id(1502),price);
            foreach(var parent in vanilla.Values.Where(r=>r.RecordType==DialogueLine &&
                r.References.TryGetValue("lines",out var children) && children.Any(l=>l.TargetStringId==source.StringId))){
                var edit=file.Records.FirstOrDefault(r=>r.StringId==parent.StringId)??Patch(parent.StringId,DialogueLine,parent.Name);
                Link(edit,"lines",counter.StringId);
            }
            foreach(var branch in source.References["lines"]){
                var original=vanilla[branch.TargetStringId];
                int id=int.Parse(original.StringId.Split('-')[0]);
                if(id is 53135 or 53609 or 53633 or 53124)continue; // insufficient funds
                if(id is 9479 or 52496){Link(counter,"lines",original.StringId,branch.Value0);continue;}
                if(!replies.TryGetValue(id,out var response)){
                    response=Add(1630+replies.Count,DialogueLine,"DIALOGUE_LINE");
                    replies.Add(id,response);
                    foreach(var (k,v) in original.Ints)response.Ints[k]=v;
                    foreach(var (k,v) in original.Bools)response.Bools[k]=v;
                    foreach(var (k,v) in original.Floats)response.Floats[k]=v;
                    foreach(var (k,links) in original.References)
                    foreach(var link in links){
                        bool money=k=="conditions" && vanilla[link.TargetStringId].Ints.GetValueOrDefault("condition name")==2 ||
                            k=="effects" && vanilla[link.TargetStringId].Ints.GetValueOrDefault("action name")==8;
                        if(money && link.Value0!=cost)throw new InvalidDataException(original.StringId);
                        Link(response,k,link.TargetStringId,money?price:link.Value0,link.Value1,link.Value2);
                    }
                    if(!response.References.GetValueOrDefault("conditions",[]).Any(l=>l.Value0==price))
                        Link(response,"conditions",Id(1502),price);
                    response.Strings["text0"]=id switch{
                        6708=>"Mucha prisa por entrar, ¿eh? ¿Qué escondes bajo esa cola?",
                        52418=>"Una Kitsune que sabe negociar... (Mira por encima del hombro.)",
                        51867=>"Así me gusta. Que la próxima caravana también pase por mi puerta.",
                        52459 or 52505=>"De acuerdo. Es el precio de hoy. La próxima vez, lo convenido.",
                        53959 or 53969=>"Ya veo que tienes donde caerte. Pasa, antes de que cambie de opinión.",
                        _=>"Por ser de Sinoria. Guarda el resto y sigue andando."};
                }
                Link(counter,"lines",response.StringId,branch.Value0);
            }
        }
    }
}
