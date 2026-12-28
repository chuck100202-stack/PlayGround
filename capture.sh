#!/usr/bin/env bash
set -euo pipefail

PROJECT_DIR="/home/runner/work/PlayGround/PlayGround"
cd "$PROJECT_DIR"

: "${CAPTURE_URL:?Set CAPTURE_URL}"
: "${CAPTURE_DIR:?Set CAPTURE_DIR}"
export CAPTURE_URL CAPTURE_DIR

/usr/bin/time -p mkdir -p "$CAPTURE_DIR"

if [[ -n "${RUNTIME_DIR:-}" && -f "$RUNTIME_DIR/scripts/default-capture.mjs" ]]; then
  /usr/bin/time -p node "$RUNTIME_DIR/scripts/default-capture.mjs"
else
  echo "Capture runtime is unavailable (RUNTIME_DIR=$RUNTIME_DIR)" >&2
  exit 75
fi

/usr/bin/time -p test -f "$CAPTURE_DIR/final-desktop.png"
/usr/bin/time -p test -f "$CAPTURE_DIR/final-mobile.png"
