/*
Copyright 2025 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.apimachinery.pkg.util;

using fmt = fmt_package;
using strings = strings_package;

partial class resourceversion_package {

partial struct InvalidResourceVersion {
    internal @string rv;
}

internal static @string Error⁔(/*this*/ InvalidResourceVersion i) {
    return fmt.Sprintf("resource version is not well formed: %s"u8, i.rv);
}

public static (nint, error) CompareResourceVersion(@string a, @string b) {
    if (!isWellFormed(a)) {
        return (0, new InvalidResourceVersion(rv: a));
    }
    if (!isWellFormed(b)) {
        return (0, new InvalidResourceVersion(rv: b));
    }
    nint aLen = len(a);
    nint bLen = len(b);
    switch (ᐧ) {
    case {} when aLen < bLen: {
        return (-1, default);
    }
    case {} when aLen > bLen: {
        return (1, default);
    }
    default: {
        return (strings.Compare(a, b), default);
    }}

}

internal static bool isWellFormed(@string s) {
    if (len(s) == 0) {
        return false;
    }
    if (s[0] == '0') {
        return false;
    }
    foreach (var (i, _) in s) {
        if (!isDigit(s[i])) {
            return false;
        }
    }
    return true;
}

internal static bool isDigit(byte b) {
    return b >= '0' && b <= '9';
}

} // end resourceversion_package
