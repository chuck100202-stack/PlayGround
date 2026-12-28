#!/usr/bin/env bash
set -euo pipefail

PROJECT_DIR="/home/runner/work/PlayGround/PlayGround"
cd "$PROJECT_DIR"

PORT="${PORT:-3000}"
DIST_DIR="$PROJECT_DIR/dist"
DEPLOY_DIR="${OPENCODE_WEB_DIR:-/home/runner/work/_temp/omgithub-web}"

/usr/bin/time -p mkdir -p "$DIST_DIR" "$DEPLOY_DIR"
/usr/bin/time -p rm -rf "$PROJECT_DIR/.build-tmp"
/usr/bin/time -p mkdir -p "$PROJECT_DIR/.build-tmp"
/usr/bin/time -p cp -a "$PROJECT_DIR/public/." "$PROJECT_DIR/.build-tmp/"
/usr/bin/time -p rm -rf "$DIST_DIR"
/usr/bin/time -p mv "$PROJECT_DIR/.build-tmp" "$DIST_DIR"

/usr/bin/time -p test -f "$DIST_DIR/index.html"
/usr/bin/time -p test -f "$DIST_DIR/game.js"

/usr/bin/time -p /usr/bin/printf '%s' '{"project":"/home/runner/work/PlayGround/PlayGround","directory":"'"$DIST_DIR"'"}' > "$DEPLOY_DIR/deployment-output.json"

echo "Serving $DIST_DIR on http://0.0.0.0:$PORT"
exec /usr/bin/time -p python3 -m http.server "$PORT" --bind 0.0.0.0 --directory "$DIST_DIR"
