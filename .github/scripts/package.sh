#!/usr/bin/env bash
# Publishes ByteCPU for one runtime and builds its installer and update packages with Velopack.
#   usage: package.sh <rid> <version> <out-dir>
#   rids:  win-x64 | linux-x64 | osx-x64 | osx-arm64
#
# Output per platform (in <out-dir>), named after the runtime so all platforms share one release:
#   Windows  ByteCPU-win-x64-Setup.exe          installer (per-user, Start menu + desktop shortcut)
#            ByteCPU-win-x64-Portable.zip       no-install copy that still updates itself
#   macOS    ByteCPU-osx-*-Setup.pkg            installer
#            ByteCPU-osx-*-Portable.zip         ByteCPU.app in a zip
#            ByteCPU-osx-*.dmg                  ByteCPU.app to drag onto Applications (window: packaging/macos)
#   Linux    ByteCPU-linux-x64.AppImage         single-file app (needs squashfs-tools to build)
#            ByteCPU-<version>-linux-x64.tar.gz plain build for the [devstarbyte] pacman repo
#   all      ByteCPU-<version>-<rid>-full.nupkg, releases.<rid>.json, assets.<rid>.json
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
dotnet publish "$root/ByteCPU.csproj" -c Release -r "$rid" --self-contained true \
  -p:Version="$version" -p:DebugType=none -o "$work/app"
cp "$root/README.md" "$root/LICENSE.md" "$root/THIRD_PARTY_NOTICES.md" "$work/app/"

# Linux also gets a plain tarball (the app plus its desktop entry and icons). The [devstarbyte] pacman
# repo packages it (packaging/arch-repo/), since Arch's own .NET SDK can't build .NET 11 yet.
if [[ "$rid" == linux-* ]]; then
  name="ByteCPU-$version-$rid"
  mkdir -p "$work/tar/$name"
  cp -R "$work/app/." "$work/tar/$name/"
  mkdir -p "$work/tar/$name/linux"
  cp -R "$root/packaging/linux/." "$work/tar/$name/linux/"
  tar -C "$work/tar" -czf "$out/$name.tar.gz" "$name"
fi

common=(
  --packId ByteCPU
  --packVersion "$version"
  --packDir "$work/app"
  --packTitle ByteCPU
  --packAuthors DevStarByte
  --outputDir "$out"
  --runtime "$rid"
  --delta None
)

case "$rid" in
  win-*)
    vpk "[win]" pack "${common[@]}" --channel "$rid" \
      --mainExe ByteCPU.exe --icon "$root/Assets/Icons/bytecpu.ico"
    ;;
  linux-*)
    vpk pack "${common[@]}" --channel "$rid" \
      --mainExe ByteCPU --icon "$root/Assets/Icons/bytecpu.png" --categories Game
    ;;
  osx-*)
    vpk pack "${common[@]}" --channel "$rid" \
      --mainExe ByteCPU --icon "$root/Assets/Icons/bytecpu.icns" --bundleId com.devstarbyte.bytecpu
    # The same app as the Portable.zip, in a .dmg whose window looks like the game's board. dmgbuild lays
    # it out without scripting Finder (unreliable on CI); the background is a 1x + @2x TIFF for Retina.
    ditto -x -k "$out/ByteCPU-$rid-Portable.zip" "$work/dmg"
    python3 -m venv "$work/venv"
    "$work/venv/bin/pip" install --quiet "dmgbuild>=1.6,<2"
    tiffutil -cathidpicheck "$root/packaging/macos/dmg-background.png" "$root/packaging/macos/dmg-background@2x.png" \
      -out "$work/background.tiff"
    "$work/venv/bin/dmgbuild" -s "$root/packaging/macos/dmg-settings.py" \
      -D app="$work/dmg/ByteCPU.app" -D background="$work/background.tiff" -D icon="$root/Assets/Icons/bytecpu.icns" \
      ByteCPU "$out/ByteCPU-$rid.dmg"
    ;;
  *)
    echo "unknown runtime: $rid" >&2
    exit 1
    ;;
esac

echo "packed $rid $version"
