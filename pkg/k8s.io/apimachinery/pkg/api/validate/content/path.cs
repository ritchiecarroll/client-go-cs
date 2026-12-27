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

namespace go.k8s.io.apimachinery.pkg.api.validate;

using fmt = fmt_package;
using strings = strings_package;

partial class content_package {

internal static slice<@string> pathSegmentNameMayNotBe = [".", ".."];

internal static slice<@string> pathSegmentNameMayNotContain = ["/", "%"];

public static slice<@string> IsPathSegmentName(@string name) {
    foreach (var (_, illegalName) in range(pathSegmentNameMayNotBe)) {
        if (name == illegalName) {
            return slice<@string>([fmt.Sprintf(@"may not be '%s'"u8, illegalName)]);
        }
    }

    return IsPathSegmentPrefix(name);
}

public static slice<@string> IsPathSegmentPrefix(@string name) {
    slice<@string> errors = default;
    foreach (var (_, illegalContent) in range(pathSegmentNameMayNotContain)) {
        if (strings.Contains(name, illegalContent)) {
            errors = append(errors, fmt.Sprintf(@"may not contain '%s'"u8, illegalContent));
        }
    }

    return errors;
}

} // end content_package
