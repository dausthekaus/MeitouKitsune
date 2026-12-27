using static System.Math;
using System.Buffers.Binary;

// Pack an original radial iris into the eye UV island of a local vanilla DXT5 skin.
// Only RGB blocks inside the iris are generated. Alpha, skin and normal data stay vanilla.
static class Iris {
 public static void Build(string source,string destination,bool female,ushort highlight=0x665f){
    var data=File.ReadAllBytes(source);
    if(!data.AsSpan(84,4).SequenceEqual("DXT5"u8)||BitConverter.ToInt32(data,12)!=1024||BitConverter.ToInt32(data,16)!=1024)throw new InvalidDataException(source);
    double u=female?.16419:.11098,v=female?.83615:.74299;
    int offset=128;
    for(int size=1024;size>=1;size/=2){
        int blocks=Max(1,size/4);
        double radius=size*(female?.022:.020);
        for(int y=0;y<blocks;y++)for(int x=0;x<blocks;x++){
            double dx=(4*x+2-u*size)/radius,dy=(4*y+2-v*size)/radius;
            if(dx*dx+dy*dy>1 || size<128)continue;
            uint indices=0;
            for(int i=0;i<16;i++){
                double a=dx+(i%4-1.5)/radius,b=dy+(i/4-1.5)/radius;
                double r=Sqrt(a*a+b*b),theta=Atan2(b,a);
                double striae=.12*Sin(37*theta+3*r)+.11*Cos(61*theta-2*r);
                double value=r<.415?.01:Clamp((1-Abs(r-.66)*2.55)*(.78+.25*b+striae),0,1);
                if(Pow(a+.32,2)+Pow(b+.46,2)<.008)value=1;
                int code=value switch {<.16=>1,<.50=>3,<.84=>2,_=>0};
                indices|=(uint)code<<(2*i);
            }
            var rgb=data.AsSpan(offset+(y*blocks+x)*16+8,8);
            BinaryPrimitives.WriteUInt16LittleEndian(rgb,highlight);
            BinaryPrimitives.WriteUInt16LittleEndian(rgb[2..],0x0022);
            BinaryPrimitives.WriteUInt32LittleEndian(rgb[4..],indices);
        }
        offset+=blocks*blocks*16;
    }
    if(offset!=data.Length)throw new InvalidDataException("DDS mip chain");
    File.WriteAllBytes(destination,data);
 }
}
