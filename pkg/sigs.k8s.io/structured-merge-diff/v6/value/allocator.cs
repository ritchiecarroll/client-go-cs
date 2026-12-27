/*
Copyright 2020 The Kubernetes Authors.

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

partial interface Allocator {
    void Free(any _);
    ж<valueUnstructured> allocValueUnstructured();
    ж<listUnstructuredRange> allocListUnstructuredRange();
    ж<valueReflect> allocValueReflect();
    ж<mapReflect> allocMapReflect();
    ж<structReflect> allocStructReflect();
    ж<listReflect> allocListReflect();
    ж<listReflectRange> allocListReflectRange();
}

public static ж<heapAllocator> HeapAllocator = Ꮡ(new heapAllocator());

public partial struct heapAllocator {
}

internal static ж<valueUnstructured> allocValueUnstructured⁔(/*this*/ ref heapAllocator p) {
    return Ꮡ(new valueUnstructured());
}

internal static ж<listUnstructuredRange> allocListUnstructuredRange⁔(/*this*/ ref heapAllocator p) {
    return Ꮡ(new listUnstructuredRange(vv: Ꮡ(new valueUnstructured())));
}

internal static ж<valueReflect> allocValueReflect⁔(/*this*/ ref heapAllocator p) {
    return Ꮡ(new valueReflect());
}

internal static ж<structReflect> allocStructReflect⁔(/*this*/ ref heapAllocator p) {
    return Ꮡ(new structReflect());
}

internal static ж<mapReflect> allocMapReflect⁔(/*this*/ ref heapAllocator p) {
    return Ꮡ(new mapReflect());
}

internal static ж<listReflect> allocListReflect⁔(/*this*/ ref heapAllocator p) {
    return Ꮡ(new listReflect());
}

internal static ж<listReflectRange> allocListReflectRange⁔(/*this*/ ref heapAllocator p) {
    return Ꮡ(new listReflectRange(vr: Ꮡ(new valueReflect())));
}

internal static void Free⁔(/*this*/ ref heapAllocator p, any _) { }

public static Allocator NewFreelistAllocator() {
    return new freelistAllocatorжAllocator(Ꮡ(new freelistAllocator(
        valueUnstructured: Ꮡ(new freelist<ж<valueUnstructured>>(@new: [GoFunc("NewFreelistAllocator.func1")] () => Ꮡ(new valueUnstructured())
        )),
        listUnstructuredRange: Ꮡ(new freelist<ж<listUnstructuredRange>>(@new: [GoFunc("NewFreelistAllocator.func2")] () => Ꮡ(new listUnstructuredRange(vv: Ꮡ(new valueUnstructured())))
        )),
        valueReflect: Ꮡ(new freelist<ж<valueReflect>>(@new: [GoFunc("NewFreelistAllocator.func3")] () => Ꮡ(new valueReflect())
        )),
        mapReflect: Ꮡ(new freelist<ж<mapReflect>>(@new: [GoFunc("NewFreelistAllocator.func4")] () => Ꮡ(new mapReflect())
        )),
        structReflect: Ꮡ(new freelist<ж<structReflect>>(@new: [GoFunc("NewFreelistAllocator.func5")] () => Ꮡ(new structReflect())
        )),
        listReflect: Ꮡ(new freelist<ж<listReflect>>(@new: [GoFunc("NewFreelistAllocator.func6")] () => Ꮡ(new listReflect())
        )),
        listReflectRange: Ꮡ(new freelist<ж<listReflectRange>>(@new: [GoFunc("NewFreelistAllocator.func7")] () => Ꮡ(new listReflectRange(vr: Ꮡ(new valueReflect())))
        ))
    )));
}

internal static UntypedInt freelistMaxSize => 1000;

partial struct freelistAllocator {
    internal ж<freelist<ж<valueUnstructured>>> valueUnstructured;
    internal ж<freelist<ж<listUnstructuredRange>>> listUnstructuredRange;
    internal ж<freelist<ж<valueReflect>>> valueReflect;
    internal ж<freelist<ж<mapReflect>>> mapReflect;
    internal ж<freelist<ж<structReflect>>> structReflect;
    internal ж<freelist<ж<listReflect>>> listReflect;
    internal ж<freelist<ж<listReflectRange>>> listReflectRange;
}

partial struct freelist<T> {
    internal slice<T> list;
    internal Func<T> @new;
}

internal static partial T allocate⁔<T>(/*this*/ ref freelist<T> f) {
    T w2 = builtin.GoZero<T>();
    nint n = len(f.list); if (n > 0) {
        (w2, f.list) = (f.list[n - 1].ΔCopy(), f.list.slice(0, n - 1));
    } else {
        w2 = f.@new();
    }
    return w2;
}

internal static void free⁔<T>(/*this*/ ref freelist<T> f, T v) {
    if (len(f.list) < freelistMaxSize) {
        f.list = append(f.list, v.ΔCopy());
    }
}

internal static void Free⁔(/*this*/ ref freelistAllocator w, any value) {
    switch (value.type()) {
    case ж<valueUnstructured> v: {
        v.Value.Value = default;
        w.valueUnstructured.free(v);
        break;
    }
    case ж<listUnstructuredRange> v: {
        v.list = default;
        v.vv.Value.Value = default;
        w.listUnstructuredRange.free(v);
        break;
    }
    case ж<valueReflect> v: {
        v.ParentMap = default;
        v.ParentMapKey = default;
        v.Value.Value = new reflect.Value();
        w.valueReflect.free(v);
        break;
    }
    case ж<mapReflect> v: {
        v.valueReflect.ParentMap = default;
        v.valueReflect.ParentMapKey = default;
        v.valueReflect.Value = new reflect.Value();
        w.mapReflect.free(v);
        break;
    }
    case ж<structReflect> v: {
        v.valueReflect.ParentMap = default;
        v.valueReflect.ParentMapKey = default;
        v.valueReflect.Value = new reflect.Value();
        w.structReflect.free(v);
        break;
    }
    case ж<listReflect> v: {
        v.Value.Value = new reflect.Value();
        w.listReflect.free(v);
        break;
    }
    case ж<listReflectRange> v: {
        v.list = new reflect.Value();
        v.vr.ParentMap = default;
        v.vr.ParentMapKey = default;
        v.vr.Value.Value = new reflect.Value();
        v.entry = default;
        w.listReflectRange.free(v);
        break;
    }}
}

internal static ж<valueUnstructured> allocValueUnstructured⁔(/*this*/ ref freelistAllocator w) {
    return w.valueUnstructured.allocate();
}

internal static ж<listUnstructuredRange> allocListUnstructuredRange⁔(/*this*/ ref freelistAllocator w) {
    return w.listUnstructuredRange.allocate();
}

internal static ж<valueReflect> allocValueReflect⁔(/*this*/ ref freelistAllocator w) {
    return w.valueReflect.allocate();
}

internal static ж<structReflect> allocStructReflect⁔(/*this*/ ref freelistAllocator w) {
    return w.structReflect.allocate();
}

internal static ж<mapReflect> allocMapReflect⁔(/*this*/ ref freelistAllocator w) {
    return w.mapReflect.allocate();
}

internal static ж<listReflect> allocListReflect⁔(/*this*/ ref freelistAllocator w) {
    return w.listReflect.allocate();
}

internal static ж<listReflectRange> allocListReflectRange⁔(/*this*/ ref freelistAllocator w) {
    return w.listReflectRange.allocate();
}

} // end value_package
