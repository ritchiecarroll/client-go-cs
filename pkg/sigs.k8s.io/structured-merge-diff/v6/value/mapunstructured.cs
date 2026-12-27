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

partial class value_package {

partial struct mapUnstructuredInterface /*map[any, any]*/;

internal static partial void Set⁔(/*this*/ mapUnstructuredInterface m, @string key, Value val) {
    m[key] = val.Unstructured();
}

internal static partial (Value, bool) Get⁔(/*this*/ mapUnstructuredInterface m, @string key) {
    return m.GetUsing(new heapAllocatorжAllocator(HeapAllocator), key);
}

internal static partial (Value, bool) GetUsing⁔(/*this*/ mapUnstructuredInterface m, Allocator a, @string key) {
    var (v, ok) = m[key, ꟷ]; if (!ok) {
        return (default, false);
    } else {
        return (a.allocValueUnstructured().reuse(v), true);
    }
}

internal static bool Has⁔(/*this*/ mapUnstructuredInterface m, @string key) {
    var (_, ok) = m[key, ꟷ];
    return ok;
}

internal static void Delete⁔(/*this*/ mapUnstructuredInterface m, @string key) {
    delete(m, key);
}

internal static bool Iterate⁔(/*this*/ mapUnstructuredInterface m, Func<@string, Value, bool> fn) {
    return m.IterateUsing(new heapAllocatorжAllocator(HeapAllocator), fn);
}

internal static bool IterateUsing⁔(/*this*/ mapUnstructuredInterface m, Allocator a, Func<@string, Value, bool> fn) { GoFrame ᒐ = default; try {
    if (len(m) == 0) {
        return true;
    }
    var vv = a.allocValueUnstructured();
    defer(a.Free, vv.OrTypedNil(), ref ᒐ);
    foreach (var (k, v) in m) {
        var (ks, ok) = k._<@string>(ᐧ); if (!ok) {
            continue;
        } else {
            if (!fn(ks, vv.reuse(v))) {
                return false;
            }
        }
    }
    return true;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static nint Length⁔(/*this*/ mapUnstructuredInterface m) {
    return len(m);
}

internal static bool Empty⁔(/*this*/ mapUnstructuredInterface m) {
    return len(m) == 0;
}

internal static bool ΔEquals⁔(/*this*/ mapUnstructuredInterface m, Map other) {
    return m.EqualsUsing(new heapAllocatorжAllocator(HeapAllocator), other);
}

internal static bool EqualsUsing⁔(/*this*/ mapUnstructuredInterface m, Allocator a, Map other) { GoFrame ᒐ = default; try {
    nint lhsLength = m.Length();
    nint rhsLength = other.Length();
    if (lhsLength != rhsLength) {
        return false;
    }
    if (lhsLength == 0) {
        return true;
    }
    var vv = a.allocValueUnstructured();
    defer(a.Free, vv.OrTypedNil(), ref ᒐ);
    var mʗ1 = m;
    var vvʗ1 = vv;
    return other.IterateUsing(a, [GoFunc("mapUnstructuredInterface.EqualsUsing.func1")] (@string key, Value value) => {
        var (lhsVal, ok) = mʗ1[key, ꟷ];
        if (!ok) {
            return false;
        }
        return EqualsUsing(a, vvʗ1.reuse(lhsVal), value);
    });
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static bool Zip⁔(/*this*/ mapUnstructuredInterface m, Map other, MapTraverseOrder order, Func<@string, Value, Value, bool> fn) {
    return m.ZipUsing(new heapAllocatorжAllocator(HeapAllocator), other, order, fn);
}

internal static bool ZipUsing⁔(/*this*/ mapUnstructuredInterface m, Allocator a, Map other, MapTraverseOrder order, Func<@string, Value, Value, bool> fn) {
    return defaultMapZip(a, m, other, order, fn);
}

partial struct mapUnstructuredString /*map[@string, any]*/;

internal static partial void Set⁔(/*this*/ mapUnstructuredString m, @string key, Value val) {
    m[key] = val.Unstructured();
}

internal static partial (Value, bool) Get⁔(/*this*/ mapUnstructuredString m, @string key) {
    return m.GetUsing(new heapAllocatorжAllocator(HeapAllocator), key);
}
internal static partial (Value, bool) GetUsing⁔(/*this*/ mapUnstructuredString m, Allocator a, @string key) {
    var (v, ok) = m[key, ꟷ]; if (!ok) {
        return (default, false);
    } else {
        return (a.allocValueUnstructured().reuse(v), true);
    }
}

internal static bool Has⁔(/*this*/ mapUnstructuredString m, @string key) {
    var (_, ok) = m[key, ꟷ];
    return ok;
}

internal static void Delete⁔(/*this*/ mapUnstructuredString m, @string key) {
    delete(m, key);
}

internal static bool Iterate⁔(/*this*/ mapUnstructuredString m, Func<@string, Value, bool> fn) {
    return m.IterateUsing(new heapAllocatorжAllocator(HeapAllocator), fn);
}

internal static bool IterateUsing⁔(/*this*/ mapUnstructuredString m, Allocator a, Func<@string, Value, bool> fn) { GoFrame ᒐ = default; try {
    if (len(m) == 0) {
        return true;
    }
    var vv = a.allocValueUnstructured();
    defer(a.Free, vv.OrTypedNil(), ref ᒐ);
    foreach (var (k, v) in m) {
        if (!fn(k, vv.reuse(v))) {
            return false;
        }
    }
    return true;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static nint Length⁔(/*this*/ mapUnstructuredString m) {
    return len(m);
}

internal static bool ΔEquals⁔(/*this*/ mapUnstructuredString m, Map other) {
    return m.EqualsUsing(new heapAllocatorжAllocator(HeapAllocator), other);
}

internal static bool EqualsUsing⁔(/*this*/ mapUnstructuredString m, Allocator a, Map other) { GoFrame ᒐ = default; try {
    nint lhsLength = m.Length();
    nint rhsLength = other.Length();
    if (lhsLength != rhsLength) {
        return false;
    }
    if (lhsLength == 0) {
        return true;
    }
    var vv = a.allocValueUnstructured();
    defer(a.Free, vv.OrTypedNil(), ref ᒐ);
    var mʗ1 = m;
    var vvʗ1 = vv;
    return other.IterateUsing(a, [GoFunc("mapUnstructuredString.EqualsUsing.func1")] (@string key, Value value) => {
        var (lhsVal, ok) = mʗ1[key, ꟷ];
        if (!ok) {
            return false;
        }
        return EqualsUsing(a, vvʗ1.reuse(lhsVal), value);
    });
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static bool Zip⁔(/*this*/ mapUnstructuredString m, Map other, MapTraverseOrder order, Func<@string, Value, Value, bool> fn) {
    return m.ZipUsing(new heapAllocatorжAllocator(HeapAllocator), other, order, fn);
}

internal static bool ZipUsing⁔(/*this*/ mapUnstructuredString m, Allocator a, Map other, MapTraverseOrder order, Func<@string, Value, Value, bool> fn) {
    return defaultMapZip(a, m, other, order, fn);
}

internal static bool Empty⁔(/*this*/ mapUnstructuredString m) {
    return len(m) == 0;
}

} // end value_package
