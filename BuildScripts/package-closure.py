#!/usr/bin/env python3
"""Package committed source and exported bytes; verify ZIPs against independent inputs."""
import argparse,hashlib,json,subprocess,zipfile,sys,runpy
from pathlib import Path

root=Path(__file__).resolve().parent.parent
def git(*args):return subprocess.check_output(['git','-C',str(root),*args])
def sha(data):return hashlib.sha256(data).hexdigest()
def archive(path,files):
 with zipfile.ZipFile(path,'w',zipfile.ZIP_DEFLATED,compresslevel=6) as z:
  for name,data in sorted(files.items()):z.writestr(name,data)
 with zipfile.ZipFile(path) as z:
  assert z.testzip() is None
  assert len(z.namelist())==len(set(z.namelist()))
  assert set(z.namelist())==set(files)
  for name,expected in files.items():assert z.read(name)==expected,name
 return {'path':str(path),'bytes':path.stat().st_size,'sha256':sha(path.read_bytes()),'files':len(files)}

def main():
 parser=argparse.ArgumentParser();parser.add_argument('--output',required=True);parser.add_argument('--evidence',required=True);args=parser.parse_args()
 subprocess.check_call([sys.executable,str(root/'BuildScripts/sanitize-evidence.py'),'--check'])
 privacy=runpy.run_path(str(root/'BuildScripts/sanitize-evidence.py'))['sanitize']
 external=Path(args.evidence).resolve()
 for captured in external.rglob('*'):
  if captured.is_file() and captured.suffix.lower() in {'.log','.xml','.json','.md','.txt','.csv','.html','.yaml','.yml'}:
   original=captured.read_text(encoding='utf-8')
   assert privacy(original)==original,'Sanitize external evidence before packaging: '+captured.name
 out=Path(args.output).resolve();out.mkdir(parents=True,exist_ok=True);evidence=Path(args.evidence).resolve()
 assert not git('status','--porcelain').strip(),'Commit source and status documents before packaging'
 head=git('rev-parse','HEAD').decode().strip()
 names=git('ls-tree','-r','--name-only','-z',head).decode().split('\0')[:-1]
 source={'ProjectOutpost/'+name:git('show',head+':'+name) for name in names}
 preview={p.relative_to(root/'WebPreview').as_posix():p.read_bytes() for p in (root/'WebPreview').rglob('*') if p.is_file()}
 assert 'build-info.json' in preview and 'index.html' in preview
 manifest={'sourceCommit':head,'build':json.loads(preview['build-info.json']),'source':{n:sha(d) for n,d in source.items()},'preview':{n:sha(d) for n,d in preview.items()}}
 # The source inventory comes from Git and preview inventory from the export, not from either ZIP.
 receipt={'source':archive(out/'ProjectOutpost-phase1-closure-source.zip',source),'preview':archive(out/'ProjectOutpost-phase1-closure-web-preview.zip',preview)}
 evidence_files={p.relative_to(evidence).as_posix():p.read_bytes() for p in evidence.rglob('*') if p.is_file() and p.name!='manifest.json'}
 assert 'ACCEPTANCE-REVIEW.json' in evidence_files,'Reviewed gate list is required, even when gates remain open'
 evmanifest={'scope':'Current captured evidence only; required gate completeness is in ACCEPTANCE-REVIEW.json. This does not reconstruct historical ZIP intent.','files':{n:sha(d) for n,d in evidence_files.items()}}
 evidence_files['manifest.json']=json.dumps(evmanifest,indent=2).encode()
 receipt['evidence']=archive(out/'ProjectOutpost-phase1-closure-evidence.zip',evidence_files)
 (out/'ProjectOutpost-phase1-closure-manifest.json').write_text(json.dumps(manifest,indent=2)+'\n')
 receipt.update(sourceCommit=head,build=manifest['build']);(out/'ProjectOutpost-phase1-closure-receipt.json').write_text(json.dumps(receipt,indent=2)+'\n')
 print(json.dumps(receipt,indent=2))
if __name__=='__main__':main()
