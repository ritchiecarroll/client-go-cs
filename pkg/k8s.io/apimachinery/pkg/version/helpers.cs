/*
Copyright 2018 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg;

using regexp = regexp_package;
using strconv = strconv_package;
using strings = strings_package;

partial class version_package {

partial struct versionType /*num:nint*/;

internal static versionType versionTypeAlpha => /* iota */ 0;
internal static versionType versionTypeBeta => 1;
internal static versionType versionTypeGA => 2;

internal static ж<regexp.Regexp> kubeVersionRegex = regexp.MustCompile("^v([\\d]+)(?:(alpha|beta)([\\d]+))?$");

internal static (nint majorVersion, versionType vType, nint minorVersion, bool ok) parseKubeVersion(@string v) {
    nint majorVersion = default;
    versionType vType = default;
    nint minorVersion = default;

    error err = default;
    var submatches = kubeVersionRegex.FindStringSubmatch(v);
    if (len(submatches) != 4) {
        return (0, 0, 0, false);
    }
    var exprᴛ1 = submatches[2];
    switch (ᐧ) {
    case {} when exprᴛ1 == "alpha"u8: {
        vType = versionTypeAlpha;
        break;
    }
    case {} when exprᴛ1 == "beta"u8: {
        vType = versionTypeBeta;
        break;
    }
    case {} when exprᴛ1 == ""u8: {
        vType = versionTypeGA;
        break;
    }
    default: {
        return (0, 0, 0, false);
    }}

    (majorVersion, err) = strconv.Atoi(submatches[1]); if (err != nil) {
        return (0, 0, 0, false);
    }
    if (vType != versionTypeGA) {
        (minorVersion, err) = strconv.Atoi(submatches[3]); if (err != nil) {
            return (0, 0, 0, false);
        }
    }
    return (majorVersion, vType, minorVersion, true);
}

public static nint CompareKubeAwareVersionStrings(@string v1, @string v2) {
    if (v1 == v2) {
        return 0;
    }
    var (v1major, v1type, v1minor, ok1) = parseKubeVersion(v1);
    var (v2major, v2type, v2minor, ok2) = parseKubeVersion(v2);
    switch (ᐧ) {
    case {} when !ok1 && !ok2: {
        return strings.Compare(v2, v1);
    }
    case {} when !ok1 && ok2: {
        return -1;
    }
    case {} when ok1 && !ok2: {
        return 1;
    }}

    if (v1type != v2type) {
        return (nint)v1type - (nint)v2type;
    }
    if (v1major != v2major) {
        return v1major - v2major;
    }
    return v1minor - v2minor;
}

} // end version_package
