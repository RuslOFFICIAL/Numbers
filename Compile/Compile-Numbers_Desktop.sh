#!/bin/bash
[ -n "${BASH_VERSION}" ] && set +H
cd "$(dirname "$0")" || exit
set -euo pipefail

# Variables.
SourceDirectory="$PWD/../Desktop"
DestinationDirectory="$PWD/../Releases"
FileDirectoryWindows="$SourceDirectory/bin/Release/net10.0/win-x64/publish"
FileDirectoryLinux="$SourceDirectory/bin/Release/net10.0/linux-x64/publish"
PublishArgs=(-c Release --self-contained true -p:PublishSingleFile=true
	-p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true)

mkdir -p "$DestinationDirectory"
shopt -s nullglob

# Removing old files.
echo "Deleting old files..."
for f in "$DestinationDirectory"/Numbers_*_Desktop-* \
         "$FileDirectoryWindows"/Numbers_*_Desktop-Windows.exe \
         "$FileDirectoryLinux"/Numbers_*_Desktop-Linux; do
	echo "Removing file: \"$(basename "$f")\"..."
	rm -f "$f"
done
echo

cd "$SourceDirectory"

# Run the publish commands.
echo "Compiling Windows file..."
dotnet publish "${PublishArgs[@]}" -r win-x64
echo; echo "Compiling Linux file..."
dotnet publish "${PublishArgs[@]}" -r linux-x64
echo; echo "Build complete."

# Copy.
echo; echo "Copying files..."
for f in "$FileDirectoryWindows"/Numbers_*_Desktop-Windows.exe; do
	cp "$f" "$DestinationDirectory/"
done
for f in "$FileDirectoryLinux"/Numbers_*_Desktop-Linux; do
	cp "$f" "$DestinationDirectory/"
	echo "Applying +x permission to Linux binary..."
	chmod +x "$DestinationDirectory/$(basename "$f")"
done
echo "Copied."

echo; echo "Done!"
