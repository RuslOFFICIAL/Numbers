#!/usr/bin/env bash
[ -n "${BASH_VERSION}" ] && set +H
cd "$(dirname "${0}")" || exit

# Running files one after another (both build `Numbers_Core`, so they must not run in parallel).
failed=0
for f in ./*.sh; do
	[[ "$(basename "${f}")" == "$(basename "${BASH_SOURCE[0]}")" ]] && continue
	echo "Running \"$(basename "${f}")\"..."
	NO_PAUSE=1 bash "${f}" || { echo "\"$(basename "${f}")\" failed!"; failed=1; }
done

# End.
echo -e "\nDone!"
if [[ -t 0 ]]; then read -r -s -p "Press [Enter] to continue..."; fi
exit ${failed}
