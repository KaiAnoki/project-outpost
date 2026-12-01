#!/usr/bin/env python3
"""Check evidence references without inferring unexecuted gates passed."""
import argparse,json
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('evidence');a=p.parse_args();root=Path(a.evidence).resolve()
r=json.loads((root/'ACCEPTANCE-REVIEW.json').read_text())
required={'source','mac-unity','export','local-browser','fullscreen','focus','windows-chrome','windows-edge','target-performance','deployment-integrity','live-browser','deliverables','diagnostics'}
assert set(r['gates'])==required,'Gate inventory must equal the prospective checklist'
for gate,item in r['gates'].items():
 assert item['status'] in ['Passed','Failed','Unverified'],gate
 if item['status']=='Passed':
  assert item['evidence'],gate+' cannot pass without raw evidence'
  for name in item['evidence']:
   path=(root/name).resolve();assert path.is_relative_to(root) and path.is_file(),gate+': '+name
 else:assert item.get('reason'),gate+' needs an explicit blocker or defect'
print(json.dumps({'gateReferences':'Passed','passed':sum(g['status']=='Passed' for g in r['gates'].values()),'failed':sum(g['status']=='Failed' for g in r['gates'].values()),'unverified':sum(g['status']=='Unverified' for g in r['gates'].values()),'unconditionalApproval':all(g['status']=='Passed' for g in r['gates'].values())},indent=2))
