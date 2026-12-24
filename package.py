"""Create a private, installable archive of a checked local build."""
import hashlib
import json
from pathlib import Path
from zipfile import ZipFile, ZipInfo, ZIP_DEFLATED

root = Path(__file__).resolve().parent
mod = root / 'mod' / 'Meitou Kitsune'
manifest = json.loads((root / 'runtime/meitou.json').read_text())
if json.loads((mod / 'meitou.json').read_text()) != manifest:
    raise SystemExit('Rebuild the runtime before packaging.')
names = {'Meitou Kitsune.mod', 'meitou.json', 'kitsune.xml', *manifest['assemblies']}
for sex in ('female', 'male'):
    names.add(f'{sex}-aoi.dds')
    names.update(f'{sex}{suffix}.mesh' for suffix in ('', 16, 17, 18, 19))
files = {}
for name in sorted(names):
    path = mod / name
    if path.is_symlink() or not path.is_file() or not path.stat().st_size:
        raise SystemExit(f'Invalid release file: {name}')
    files[f'{mod.name}/{name}'] = path.read_bytes()

target = root / 'artifacts' / f'MeitouKitsune-{manifest["version"]}.zip'
target.parent.mkdir(exist_ok=True)
with ZipFile(target, 'w') as archive:
    for key, data in files.items():
        item = ZipInfo(key)
        item.external_attr = 0o100644 << 16
        archive.writestr(item, data, compress_type=ZIP_DEFLATED, compresslevel=9)
with ZipFile(target) as archive:
    if archive.namelist() != list(files) or any(archive.read(k) != v for k,v in files.items()):
        raise SystemExit('Archive verification failed')
digest = hashlib.sha256(target.read_bytes()).hexdigest()
target.with_suffix('.zip.sha256').write_text(f'{digest}  {target.name}\n')
print(target, len(files), digest)
