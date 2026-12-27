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

namespace go.k8s.io.apimachinery.pkg.api.validate;

using regexp = regexp_package;

partial class content_package {

internal static readonly @string cIdentifierFmt = "[A-Za-z_][A-Za-z0-9_]*"u8;
internal static readonly @string identifierErrMsg = "a valid C identifier must start with alphabetic character or '_', followed by a string of alphanumeric characters or '_'"u8;

internal static ж<regexp.Regexp> cIdentifierRegexp = regexp.MustCompile("^"u8 + cIdentifierFmt + "$"u8);

public static slice<@string> IsCIdentifier(@string value) {
    if (!cIdentifierRegexp.MatchString(value)) {
        return slice<@string>([RegexError(identifierErrMsg, cIdentifierFmt, "my_name", "MY_NAME", "MyName")]);
    }
    return default;
}

} // end content_package
