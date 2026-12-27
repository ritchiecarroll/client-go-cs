// Copyright 2009 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.k8s.io.utils.@internal.third_party.forked.golang;

partial class net_package {

internal static UntypedInt big => 0xFFFFFF;

internal static (nint n, nint i, bool ok) dtoi(@string s) {
    nint n = default;
    nint i = default;

    n = 0;
    for (i = 0; i < len(s) && '0' <= s[i] && s[i] <= '9'; i++) {
        n = n * 10 + (nint)((byte)(s[i] - '0'));
        if (n >= big) {
            return (big, i, false);
        }
    }
    if (i == 0) {
        return (0, 0, false);
    }
    return (n, i, true);
}

internal static (nint n, nint i, bool ok) xtoi(@string s) {
    nint n = default;
    nint i = default;

    n = 0;
    for (i = 0; i < len(s); i++) {
        if ('0' <= s[i] && s[i] <= '9') {
            n *= 16;
            n += (nint)((byte)(s[i] - '0'));
        } else if ('a' <= s[i] && s[i] <= 'f') {
            n *= 16;
            n += (nint)((byte)(s[i] - 'a')) + 10;
        } else if ('A' <= s[i] && s[i] <= 'F') {
            n *= 16;
            n += (nint)((byte)(s[i] - 'A')) + 10;
        } else {
            break;
        }
        if (n >= big) {
            return (0, i, false);
        }
    }
    if (i == 0) {
        return (0, i, false);
    }
    return (n, i, true);
}

} // end net_package
