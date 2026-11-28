#!/usr/bin/env bash
# Publishes ByteGPU for one runtime and packs it for release.
#   usage: package.sh <rid> <version> <out-dir>
#   rids:  win-x64 | linux-x64 | osx-x64 | osx-arm64
set -euo pipefail

rid="$1"
version="$2"
out="$(mkdir -p "$3" && cd "$3" && pwd)"
root="$(cd "$(dirname "$0")/../.." && pwd)"
work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT

# Self-contained: players don't need .NET installed.
dotnet publish "$root/ByteGPU.csproj" -c Release -r "$rid" --self-contained true \
  -p:Version="$version" -p:DebugType=none -o "$work/ByteGPU"

docs=("$root/README.md" "$root/LICENSE.md" "$root/THIRD_PARTY_NOTICES.md")

case "$rid" in
  win-*)
    name="ByteGPU-$version-windows-${rid#win-}"
    cp "${docs[@]}" "$work/ByteGPU/"
    (cd "$work" && mv ByteGPU "$name" && zip -qr "$out/$name.zip" "$name")
    ;;
  linux-*)
    name="ByteGPU-$version-linux-${rid#linux-}"
    cp "${docs[@]}" "$work/ByteGPU/"
    chmod +x "$work/ByteGPU/ByteGPU"
    (cd "$work" && mv ByteGPU "$name" && tar -czf "$out/$name.tar.gz" "$name")
    ;;
  osx-*)
    # A minimal .app bundle so ByteGPU opens like any other Mac app.
    name="ByteGPU-$version-macos-${rid#osx-}"
    app="$work/$name/ByteGPU.app/Contents"
    mkdir -p "$app/MacOS"
    cp -R "$work/ByteGPU/." "$app/MacOS/"
    chmod +x "$app/MacOS/ByteGPU"
    cat > "$app/Info.plist" <<PLIST
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
  <key>CFBundleName</key><string>ByteGPU</string>
  <key>CFBundleDisplayName</key><string>ByteGPU</string>
  <key>CFBundleIdentifier</key><string>com.devstarbyte.bytegpu</string>
  <key>CFBundleExecutable</key><string>ByteGPU</string>
  <key>CFBundlePackageType</key><string>APPL</string>
  <key>CFBundleShortVersionString</key><string>$version</string>
  <key>CFBundleVersion</key><string>$version</string>
  <key>LSMinimumSystemVersion</key><string>12.0</string>
  <key>NSHighResolutionCapable</key><true/>
</dict>
</plist>
PLIST
    cp "${docs[@]}" "$work/$name/"
    (cd "$work" && zip -qry "$out/$name.zip" "$name")
    ;;
  *)
    echo "unknown runtime: $rid" >&2
    exit 1
    ;;
esac

echo "packed $name"
