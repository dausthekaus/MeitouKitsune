from pathlib import Path
import shutil
src=Path(__file__).resolve().parent/'mod/Meitou Kitsune'
mods=Path.home()/'.local/share/Steam/steamapps/common/Kenshi/mods'
dest=mods/src.name
from check_miko import check_coverage
check_coverage(src)
assert mods.is_dir() and not dest.is_symlink()
assert len(list(src.glob('*.mesh')))==57 and (src/'Meitou Kitsune.mod').is_file()
assert all((src/f'{sex}{n}.mesh').is_file() for n in (24,26,28,30,32) for sex in ('female','male'))
assert all((src/file).is_file() for file in ["female22.mesh","male22.mesh","KitsuneMask.mesh","KitsuneMask_F.mesh","KitsuneMask_D.dds","KitsuneMask_N.dds","Inari.mesh","Inari.xml","Inari_D.dds","Inari_N.dds","Inari.png","female-inari.dds","female-sumire.dds","female-ran.dds","female-hotaru.dds","female-akane.dds","female-aoi.dds","male-aoi.dds","KitsuneTraits.dll","meitou.json"])
from datetime import datetime

# The former Village module is now part of the main mod.
legacy=mods/'Meitou Kitsune Village'
config=mods.parent/'data/mods.cfg'
assert not legacy.is_symlink() and not config.is_symlink()
previous=config.read_bytes()
lines=previous.splitlines(keepends=True)
new_config=b''.join(line for line in lines if line.strip()!=b'Meitou Kitsune Village.mod')
assert b'Meitou Kitsune.mod' in new_config or new_config==previous
levels=src.parents[1]/'Sinoria/leveldata'
maps=[src/'leveldata'/f.name for f in [levels/'leveldata.level',*sorted(levels.glob('zone.*.*.zone'))]]
assert all(f.read_bytes()==(levels/f.name).read_bytes() for f in maps), 'Rebuild level data first'
assert not (dest/'leveldata').is_symlink()
for f in maps:
    target=dest/f.relative_to(src)
    if target.exists() and target.read_bytes()!=f.read_bytes():
        raise SystemExit(f'Merge local level edits before installing: {target}')
files=[f for f in src.iterdir() if f.is_file()]+maps
assert all((src/(name+'.bod2')).is_file() for name in ('Kiria','Christina','Mikoto','Ran'))
stamp=datetime.now().strftime('%Y%m%d-%H%M%S-%f')
backup=mods.parent/'mod-backups'/('kitsune-'+stamp)
backup.mkdir(parents=True)
shutil.copy2(config,backup/'mods.cfg')
if dest.exists():shutil.copytree(dest,backup/dest.name,symlinks=True)
print('Backup:',backup)
for f in files:
    target=dest/f.relative_to(src)
    assert not f.is_symlink() and not target.is_symlink()
    target.parent.mkdir(parents=True,exist_ok=True)
    shutil.copy2(f,target)
    assert target.read_bytes()==f.read_bytes()
if new_config!=previous:
    assert config.read_bytes()==previous
    config.write_bytes(new_config)
if legacy.is_dir():
    legacy.rename(backup/legacy.name)
    print('Archived standalone Village in backup.')
print('Installed Meitou Kitsune with Sinoria and Hidden Forest.')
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
    assert tuple(map(int,version.split('.'))) >= (0,4,7)
    assert 'KenshiOrigins.mod' in enabled and 'Meitou Kitsune.mod' in enabled
    assert not folder.is_symlink() and not config.is_symlink()
    if folder.exists():shutil.copytree(folder,backup/folder.name,symlinks=True)
    folder.mkdir(exist_ok=True)
    for name in (bridge.name+'.mod','originform.json'):
        assert not (folder/name).is_symlink()
        shutil.copy2(bridge/name,folder/name)
        assert (folder/name).read_bytes()==(bridge/name).read_bytes()
    if bridge.name+'.mod' not in enabled:
        backup.mkdir(exist_ok=True,parents=True)
        nl=b'\r\n' if b'\r\n' in previous else b'\n'
        assert config.read_bytes()==previous
        config.write_bytes(previous+(b'' if previous.endswith(b'\n') else nl)+(bridge.name+'.mod').encode()+nl)
    print('Installed Kitsune Origins after its dependencies.')
