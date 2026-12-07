"""CLI contracts: scrub identifiers, preserve outcomes and dates, reject unsafe exports."""
import json,subprocess,sys,tempfile,unittest
from pathlib import Path
SCRIPT=Path(__file__).parent/'sanitize-evidence.py'
class EvidencePublicationTests(unittest.TestCase):
 def run_cli(self,root,*args):
  return subprocess.run([sys.executable,str(SCRIPT),'--root',str(root),*args],capture_output=True,text=True)
 def test_publication_check_fails_then_sanitization_is_idempotent(self):
  with tempfile.TemporaryDirectory() as folder:
   root=Path(folder); (root/'docs/evidence').mkdir(parents=True)
   log=root/'docs/evidence/Unity-Test.log'
   log.write_text('2026-12-07T12:34:56Z\n  Machine Id: example-device-id\n/Users/example/private-work/Assets/Test.cs:42\nC:\\Users\\example\\project\\Test.cs\n/home/example/project/Test.cs\n/private/var/folders/ab/example/T/build\nPassed: 24 Failed: 0\n')
   xml=root/'docs/evidence/Test.xml';xml.write_text('<?xml version="1.0"?><test-run result="Passed" total="24" start-time="2026-12-07T12:34:56Z"><path>/Users/example/build</path></test-run>')
   report=root/'docs/evidence/report.json';report.write_text(json.dumps({'path':'/Users/example/build','passed':24}))
   self.assertNotEqual(self.run_cli(root,'--check').returncode,0)
   result=self.run_cli(root,'--write');self.assertEqual(result.returncode,0,result.stderr)
   for p in [log,xml,report]:
    text=p.read_text();self.assertNotIn('example',text);self.assertIn('[USER_HOME]',text)
   self.assertIn('[REDACTED]',log.read_text());self.assertIn('Passed: 24 Failed: 0',log.read_text())
   self.assertIn('2026-12-07T12:34:56Z',log.read_text())
   import xml.etree.ElementTree as ET
   self.assertEqual(ET.parse(xml).getroot().attrib['total'],'24')
   self.assertEqual(json.loads(report.read_text())['passed'],24)
   before={p.name:p.read_bytes() for p in (root/'docs/evidence').iterdir()}
   self.assertEqual(self.run_cli(root,'--write').returncode,0)
   self.assertEqual(before,{p.name:p.read_bytes() for p in (root/'docs/evidence').iterdir()})
   self.assertEqual(self.run_cli(root,'--check').returncode,0)
 def test_check_detects_changed_manifest_and_does_not_modify_files(self):
  with tempfile.TemporaryDirectory() as folder:
   root=Path(folder);(root/'docs/evidence').mkdir(parents=True)
   log=root/'docs/evidence/test.log';log.write_text('Machine Id: fake-id\nPassed: 20\n')
   self.assertEqual(self.run_cli(root,'--write').returncode,0)
   log.write_text(log.read_text()+'Additional diagnostic\n')
   before=log.read_bytes();result=self.run_cli(root,'--check')
   self.assertNotEqual(result.returncode,0);self.assertEqual(before,log.read_bytes())
if __name__=='__main__':unittest.main()
