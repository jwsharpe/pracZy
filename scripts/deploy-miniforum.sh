#!/usr/bin/env bash
# Upload the last dev build (.devbuild/package from scripts/dev-build.sh) to the CS2
# server on the miniforum, restart it, and confirm MatchZy loaded.
#
# The server's 4am update job normally installs the latest pracZy GitHub release.
# Deploying a dev build pins MatchZy (/home/cs2server/.matchzy_pin) so that job leaves
# it alone. To go back to releases:
#   scripts/deploy-miniforum.sh --unpin     (next 4am run reinstalls the latest release)
#
# Needs on the miniforum (see /etc/sudoers.d/claude-cs2): sudo -u cs2server, and
# sudo systemctl restart cs2server.service.
set -euo pipefail
cd "$(dirname "$0")/.."

HOST=${PRACZY_HOST:-miniforum}
PIN=/home/cs2server/.matchzy_pin

if [[ ${1:-} == --unpin ]]; then
    ssh "$HOST" "sudo -n -u cs2server rm -f $PIN"
    echo "Unpinned. The next update run (4am, or: ssh $HOST sudo systemctl start cs2server-restart.service)"
    echo "reinstalls the latest pracZy release."
    exit 0
fi

[[ -f .devbuild/BUILD_INFO ]] || { echo "No dev build found — run scripts/dev-build.sh first" >&2; exit 1; }
info=$(cat .devbuild/BUILD_INFO)
echo "==> Deploying ${info} to ${HOST}"

stage=$(ssh "$HOST" mktemp -d -t praczy-deploy.XXXXXX)
trap 'ssh "$HOST" "rm -rf $stage" >/dev/null 2>&1 || true' EXIT
rsync -a --delete .devbuild/package/ "$HOST:$stage/"

ssh "$HOST" "STAGE=$stage INFO=$(printf %q "$info") PIN=$PIN bash -s" <<'REMOTE'
set -euo pipefail
CSGO=/home/cs2server/cs2/game/csgo
PLUGIN=$CSGO/addons/counterstrikesharp/plugins/MatchZy

chmod -R a+rX "$STAGE"   # cs2server reads the staged files (no secrets in them)

# Replace the plugin files; keep MatchZy's runtime database.
sudo -n -u cs2server rsync -a --delete --exclude 'matchzy.db*' \
    "$STAGE/addons/counterstrikesharp/plugins/MatchZy/" "$PLUGIN/"
sudo -n -u cs2server install -m 644 "$STAGE/addons/counterstrikesharp/gamedata/matchzy.json" \
    "$CSGO/addons/counterstrikesharp/gamedata/matchzy.json"
printf '%s\n' "$INFO" | sudo -n -u cs2server tee "$PIN" >/dev/null

echo "==> Restarting cs2server"
t0=$(date +%s)
sudo -n systemctl restart cs2server.service

for _ in $(seq 1 45); do
    log=$(journalctl -u cs2server.service --since "@$t0" --no-pager -o cat)
    if grep -q 'Finished loading plugin MatchZy' <<<"$log"; then
        grep -m1 -E '\[MatchZy .* LOADED\]' <<<"$log" || true
        echo "==> MatchZy loaded. Pinned to: $INFO"
        exit 0
    fi
    if grep -qiE 'Failed to load plugin.*MatchZy|MatchZy.*(exception|error)' <<<"$log"; then
        echo "==> MatchZy FAILED to load:" >&2
        grep -iE 'MatchZy' <<<"$log" | tail -20 >&2
        exit 1
    fi
    sleep 2
done
echo "==> Timed out waiting for MatchZy to load; check: journalctl -u cs2server -n 100" >&2
exit 1
REMOTE
