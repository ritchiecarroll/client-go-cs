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
using dump = global::go.k8s.io.utils.dump_package;
using yaml = sigs.k8s.io.yaml_package;
using global::go.k8s.io.utils;
using sigs.k8s.io;

partial class mergepatch_package {

public delegate bool PreconditionFunc(any _);

public static PreconditionFunc RequireKeyUnchanged(@string key) {
    return [GoFunc("RequireKeyUnchanged.func1")] (any patch) => {
        var (patchMap, ok) = patch._<map<@string, any>>(ᐧ);
        if (!ok) {
            return true;
        }

        (_, ok) = patchMap[key, ꟷ];
        return !ok;
    };
}

public static PreconditionFunc RequireMetadataKeyUnchanged(@string key) {
    return [GoFunc("RequireMetadataKeyUnchanged.func1")] (any patch) => {
        var (patchMap, ok) = patch._<map<@string, any>>(ᐧ);
        if (!ok) {
            return true;
        }
        (var patchMap1, ok) = patchMap["metadata", ꟷ];
        if (!ok) {
            return true;
        }
        (var patchMap2, ok) = patchMap1._<map<@string, any>>(ᐧ);
        if (!ok) {
            return true;
        }
        (_, ok) = patchMap2[key, ꟷ];
        return !ok;
    };
}

public static partial @string ToYAMLOrError(any v) {
    var (y, err) = toYAML(v);
    if (err != nil) {
        return err.Error();
    }

    return y;
}

internal static (@string, error) toYAML(any v) {
    var (y, err) = yaml.Marshal(v);
    if (err != nil) {
        return ("", fmt.Errorf("yaml marshal failed:%v\n%v\n"u8, err, dump.Pretty(v)));
    }

    return ((@string)y, default);
}

public static (bool, error) HasConflicts(any left, any right) {
    switch (left.type()) {
    case map<@string, any> typedLeft: {
        switch (right.type()) {
        case map<@string, any> typedRight: {
            foreach (var (key, leftValue) in typedLeft) {
                var (rightValue, ok) = typedRight[key, ꟷ];
                if (!ok) {
                    continue;
                }
                var (conflict, err) = HasConflicts(leftValue, rightValue); if (err != nil || conflict) {
                    return (conflict, err);
                }
            }

            return (false, default);
        }
        default: {
            var typedRight = right;
            return (true, default);
        }}
        break;
    }
    case slice<any> typedLeft: {
        switch (right.type()) {
        case slice<any> typedRight: {
            if (len(typedLeft) != len(typedRight)) {
                return (true, default);
            }

            foreach (var i in range(len(typedLeft))) {
                var (conflict, err) = HasConflicts(typedLeft[i], typedRight[i]); if (err != nil || conflict) {
                    return (conflict, err);
                }
            }

            return (false, default);
        }
        default: {
            var typedRight = right;
            return (true, default);
        }}
        break;
    }
    case @string _:
    case float64 _:
    case bool _:
    case int64 _:
    case null: {
        var typedLeft = left;
        return (!reflect.DeepEqual(left, right), default);
    }
    default: {
        var typedLeft = left;
        return (true, fmt.Errorf("unknown type: %v"u8, reflect.TypeOf(left)));
    }}
}

} // end mergepatch_package
