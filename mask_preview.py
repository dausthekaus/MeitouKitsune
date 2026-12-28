"""Render the generated meshes from two angles, without an in-game camera."""
from preview import view,Image
sheet=Image.new('RGB',(1240,620))
for i,a in enumerate([0,.87]):
    sheet.paste(view('female',20,a,166,18.43,620,620,'Inari','Aoi'),(620*i,0))
sheet.save('artifacts/Mascara.png')
