#!/bin/sh
# Builds CreamInstaller for macOS (Apple Silicon) and bundles CreamInstaller.app
set -eu
cd "$(dirname "$0")"

export PATH="$HOME/.dotnet:$PATH"
command -v dotnet >/dev/null 2>&1 || { echo "error: dotnet SDK not found. Install: brew install --cask dotnet-sdk"; exit 1; }

RID="${RID:-osx-arm64}"
echo "Building CreamInstaller.Mac ($RID, Release, self-contained)..."
dotnet publish CreamInstaller.Mac/CreamInstaller.Mac.csproj -c Release -r "$RID" \
    --self-contained true -p:PublishSingleFile=false -o dist/publish

APP="dist/CreamInstaller.app"
rm -rf "$APP"
mkdir -p "$APP/Contents/MacOS" "$APP/Contents/Resources"
cp -R dist/publish/* "$APP/Contents/MacOS/"

cat > "$APP/Contents/Info.plist" <<'PLIST'
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
    <key>CFBundleName</key><string>CreamInstaller</string>
    <key>CFBundleDisplayName</key><string>CreamInstaller</string>
    <key>CFBundleIdentifier</key><string>com.froggmaster.creaminstaller</string>
    <key>CFBundleVersion</key><string>5.2.0.0</string>
    <key>CFBundleShortVersionString</key><string>5.2.0.0</string>
    <key>CFBundlePackageType</key><string>APPL</string>
    <key>CFBundleExecutable</key><string>CreamInstaller</string>
    <key>LSMinimumSystemVersion</key><string>11.0</string>
    <key>NSHighResolutionCapable</key><true/>
</dict>
</plist>
PLIST

# Ad-hoc sign (strips quarantine issues on unsigned builds; harmless if it fails)
codesign --force --deep --sign - "$APP" 2>/dev/null || true

echo "Done: $APP"
echo "Launch with:  open $APP"
echo "First launch: right-click -> Open (Gatekeeper), or: xattr -dr com.apple.quarantine $APP"
