from preview import view,Image,ImageDraw,ImageFont
portrait=Image.new('RGB',(1292,840),'#172029')
for angle,scale,center,x,width in [(.10,178,18.27,0,692),(-.82,112,17.19,702,590)]:
 portrait.paste(view('female',20,angle,scale,center,width,762,'Inari'),(x,0))
d=ImageDraw.Draw(portrait)
font=ImageFont.truetype('/usr/share/fonts/google-noto/NotoSans-Regular.ttf',26)
d.text((35,782),'INARI     /     Kitsune',font=font,fill='#f5d3a4')
d.text((738,782),'10   Rostro       05   Peinado',font=font,fill='#eddfd3')
portrait.save('inari.png')
portrait.resize((850,553)).save('/tmp/inari-check.png')
