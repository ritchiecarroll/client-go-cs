/*
Copyright 2015 The Kubernetes Authors.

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

using strings = strings_package;
using sets = go.k8s.io.apimachinery.pkg.util.sets_package;
using go.k8s.io.apimachinery.pkg.util;

partial class net_package {

internal static sets.String validSchemes;
internal static void initᴛvalidSchemes() { validSchemes = sets.NewString("http", "https", ""); }

public static (@string scheme, @string name, @string port, bool valid) SplitSchemeNamePort(@string id) {
    @string scheme = default;
    @string name = default;
    @string port = default;

    var parts = strings.Split(id, ":");
    switch (len(parts)) {
    case 1: {
        name = parts[0];
        break;
    }
    case 2: {
        name = parts[0];
        port = parts[1];
        break;
    }
    case 3: {
        scheme = parts[0];
        name = parts[1];
        port = parts[2];
        break;
    }
    default: {
        return ("", "", "", false);
    }}

    if (len(name) > 0 && validSchemes.Has(scheme)) {
        return (scheme, name, port, true);
    } else {
        return ("", "", "", false);
    }
}

public static @string JoinSchemeNamePort(@string scheme, @string name, @string port) {
    if (len(scheme) > 0) {
        return scheme + ":"u8 + name + ":"u8 + port;
    }
    if (len(port) > 0) {
        return name + ":"u8 + port;
    }
    return name;
}

} // end net_package
