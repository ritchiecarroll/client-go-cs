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

namespace go.k8s.io.apimachinery.pkg.util;

using fmt = fmt_package;
using regexp = regexp_package;
using goruntime = runtime_package;
using debug = go.runtime.debug_package;
using strconv = strconv_package;
using strings = strings_package;
using go.runtime;
using ꓸꓸꓸstring = variadic<@string>;

partial class naming_package {

public static partial @string GetNameFromCallsite(params ꓸꓸꓸstring ignoredPackagesʗp) {
    var ignoredPackages = ignoredPackagesʗp.slice();

    @string name = "????";
    const nint maxStack = 10;
    for (nint i = 1; i < maxStack; i++) {
        var (_, @file, line, ok) = goruntime.Caller(i);
        if (!ok) {
            (@file, line, ok) = extractStackCreator();
            if (!ok) {
                break;
            }
            i += maxStack;
        }
        if (hasPackage(@file, append(ignoredPackages, (@string)"/runtime/asm_"))) {
            continue;
        }

        @file = trimPackagePrefix(@file);
        name = fmt.Sprintf("%s:%d"u8, @file, line);
        break;
    }
    return name;
}

internal static bool hasPackage(@string @file, slice<@string> ignoredPackages) {
    foreach (var (_, ignoredPackage) in range(ignoredPackages)) {
        if (strings.Contains(@file, ignoredPackage)) {
            return true;
        }
    }
    return false;
}

internal static @string trimPackagePrefix(@string @file) {
    {
        nint l = strings.LastIndex(@file, "/vendor/"); if (l >= 0) {
            return @file.slice(l + len("/vendor/"));
        }
    }
    {
        nint l = strings.LastIndex(@file, "/src/"); if (l >= 0) {
            return @file.slice(l + 5);
        }
    }
    {
        nint l = strings.LastIndex(@file, "/pkg/"); if (l >= 0) {
            return @file.slice(l + 1);
        }
    }
    return @file;
}

internal static ж<regexp.Regexp> stackCreator = regexp.MustCompile(@"(?m)^created by (.*)\n\s+(.*):(\d+) \+0x[[:xdigit:]]+$");

internal static partial (@string, nint, bool) extractStackCreator() {
    var stack = debug.Stack();
    var matches = stackCreator.FindStringSubmatch((@string)stack);
    if (len(matches) != 4) {
        return ("", 0, false);
    }
    var (line, err) = strconv.Atoi(matches[3]);
    if (err != nil) {
        return ("", 0, false);
    }
    return (matches[2], line, true);
}

} // end naming_package
