#!/bin/sh
# Pegasi after a real crash, and after really quitting, during a visit to the Company (with Company R&D): four launches, in
# pairs (see SelfTestReload.cs). It stops at the first failure, because the check only means something if the setup worked.
# Each launch makes or loads a throwaway save (PegasusSelfTest).
HERE="$(cd "$(dirname "$0")" && pwd)"
for step in reload-crash reload-check reload-quit reload-check; do
  echo "===== $step"
  sh "$HERE/selftest.sh" rnd "$step" </dev/null || { echo "STOPPED at $step"; exit 1; }
  sleep 20   # so Steam notices that the game has closed
done
echo "===== ALL FOUR LAUNCHES PASSED"
