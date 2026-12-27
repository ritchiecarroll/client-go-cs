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

global using reflectType = nint;

namespace go.sigs.k8s.io.structured_merge_diff.v6;

using base64 = encoding.base64_package;
using fmt = fmt_package;
using reflect = reflect_package;
using encoding;

partial class value_package {

public static (Value, error) NewValueReflect(any value) {
    if (value == nil) {
        return (NewValueInterface(default), default);
    }
    var v = reflect.ValueOf(value);
    if (v.Kind() != reflect.Ptr) {
        return (default, fmt.Errorf("value provided to NewValueReflect must be a pointer"u8));
    }
    return wrapValueReflect(v, nil, nil);
}

internal static (Value, error) wrapValueReflect(reflect.Value value, ж<reflect.Value> parentMap, ж<reflect.Value> parentMapKey) {
    var val = HeapAllocator.allocValueReflect();
    return val.reuse(value, nil, parentMap, parentMapKey);
}

internal static Value mustWrapValueReflect(reflect.Value value, ж<reflect.Value> parentMap, ж<reflect.Value> parentMapKey) {
    var (v, err) = wrapValueReflect(value, parentMap, parentMapKey);
    if (err != nil) {
        throw panic(err);
    }
    return v;
}

internal static reflect.Type nilType;
internal static void initᴛnilType() { nilType = reflect.TypeOf(Ꮡ(new EmptyStruct())); }

internal static (Value, error) reuse⁔(/*this*/ ж<valueReflect> Ꮡr, reflect.Value value, ж<TypeReflectCacheEntry> ᏑcacheEntry, ж<reflect.Value> parentMap, ж<reflect.Value> parentMapKey) {
    ref var r = ref Ꮡr.DerefOrNull();
    ref var cacheEntry = ref ᏑcacheEntry.DerefOrNull();

    if (ᏑcacheEntry == nil) {
        ᏑcacheEntry = TypeReflectEntryOf(value.Type()); cacheEntry = ref ᏑcacheEntry.DerefOrNull();
    }
    if (ᏑcacheEntry.CanConvertToUnstructured()) {
        var (u, err) = ᏑcacheEntry.ToUnstructured(value);
        if (err != nil) {
            return (default, err);
        }
        if (u == nil) {
            value = reflect.Zero(nilType);
        } else {
            value = reflect.ValueOf(u);
        }
    }
    r.Value = dereference(value);
    r.ParentMap = parentMap;
    r.ParentMapKey = parentMapKey;
    r.kind = kind(r.Value);
    return (new valueReflectжValue(Ꮡr), default);
}

internal static Value mustReuse⁔(/*this*/ ж<valueReflect> Ꮡr, reflect.Value value, ж<TypeReflectCacheEntry> cacheEntry, ж<reflect.Value> parentMap, ж<reflect.Value> parentMapKey) {
    var (v, err) = Ꮡr.reuse(value, cacheEntry, parentMap, parentMapKey);
    if (err != nil) {
        throw panic(err);
    }
    return v;
}

internal static reflect.Value dereference(reflect.Value val) {
    reflect.Kind kind = val.Kind();
    if ((kind == reflect.Interface || kind == reflect.Ptr) && !safeIsNil(val)) {
        return val.Elem();
    }
    return val;
}

public partial struct valueReflect {
    public ж<reflect.Value> ParentMap;
    public ж<reflect.Value> ParentMapKey;
    public reflect.Value Value;
    internal reflectType kind;
}

internal static bool IsMap⁔(/*this*/ valueReflect r) {
    return r.kind == mapType || r.kind == structMapType;
}

internal static bool IsList⁔(/*this*/ valueReflect r) {
    return r.kind == listType;
}

internal static bool IsBool⁔(/*this*/ valueReflect r) {
    return r.kind == boolType;
}

internal static bool IsInt⁔(/*this*/ valueReflect r) {
    return r.kind == intType || r.kind == uintType;
}

internal static bool IsFloat⁔(/*this*/ valueReflect r) {
    return r.kind == floatType;
}

internal static bool IsString⁔(/*this*/ valueReflect r) {
    return r.kind == stringType || r.kind == byteStringType;
}

internal static bool IsNull⁔(/*this*/ valueReflect r) {
    return r.kind == nullType;
}

internal static UntypedInt mapType => iota;
internal static UntypedInt structMapType => 1;
internal static UntypedInt listType => 2;
internal static UntypedInt intType => 3;
internal static UntypedInt uintType => 4;
internal static UntypedInt floatType => 5;
internal static UntypedInt stringType => 6;
internal static UntypedInt byteStringType => 7;
internal static UntypedInt boolType => 8;
internal static UntypedInt nullType => 9;

internal static reflectType kind(reflect.Value v) {
    var typ = v.Type();
    reflect.Kind rk = typ.Kind();
    switch (rk) {
    case var ᴛ when ᴛ == reflect.Map: {
        if (v.IsNil()) {
            return nullType;
        }
        return mapType;
    }
    case var ᴛ when ᴛ == reflect.Struct: {
        return structMapType;
    }
    case var ᴛ when ᴛ == reflect.Int || ᴛ == reflect.Int64 || ᴛ == reflect.Int32 || ᴛ == reflect.Int16 || ᴛ == reflect.Int8: {
        return intType;
    }
    case var ᴛ when ᴛ == reflect.Uint || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint8: {
        return uintType;
    }
    case var ᴛ when ᴛ == reflect.Float64 || ᴛ == reflect.Float32: {
        return floatType;
    }
    case var ᴛ when ᴛ == reflect.String: {
        return stringType;
    }
    case var ᴛ when ᴛ == reflect.Bool: {
        return boolType;
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        if (v.IsNil()) {
            return nullType;
        }
        reflect.Kind elemKind = typ.Elem().Kind();
        if (elemKind == reflect.Uint8) {
            return byteStringType;
        }
        return listType;
    }
    case var ᴛ when ᴛ == reflect.Chan || ᴛ == reflect.Func || ᴛ == reflect.Ptr || ᴛ == reflect.UnsafePointer || ᴛ == reflect.Interface: {
        if (v.IsNil()) {
            return nullType;
        }
        throw panic(fmt.Sprintf("unsupported type: %v"u8, v.Type()));
        break;
    }
    default: {
        throw panic(fmt.Sprintf("unsupported type: %v"u8, v.Type()));
        break;
    }}

}

internal static bool safeIsNil(reflect.Value v) {
    reflect.Kind k = v.Kind();
    switch (k) {
    case var ᴛ when ᴛ == reflect.Chan || ᴛ == reflect.Func || ᴛ == reflect.Map || ᴛ == reflect.Ptr || ᴛ == reflect.UnsafePointer || ᴛ == reflect.Interface || ᴛ == reflect.Slice: {
        return v.IsNil();
    }}

    return false;
}

internal static Map AsMap⁔(/*this*/ valueReflect r) {
    return r.AsMapUsing(new heapAllocatorжAllocator(HeapAllocator));
}

internal static Map AsMapUsing⁔(/*this*/ valueReflect r, Allocator a) {
    switch (r.kind) {
    case var ᴛ when ᴛ == structMapType: {
        var v = a.allocStructReflect();
        v.valueReflect = r;
        return new structReflectжMap(v);
    }
    case var ᴛ when ᴛ == mapType: {
        var v = a.allocMapReflect();
        v.valueReflect = r;
        return new mapReflectжMap(v);
    }
    default: {
        throw panic("value is not a map or struct");
        break;
    }}

}

internal static partial List AsList⁔(/*this*/ valueReflect r) {
    return r.AsListUsing(new heapAllocatorжAllocator(HeapAllocator));
}

internal static partial List AsListUsing⁔(/*this*/ valueReflect r, Allocator a) {
    if (r.IsList()) {
        var v = a.allocListReflect();
        v.Value.Value = r.Value;
        return new listReflectжList(v);
    }
    throw panic("value is not a list");
}

internal static bool AsBool⁔(/*this*/ valueReflect r) {
    if (r.IsBool()) {
        return r.Value.Bool();
    }
    throw panic("value is not a bool");
}

internal static int64 AsInt⁔(/*this*/ valueReflect r) {
    if (r.kind == intType) {
        return r.Value.Int();
    }
    if (r.kind == uintType) {
        return (int64)r.Value.Uint();
    }

    throw panic("value is not an int");
}

internal static float64 AsFloat⁔(/*this*/ valueReflect r) {
    if (r.IsFloat()) {
        return r.Value.Float();
    }
    throw panic("value is not a float");
}

internal static @string AsString⁔(/*this*/ valueReflect r) {
    switch (r.kind) {
    case var ᴛ when ᴛ == stringType: {
        return r.Value.String();
    }
    case var ᴛ when ᴛ == byteStringType: {
        var evalᴛ1 = r.Value.Bytes();
        return base64.StdEncoding.EncodeToString(evalᴛ1);
    }}

    throw panic("value is not a string");
}

internal static any Unstructured⁔(/*this*/ valueReflect r) {
    var val = r.Value;
    switch (ᐧ) {
    case {} when r.IsNull(): {
        return default;
    }
    case {} when val.Kind() == reflect.Struct: {
        return new structReflect(r).Unstructured();
    }
    case {} when val.Kind() == reflect.Map: {
        return new mapReflect(valueReflect: r).Unstructured();
    }
    case {} when r.IsList(): {
        return new listReflect(r.Value).Unstructured();
    }
    case {} when r.IsString(): {
        return r.AsString();
    }
    case {} when r.IsInt(): {
        return r.AsInt();
    }
    case {} when r.IsBool(): {
        return r.AsBool();
    }
    case {} when r.IsFloat(): {
        return r.AsFloat();
    }
    default: {
        throw panic(fmt.Sprintf("value of type %s is not a supported by value reflector"u8, val.Type()));
        break;
    }}

}

} // end value_package
