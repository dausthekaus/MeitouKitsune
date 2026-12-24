from pathlib import Path
import shutil
src=Path(__file__).resolve().parent/'mod/Meitou Kitsune'
mods=Path.home()/'.local/share/Steam/steamapps/common/Kenshi/mods'
dest=mods/src.name
assert mods.is_dir() and not dest.is_symlink()
assert len(list(src.glob('*.mesh')))==10 and (src/'Meitou Kitsune.mod').is_file()
assert all((src/file).is_file() for file in ["female-aoi.dds","male-aoi.dds","KitsuneTraits.dll","meitou.json"])
if dest.exists():
    from datetime import datetime
    shutil.copytree(dest,mods.parent/'mod-backups'/('kitsune-'+datetime.now().strftime('%Y%m%d-%H%M%S-%f')),symlinks=True)
dest.mkdir(exist_ok=True)
for f in src.iterdir():
    target=dest/f.name
    assert f.is_file() and not target.is_symlink()
    shutil.copy2(f,target)
    assert target.read_bytes()==f.read_bytes()
    print(target.name)
