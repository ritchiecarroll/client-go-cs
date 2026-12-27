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

using json = encoding.json_package;
using fmt = fmt_package;
using difflib = github.com.pmezard.go_difflib.difflib_package;
using dump = go.k8s.io.utils.dump_package;
using encoding;
using github.com.pmezard.go_difflib;
using go.k8s.io.utils;

partial class diff_package {

public static @string Diff(any a, any b) {
    var (aStr, aErr) = toPrettyJSON(a);
    var (bStr, bErr) = toPrettyJSON(b);
    if (aErr != nil || bErr != nil) {
        aStr = dump.Pretty(a);
        bStr = dump.Pretty(b);
    }

    var diff = new difflib.UnifiedDiff(
        A: difflib.SplitLines(aStr),
        B: difflib.SplitLines(bStr),
        Context: 3
    );

    var (diffstr, err) = difflib.GetUnifiedDiffString(diff);
    if (err != nil) {
        return fmt.Sprintf("error generating diff: %v"u8, err);
    }

    return diffstr;
}

internal static (@string, error) toPrettyJSON(any data) {
    var (jsonData, err) = json.MarshalIndent(data, "", " ");
    return ((@string)jsonData, err);
}

} // end diff_package
