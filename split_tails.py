"""Meitou-only render pieces. Classic attachments remain complete on disk."""
from mesh import model, hair, np

styles=(*range(16,21),22,24,26,28,30,32)
def generate():
 for sex in ('female','male'):
  for style in styles:
   hair(sex,style,model(sex,style,count=0),f'InariHair_{sex}{style}')
 for count in (1,3,6,9):
  xyz,tex,bones,faces=model('female',16,count=count)
  start=bones.index(1)
  assert set(bones[start:])=={1}
  tailfaces=faces[faces[:,0]>=start]-start
  assert tailfaces.min()==0
  hair('female',16,(xyz[start:],tex[start:],bones[start:],tailfaces),f'InariTail_{count}',bare=True)
if __name__=='__main__':generate()
