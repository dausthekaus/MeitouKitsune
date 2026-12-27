"""Local mesh study, bind pose, approximate hair tint and skin."""
from preview import Image,view,out
from check_miko import check_coverage
check_coverage(out)
sheet=Image.new('RGB',(1240,760))
for pos,style,face,variant,angle in [(0,16,'Akane','Miko',-.24),(300,20,'Inari','Aoi',.22)]:
    sheet.paste(view('female',style,angle,34,10,300,760,face,variant),(pos,0))
sheet.paste(view('female',20,.26,149,17.9,640,760,'Inari','Aoi'),(600,0))
sheet.save('artifacts/Miko.png')
