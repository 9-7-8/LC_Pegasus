#!/bin/sh
# Runs the pegasus mod's in-game self-test: starts Lethal Company through Steam with the Pegasus-SelfTest profile and
# --pegasus-selftest, waits for the mod to write its results and quit, then prints them. Game test runs need no per-run yes (her say, 2026-12-05); claim GAME-TURN.md first.
# Usage: sh tools/selftest.sh [rnd]   With rnd, Company R&D (the build in its repo) is loaded too, and the test ends at the
# Company with its bench. Without it, Company R&D is taken out of the test profile.
# Never runs while the game is already open (someone may be playing), or with less than 5.5 GB of memory to spare.
PROFILE="${PEG_PROFILE:-Pegasus-SelfTest}"   # PEG_PROFILE=<profile> runs it in another profile (e.g. one with the Core essentials)
BASE="$APPDATA/Thunderstore Mod Manager/DataFolder/LethalCompany/profiles/$PROFILE"
RESULTS="$BASE/BepInEx/Pegasus-selftest.txt"
STEAM="/c/Program Files (x86)/Steam/steam.exe"
running() { tasklist //FI "IMAGENAME eq Lethal Company.exe" //NH | grep -qi "lethal company"; }

if running; then echo "Lethal Company is already running: not starting a self-test."; exit 2; fi
# Her settings and saves are shared by every profile: snapshot them now, put them back when this script exits (guard.sh, 2026-12-07).
GUARD="$(dirname "$0")/../../modpack-builder/tools/smoketest/guard.sh"
if [ -f "$GUARD" ]; then . "$GUARD"; guard_begin || exit 4; else echo "WARNING: $GUARD not found, so her settings file is NOT protected"; fi
[ -d "$BASE" ] || { echo "No profile $PROFILE"; exit 2; }
FREE=$(powershell -NoProfile -Command "[int]((Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory/1024)" | tr -d '\r')
echo "Memory available: $FREE MB"
[ "$FREE" -ge "${PEG_MIN_FREE:-5500}" ] || { echo "Not enough memory: not starting."; exit 3; }
rm -f "$RESULTS"
REPO="$(cd "$(dirname "$0")/.." && pwd)"
# only Debug builds have the self-test (release builds have no test code), so test a fresh Debug build
dotnet build -c Debug -nologo -v q "$REPO/src/Pegasus" >/dev/null || { echo "The Debug build failed."; exit 2; }
mkdir -p "$BASE/BepInEx/plugins/Pegasus"
rm -f "$BASE/BepInEx/plugins/Pegasus/Pegasus.dll"   # its old name, which would load as a second mod
cp "$REPO/src/Pegasus/bin/Debug/netstandard2.1/PegasusInAJar.dll" "$BASE/BepInEx/plugins/Pegasus/" || exit 2
RND="$BASE/BepInEx/plugins/CompanyRnD"; EXTRA=""; TRIES=520
if [ "$1" = "rnd" ]; then
  R="$REPO/../lethal-company"; mkdir -p "$RND"
  cp "$R/src/CompanyRnD/bin/Release/netstandard2.1/CompanyRnD.dll" "$RND/" && cp "$R/unity-project/Build/companyrnd" "$RND/" || exit 2
  EXTRA="--pegasus-rnd"; TRIES=800
  case "$2" in reload-crash|reload-quit|reload-check) EXTRA="$EXTRA --pegasus-$2";; esac   # see tools/reload_test.sh
else
  rm -f "$RND/CompanyRnD.dll" "$RND/companyrnd"
  [ "$2" = "features" ] && EXTRA="--pegasus-features"   # plain features: everything built after the first version
  [ "$2" = "hazards" ] && EXTRA="--pegasus-hazards"     # plain hazards: staying out of water and deadly places, on three moons
  [ "$2" = "depart" ] && EXTRA="--pegasus-depart"   # plain depart: really leaving with FigurinesWhenLeaving on, then being fired
  [ "$2" = "probe" ] && EXTRA="--pegasus-probe"     # plain probe: measures the inside of the ship
  [ "$2" = "flyback" ] && EXTRA="--pegasus-flyback" # plain flyback: only the fly back key checks (open ground, behind a hill, cancel, facility, orbit)
  [ "$2" = "cave" ] && EXTRA="--pegasus-cave"       # plain cave: Crystallum (needs it in the profile: PEG_PROFILE=MP-PegasusCore)
fi
PRELOADER="$(cygpath -w "$BASE/BepInEx/core/BepInEx.Preloader.dll")"
# Blame Finder in every mod test (her rule, 2026-12-05); skipped with MB_NO_BLAME=1
[ -f "$(dirname "$0")/../../blame-finder/tools/add-to-profile.sh" ] && sh "$(dirname "$0")/../../blame-finder/tools/add-to-profile.sh" "$BASE"
# Core essentials in every mod test (her rule, 2026-12-05): adds whatever the profile is missing; MB_NO_CORE=1 skips (bare control runs only)
CORE="$(dirname "$0")/../../modpack-builder/tools/smoketest/core.py"
if [ -f "$CORE" ]; then python -I "$CORE" ensure "$PROFILE" || { echo "Core essentials missing: not starting."; exit 2; }; else echo "WARNING: $CORE not found, so the Core essentials were not checked"; fi
echo "Starting Lethal Company ($PROFILE) for the self-test..."
"$STEAM" -applaunch 1966720 --doorstop-enabled true --doorstop-target-assembly "$PRELOADER" --pegasus-selftest $EXTRA >/dev/null 2>&1 </dev/null &

for i in $(seq 1 60); do running && break; sleep 2; done
running || { echo "The game didn't start."; exit 1; }
for i in $(seq 1 $TRIES); do
  # Only a final result counts. The file can be empty for a moment while the game rewrites it
  if [ -f "$RESULTS" ] && head -1 "$RESULTS" | grep -qE '^(ALL PASSED|[0-9]+ FAILED)'; then break; fi
  running || break
  sleep 2
done
for i in $(seq 1 30); do running || break; sleep 2; done
STUCK=0; running && { echo "FAILED: the game is still open."; STUCK=1; }
if [ -f "$RESULTS" ]; then cat "$RESULTS"; else echo "No results file. See $BASE/BepInEx/LogOutput.log"; exit 1; fi
[ "$STUCK" -eq 0 ] && head -1 "$RESULTS" | grep -q "^ALL PASSED"
