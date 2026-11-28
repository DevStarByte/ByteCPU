#!/usr/bin/env bash
# Publishes ByteGPU for one runtime and builds its installer and update packages with Velopack.
#   usage: package.sh <rid> <version> <out-dir>
#   rids:  win-x64 | linux-x64 | osx-x64 | osx-arm64
#
# Output per platform (in <out-dir>), named after the runtime so all platforms share one release:
#   Windows  ByteGPU-win-x64-Setup.exe          installer (per-user, Start menu + desktop shortcut)
#            ByteGPU-win-x64-Portable.zip       no-install copy that still updates itself
#   macOS    ByteGPU-osx-*-Setup.pkg            installer
#            ByteGPU-osx-*-Portable.zip         ByteGPU.app in a zip
#   Linux    ByteGPU-linux-x64.AppImage         single-file app (needs squashfs-tools to build)
#   all      ByteGPU-<version>-<rid>-full.nupkg, releases.<rid>.json, assets.<rid>.json
#            (what the in-game updater downloads)
#
# Windows and Linux packages can be built on Linux; macOS packages must be built on macOS.
set -euo pipefail

rid="$1"
version="$2"
out="$(mkdir -p "$3" && cd "$3" && pwd)"
root="$(cd "$(dirname "$0")/../.." && pwd)"
work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT

# Self-contained: players don't need .NET installed.
dotnet publish "$root/ByteGPU.csproj" -c Release -r "$rid" --self-contained true \
  -p:Version="$version" -p:DebugType=none -o "$work/app"
cp "$root/README.md" "$root/LICENSE.md" "$root/THIRD_PARTY_NOTICES.md" "$work/app/"

common=(
  --packId ByteGPU
  --packVersion "$version"
  --packDir "$work/app"
  --packTitle ByteGPU
  --packAuthors DevStarByte
  --outputDir "$out"
  --runtime "$rid"
  --delta None
)

case "$rid" in
  win-*)
    vpk "[win]" pack "${common[@]}" --channel "$rid" \
      --mainExe ByteGPU.exe --icon "$root/Assets/Icons/bytegpu.ico"
    ;;
  linux-*)
    vpk pack "${common[@]}" --channel "$rid" \
      --mainExe ByteGPU --icon "$root/Assets/Icons/bytegpu.png" --categories Game
    ;;
  osx-*)
    vpk pack "${common[@]}" --channel "$rid" \
      --mainExe ByteGPU --icon "$root/Assets/Icons/bytegpu.icns" --bundleId com.devstarbyte.bytegpu
    ;;
  *)
    echo "unknown runtime: $rid" >&2
    exit 1
    ;;
esac

echo "packed $rid $version"
