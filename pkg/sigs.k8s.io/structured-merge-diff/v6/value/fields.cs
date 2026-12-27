/*
Copyright 2019 The Kubernetes Authors.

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

namespace go.sigs.k8s.io.structured_merge_diff.v6;

using sort = sort_package;
using strings = strings_package;

partial class value_package {

partial struct Field {
    public @string Name;
    public Value Value;
}

partial struct FieldList /*[]Field*/;

internal static FieldList Copy⁔(/*this*/ FieldList f) {
    var c = new FieldList(len(f));
    copy(c, f);
    return c;
}

internal static void Sort⁔(/*this*/ FieldList f) {
    if (len(f) < 2) {
        return;
    }
    if (len(f) == 2) {
        if (f[1].Name < f[0].Name) {
            (f[0], f[1]) = (f[1], f[0]);
        }
        return;
    }
    var fʗ1 = f;
    sort.SliceStable(f, [GoFunc("FieldList.Sort.func1")] (nint i, nint j) => fʗ1[i].Name < fʗ1[j].Name);
}

internal static bool Less⁔(/*this*/ FieldList f, FieldList rhs) {
    return f.Compare(rhs) == -1;
}

internal static nint Compare⁔(/*this*/ FieldList f, FieldList rhs) {
    nint i = 0;
    for (;;) {
        if (i >= len(f) && i >= len(rhs)) {
            return 0;
        }
        if (i >= len(f)) {
            return -1;
        }
        if (i >= len(rhs)) {
            return 1;
        }
        {
            nint c = strings.Compare(f[i].Name, rhs[i].Name); if (c != 0) {
                return c;
            }
        }
        {
            nint c = Compare(f[i].Value, rhs[i].Value); if (c != 0) {
                return c;
            }
        }
        i++;
    }
}

internal static bool ΔEquals⁔(/*this*/ FieldList f, FieldList rhs) {
    if (len(f) != len(rhs)) {
        return false;
    }
    foreach (var i in range(len(f))) {
        if (f[i].Name != rhs[i].Name) {
            return false;
        }
        if (!ΔEquals(f[i].Value, rhs[i].Value)) {
            return false;
        }
    }
    return true;
}

} // end value_package
