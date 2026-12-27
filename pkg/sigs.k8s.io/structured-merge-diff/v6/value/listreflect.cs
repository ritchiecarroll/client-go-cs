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

using reflect = reflect_package;

partial class value_package {

public partial struct listReflect {
    public reflect.Value Value;
}

internal static nint Length⁔(/*this*/ listReflect r) {
    var val = r.Value;
    return val.Len();
}

internal static Value At⁔(/*this*/ listReflect r, nint i) {
    var val = r.Value;
    return mustWrapValueReflect(val.Index(i), nil, nil);
}

internal static partial Value AtUsing⁔(/*this*/ listReflect r, Allocator a, nint i) {
    var val = r.Value;
    return a.allocValueReflect().mustReuse(val.Index(i), nil, nil, nil);
}

internal static any Unstructured⁔(/*this*/ listReflect r) {
    nint l = r.Length();
    var result = new slice<any>(l);
    for (nint i = 0; i < l; i++) {
        result[i] = r.At(i).Unstructured();
    }
    return result;
}

internal static partial ListRange Range⁔(/*this*/ listReflect r) {
    return r.RangeUsing(new heapAllocatorжAllocator(HeapAllocator));
}

internal static partial ListRange RangeUsing⁔(/*this*/ listReflect r, Allocator a) {
    nint length = r.Value.Len();
    if (length == 0) {
        return new emptyRangeжListRange(EmptyRange);
    }
    var rr = a.allocListReflectRange();
    rr.list = r.Value;
    rr.i = -1;
    rr.entry = TypeReflectEntryOf(r.Value.Type().Elem());
    return new listReflectRangeжListRange(rr);
}

internal static bool ΔEquals⁔(/*this*/ listReflect r, List other) {
    return r.EqualsUsing(new heapAllocatorжAllocator(HeapAllocator), other);
}
internal static bool EqualsUsing⁔(/*this*/ listReflect rʗp, Allocator a, List other) {
    ref var r = ref heap(rʗp, out var Ꮡr);

    var (otherReflectList, ok) = other._<ж<listReflect>>(ᐧ); if (ok) {
        return reflect.DeepEqual(r.Value.Interface(), (~otherReflectList).Value.Interface());
    }
    return ListEqualsUsing(a, new listReflectжList(Ꮡr), other);
}

public partial struct listReflectRange {
    internal reflect.Value list;
    internal ж<valueReflect> vr;
    internal nint i;
    internal ж<TypeReflectCacheEntry> entry;
}

internal static bool Next⁔(/*this*/ ref listReflectRange r) {
    r.i += 1;
    var evalᴛ1 = r.list.Len();
    return r.i < evalᴛ1;
}

internal static (nint index, Value value) Item⁔(/*this*/ ref listReflectRange r) {
    if (r.i < 0) {
        throw panic("Item() called before first calling Next()");
    }
    var evalᴛ1 = r.list.Len();
    if (r.i >= evalᴛ1) {
        throw panic("Item() called on ListRange with no more items");
    }
    var v = r.list.Index(r.i);
    var evalᴛ2 = r.vr.mustReuse(v, r.entry, nil, nil);
    return (r.i, evalᴛ2);
}

} // end value_package
