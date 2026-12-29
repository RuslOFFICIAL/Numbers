#!/usr/bin/env bash
[ -n "${BASH_VERSION}" ] && set +H
cd "$(dirname "${0}")" || exit
set -euo pipefail

# Read config.
read_conf() {
	local conf_file="$1"
	local allow_regex="${2:-}"
	local line key value
	while IFS= read -r line || [[ -n "${line}" ]]; do
		line="${line%$'\r'}"
		[[ "${line}" =~ ^[[:space:]]*(#|$) ]] && continue
		key="${line%%=*}"; value="${line#*=}"
		key="${key//[[:space:]]/}"
		[[ "${key}" =~ ^[A-Za-z_][A-Za-z0-9_]*$ ]] || continue
		if [[ -n "${allow_regex}" && ! "${key}" =~ ${allow_regex} ]]; then
			continue
		fi
		if [[ "${value}" =~ ^\"(.*)\"$ ]]; then value="${BASH_REMATCH[1]}"; fi
		printf -v "${key}" '%s' "${value}"
	done < "${conf_file}"
}

# .conf files.
ConfigPath="${PWD}/Mobile-Signature_Info.conf"
if [[ ! -f "${ConfigPath}" ]]; then
	echo "Error: Mobile-Signature_Info.conf not found!"
	echo "Check if there is that file or follow the instruction in 'Mobile-Signature_Info.conf.example'!"
	exit 1
fi
read_conf "${ConfigPath}" '^(AndroidSignatureInfoPath|AndroidKeystorePath)$'
[[ -f "${AndroidSignatureInfoPath:-}" ]] || { echo "Error: AndroidSignatureInfoPath file not found!"; exit 1; }
[[ -f "${AndroidKeystorePath:-}" ]] || { echo "Error: AndroidKeystorePath file not found!"; exit 1; }
read_conf "${AndroidSignatureInfoPath}" '^(AndroidKeystorePath|AndroidKeyAlias|AndroidKeypass|AndroidStorepass)$'

# Variables.
SourceDirectory="${PWD}/../Mobile"
DestinationDirectory="${PWD}/../Releases"
FileDirectoryAndroid="${SourceDirectory}/bin/Release/net10.0-android/publish"
CsprojPath="${SourceDirectory}/Numbers_Mobile.csproj"

mkdir -p "${DestinationDirectory}"
shopt -s nullglob

# Removing old APK files.
echo "Deleting old APK files..."
for f in "${FileDirectoryAndroid}"/*.apk; do
	echo "Removing file: \"$(basename "${f}")\"..."
	rm -f "${f}"
done
echo

cd "${SourceDirectory}"

# Run the publish command.
echo "Compiling Android APK..."
export AndroidKeypass AndroidStorepass
dotnet publish -f net10.0-android -c Release -p:AndroidPackageFormat=apk \
	-p:AndroidSigningKeyStore="${AndroidKeystorePath}" \
	-p:AndroidSigningKeyAlias="${AndroidKeyAlias}" \
	-p:AndroidSigningKeyPass=env:AndroidKeypass \
	-p:AndroidSigningStorePass=env:AndroidStorepass
echo -e "\nBuild complete."

# Copy.
echo -e "\nCopying files..."
AppVersion="$(sed -n 's:.*<ApplicationDisplayVersion>\(.*\)</ApplicationDisplayVersion>.*:\1:p' "${CsprojPath}" | head -n 1 | tr -d '[:space:]')"
AppVersion="${AppVersion:-Unknown}"
PlatformString="Mobile-Android"

apks=("${FileDirectoryAndroid}"/*-Signed.apk)
(( ${#apks[@]} )) || { echo "Error: signed APK not found!"; exit 1; }
rm -f "${DestinationDirectory}"/Numbers_*_Mobile-Android.apk
cp "${apks[0]}" "${DestinationDirectory}/Numbers_${AppVersion}_${PlatformString}.apk"
echo "Copied."

# End.
echo -e "\nDone!"
if [[ -t 0 && -z "${NO_PAUSE:-}" ]]; then read -r -s -p "Press [Enter] to continue..."; fi
exit 0
