/*
Copyright 2022 The Kubernetes Authors.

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

using cmp = cmp_package;
using slices = slices_package;

partial class sets_package {

partial struct Set<T> /*map[T, Empty]*/;

internal static Set<T> cast<T>(map<T, Empty> s) { return s; }

public static Set<T> New<T>(params variadic<T> itemsʗp) {
    var items = itemsʗp.slice();

    var ss = new Set<T>(len(items));
    ss.Insert(items.ꓸꓸꓸ);
    return ss;
}

public static Set<T> KeySet<T, V>(map<T, V> theMap) {
    var ret = new Set<T>(len(theMap));
    foreach (var (keyValue, _) in theMap) {
        ret.Insert(keyValue);
    }
    return ret;
}

internal static Set<T> Insert⁔<T>(/*this*/ Set<T> s, params variadic<T> itemsʗp) {
    var items = itemsʗp.sslice();

    foreach (var (_, vᴛ1) in range(items)) {
        var item = vᴛ1.ΔCopy();

        s[item] = new Empty();
    }
    return s;
}

public static Set<T> Insert<T>(Set<T> set, params variadic<T> itemsʗp) {
    var items = itemsʗp;

    return set.Insert(items.ꓸꓸꓸ);
}

internal static Set<T> Delete⁔<T>(/*this*/ Set<T> s, params variadic<T> itemsʗp) {
    var items = itemsʗp.sslice();

    foreach (var (_, vᴛ1) in range(items)) {
        var item = vᴛ1.ΔCopy();

        delete(s, item);
    }
    return s;
}

internal static Set<T> Clear⁔<T>(/*this*/ Set<T> s) {
    clear(s);
    return s;
}

internal static bool Has⁔<T>(/*this*/ Set<T> s, T item) {
    var (_, contained) = s[item, ꟷ];
    return contained;
}

internal static bool HasAll⁔<T>(/*this*/ Set<T> s, params variadic<T> itemsʗp) {
    var items = itemsʗp.sslice();

    foreach (var (_, item) in range(items)) {
        if (!s.Has(item)) {
            return false;
        }
    }
    return true;
}

internal static bool HasAny⁔<T>(/*this*/ Set<T> s, params variadic<T> itemsʗp) {
    var items = itemsʗp.sslice();

    foreach (var (_, item) in range(items)) {
        if (s.Has(item)) {
            return true;
        }
    }
    return false;
}

internal static Set<T> Clone⁔<T>(/*this*/ Set<T> s) {
    var result = new Set<T>(len(s));
    foreach (var (key, _) in s) {
        result.Insert(key);
    }
    return result;
}

internal static Set<T> Difference⁔<T>(/*this*/ Set<T> s1, Set<T> s2) {
    var result = New<T>();
    foreach (var (kᴛ1, _) in s1) {
        var key = kᴛ1.ΔCopy();

        if (!s2.Has(key)) {
            result.Insert(key);
        }
    }
    return result;
}

internal static Set<T> SymmetricDifference⁔<T>(/*this*/ Set<T> s1, Set<T> s2) {
    return s1.Difference(s2).Union(s2.Difference(s1));
}

internal static Set<T> Union⁔<T>(/*this*/ Set<T> s1, Set<T> s2) {
    var result = s1.Clone();
    foreach (var (key, _) in s2) {
        result.Insert(key);
    }
    return result;
}

internal static Set<T> Intersection⁔<T>(/*this*/ Set<T> s1, Set<T> s2) {
    Set<T> walk = default, other = default;
    var result = New<T>();
    if (s1.Len() < s2.Len()) {
        walk = s1;
        other = s2;
    } else {
        walk = s2;
        other = s1;
    }
    foreach (var (kᴛ1, _) in walk) {
        var key = kᴛ1.ΔCopy();

        if (other.Has(key)) {
            result.Insert(key);
        }
    }
    return result;
}

internal static bool IsSuperset⁔<T>(/*this*/ Set<T> s1, Set<T> s2) {
    foreach (var (item, _) in s2) {
        if (!s1.Has(item)) {
            return false;
        }
    }
    return true;
}

internal static bool Equal⁔<T>(/*this*/ Set<T> s1, Set<T> s2) {
    return len(s1) == len(s2) && s1.IsSuperset(s2);
}

public static slice<T> List<T>(Set<T> s)
    where T : /* cmp.Ordered */ IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    var res = s.UnsortedList();
    slices.Sort<slice<T>, T>(res);
    return res;
}

internal static slice<T> UnsortedList⁔<T>(/*this*/ Set<T> s) {
    var res = new slice<T>(0, len(s));
    foreach (var (key, _) in s) {
        res = append(res, key.ΔCopy());
    }
    return res;
}

internal static (T, bool) PopAny⁔<T>(/*this*/ Set<T> s) {
    foreach (var (kᴛ1, _) in s) {
        var key = kᴛ1.ΔCopy();

        s.Delete(key.ΔCopy());
        return (key, true);
    }
    T zeroValue = builtin.GoZero<T>();
    return (zeroValue, false);
}

internal static nint Len⁔<T>(/*this*/ Set<T> s) {
    return len(s);
}

} // end sets_package
