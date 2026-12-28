"""Bind-pose previews from Meitou weights. Approximate tint and light."""
from preview import view, Image
from pathlib import Path
def render(i):
    style,angle,face,zoom,height=((24,.14,'Ran',159,18.24),(26,-1.08,'Akane',85,16.87),(28,-.44,'Hotaru',149,18.2))[i]
    pic=view('female',style,angle,zoom,height,520,680,face,profile=('Ran','Pony','Short')[i])
    pic.save(f'artifacts/cut{style}.png')
if __name__=='__main__':
    Path('artifacts').mkdir(exist_ok=True)
    for i in range(3):render(i)
    sheet=Image.new('RGB',(1576,680),'#192027')
    for i,n in enumerate((24,26,28)):sheet.paste(Image.open(f'artifacts/cut{n}.png'),(528*i,0))
    sheet.save('artifacts/Ran-Hibiki-Rin.png')
