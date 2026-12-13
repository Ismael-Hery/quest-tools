#!/usr/bin/env bash
set -euo pipefail

# Project wrapper supplies the scene registry next to its existing launcher.
checker="${1:?Expected project identity checker}"
shift
expect_release=false
if [[ ${1:-} == --release ]]; then
    expect_release=true
    shift
fi

if [[ $# -lt 2 ]]; then
    echo "Usage: bash tools/verify_quest_apk.sh [--release] <Unity AndroidPlayer directory> <APK> [--app SCENE] [--installed-sha256 HASH]" >&2
    exit 2
fi

android_player=$1
apk=$2
shift 2
build_tools="$android_player/SDK/build-tools/36.0.0"

signature=$(JAVA_HOME="$android_player/OpenJDK" "$build_tools/apksigner" verify --verbose "$apk")
printf '%s\n' "$signature"
if ! rg -q '^Verified using v2 scheme .*: true$' <<< "$signature"; then
    echo 'Expected APK Signature Scheme v2.' >&2
    exit 1
fi
badging=$("$build_tools/aapt2" dump badging "$apk")
manifest=$("$build_tools/aapt2" dump xmltree "$apk" --file AndroidManifest.xml)
files=$(unzip -Z1 "$apk")

printf '%s\n' "$badging" | rg "^package:|^application-label:|^launchable-activity:|^minSdkVersion:|^targetSdkVersion:"
if [[ $expect_release == true ]]; then
    if rg -q '^application-debuggable$' <<< "$badging"; then
        echo 'A release APK must have debugging disabled.' >&2
        exit 1
    fi
    echo 'APK debugging disabled.'
else
    printf '%s\n' "$badging" | rg '^application-debuggable$'
fi
printf '%s\n' "$badging" | rg "^native-code: 'arm64-v8a' *$"
printf '%s\n' "$manifest" | rg '="com\.oculus\.intent\.category\.VR"'
printf '%s\n' "$manifest" | rg '="android\.hardware\.vr\.headtracking"'
printf '%s\n' "$manifest" | rg 'android:value[^=]*="([^"|]+\|)*quest3(\|[^"|]+)*"'
printf '%s\n' "$files" | rg '^lib/arm64-v8a/libil2cpp\.so$'
printf '%s\n' "$files" | rg '^lib/arm64-v8a/libopenxr_loader\.so$'
python3 "$checker" "$apk" "$@" <<< "$badging"
