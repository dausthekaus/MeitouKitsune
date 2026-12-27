"""Let Meitou redraw only the empty garment icons cached by version 0.9.0."""
from pathlib import Path
from PIL import Image
import shutil

def refresh(backup):
    icons=Path.home()/'.local/share/Meitou/icons'
    for subdir in ('','supersampled'):
        for item,material in [(18,20),(19,20),(21,23),(22,23)]:
            name=f'{item}-Meitou Kitsune.mod.{material}-Meitou Kitsune.mod.png'
            path=icons/subdir/name
            if not path.is_file() or path.is_symlink():
                continue
            with Image.open(path) as image:
                if image.mode!='RGBA' or image.getchannel('A').getextrema()!=(0,0):
                    continue
            target=backup/'icons'/subdir/name
            target.parent.mkdir(parents=True,exist_ok=True)
            if target.exists():
                raise FileExistsError(target)
            shutil.move(path,target)
            print('Archived empty icon:',name)
