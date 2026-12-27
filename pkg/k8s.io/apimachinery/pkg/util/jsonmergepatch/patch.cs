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

namespace go.k8s.io.apimachinery.pkg.util;

using fmt = fmt_package;
using reflect = reflect_package;
using jsonpatch = gopkg.@in.evanphx.json_patch.v4.jsonpatch_package;
using json = global::go.k8s.io.apimachinery.pkg.util.json_package;
using mergepatch = global::go.k8s.io.apimachinery.pkg.util.mergepatch_package;
using global::go.k8s.io.apimachinery.pkg.util;
using gopkg.@in.evanphx.json_patch.v4;
using ꓸꓸꓸmergepatchꓸPreconditionFunc = variadic<global::go.k8s.io.apimachinery.pkg.util.mergepatch_package.PreconditionFunc>;

partial class jsonmergepatch_package {

public static (slice<byte>, error) CreateThreeWayJSONMergePatch(slice<byte> original, slice<byte> modified, slice<byte> current, params ꓸꓸꓸmergepatchꓸPreconditionFunc fnsʗp) {
    var fns = fnsʗp;

    if (len(original) == 0) {
        original = slice<byte>(@"{}"u8);
    }
    if (len(modified) == 0) {
        modified = slice<byte>(@"{}"u8);
    }
    if (len(current) == 0) {
        current = slice<byte>(@"{}"u8);
    }

    var (addAndChangePatch, err) = jsonpatch.CreateMergePatch(current, modified);
    if (err != nil) {
        return (default, err);
    }
    (addAndChangePatch, var addAndChangePatchObj, err) = keepOrDeleteNullInJsonPatch(addAndChangePatch, false);
    if (err != nil) {
        return (default, err);
    }

    (var deletePatch, err) = jsonpatch.CreateMergePatch(original, modified);
    if (err != nil) {
        return (default, err);
    }
    (deletePatch, var deletePatchObj, err) = keepOrDeleteNullInJsonPatch(deletePatch, true);
    if (err != nil) {
        return (default, err);
    }

    (var hasConflicts, err) = mergepatch.HasConflicts(addAndChangePatchObj, deletePatchObj);
    if (err != nil) {
        return (default, err);
    }
    if (hasConflicts) {
        return (default, new mergepatch_ErrConflictᴠerror(mergepatch.NewErrConflict(mergepatch.ToYAMLOrError(addAndChangePatchObj), mergepatch.ToYAMLOrError(deletePatchObj))));
    }
    (var patch, err) = jsonpatch.MergePatch(deletePatch, addAndChangePatch);
    if (err != nil) {
        return (default, err);
    }

    ref var patchMap = ref heap<map<@string, any>>(out var ᏑpatchMap);
    err = json.Unmarshal(patch, ᏑpatchMap);
    if (err != nil) {
        return (default, fmt.Errorf("failed to unmarshal patch for precondition check: %s"u8, patch));
    }
    (var meetPreconditionsΔ1, err) = meetPreconditions(patchMap, fns.ꓸꓸꓸ);
    if (err != nil) {
        return (default, err);
    }
    if (!meetPreconditionsΔ1) {
        return (default, new mergepatch_ErrPreconditionFailedᴠerror(mergepatch.NewErrPreconditionFailed(patchMap)));
    }

    return (patch, default);
}

internal static (slice<byte>, map<@string, any>, error) keepOrDeleteNullInJsonPatch(slice<byte> patch, bool keepNull) {
    ref var patchMap = ref heap<map<@string, any>>(out var ᏑpatchMap);
    var err = json.Unmarshal(patch, ᏑpatchMap);
    if (err != nil) {
        return (default, default, err);
    }
    (var filteredMap, err) = keepOrDeleteNullInObj(patchMap, keepNull);
    if (err != nil) {
        return (default, default, err);
    }
    (var o, err) = json.Marshal(filteredMap);
    return (o, filteredMap, err);
}

internal static (map<@string, any>, error) keepOrDeleteNullInObj(map<@string, any> m, bool keepNull) {
    var filteredMap = new map<@string, any>();
    error err = default;
    foreach (var (key, val) in m) {
        switch (ᐧ) {
        case {} when keepNull && val == nil: {
            filteredMap[key] = default;
            break;
        }
        case {} when val != nil: {
            switch (val.type()) {
            case map<@string, any> typedVal: {
                if (len(typedVal) == 0) {
                    if (!keepNull) {
                        filteredMap[key] = typedVal;
                    }
                    continue;
                }

                map<@string, any> filteredSubMap = default;
                (filteredSubMap, err) = keepOrDeleteNullInObj(typedVal, keepNull);
                if (err != nil) {
                    return (default, err);
                }

                if (len(filteredSubMap) != 0) {
                    filteredMap[key] = filteredSubMap;
                }
                break;
            }
            case slice<any> _:
            case @string _:
            case float64 _:
            case bool _:
            case int64 _:
            case null: {
                var typedVal = val;
                if (!keepNull) {
                    filteredMap[key] = val;
                }
                break;
            }
            default: {
                var typedVal = val;
                return (default, fmt.Errorf("unknown type: %v"u8, reflect.TypeOf(typedVal)));
            }}
            break;
        }}

    }
    return (filteredMap, default);
}

internal static (bool, error) meetPreconditions(map<@string, any> patchObj, params ꓸꓸꓸmergepatchꓸPreconditionFunc fnsʗp) {
    var fns = fnsʗp.sslice();

    foreach (var (_, fn) in range(fns)) {
        if (!fn(patchObj)) {
            return (false, fmt.Errorf("precondition failed for: %v"u8, patchObj));
        }
    }
    return (true, default);
}

} // end jsonmergepatch_package
