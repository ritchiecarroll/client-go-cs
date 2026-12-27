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

partial interface List {
    nint Length();
    Value At(nint _);
    Value AtUsing(Allocator _Δp0, nint _Δp1);
    ListRange Range();
    ListRange RangeUsing(Allocator _);
    bool ΔEquals(List _);
    bool EqualsUsing(Allocator _Δp0, List _Δp1);
}

partial interface ListRange {
    bool Next();
    (nint index, Value value) Item();
}

public static ж<emptyRange> EmptyRange = Ꮡ(new emptyRange());

public partial struct emptyRange {
}

internal static bool Next⁔(/*this*/ ref emptyRange _) {
    return false;
}

internal static (nint index, Value value) Item⁔(/*this*/ ref emptyRange _) {
    throw panic("Item called on empty ListRange");
}

public static bool ListEquals(List lhs, List rhs) {
    return ListEqualsUsing(new heapAllocatorжAllocator(HeapAllocator), lhs, rhs);
}

public static bool ListEqualsUsing(Allocator a, List lhs, List rhs) { GoFrame ᒐ = default; try {
    if (lhs.Length() != rhs.Length()) {
        return false;
    }

    var lhsRange = lhs.RangeUsing(a);
    defer(a.Free, lhsRange, ref ᒐ);
    var rhsRange = rhs.RangeUsing(a);
    defer(a.Free, rhsRange, ref ᒐ);

    while (lhsRange.Next() && rhsRange.Next()) {
        var (_, lv) = lhsRange.Item();
        var (_, rv) = rhsRange.Item();
        if (!EqualsUsing(a, lv, rv)) {
            return false;
        }
    }
    return true;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static bool ListLess(List lhs, List rhs) {
    return ListCompare(lhs, rhs) == -1;
}

public static nint ListCompare(List lhs, List rhs) {
    return ListCompareUsing(new heapAllocatorжAllocator(HeapAllocator), lhs, rhs);
}

public static nint ListCompareUsing(Allocator a, List lhs, List rhs) { GoFrame ᒐ = default; try {
    var lhsRange = lhs.RangeUsing(a);
    defer(a.Free, lhsRange, ref ᒐ);
    var rhsRange = rhs.RangeUsing(a);
    defer(a.Free, rhsRange, ref ᒐ);

    for (;;) {
        var lhsOk = lhsRange.Next();
        var rhsOk = rhsRange.Next();
        if (!lhsOk && !rhsOk) {
            return 0;
        }
        if (!lhsOk) {
            return -1;
        }
        if (!rhsOk) {
            return 1;
        }
        var (_, lv) = lhsRange.Item();
        var (_, rv) = rhsRange.Item();
        nint c = CompareUsing(a, lv, rv); if (c != 0) {
            return c;
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end value_package
