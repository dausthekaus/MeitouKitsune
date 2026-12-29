using Meitou.Data.Fcs;

static class World {
    static FcsRecord Add(FcsFile file,string id,FcsRecordType type,string name){
        var r=new FcsRecord{StringId=id,RecordType=type,Name=name,Flags=16};
        file.Records.Add(r);
        return r;
    }
    public static void Shrine(FcsFile file,string prefix){
        const string suffix="-Meitou Kitsune.mod";
        var b=Add(file,"15"+suffix,FcsRecordType.Building,"Santuario de Inari");
        var part=Add(file,"16"+suffix,FcsRecordType.BuildingPart,"Inari · altar y torii");
        var mat=Add(file,"17"+suffix,FcsRecordType.MaterialSpec,"Inari · basalto y laca");
        b.Strings["building category"]="EXTERIOR";
        b.Strings["building group"]=b.Name;
        b.Strings["Description"]="Un espejo de luz custodia el altar. Bajo la laca del torii, los circuitos aún laten. Bendición de Inari en Meitou: +20 % a fabricación, procesamiento, investigación y cosecha y +10 % a experiencia en tu asentamiento. No se acumula.";
        b.Filenames["icon"]=prefix+"Inari.png";
        b.Bools["creates player town"]=true;
        b.Bools["is exterior furniture"]=true;
        b.Bools["is interior furniture"]=false;
        b.Bools["match slope"]=false;
        b.Ints["path mode"]=2;
        b.Ints["max operators"]=-1;
        b.Ints["build materials"]=16;
        b.Floats["build speed mult"]=1;
        b.Floats["building height"]=75;
        b.Floats["scale"]=1;
        b.Floats["max slope"]=8;
        b.Floats["vertical position tolerance"]=8;
        b.References["construction"]=[new("580-gamedata.base",16,0,0),new("42159-gamedata.base",8,0,0),new("42164-gamedata.base",2,0,0)];
        b.References["parts"]=[new(part.StringId,0,100,0)];
        b.References["material"]=[new(mat.StringId,0,100,0)];
        part.References["material"]=[new(mat.StringId,0,100,0)];
        part.Filenames["phs or mesh"]=prefix+"Inari.mesh";
        part.Filenames["xml collision"]=prefix+"Inari.xml";
        part.Bools["above ground"]=true;
        part.Bools["affects footprint"]=true;
        part.Ints["material match chance"]=100;
        part.Floats["density"]=1;
        mat.Filenames["texture map"]=prefix+"Inari_D.dds";
        mat.Filenames["normal map"]=prefix+"Inari_N.dds";
        mat.Ints["material type"]=0;
        mat.Floats["tile X"]=mat.Floats["tile Y"]=1;
        mat.Floats["specular mult"]=.12f;
        mat.Floats["scaffolding tex scale"]=4;
        var start=Add(file,"5359-gamedata.base",FcsRecordType.Research,"_Default Start");
        start.Flags=17;
        start.References["enable buildings"]=[new(b.StringId,0,0,0)];
    }

}
