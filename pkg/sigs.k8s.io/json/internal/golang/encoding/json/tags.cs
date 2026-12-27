// Copyright 2011 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.sigs.k8s.io.json.@internal.golang.encoding;

using strings = strings_package;

partial class json_package {

partial struct tagOptions /*@string*/;

internal static (@string, tagOptions) parseTag(@string tag) {
    (tag, var opt, _) = strings.Cut(tag, ",");
    return (tag, (tagOptions)opt);
}

internal static bool Contains⁔(/*this*/ tagOptions o, @string optionName) {
    if (len(o) == 0) {
        return false;
    }
    @string s = (@string)o;
    while (s != ""u8) {
        @string name = default;
        (name, s, _) = strings.Cut(s, ",");
        if (name == optionName) {
            return true;
        }
    }
    return false;
}

} // end json_package
