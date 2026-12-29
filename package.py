"""Create a private, installable archive of a checked local build."""
import hashlib
import json
from pathlib import Path
from zipfile import ZipFile, ZipInfo, ZIP_DEFLATED

root = Path(__file__).resolve().parent
mod = root / 'mod' / 'Meitou Kitsune'
from check_miko import check_coverage
check_coverage(mod)
manifest = json.loads((root / 'runtime/meitou.json').read_text())
if json.loads((mod / 'meitou.json').read_text()) != manifest:
    raise SystemExit('Rebuild the runtime before packaging.')
names = {'Meitou Kitsune.mod', 'meitou.json', 'kitsune.xml', *manifest['assemblies']}
for sex in ('female', 'male'):
    names.add(f'{sex}-aoi.dds')
    names.update(f'{sex}{suffix}.mesh' for suffix in ('', 16, 17, 18, 19, 20, 22, 24, 26, 28, 30, 32))
names.update({"female-inari.dds", "female-sumire.dds","female-ran.dds", "female-hotaru.dds", "female-akane.dds"})
names.update(f'InariTail_{n}.mesh' for n in (1,3,6,9))
names.update(f'InariHair_{sex}{n}.mesh' for sex in ('female','male') for n in (*range(16,21),22,24,26,28,30,32))
names.update({"Inari.mesh" ,"Inari.xml","Inari_D.dds","Inari_N.dds","Inari.png"})
names.update({"KitsuneMask.mesh","KitsuneMask_F.mesh","KitsuneMask_D.dds","KitsuneMask_N.dds","Kosode.mesh","Kosode_F.mesh","Hakama.mesh","Hakama_F.mesh","Miko_D.dds","Aoi_D.dds","Miko_N.dds"})
names.update({'Kiria.bod2','Christina.bod2','Mikoto.bod2','Ran.bod2'})
levels=root/'Sinoria/leveldata'
for level in [levels/'leveldata.level', *levels.glob('zone.*.*.zone')]:
    name='leveldata/'+level.name
    if (mod/name).read_bytes()!=level.read_bytes():
        raise SystemExit(f'Rebuild level data first: {level}')
    names.add(name)
files = {}
for name in sorted(names):
    path = mod / name
    if path.is_symlink() or not path.is_file() or not path.stat().st_size:
        raise SystemExit(f'Invalid release file: {name}')
    files[f'{mod.name}/{name}'] = path.read_bytes()

target = root / 'artifacts' / f'MeitouKitsune-{manifest["version"]}.zip'
def package(target,files):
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

package(target,files)
bridge='Meitou Kitsune Origins'
package(target.with_name(target.name.replace("Kitsune-", "KitsuneOrigins-")),
        {f'{bridge}/{f}':(root/'mod'/bridge/f).read_bytes() for f in (bridge+'.mod','originform.json')})
