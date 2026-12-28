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
    names.update(f'{sex}{suffix}.mesh' for suffix in ('', 16, 17, 18, 19, 20))
names.update({"female-inari.dds", "female-sumire.dds", "female-hotaru.dds", "female-akane.dds"})
names.update({"Inari.mesh","Inari.xml","Inari_D.dds","Inari_N.dds","Inari.png"})
names.update({"KitsuneMask.mesh","KitsuneMask_F.mesh","KitsuneMask_D.dds","KitsuneMask_N.dds","Kosode.mesh","Kosode_F.mesh","Hakama.mesh","Hakama_F.mesh","Miko_D.dds","Aoi_D.dds","Miko_N.dds"})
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
village='Meitou Kitsune Village'
resources=[village+'.mod','Kiria.bod2','Mikoto.bod2','Christina.bod2','leveldata/leveldata.level',
           'leveldata/zone.28.7.zone','leveldata/zone.29.7.zone']
package(target.with_name(target.name.replace("Kitsune-", "KitsuneVillage-")),
        {f'{village}/{f}':(root/'mod'/village/f).read_bytes() for f in resources})

bridge='Meitou Kitsune Origins'
package(target.with_name(target.name.replace("Kitsune-", "KitsuneOrigins-")),
        {f'{bridge}/{f}':(root/'mod'/bridge/f).read_bytes() for f in (bridge+'.mod','originform.json')})
