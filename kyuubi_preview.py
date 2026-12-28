"""Local fitting study of the nine-tail fan from behind and off axis."""
from preview import view,Image,np
sheet=Image.new('RGB',(1520,720))
for i,a in enumerate((np.pi+.18,.41)):
    sheet.paste(view('female',22,a,31,10.5,760,720,'Akane','Miko'),(760*i,0))
sheet.save('artifacts/Kyuubi.png')
