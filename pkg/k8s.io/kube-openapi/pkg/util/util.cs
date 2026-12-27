/*
Copyright 2017 The Kubernetes Authors.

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

namespace go.k8s.io.kube_openapi.pkg;

using reflect = reflect_package;
using strings = strings_package;

partial class util_package {

public static @string ToCanonicalName(@string name) {
    return ToRESTFriendlyName(name);
}

public static @string ToRESTFriendlyName(@string name) {
    var nameParts = strings.Split(name, "/");
    if (len(nameParts) > 0 && strings.Contains(nameParts[0], ".")) {
        var parts = strings.Split(nameParts[0], ".");
        for ((nint i, nint j) = (0, len(parts) - 1); i < j; (i, j) = (i + 1, j - 1)) {
            (parts[i], parts[j]) = (parts[j], parts[i]);
        }
        nameParts[0] = strings.Join(parts, ".");
    }
    return strings.Join(nameParts, ".");
}

partial interface OpenAPICanonicalTypeNamer {
    @string OpenAPICanonicalTypeName();
}

partial interface OpenAPIModelNamer {
    @string OpenAPIModelName();
}

public static @string GetCanonicalTypeName(any model) {
    switch (model.type()) {
    case {} Δnamer when Δnamer._<OpenAPIModelNamer>(out var namer): {
        return namer.OpenAPIModelName();
    }
    case {} Δnamer when Δnamer._<OpenAPICanonicalTypeNamer>(out var namer): {
        return namer.OpenAPICanonicalTypeName();
    }}
    var t = reflect.TypeOf(model);
    if (t.Kind() == reflect.Ptr) {
        t = t.Elem();
    }
    if (t.PkgPath() == ""u8) {
        return t.Name();
    }
    @string path = t.PkgPath();
    if (strings.Contains(path, "/vendor/")) {
        path = path.slice(strings.Index(path, "/vendor/") + len("/vendor/"));
    } else if (strings.HasPrefix(path, "vendor/")) {
        path = strings.TrimPrefix(path, "vendor/");
    }
    return path + "."u8 + t.Name();
}

} // end util_package
