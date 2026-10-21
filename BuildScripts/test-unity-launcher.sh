#!/usr/bin/env bash
export PATH="/usr/bin:/bin:$PATH"
set -eu
bash -n BuildScripts/run-unity.sh
sandbox="$PWD/TestResults/mac launcher contract"
mkdir -p "$sandbox/BuildScripts"
cp BuildScripts/run-unity.sh "$sandbox/BuildScripts/run-unity.sh"
cat > "$sandbox/fake editor" <<'EOF'
#!/usr/bin/env bash
printf '%s\n' "$@" > "${CAPTURE}"
exit "${FAKE_EXIT:-0}"
EOF
chmod +x "$sandbox/fake editor"
export CAPTURE="$sandbox/arguments.txt"
export UNITY_EDITOR="$sandbox/fake editor"
bash "$sandbox/BuildScripts/run-unity.sh" Prepare
[[ "$(grep -c 'Outpost.Editor.ProjectSetup.PrepareFoundation' "$CAPTURE")" == 1 ]]
grep -Fx "$sandbox" "$CAPTURE"
echo 'PASS: spaced project/editor paths and Prepare arguments.'
if FAKE_EXIT=7 bash "$sandbox/BuildScripts/run-unity.sh" Prepare; then exit 1; else [[ "$?" == 7 ]]; fi
echo 'PASS: actual child failure exit 7 is propagated.'
mkdir -p "$sandbox/TestResults"
printf '<test-run result="Passed" total="1" />' > "$sandbox/TestResults/EditMode.xml"
if bash "$sandbox/BuildScripts/run-unity.sh" EditMode; then exit 1; else [[ "$?" == 1 ]]; fi
[[ ! -e "$sandbox/TestResults/EditMode.xml" ]]
echo 'PASS: stale NUnit result removed; missing fresh result fails.'
if bash "$sandbox/BuildScripts/run-unity.sh" InvalidAction; then exit 1; else [[ "$?" == 64 ]]; fi
echo 'PASS: invalid action fails with usage exit 64.'