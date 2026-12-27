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

partial class value_package {

partial interface Map {
    void Set(@string key, Value val);
    (Value, bool) Get(@string key);
    (Value, bool) GetUsing(Allocator a, @string key);
    bool Has(@string key);
    void Delete(@string key);
    bool ΔEquals(Map other);
    bool EqualsUsing(Allocator a, Map other);
    bool Iterate(Func<@string, Value, bool> _);
    bool IterateUsing(Allocator _Δp0, Func<@string, Value, bool> _Δp1);
    nint Length();
    bool Empty();
    bool Zip(Map other, MapTraverseOrder order, Func<@string, Value, Value, bool> fn);
    bool ZipUsing(Allocator a, Map other, MapTraverseOrder order, Func<@string, Value, Value, bool> fn);
}

partial struct MapTraverseOrder /*num:nint*/;

public static UntypedInt Unordered => iota;
public static UntypedInt LexicalKeyOrder => 1;

public static bool MapZip(Map lhs, Map rhs, MapTraverseOrder order, Func<@string, Value, Value, bool> fn) {
    return MapZipUsing(new heapAllocatorжAllocator(HeapAllocator), lhs, rhs, order, fn);
}

public static bool MapZipUsing(Allocator a, Map lhs, Map rhs, MapTraverseOrder order, Func<@string, Value, Value, bool> fn) {
    if (lhs != nil) {
        return lhs.ZipUsing(a, rhs, order, fn);
    }
    if (rhs != nil) {
        return rhs.ZipUsing(a, lhs, order, [GoFunc("MapZipUsing.func1")] (@string key, Value rhsΔ1, Value lhsΔ1) => fn(key, lhsΔ1, rhsΔ1));
    }
    return true;
}

internal static bool defaultMapZip(Allocator a, Map lhs, Map rhs, MapTraverseOrder order, Func<@string, Value, Value, bool> fn) {
    switch (order) {
    case var ᴛ when ᴛ == Unordered: {
        return unorderedMapZip(a, lhs, rhs, fn);
    }
    case var ᴛ when ᴛ == LexicalKeyOrder: {
        return lexicalKeyOrderedMapZip(a, lhs, rhs, fn);
    }
    default: {
        throw panic("Unsupported map order");
        break;
    }}

}

internal static bool unorderedMapZip(Allocator a, Map lhs, Map rhs, Func<@string, Value, Value, bool> fn) {
    if ((lhs == nil || lhs.Empty()) && (rhs == nil || rhs.Empty())) {
        return true;
    }

    if (lhs != nil) {
        var ok = lhs.IterateUsing(a, [GoFunc("unorderedMapZip.func1")] (@string key, Value lhsValue) => { GoFrame ᒐ = default; try {
            Value rhsValue = default;
            if (rhs != nil) {
                {
                    var (item, okΔ1) = rhs.GetUsing(a, key); if (okΔ1) {
                        rhsValue = item;
                        defer(a.Free, rhsValue, ref ᒐ);
                    }
                }
            }
            return fn(key, lhsValue, rhsValue);
        } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } });
        if (!ok) {
            return false;
        }
    }
    if (rhs != nil) {
        return rhs.IterateUsing(a, [GoFunc("unorderedMapZip.func2")] (@string key, Value rhsValue) => {
            if (lhs == nil || !lhs.Has(key)) {
                return fn(key, default, rhsValue);
            }
            return true;
        });
    }
    return true;
}

internal static bool lexicalKeyOrderedMapZip(Allocator a, Map lhs, Map rhs, Func<@string, Value, Value, bool> fn) {
    nint lhsLength = default, rhsLength = default;
    nint orderedLength = default;
    if (lhs != nil) {
        lhsLength = lhs.Length();
        orderedLength = lhsLength;
    }
    if (rhs != nil) {
        rhsLength = rhs.Length();
        if (rhsLength > orderedLength) {
            orderedLength = rhsLength;
        }
    }
    if (lhsLength == 0 && rhsLength == 0) {
        return true;
    }

    ref var ordered = ref heap<slice<@string>>(new slice<@string>(0, orderedLength), out var Ꮡordered);
    if (lhs != nil) {
        lhs.IterateUsing(a, [GoFunc("lexicalKeyOrderedMapZip.func1")] (@string key, Value _Δp1) => {
            Ꮡordered.ValueSlot = append(Ꮡordered.ValueSlot, key);
            return true;
        });
    }
    if (rhs != nil) {
        rhs.IterateUsing(a, [GoFunc("lexicalKeyOrderedMapZip.func2")] (@string key, Value _Δp1) => {
            if (lhs == nil || !lhs.Has(key)) {
                Ꮡordered.ValueSlot = append(Ꮡordered.ValueSlot, key);
            }
            return true;
        });
    }
    sort.Strings(ordered);
    foreach (var (_, key) in range(ordered)) {
        Value litem = default, ritem = default;
        if (lhs != nil) {
            (litem, _) = lhs.GetUsing(a, key);
        }
        if (rhs != nil) {
            (ritem, _) = rhs.GetUsing(a, key);
        }
        var ok = fn(key, litem, ritem);
        if (litem != nil) {
            a.Free(litem);
        }
        if (ritem != nil) {
            a.Free(ritem);
        }
        if (!ok) {
            return false;
        }
    }
    return true;
}

public static bool MapLess(Map lhs, Map rhs) {
    return MapCompare(lhs, rhs) == -1;
}

public static nint MapCompare(Map lhs, Map rhs) {
    return MapCompareUsing(new heapAllocatorжAllocator(HeapAllocator), lhs, rhs);
}

public static nint MapCompareUsing(Allocator a, Map lhs, Map rhs) {
    nint c = 0;
    nint llength = default, rlength = default;
    if (lhs != nil) {
        llength = lhs.Length();
    }
    if (rhs != nil) {
        rlength = rhs.Length();
    }
    if (llength == 0 && rlength == 0) {
        return 0;
    }
    nint i = 0;
    MapZipUsing(a, lhs, rhs, LexicalKeyOrder, [GoFunc("MapCompareUsing.func1")] (@string key, Value lhsΔ1, Value rhsΔ1) => {
        switch (ᐧ) {
        case {} when i == llength: {
            c = -1;
            break;
        }
        case {} when i == rlength: {
            c = 1;
            break;
        }
        case {} when lhsΔ1 == nil: {
            c = 1;
            break;
        }
        case {} when rhsΔ1 == nil: {
            c = -1;
            break;
        }
        default: {
            c = CompareUsing(a, lhsΔ1, rhsΔ1);
            break;
        }}

        i++;
        return c == 0;
    });
    return c;
}

public static bool MapEquals(Map lhs, Map rhs) {
    return MapEqualsUsing(new heapAllocatorжAllocator(HeapAllocator), lhs, rhs);
}

public static bool MapEqualsUsing(Allocator a, Map lhs, Map rhs) {
    if (lhs == nil && rhs == nil) {
        return true;
    }
    if (lhs == nil || rhs == nil) {
        return false;
    }
    if (lhs.Length() != rhs.Length()) {
        return false;
    }
    return MapZipUsing(a, lhs, rhs, Unordered, [GoFunc("MapEqualsUsing.func1")] (@string key, Value lhsΔ1, Value rhsΔ1) => {
        if (lhsΔ1 == nil || rhsΔ1 == nil) {
            return false;
        }
        return EqualsUsing(a, lhsΔ1, rhsΔ1);
    });
}

} // end value_package
