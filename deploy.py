from pathlib import Path
import shutil
src=Path(__file__).resolve().parent/'mod/Meitou Kitsune'
mods=Path.home()/'.local/share/Steam/steamapps/common/Kenshi/mods'
dest=mods/src.name
from check_miko import check_coverage
check_coverage(src)
assert mods.is_dir() and not dest.is_symlink()
assert len(list(src.glob('*.mesh')))==19 and (src/'Meitou Kitsune.mod').is_file()
assert all((src/file).is_file() for file in ["KitsuneMask.mesh","KitsuneMask_F.mesh","KitsuneMask_D.dds","KitsuneMask_N.dds","Inari.mesh","Inari.xml","Inari_D.dds","Inari_N.dds","Inari.png","female-inari.dds","female-sumire.dds","female-hotaru.dds","female-akane.dds","female-aoi.dds","male-aoi.dds","KitsuneTraits.dll","meitou.json"])
from datetime import datetime
import hashlib

village=src.parent/'Meitou Kitsune Village'
installed=mods/village.name
seed=village/(village.name+'.mod')
assert not installed.is_symlink()
required=[seed,village/'Christina.bod2',village/'Kiria.bod2',village/'Mikoto.bod2']
maps=[village/'leveldata'/name for name in ('leveldata.level','zone.28.7.zone','zone.29.7.zone')]
stamp=datetime.now().strftime('%Y%m%d-%H%M%S-%f')
backup=mods.parent/'mod-backups'/('kitsune-'+stamp)
previous='b9cea44f6c50ff2f4b76ec0b42c3fc0f944e388c7717df9c18adba849a00252e'
def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()
# Only migrate the verified 06:19 west zone. Preserve any subsequent editor work.
west=installed/'leveldata/zone.28.7.zone'
before_cleanup='e50abfd038e72a1c6e966da414673031cd36bcaa1daee7214b587c89fab2a86b'
after_cleanup='2b7c6c3c0ceb948159d192a676de2f3248531bd364ea6a7bea3bf29ba937cda8'
def migrate(source,target):
    return target==west and digest(source)==after_cleanup and digest(target)==before_cleanup
receipt=installed/'.sinoria-installed'
assert not receipt.is_symlink() and not (installed/'leveldata').is_symlink()
known=receipt.read_text().splitlines() if receipt.exists() else [previous]
for f in required+maps:
    target=installed/f.relative_to(village)
    assert not target.is_symlink() and f.is_file() and f.stat().st_size
    if f in maps and target.exists() and digest(target)!=digest(f) and not migrate(f,target):
        raise SystemExit(f'New map edits on disk, merge before deploying: {target}')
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
            if digest(target)==digest(f): continue
            if not migrate(f,target): raise SystemExit(f'Map changed during backup: {target}')
        target.parent.mkdir(parents=True,exist_ok=True)
        shutil.copy2(f,target)
        assert target.read_bytes()==f.read_bytes()
receipt.write_text(''.join(digest(f)+'\n' for f in required))
print('Installed both mods. Load order unchanged.')
from refresh_miko_icons import refresh
refresh(backup)

# Optional bridge is separate so the base mod does not require an Origins install.
import sys
if '--origins' in sys.argv:
    import json
    bridge=src.parent/'Meitou Kitsune Origins'
    folder=mods/bridge.name
    config=mods.parent/'data/mods.cfg'
    previous=config.read_bytes()
    enabled=previous.decode('utf-8-sig').splitlines()
    version=json.loads((mods/'KenshiOrigins/meitou.json').read_text())['version']
    assert tuple(map(int,version.split('.'))) >= (0,4,6)
    assert 'KenshiOrigins.mod' in enabled and 'Meitou Kitsune.mod' in enabled
    assert not folder.is_symlink() and not config.is_symlink()
    if folder.exists():shutil.copytree(folder,backup/folder.name,symlinks=True)
    folder.mkdir(exist_ok=True)
    for name in (bridge.name+'.mod','originform.json'):
        assert not (folder/name).is_symlink()
        shutil.copy2(bridge/name,folder/name)
        assert digest(folder/name)==digest(bridge/name)
    if bridge.name+'.mod' not in enabled:
        backup.mkdir(exist_ok=True,parents=True)
        shutil.copy2(config,backup/'mods.cfg')
        nl=b'\r\n' if b'\r\n' in previous else b'\n'
        assert config.read_bytes()==previous
        config.write_bytes(previous+(b'' if previous.endswith(b'\n') else nl)+(bridge.name+'.mod').encode()+nl)
    print('Installed Kitsune Origins after its dependencies.')
