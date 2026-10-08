"""Verify hashes and reproduce the delivered tracked tree from its baseline patch.
Requires the baseline Git commit locally. Uses a new isolated folder in artifacts;
never resets, switches, deletes or modifies the working repository.
"""
import argparse,hashlib,io,json,subprocess,tempfile,zipfile
from pathlib import Path,PurePosixPath
p=argparse.ArgumentParser();p.add_argument('zip');p.add_argument('--output',required=True);a=p.parse_args()
root=Path(__file__).resolve().parent.parent
with zipfile.ZipFile(a.zip) as archive:
    manifest=json.loads(archive.read('HANDOFF_MANIFEST.json'))
    for name,value in manifest['files'].items():
        path=PurePosixPath(name)
        if path.is_absolute() or '..' in path.parts or ':' in name:raise ValueError('Unsafe path')
        if path.suffix.lower() in ('.pfx','.p12','.key') or 'LocalState' in path.parts:raise ValueError('Excluded private file')
        if hashlib.sha256(archive.read(name)).hexdigest()!=value['sha256']:raise ValueError('Hash mismatch: '+name)
    baseline=subprocess.check_output(['git','archive','--format=zip',manifest['starting_commit']],cwd=root)
    target=Path(tempfile.mkdtemp(prefix='handoff-reproduction-',dir=root/'artifacts')).resolve()
    if not target.is_relative_to((root/'artifacts').resolve()):raise ValueError('Unexpected reproduction directory')
    with zipfile.ZipFile(io.BytesIO(baseline)) as old:
        old.extractall(target)
    subprocess.run(['git','init','--quiet',str(target)],check=True,capture_output=True)
    patch=archive.read('reproduce/from-baseline.patch')
    subprocess.run(['git','-C',str(target),'apply','--check','--whitespace=nowarn','-'],input=patch,check=True,capture_output=True)
    subprocess.run(['git','-C',str(target),'apply','--whitespace=nowarn','-'],input=patch,check=True,capture_output=True)
    tracked=subprocess.check_output(['git','ls-tree','-r','--name-only',manifest['ending_commit']],cwd=root).decode().splitlines()
    for name in tracked:
        if (target/name).read_bytes()!=archive.read(name):raise ValueError('Reproduction differs: '+name)
result={'zip':Path(a.zip).name,'starting_commit':manifest['starting_commit'],'ending_commit':manifest['ending_commit'],'entries_verified':len(manifest['files']),'source_files_reproduced':len(tracked),'all_checksums_match':True,'patch_applies_and_matches_source':True,'private_key_or_localstate_entries':False,'note':'Isolated reproduction folder retained under ignored artifacts. No personal saves copied.'}
Path(a.output).write_text(json.dumps(result,indent=2),encoding='utf-8');print(json.dumps(result,indent=2))
