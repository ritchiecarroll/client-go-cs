// Copyright 2025 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net.@internal;

using strings = strings_package;

partial class httpcommon_package {

internal static bool asciiEqualFold(@string s, @string t) {
    if (len(s) != len(t)) {
        return false;
    }
    for (nint i = 0; i < len(s); i++) {
        if (lower(s[i]) != lower(t[i])) {
            return false;
        }
    }
    return true;
}

internal static byte lower(byte b) {
    if ('A' <= b && b <= 'Z') {
        return (byte)(b + ((rune)'a' - (rune)'A'));
    }
    return b;
}

internal static bool isASCIIPrint(@string s) {
    for (nint i = 0; i < len(s); i++) {
        if (s[i] < ' ' || s[i] > '~') {
            return false;
        }
    }
    return true;
}

internal static (@string lower, bool ok) asciiToLower(@string s) {
    if (!isASCIIPrint(s)) {
        return ("", false);
    }
    return (strings.ToLower(s), true);
}

} // end httpcommon_package
