# Publishing evidence safely

The committed logs, XML results and diagnostic reports are sanitized copies of historical runs. Log headers identify sanitized logs. For XML, JSON and Markdown, the inventory in `evidence/public-sanitization.json` identifies edited copies and records their current SHA-256 hashes. Test outcomes, run timestamps, build IDs and diagnostic line numbers are retained. This change does not rerun the historical tests.

User-home prefixes become `[USER_HOME]`, private macOS temporary roots become `[TEMP_DIR]`, and device identifiers become `[REDACTED]`. Remaining relative paths retain diagnostic context. Original identifiers remain accessible in earlier Git commits. No history was rewritten.

Before committing or packaging new evidence, run from the repository root with Python 3.11 or newer:

```bash
python BuildScripts/sanitize-evidence.py --write
python BuildScripts/sanitize-evidence.py --check
python -m unittest discover -s BuildScripts -p 'test_sanitize_evidence.py'
```

Review the diff and the checksum inventory after `--write`. It updates hashes for previously sanitized files when their diagnostics intentionally change. `--check` only reads files and fails on identifiers, personal home paths, unreadable text or changed recorded checksums. The publication CI runs the tests and check on pushes and pull requests. Source-packaging scripts also require the check to pass.

The filter scans UTF-8 text under `docs/` with log, XML, JSON, Markdown, text, CSV, HTML or YAML extensions. It does not inspect images, binary builds, Git history or external artifacts, and does not replace credential scanning or a manual data and asset review. Review those separately before publication. Existing deployment integrity manifests cover exported build bytes, not these diagnostic logs; their build hashes remain unchanged.
