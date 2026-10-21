#!/usr/bin/env bash
set -euo pipefail

action="${1:-Prepare}"
case "$action" in Prepare|EditMode|PlayMode|Web) ;; *) echo "Usage: bash BuildScripts/run-unity.sh [Prepare|EditMode|PlayMode|Web]" >&2; exit 64 ;; esac
script_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
project_root="$(cd "$script_dir/.." && pwd)"
editor="${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/6000.3.26f1/Unity.app/Contents/MacOS/Unity}"
if [[ ! -x "$editor" ]]; then
  echo "Unity 6000.3.26f1 was not found at $editor. Install the Apple silicon editor in Unity Hub, or set UNITY_EDITOR." >&2
  exit 1
fi
results="$project_root/TestResults"
mkdir -p "$results"
args=(-batchmode -nographics -projectPath "$project_root" -logFile "$results/$action.log")
case "$action" in
  Prepare) args+=(-executeMethod Outpost.Editor.ProjectSetup.PrepareFoundation -quit) ;;
  Web)
    args+=(-buildTarget WebGL -executeMethod Outpost.Editor.WebBuild.Export -quit)
    if [[ -z "${OUTPOST_SOURCE_COMMIT:-}" ]]; then
      OUTPOST_SOURCE_COMMIT="$(git -C "$project_root" rev-parse HEAD 2>/dev/null || printf 'unversioned-local-source')"
      export OUTPOST_SOURCE_COMMIT
    fi
    ;;
  *)
    rm -f "$results/$action.xml"
    args+=(-runTests -testPlatform "$action" -testResults "$results/$action.xml")
    ;;
esac
if "$editor" "${args[@]}"; then :; else
  code=$?
  echo "Unity $action failed with exit $code. See $results/$action.log" >&2
  exit "$code"
fi
if [[ "$action" == EditMode || "$action" == PlayMode ]]; then
  if [[ ! -s "$results/$action.xml" ]]; then echo 'Unity did not produce fresh NUnit results.' >&2; exit 1; fi
  run_line="$(grep -m 1 '<test-run ' "$results/$action.xml")"
  if [[ "$run_line" != *'result="Passed"'* ]] || ! printf '%s\n' "$run_line" | grep -Eq ' total="[1-9][0-9]*"'; then
    echo "Unity tests did not pass. Inspect $results/$action.xml" >&2
    exit 1
  fi
fi
if [[ "$action" == Web ]]; then node "$script_dir/validate-export.mjs"; fi
printf 'Unity %s completed. Log: %s/%s.log\n' "$action" "$results" "$action"
