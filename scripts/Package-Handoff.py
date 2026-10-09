"""Create one self-contained, checksummed handoff from a clean committed tree.
Includes only tracked source, a baseline patch, explicitly selected runtime
files, and an optional Xbox workflow snapshot. Never crawls private app data.
"""
import argparse, hashlib, io, json, subprocess, zipfile
import xml.etree.ElementTree as ET
from datetime import datetime, timezone
from pathlib import Path, PurePosixPath

parser = argparse.ArgumentParser()
parser.add_argument('--baseline', default='7a22917a86bc06176b4a1a5edc43dd497c40718f')
parser.add_argument('--output', required=True)
parser.add_argument('--package', required=True)
parser.add_argument('--dependencies', required=True)
parser.add_argument('--workflow')
parser.add_argument('--configuration',choices=['Debug x64 UWP','Release x64 UWP .NET Native with validation scenes'],default='Debug x64 UWP')
parser.add_argument('--fallback-package')
parser.add_argument('--fallback-dependencies')
args = parser.parse_args()
root = Path(__file__).resolve().parent.parent
def git(*args):
    return subprocess.check_output(['git', *args], cwd=root)
if git('status', '--porcelain').strip():
    raise RuntimeError('Commit the intended source/evidence first; handoff requires a clean tree')
head = git('rev-parse', 'HEAD').decode().strip()
baseline = git('rev-parse', args.baseline).decode().strip()
branch = git('branch', '--show-current').decode().strip()
entries = {}
def add(name, data):
    p = PurePosixPath(name)
    if p.is_absolute() or '..' in p.parts or ':' in name or name in entries:
        raise ValueError('Unsafe or duplicate ZIP entry: ' + name)
    if p.suffix.lower() in ('.pfx', '.p12', '.key') or any(part in ('.git', '__pycache__', 'LocalState') for part in p.parts):
        raise ValueError('Excluded file type/path: ' + name)
    entries[name] = data
with zipfile.ZipFile(io.BytesIO(git('archive', '--format=zip', head))) as source:
    for entry in source.infolist():
        if not entry.is_dir(): add(entry.filename, source.read(entry))
add('reproduce/from-baseline.patch', git('diff', '--binary', '--full-index', baseline, head))
add('reproduce/commits.txt', git('log', '--reverse', '--format=%H %s', baseline+'..'+head))
package = Path(args.package).resolve()
if package.suffix.lower() != '.msix': raise ValueError('Expected a built MSIX')
with zipfile.ZipFile(package) as built:
    package_version = ET.fromstring(built.read('AppxManifest.xml')).find('{http://schemas.microsoft.com/appx/manifest/foundation/windows10}Identity').attrib['Version']
add('package/' + package.name, package.read_bytes())
dependencies = sorted(Path(args.dependencies).resolve().glob('*.appx'))
if not dependencies: raise ValueError('Expected explicit x64 dependency APPX files')
for dep in dependencies: add('package/Dependencies/x64/' + dep.name, dep.read_bytes())
if args.fallback_package:
    fallback=Path(args.fallback_package).resolve()
    if fallback.suffix.lower()!='.msix' or not args.fallback_dependencies:raise ValueError('Explicit fallback MSIX and dependencies required')
    add('package/debug-fallback/'+fallback.name,fallback.read_bytes())
    for dep in sorted(Path(args.fallback_dependencies).glob('*.appx')):add('package/debug-fallback/Dependencies/x64/'+dep.name,dep.read_bytes())
if args.workflow:
    workflow = Path(args.workflow).resolve()
    for relative in ('SKILL.md', 'references/build-and-deploy.md', 'references/input-and-validation.md'):
        add('workflow/xbox-uwp-game/' + relative, (workflow / relative).read_bytes())
    add('workflow/README.md', b'# Workflow snapshot\n\nExisting user-owned Xbox workflow used for this project. Extraction does not install or modify a skill. Its earlier Release limitation is historical: see docs/PLAYTEST_VALIDATION.md for the scoped dependency correction and actual current evidence.\n')
manifest = {
    'format': 'industrial-ascent-handoff-v1',
    'created_utc': datetime.now(timezone.utc).isoformat(),
    'starting_commit': baseline, 'ending_commit': head, 'branch': branch,
    'package_version': package_version, 'configuration': args.configuration,
    'acceptance': 'Engineering build for structured human playtesting; human enjoyment, physical input and full release acceptance unverified. See docs/DIRECT_OPENING_VALIDATION.md for current evidence and limits; docs/PLAYTEST_VALIDATION.md is historical.',
    'checksums_scope': 'Every ZIP file except this manifest; SHA-256 of uncompressed bytes',
    'files': {name: {'bytes': len(data), 'sha256': hashlib.sha256(data).hexdigest()} for name, data in sorted(entries.items())}
}
add('HANDOFF_MANIFEST.json', json.dumps(manifest, indent=2).encode())
destination = Path(args.output).resolve()
destination.parent.mkdir(parents=True, exist_ok=True)
if destination.exists(): raise FileExistsError('Choose a new output name; existing ZIP is preserved')
with zipfile.ZipFile(destination, 'w', zipfile.ZIP_DEFLATED, compresslevel=6) as output:
    for name, data in sorted(entries.items()): output.writestr(name, data)
with zipfile.ZipFile(destination) as check:
    if check.testzip() is not None: raise RuntimeError('ZIP integrity check failed')
    for name, expected in manifest['files'].items():
        if hashlib.sha256(check.read(name)).hexdigest() != expected['sha256']:
            raise RuntimeError('Checksum mismatch: ' + name)
print(json.dumps({'zip': str(destination), 'entries': len(entries), 'bytes': destination.stat().st_size, 'starting_commit': baseline, 'ending_commit': head, 'sha256': hashlib.sha256(destination.read_bytes()).hexdigest(), 'verified': True}, indent=2))
