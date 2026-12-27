/*
Copyright 2014 The Kubernetes Authors.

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

using fmt = fmt_package;
using sort = sort_package;
using strings = strings_package;
using field = go.k8s.io.apimachinery.pkg.util.validation.field_package;
using go.k8s.io.apimachinery.pkg.util.validation;
using ꓸꓸꓸfieldꓸPathOption = variadic<go.k8s.io.apimachinery.pkg.util.validation.field_package.PathOption>;

partial class labels_package {

partial interface Labels {
    bool /*exists*/ Has(@string label);
    @string /*value*/ Get(@string label);
    (@string value, bool exists) Lookup(@string label);
}

partial struct Set /*map[@string, @string]*/;

internal static @string String⁔(/*this*/ Set ls) {
    var selector = new slice<@string>(0, len(ls));
    foreach (var (key, value) in ls) {
        selector = append(selector, key + "="u8 + value);
    }
    ((sort.StringSlice)selector).Sort();
    return strings.Join(selector, ",");
}

internal static bool Has⁔(/*this*/ Set ls, @string label) {
    var (_, exists) = ls[label, ꟷ];
    return exists;
}

internal static @string Get⁔(/*this*/ Set ls, @string label) {
    return ls[label];
}

internal static (@string, bool) Lookup⁔(/*this*/ Set ls, @string label) {
    var (val, exists) = ls[label, ꟷ];
    return (val, exists);
}

internal static Selector AsSelector⁔(/*this*/ Set ls) {
    return SelectorFromSet(ls);
}

internal static (Selector, error) AsValidatedSelector⁔(/*this*/ Set ls) {
    return ValidatedSelectorFromSet(ls);
}

internal static Selector AsSelectorPreValidated⁔(/*this*/ Set ls) {
    return SelectorFromValidatedSet(ls);
}

public static @string FormatLabels(map<@string, @string> labelMap) {
    @string l = ((Set)labelMap).String();
    if (l == ""u8) {
        l = "<none>";
    }
    return l;
}

public static bool Conflicts(Set labels1, Set labels2) {
    var small = labels1;
    var big = labels2;
    if (len(labels2) < len(labels1)) {
        small = labels2;
        big = labels1;
    }

    foreach (var (k, v) in small) {
        var (val, match) = big[k, ꟷ]; if (match) {
            if (val != v) {
                return true;
            }
        }
    }

    return false;
}

public static Set Merge(Set labels1, Set labels2) {
    var mergedMap = new Set(new map<@string, @string>{});

    foreach (var (k, v) in labels1) {
        mergedMap[k] = v;
    }
    foreach (var (k, v) in labels2) {
        mergedMap[k] = v;
    }
    return mergedMap;
}

public static bool ΔEquals(Set labels1, Set labels2) {
    if (len(labels1) != len(labels2)) {
        return false;
    }

    foreach (var (k, v) in labels1) {
        var (value, ok) = labels2[k, ꟷ];
        if (!ok) {
            return false;
        }
        if (value != v) {
            return false;
        }
    }
    return true;
}

public static (Set, error) ConvertSelectorToLabelsMap(@string selector, params ꓸꓸꓸfieldꓸPathOption optsʗp) {
    var opts = optsʗp.slice();

    var labelsMap = new Set(new map<@string, @string>{});

    if (len(selector) == 0) {
        return (labelsMap, default);
    }

    var labels = strings.Split(selector, ",");
    foreach (var (_, label) in range(labels)) {
        var l = strings.Split(label, "=");
        if (len(l) != 2) {
            return (labelsMap, fmt.Errorf("invalid selector: %s"u8, l));
        }
        @string key = strings.TrimSpace(l[0]);
        {
            var err = validateLabelKey(key, field.ToPath(opts.ꓸꓸꓸ)); if (err != nil) {
                return (labelsMap, new field.Errorжerror(err));
            }
        }
        @string value = strings.TrimSpace(l[1]);
        {
            var err = validateLabelValue(key, value, field.ToPath(opts.ꓸꓸꓸ)); if (err != nil) {
                return (labelsMap, new field.Errorжerror(err));
            }
        }
        labelsMap[key] = value;
    }
    return (labelsMap, default);
}

} // end labels_package
