from pathlib import Path
import shutil
src=Path(__file__).resolve().parent/'mod/Meitou Kitsune'
mods=Path.home()/'.local/share/Steam/steamapps/common/Kenshi/mods'
dest=mods/src.name
assert mods.is_dir() and not dest.is_symlink()
assert len(list(src.glob('*.mesh')))==13 and (src/'Meitou Kitsune.mod').is_file()
assert all((src/file).is_file() for file in ["Inari.mesh","Inari.xml","Inari_D.dds","Inari_N.dds","Inari.png","female-inari.dds","female-sumire.dds","female-hotaru.dds","female-akane.dds","female-aoi.dds","male-aoi.dds","KitsuneTraits.dll","meitou.json"])
from datetime import datetime
import hashlib

village=src.parent/'Meitou Kitsune Village'
installed=mods/village.name
seed=village/(village.name+'.mod')
assert not installed.is_symlink()
required=[seed,village/'Christina.bod2',village/'Kiria.bod2']
maps=[village/'leveldata'/name for name in ('leveldata.level','zone.28.7.zone','zone.29.7.zone')]
stamp=datetime.now().strftime('%Y%m%d-%H%M%S-%f')
backup=mods.parent/'mod-backups'/('kitsune-'+stamp)
previous='b9cea44f6c50ff2f4b76ec0b42c3fc0f944e388c7717df9c18adba849a00252e'
def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()
# Preserve later FCS changes and never replace level-editor files on an update.
receipt=installed/'.sinoria-installed'
assert not receipt.is_symlink() and not (installed/'leveldata').is_symlink()
known=receipt.read_text().splitlines() if receipt.exists() else [previous]
for f in required+maps:
    target=installed/f.relative_to(village)
    assert not target.is_symlink() and f.is_file() and f.stat().st_size
    if f in required and target.exists() and digest(target) not in known+[digest(f)]:
        raise SystemExit(f'Local edits detected, deployment stopped before copying: {target}')
for folder in (dest,installed):
    if folder.exists():
        shutil.copytree(folder,backup/folder.name,symlinks=True)
print('Backup:',backup)
for source,folder,files in [(src,dest,src.iterdir()),(village,installed,required+maps)]:
    for f in files:
        target=folder/f.relative_to(source)
        assert f.is_file() and not target.is_symlink()
        if f in maps and target.exists():
            if digest(target)!=digest(f): print('Preserved newer local map',target)
            continue
        target.parent.mkdir(parents=True,exist_ok=True)
        shutil.copy2(f,target)
        assert target.read_bytes()==f.read_bytes()
receipt.write_text(''.join(digest(f)+'\n' for f in required))
print('Installed both mods. Load order unchanged.')
