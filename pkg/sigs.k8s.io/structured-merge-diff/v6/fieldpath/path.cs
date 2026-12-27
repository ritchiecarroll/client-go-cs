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

namespace go.sigs.k8s.io.structured_merge_diff.v6;

using fmt = fmt_package;
using strings = strings_package;
using value = global::go.sigs.k8s.io.structured_merge_diff.v6.value_package;
using global::go.sigs.k8s.io.structured_merge_diff.v6;
using ꓸꓸꓸany = variadic<any>;

partial class fieldpath_package {

partial struct Path /*[]PathElement*/;

internal static @string String⁔(/*this*/ Path fp) {
    var strs = new slice<@string>(len(fp));
    foreach (var i in range(len(fp))) {
        strs[i] = fp[i].String();
    }
    return strings.Join(strs, "");
}

internal static bool ΔEquals⁔(/*this*/ Path fp, Path fp2) {
    if (len(fp) != len(fp2)) {
        return false;
    }
    foreach (var i in range(len(fp))) {
        if (!fp[i].ΔEquals(fp2[i])) {
            return false;
        }
    }
    return true;
}

internal static nint Compare⁔(/*this*/ Path fp, Path rhs) {
    nint i = 0;
    for (;;) {
        if (i >= len(fp) && i >= len(rhs)) {
            return 0;
        }
        if (i >= len(fp)) {
            return -1;
        }
        if (i >= len(rhs)) {
            return 1;
        }
        nint c = fp[i].Compare(rhs[i]); if (c != 0) {
            return c;
        }
        i++;
    }
}

internal static Path Copy⁔(/*this*/ Path fp) {
    var @new = new Path(len(fp));
    copy(@new, fp);
    return @new;
}

public static (Path, error) MakePath(params ꓸꓸꓸany partsʗp) {
    var parts = partsʗp.sslice();

    Path fp = default;
    foreach (var (_, p) in range(parts)) {
        switch (p.type()) {
        case PathElement t: {
            fp = append(fp, t);
            break;
        }
        case nint tᴛ1: {
            ref var t = ref heap(tᴛ1, out var Ꮡt);
            fp = append(fp, new PathElement(Index: Ꮡt));
            break;
        }
        case @string tᴛ2: {
            ref var t = ref heap(tᴛ2, out var Ꮡt);
            fp = append(fp, new PathElement(FieldName: Ꮡt));
            break;
        }
        case ж<value.FieldList> t: {
            if (len(t.ValueSlot) == 0) {
                return (default, fmt.Errorf("associative list key type path elements must have at least one key (got zero)"u8));
            }
            fp = append(fp, new PathElement(Key: t));
            break;
        }
        case {} Δtᴛ3 when Δtᴛ3._<value.Value>(out var tᴛ3): {
            ref var t = ref heap(tᴛ3, out var Ꮡt);
            fp = append(fp, new PathElement(Value: Ꮡt));
            break;
        }
        default: {
            var t = p;
            return (default, fmt.Errorf("unable to make %#v into a path element"u8, p));
        }}
    }
    return (fp, default);
}

public static Path MakePathOrDie(params ꓸꓸꓸany partsʗp) {
    var parts = partsʗp;

    var (fp, err) = MakePath(parts.ꓸꓸꓸ);
    if (err != nil) {
        throw panic(err);
    }
    return fp;
}

} // end fieldpath_package
