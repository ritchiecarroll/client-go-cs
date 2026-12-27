// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using strings = strings_package;

partial class version_package {

public static UntypedInt Major => 1;
public static UntypedInt Minor => 36;
public static UntypedInt Patch => 11;
public static readonly @string PreRelease = "devel"u8;

public static @string String() {
    @string v = fmt.Sprintf("v%d.%d.%d"u8, (nint)(Major), (nint)(Minor), (nint)(Patch));
    if (PreRelease != "") {
        v += "-" + PreRelease;

        @string metadata = default;
        if (strings.Contains(PreRelease, "devel") && metadata != ""u8) {
            v += "+"u8 + metadata;
        }
    }
    return v;
}

} // end version_package
