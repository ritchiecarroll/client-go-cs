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

partial struct listUnstructured /*[]any*/;

internal static nint Length⁔(/*this*/ listUnstructured l) {
    return len(l);
}

internal static Value At⁔(/*this*/ listUnstructured l, nint i) {
    return NewValueInterface(l[i]);
}

internal static partial Value AtUsing⁔(/*this*/ listUnstructured l, Allocator a, nint i) {
    return a.allocValueUnstructured().reuse(l[i]);
}

internal static bool ΔEquals⁔(/*this*/ listUnstructured l, List other) {
    return l.EqualsUsing(new heapAllocatorжAllocator(HeapAllocator), other);
}

internal static bool EqualsUsing⁔(/*this*/ listUnstructured lʗp, Allocator a, List other) {
    ref var l = ref heap(lʗp, out var Ꮡl);

    return ListEqualsUsing(a, new listUnstructuredжList(Ꮡl), other);
}

internal static partial ListRange Range⁔(/*this*/ listUnstructured l) {
    return l.RangeUsing(new heapAllocatorжAllocator(HeapAllocator));
}

internal static partial ListRange RangeUsing⁔(/*this*/ listUnstructured l, Allocator a) {
    if (len(l) == 0) {
        return new emptyRangeжListRange(EmptyRange);
    }
    var r = a.allocListUnstructuredRange();
    r.list = l;
    r.i = -1;
    return new listUnstructuredRangeжListRange(r);
}

public partial struct listUnstructuredRange {
    internal listUnstructured list;
    internal ж<valueUnstructured> vv;
    internal nint i;
}

internal static bool Next⁔(/*this*/ ref listUnstructuredRange r) {
    r.i += 1;
    return r.i < len(r.list);
}

internal static (nint index, Value value) Item⁔(/*this*/ ref listUnstructuredRange r) {
    if (r.i < 0) {
        throw panic("Item() called before first calling Next()");
    }
    if (r.i >= len(r.list)) {
        throw panic("Item() called on ListRange with no more items");
    }
    var evalᴛ1 = r.vv.reuse(r.list[r.i]);
    return (r.i, evalᴛ1);
}

} // end value_package
