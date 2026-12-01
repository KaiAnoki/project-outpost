#!/usr/bin/env python3
"""Compare every exported file and the served root against unencoded HTTP bytes."""
import argparse,datetime,hashlib,json,urllib.request
from pathlib import Path
from urllib.parse import quote
p=argparse.ArgumentParser();p.add_argument('export');p.add_argument('url');p.add_argument('output');a=p.parse_args()
root=Path(a.export);out=Path(a.output);out.mkdir(parents=True,exist_ok=True)
report={'url':a.url,'startedUtc':datetime.datetime.now(datetime.timezone.utc).isoformat(),'files':[]}
for path in sorted(x for x in root.rglob('*') if x.is_file()):
 rel=path.relative_to(root).as_posix();url=a.url.rstrip('/')+'/'+quote(rel)
 with urllib.request.urlopen(urllib.request.Request(url,headers={'Accept-Encoding':'identity','Cache-Control':'no-cache'}),timeout=60) as response:
  data=response.read();item={'path':rel,'status':response.status,'bytes':len(data),'sha256':hashlib.sha256(data).hexdigest(),'matchesExport':data==path.read_bytes(),'headers':dict(response.headers)}
 report['files'].append(item);assert item['status']==200 and item['matchesExport'],rel
with urllib.request.urlopen(urllib.request.Request(a.url.rstrip('/')+'/',headers={'Accept-Encoding':'identity'}),timeout=60) as response:
 data=response.read();report['root']={'status':response.status,'sha256':hashlib.sha256(data).hexdigest(),'matchesIndex':data==(root/'index.html').read_bytes()}
assert report['root']['status']==200 and report['root']['matchesIndex']
report['build']=json.loads((root/'build-info.json').read_text());report['result']='Passed';report['finishedUtc']=datetime.datetime.now(datetime.timezone.utc).isoformat()
(out/'asset-verification.json').write_text(json.dumps(report,indent=2)+'\n');print(json.dumps({'result':report['result'],'files':len(report['files']),'bytes':sum(f['bytes'] for f in report['files']),'build':report['build']},indent=2))
