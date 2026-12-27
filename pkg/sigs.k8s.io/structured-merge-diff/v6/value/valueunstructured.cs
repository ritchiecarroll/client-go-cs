/*
Copyright 2018 The Kubernetes Authors.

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

using fmt = fmt_package;

partial class value_package {

public static Value NewValueInterface(any v) {
    return ((Value)HeapAllocator.allocValueUnstructured().reuse(v));
}

public partial struct valueUnstructured {
    public any Value;
}

internal static Value reuse⁔(/*this*/ ж<valueUnstructured> Ꮡvi, any value) {
    ref var vi = ref Ꮡvi.DerefOrNull();

    vi.Value = value;
    return new valueUnstructuredжValue(Ꮡvi);
}

internal static bool IsMap⁔(/*this*/ valueUnstructured v) {
    if (v.Value._<map<@string, any>>(out _)) {
        return true;
    }
    if (v.Value._<map<any, any>>(out _)) {
        return true;
    }
    return false;
}

internal static Map AsMap⁔(/*this*/ valueUnstructured v) {
    return v.AsMapUsing(new heapAllocatorжAllocator(HeapAllocator));
}

internal static Map AsMapUsing⁔(/*this*/ valueUnstructured v, Allocator _) {
    if (v.Value == nil) {
        throw panic("invalid nil");
    }
    switch (v.Value.type()) {
    case map<@string, any> t: {
        return ((mapUnstructuredString)t);
    }
    case map<any, any> t: {
        return ((mapUnstructuredInterface)t);
    }}
    throw panic(fmt.Errorf("not a map: %#v"u8, v));
}

internal static bool IsList⁔(/*this*/ valueUnstructured v) {
    if (v.Value == nil) {
        return false;
    }
    var (_, ok) = v.Value._<slice<any>>(ᐧ);
    return ok;
}

internal static List AsList⁔(/*this*/ valueUnstructured v) {
    return v.AsListUsing(new heapAllocatorжAllocator(HeapAllocator));
}

internal static List AsListUsing⁔(/*this*/ valueUnstructured v, Allocator _) {
    return ((listUnstructured)(v.Value._<slice<any>>()));
}

internal static bool IsFloat⁔(/*this*/ valueUnstructured v) {
    if (v.Value == nil) {
        return false;
    } else if (v.Value._<float64>(out _)) {
        return true;
    } else if (v.Value._<float32>(out _)) {
        return true;
    }
    return false;
}

internal static float64 AsFloat⁔(/*this*/ valueUnstructured v) {
    var (f, ok) = v.Value._<float32>(ᐧ); if (ok) {
        return (float64)f;
    }
    return v.Value._<float64>();
}

internal static bool IsInt⁔(/*this*/ valueUnstructured v) {
    if (v.Value == nil) {
        return false;
    } else if (v.Value._<nint>(out _)) {
        return true;
    } else if (v.Value._<int8>(out _)) {
        return true;
    } else if (v.Value._<int16>(out _)) {
        return true;
    } else if (v.Value._<int32>(out _)) {
        return true;
    } else if (v.Value._<int64>(out _)) {
        return true;
    } else if (v.Value._<nuint>(out _)) {
        return true;
    } else if (v.Value._<uint8>(out _)) {
        return true;
    } else if (v.Value._<uint16>(out _)) {
        return true;
    } else if (v.Value._<uint32>(out _)) {
        return true;
    }
    return false;
}

internal static int64 AsInt⁔(/*this*/ valueUnstructured v) {
    var (i, ok) = v.Value._<nint>(ᐧ); if (ok) {
        return (int64)i;
    } else if (v.Value._<int8>(out var iΔ1)) {
        return (int64)iΔ1;
    } else if (v.Value._<int16>(out var iΔ2)) {
        return (int64)iΔ2;
    } else if (v.Value._<int32>(out var iΔ3)) {
        return (int64)iΔ3;
    } else if (v.Value._<nuint>(out var iΔ4)) {
        return (int64)iΔ4;
    } else if (v.Value._<uint8>(out var iΔ5)) {
        return (int64)iΔ5;
    } else if (v.Value._<uint16>(out var iΔ6)) {
        return (int64)iΔ6;
    } else if (v.Value._<uint32>(out var iΔ7)) {
        return (int64)iΔ7;
    }
    return v.Value._<int64>();
}

internal static bool IsString⁔(/*this*/ valueUnstructured v) {
    if (v.Value == nil) {
        return false;
    }
    var (_, ok) = v.Value._<@string>(ᐧ);
    return ok;
}

internal static @string AsString⁔(/*this*/ valueUnstructured v) {
    return v.Value._<@string>();
}

internal static bool IsBool⁔(/*this*/ valueUnstructured v) {
    if (v.Value == nil) {
        return false;
    }
    var (_, ok) = v.Value._<bool>(ᐧ);
    return ok;
}

internal static bool AsBool⁔(/*this*/ valueUnstructured v) {
    return v.Value._<bool>();
}

internal static bool IsNull⁔(/*this*/ valueUnstructured v) {
    return v.Value == nil;
}

internal static any Unstructured⁔(/*this*/ valueUnstructured v) {
    return v.Value;
}

} // end value_package
