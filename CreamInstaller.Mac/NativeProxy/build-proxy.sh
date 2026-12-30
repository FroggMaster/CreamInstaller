#!/bin/sh
# Builds the universal Mach-O Steamworks proxy.
#
# Design (fixed after field failure): the old proxy generated C stubs of the
# form `void Foo(void){ ((void(*)(void))orig)(); }` which DROP all arguments.
# Steamworks flat getters like SteamAPI_ISteamClient_GetISteamApps(pipe,user,ver)
# then returned NULL and Steamworks.NET considered init failed (Init retried
# 49x, DLCs never detected). The fix: re-export every non-intercepted symbol
# natively via dyld (-reexport_library) so the loader binds the ORIGINAL code
# directly with arguments intact in registers. Only the 25 typed ownership/
# DLC functions in steam_proxy.c are intercepted in C.
#
# Regenerate stuball.c when a new libsteam_api.dylib export set appears:
#   nm -gU <libsteam_api.dylib> | awk '{print $NF}' | sed 's/^_//' | sort -u
set -eu
cd "$(dirname "$0")"
S="$(mktemp -d)"
trap 'rm -rf "$S"' EXIT
# stub lib (all exports, empty bodies) pinned to the _o install name
for arch in arm64 x86_64; do
  clang -arch $arch -O2 -fPIC -shared -o "$S/stub_$arch.dylib" \
    -Wl,-install_name,@loader_path/libsteam_api_o.dylib stuball.c
done
lipo -create "$S/stub_arm64.dylib" "$S/stub_x86_64.dylib" -output "$S/stuball_universal.dylib"
# proxy per-arch + reexport, then lipo + install name + ad-hoc sign
for arch in arm64 x86_64; do
  clang -arch $arch -O2 -fPIC -shared -o "$S/proxy_$arch.dylib" steam_proxy.c \
    -Wl,-reexport_library,"$S/stuball_universal.dylib"
done
lipo -create "$S/proxy_arm64.dylib" "$S/proxy_x86_64.dylib" -output libsteam_api_proxy_universal.dylib
install_name_tool -id @loader_path/libsteam_api.dylib libsteam_api_proxy_universal.dylib
codesign --force --sign - libsteam_api_proxy_universal.dylib
echo "Built libsteam_api_proxy_universal.dylib (reexport design)"
