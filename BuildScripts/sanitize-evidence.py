#!/usr/bin/env python3
"""Sanitize public text evidence, or fail without printing private values.

Only docs/ text is considered. Binary evidence and original Git history are
unchanged. This is an identifier filter, not a credential or ownership review.
"""
import argparse
import hashlib
import json
import re
from pathlib import Path

TEXT_SUFFIXES = {'.log', '.xml', '.json', '.md', '.txt', '.csv', '.html', '.yaml', '.yml'}
NOTICE = '[Sanitized public evidence: device identifiers and user paths redacted; original outcomes and timestamps retained.]\n'
PATTERNS = [
    (re.compile(r'(?im)(\bMachine Id:\s*)[^\r\n]+'), r'\1[REDACTED]'),
    (re.compile(r'(?i)(\bdeviceUniqueIdentifier\s*[:=]\s*)[^\s,;]+'), r'\1[REDACTED]'),
    (re.compile(r'/(?:Users|home)/[^/\s<>"\'\\]+'), '[USER_HOME]'),
    (re.compile(r'(?i)[A-Z]:[\\/]+Users[\\/]+[^\\/\s<>"\']+'), '[USER_HOME]'),
    (re.compile(r'/private/var/folders/[^/\s]+/[^/\s]+/'), '[TEMP_DIR]/'),
]
MANIFEST = 'docs/evidence/public-sanitization.json'


def sanitize(text):
    for pattern, replacement in PATTERNS:
        text = pattern.sub(replacement, text)
    return text


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--root', type=Path, default=Path(__file__).resolve().parents[1])
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument('--write', action='store_true')
    mode.add_argument('--check', action='store_true')
    args = parser.parse_args()
    root = args.root.resolve()
    manifest_path = root / MANIFEST
    if manifest_path.exists():
        manifest = json.loads(manifest_path.read_text())
    else:
        manifest = {'scope': 'Sanitized copies of historical evidence. Outcomes and timestamps are unchanged. Original identifiers remain in Git history; binary files are excluded. This is not a secret scanner.', 'files': {}}
    changed, failures = [], []
    for path in sorted((root / 'docs').rglob('*')):
        if not path.is_file() or path == manifest_path or path.suffix.lower() not in TEXT_SUFFIXES:
            continue
        raw = path.read_bytes()
        try:
            original = raw.decode('utf-8')
        except UnicodeDecodeError:
            failures.append(path.relative_to(root).as_posix() + ' (non-UTF-8 text)')
            continue
        clean = sanitize(original)
        relative = path.relative_to(root).as_posix()
        if clean != original:
            if args.check:
                failures.append(relative + ' (identifier or home path)')
                continue
            if path.suffix.lower() == '.log' and not clean.startswith(NOTICE):
                clean = NOTICE + clean
            path.write_bytes(clean.encode('utf-8'))
            changed.append(relative)
            manifest['files'][relative] = hashlib.sha256(path.read_bytes()).hexdigest()
    if args.write:
        # Refresh only recorded sanitized files, including after an intentional
        # diagnostic edit. Check mode never writes or silently repairs hashes.
        for relative in manifest['files']:
            path = root / relative
            if path.is_file():
                manifest['files'][relative] = hashlib.sha256(path.read_bytes()).hexdigest()
        manifest_path.parent.mkdir(parents=True, exist_ok=True)
        manifest_path.write_text(json.dumps(manifest, indent=2, sort_keys=True) + '\n')
    for relative, expected in manifest['files'].items():
        path = root / relative
        if not path.is_file() or hashlib.sha256(path.read_bytes()).hexdigest() != expected:
            failures.append(relative + ' (sanitized checksum mismatch)')
    print(json.dumps({'changed': changed, 'failures': failures, 'sanitizedFiles': len(manifest['files'])}, indent=2))
    return 1 if failures else 0


if __name__ == '__main__':
    raise SystemExit(main())
