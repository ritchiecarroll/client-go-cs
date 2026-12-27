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

using fmt = fmt_package;
using reflect = reflect_package;

partial class value_package {

public partial struct structReflect {
    /*embed*/ internal valueReflect valueReflect;
}

internal static nint Length⁔(/*this*/ structReflect r) {
    nint i = 0;
    eachStructField(r.Value, [GoFunc("structReflect.Length.func1")] (ж<TypeReflectCacheEntry> _, @string s, reflect.Value value) => {
        i++;
        return true;
    });
    return i;
}

internal static bool Empty⁔(/*this*/ structReflect r) {
    return eachStructField(r.Value, [GoFunc("structReflect.Empty.func1")] (ж<TypeReflectCacheEntry> _, @string s, reflect.Value value) => false);
}

internal static partial (Value, bool) Get⁔(/*this*/ structReflect r, @string key) {
    return r.GetUsing(new heapAllocatorжAllocator(HeapAllocator), key);
}

internal static partial (Value, bool) GetUsing⁔(/*this*/ structReflect r, Allocator a, @string key) {
    var (val, ok) = r.findJsonNameField(key); if (ok) {
        return (a.allocValueReflect().mustReuse(val, nil, nil, nil), true);
    }
    return (default, false);
}

internal static bool Has⁔(/*this*/ structReflect r, @string key) {
    var (_, ok) = r.findJsonNameField(key);
    return ok;
}

internal static partial void Set⁔(/*this*/ structReflect r, @string key, Value val) {
    var (fieldEntry, ok) = TypeReflectEntryOf(r.Value.Type()).Fields()[key, ꟷ];
    if (!ok) {
        throw panic(fmt.Sprintf("key %s may not be set on struct %T: field does not exist"u8, key, r.Value.Interface()));
    }
    var oldVal = fieldEntry.GetFrom(r.Value);
    var newVal = reflect.ValueOf(val.Unstructured());
    r.update(fieldEntry, key, oldVal, newVal);
}

internal static void Delete⁔(/*this*/ structReflect r, @string key) {
    var (fieldEntry, ok) = TypeReflectEntryOf(r.Value.Type()).Fields()[key, ꟷ];
    if (!ok) {
        throw panic(fmt.Sprintf("key %s may not be deleted on struct %T: field does not exist"u8, key, r.Value.Interface()));
    }
    var oldVal = fieldEntry.GetFrom(r.Value);
    if (oldVal.Kind() != reflect.Ptr && !fieldEntry.isOmitEmpty) {
        throw panic(fmt.Sprintf("key %s may not be deleted on struct: %T: value is neither a pointer nor an omitempty field"u8, key, r.Value.Interface()));
    }
    r.update(fieldEntry, key, oldVal, reflect.Zero(oldVal.Type()));
}

internal static void update⁔(/*this*/ structReflect r, ж<FieldCacheEntry> ᏑfieldEntry, @string key, reflect.Value oldVal, reflect.Value newVal) {
    ref var fieldEntry = ref ᏑfieldEntry.DerefOrNull();

    if (oldVal.CanSet()) {
        oldVal.Set(newVal);
        return;
    }

    if (r.ParentMap != nil) {
        if (r.ParentMapKey == nil) {
            throw panic("ParentMapKey must not be nil if ParentMap is not nil");
        }
        var replacement = reflect.New(r.Value.Type()).Elem();
        fieldEntry.GetFrom(replacement).Set(newVal);
        (~r.ParentMap).SetMapIndex(r.ParentMapKey.Value, replacement);
        return;
    }

    throw panic(fmt.Sprintf("key %s may not be modified on struct: %T: struct is not settable"u8, key, r.Value.Interface()));
}

internal static bool Iterate⁔(/*this*/ structReflect r, Func<@string, Value, bool> fn) {
    return r.IterateUsing(new heapAllocatorжAllocator(HeapAllocator), fn);
}

internal static bool IterateUsing⁔(/*this*/ structReflect r, Allocator a, Func<@string, Value, bool> fn) { GoFrame ᒐ = default; try {
    var vr = a.allocValueReflect();
    defer(a.Free, vr.OrTypedNil(), ref ᒐ);
    var vrʗ1 = vr;
    return eachStructField(r.Value, [GoFunc("structReflect.IterateUsing.func1")] (ж<TypeReflectCacheEntry> e, @string s, reflect.Value value) => fn(s, vrʗ1.mustReuse(value, e, nil, nil)));
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static bool eachStructField(reflect.Value structVal, Func<ж<TypeReflectCacheEntry>, @string, reflect.Value, bool> fn) {
    foreach (var (_, fieldCacheEntry) in range(TypeReflectEntryOf(structVal.Type()).OrderedFields())) {
        var fieldVal = fieldCacheEntry.GetFrom(structVal);
        if (fieldCacheEntry.CanOmit(fieldVal)) {
            continue;
        }
        var ok = fn(fieldCacheEntry.TypeEntry, fieldCacheEntry.JsonName, fieldVal);
        if (!ok) {
            return false;
        }
    }
    return true;
}

internal static any Unstructured⁔(/*this*/ structReflect r) {
    var result = new map<@string, any>(r.Value.NumField());
    var resultʗ1 = result;
    r.Iterate([GoFunc("structReflect.Unstructured.func1")] (@string s, Value value) => {
        resultʗ1[s] = value.Unstructured();
        return true;
    });
    return result;
}

internal static bool ΔEquals⁔(/*this*/ structReflect r, Map m) {
    return r.EqualsUsing(new heapAllocatorжAllocator(HeapAllocator), m);
}

internal static bool EqualsUsing⁔(/*this*/ structReflect rʗp, Allocator a, Map m) {
    ref var r = ref heap(rʗp, out var Ꮡr);

    return MapEqualsUsing(a, new structReflectжMap(Ꮡr), m);
}

internal static (reflect.Value, bool) findJsonNameFieldAndNotEmpty⁔(/*this*/ structReflect r, @string jsonName) {
    var (structCacheEntry, ok) = TypeReflectEntryOf(r.Value.Type()).Fields()[jsonName, ꟷ];
    if (!ok) {
        return (new reflect.Value(), false);
    }
    var fieldVal = structCacheEntry.GetFrom(r.Value);
    return (fieldVal, !structCacheEntry.CanOmit(fieldVal));
}

internal static (reflect.Value val, bool ok) findJsonNameField⁔(/*this*/ structReflect r, @string jsonName) {
    bool ok = default;

    (var structCacheEntry, ok) = TypeReflectEntryOf(r.Value.Type()).Fields()[jsonName, ꟷ];
    if (!ok) {
        return (new reflect.Value(), false);
    }
    var fieldVal = structCacheEntry.GetFrom(r.Value);
    return (fieldVal, !structCacheEntry.CanOmit(fieldVal));
}

internal static bool Zip⁔(/*this*/ structReflect r, Map other, MapTraverseOrder order, Func<@string, Value, Value, bool> fn) {
    return r.ZipUsing(new heapAllocatorжAllocator(HeapAllocator), other, order, fn);
}

internal static bool ZipUsing⁔(/*this*/ structReflect rʗp, Allocator a, Map other, MapTraverseOrder order, Func<@string, Value, Value, bool> fn) { GoFrame ᒐ = default; try {
    ref var r = ref heap(rʗp, out var Ꮡr);

    {
        var (otherStruct, ok) = other._<ж<structReflect>>(ᐧ); if (ok && AreEqual(r.Value.Type(), (~otherStruct).Value.Type())) {
            var (lhsvr, rhsvr) = (a.allocValueReflect(), a.allocValueReflect());
            defer(a.Free, lhsvr.OrTypedNil(), ref ᒐ);
            defer(a.Free, rhsvr.OrTypedNil(), ref ᒐ);
            return r.structZip(otherStruct, lhsvr, rhsvr, fn);
        }
    }
    return defaultMapZip(a, new structReflectжMap(Ꮡr), other, order, fn);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static bool structZip⁔(/*this*/ structReflect r, ж<structReflect> Ꮡother, ж<valueReflect> lhsvr, ж<valueReflect> rhsvr, Func<@string, Value, Value, bool> fn) {
    ref var other = ref Ꮡother.DerefOrNull();

    var lhsVal = r.Value;
    var rhsVal = other.Value;

    foreach (var (_, fieldCacheEntry) in range(TypeReflectEntryOf(lhsVal.Type()).OrderedFields())) {
        var lhsFieldVal = fieldCacheEntry.GetFrom(lhsVal);
        var rhsFieldVal = fieldCacheEntry.GetFrom(rhsVal);
        var lhsOmit = fieldCacheEntry.CanOmit(lhsFieldVal);
        var rhsOmit = fieldCacheEntry.CanOmit(rhsFieldVal);
        if (lhsOmit && rhsOmit) {
            continue;
        }
        Value lhsValΔ1 = default, rhsValΔ1 = default;
        if (!lhsOmit) {
            lhsValΔ1 = lhsvr.mustReuse(lhsFieldVal, fieldCacheEntry.TypeEntry, nil, nil);
        }
        if (!rhsOmit) {
            rhsValΔ1 = rhsvr.mustReuse(rhsFieldVal, fieldCacheEntry.TypeEntry, nil, nil);
        }
        if (!fn(fieldCacheEntry.JsonName, lhsValΔ1, rhsValΔ1)) {
            return false;
        }
    }
    return true;
}

} // end value_package
