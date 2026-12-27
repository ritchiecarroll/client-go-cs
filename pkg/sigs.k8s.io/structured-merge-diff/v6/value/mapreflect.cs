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

public partial struct mapReflect {
    /*embed*/ internal valueReflect valueReflect;
}

internal static nint Length⁔(/*this*/ mapReflect r) {
    var val = r.Value;
    return val.Len();
}

internal static bool Empty⁔(/*this*/ mapReflect r) {
    var val = r.Value;
    return val.Len() == 0;
}

internal static partial (Value, bool) Get⁔(/*this*/ mapReflect r, @string key) {
    return r.GetUsing(new heapAllocatorжAllocator(HeapAllocator), key);
}

internal static partial (Value, bool) GetUsing⁔(/*this*/ mapReflect rʗp, Allocator a, @string key) {
    ref var r = ref heap(rʗp, out var Ꮡr);

    ref var k = ref heap<reflect.Value>(out var Ꮡk);
    (k, var v, var ok) = r.get(key);
    if (!ok) {
        return (default, false);
    }
    return (a.allocValueReflect().mustReuse(v, nil, Ꮡr.of(mapReflect.ᏑValue), Ꮡk), true);
}

internal static (reflect.Value key, reflect.Value value, bool ok) get⁔(/*this*/ mapReflect r, @string k) {
    var mapKey = r.toMapKey(k);
    var val = r.Value.MapIndex(mapKey);
    return (mapKey, val, val.IsValid() && val != new reflect.Value());
}

internal static bool Has⁔(/*this*/ mapReflect r, @string key) {
    reflect.Value val = new(nil);
    val = r.Value.MapIndex(r.toMapKey(key));
    if (!val.IsValid()) {
        return false;
    }
    return val != new reflect.Value();
}

internal static partial void Set⁔(/*this*/ mapReflect r, @string key, Value val) {
    r.Value.SetMapIndex(r.toMapKey(key), reflect.ValueOf(val.Unstructured()));
}

internal static void Delete⁔(/*this*/ mapReflect r, @string key) {
    var val = r.Value;
    val.SetMapIndex(r.toMapKey(key), new reflect.Value());
}

internal static partial reflect.Value toMapKey⁔(/*this*/ mapReflect r, @string key) {
    var val = r.Value;
    return reflect.ValueOf(key).Convert(val.Type().Key());
}

internal static bool Iterate⁔(/*this*/ mapReflect r, Func<@string, Value, bool> fn) {
    return r.IterateUsing(new heapAllocatorжAllocator(HeapAllocator), fn);
}

internal static bool IterateUsing⁔(/*this*/ mapReflect rʗp, Allocator a, Func<@string, Value, bool> fn) { GoFrame ᒐ = default; try {
    ref var r = ref heap(rʗp, out var Ꮡr);

    if (r.Value.Len() == 0) {
        return true;
    }
    var v = a.allocValueReflect();
    defer(a.Free, v.OrTypedNil(), ref ᒐ);
    var vʗ1 = v;
    return eachMapEntry(r.Value, [GoFunc("mapReflect.IterateUsing.func1")] (ж<TypeReflectCacheEntry> e, reflect.Value keyʗp, reflect.Value value) => {
        ref var key = ref heap(keyʗp, out var Ꮡkey);
        return fn(key.String(), vʗ1.mustReuse(value, e, Ꮡr.of(mapReflect.ᏑValue), Ꮡkey));
    });
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static bool eachMapEntry(reflect.Value val, Func<ж<TypeReflectCacheEntry>, reflect.Value, reflect.Value, bool> fn) {
    var iter = val.MapRange();
    var entry = TypeReflectEntryOf(val.Type().Elem());
    while (iter.Next()) {
        var next = iter.Value();
        if (!next.IsValid()) {
            continue;
        }
        if (!fn(entry, iter.Key(), next)) {
            return false;
        }
    }
    return true;
}

internal static any Unstructured⁔(/*this*/ mapReflect r) {
    var result = new map<@string, any>(r.Length());
    var resultʗ1 = result;
    r.Iterate([GoFunc("mapReflect.Unstructured.func1")] (@string s, Value value) => {
        resultʗ1[s] = value.Unstructured();
        return true;
    });
    return result;
}

internal static bool ΔEquals⁔(/*this*/ mapReflect r, Map m) {
    return r.EqualsUsing(new heapAllocatorжAllocator(HeapAllocator), m);
}

internal static bool EqualsUsing⁔(/*this*/ mapReflect r, Allocator a, Map m) { GoFrame ᒐ = default; try {
    nint lhsLength = r.Length();
    nint rhsLength = m.Length();
    if (lhsLength != rhsLength) {
        return false;
    }
    if (lhsLength == 0) {
        return true;
    }
    var vr = a.allocValueReflect();
    defer(a.Free, vr.OrTypedNil(), ref ᒐ);
    var entry = TypeReflectEntryOf(r.Value.Type().Elem());
    var entryʗ1 = entry;
    var rʗ1 = r;
    var vrʗ1 = vr;
    return m.Iterate([GoFunc("mapReflect.EqualsUsing.func1")] (@string key, Value value) => {
        var (_, lhsVal, ok) = rʗ1.get(key);
        if (!ok) {
            return false;
        }
        return EqualsUsing(a, vrʗ1.mustReuse(lhsVal, entryʗ1, nil, nil), value);
    });
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static bool Zip⁔(/*this*/ mapReflect r, Map other, MapTraverseOrder order, Func<@string, Value, Value, bool> fn) {
    return r.ZipUsing(new heapAllocatorжAllocator(HeapAllocator), other, order, fn);
}

internal static bool ZipUsing⁔(/*this*/ mapReflect rʗp, Allocator a, Map other, MapTraverseOrder order, Func<@string, Value, Value, bool> fn) {
    ref var r = ref heap(rʗp, out var Ꮡr);

    var (otherMapReflect, ok) = other._<ж<mapReflect>>(ᐧ); if (ok && order == Unordered) {
        return r.unorderedReflectZip(a, otherMapReflect, fn);
    }
    return defaultMapZip(a, new mapReflectжMap(Ꮡr), other, order, fn);
}

internal static bool unorderedReflectZip⁔(/*this*/ mapReflect r, Allocator a, ж<mapReflect> Ꮡother, Func<@string, Value, Value, bool> fn) { GoFrame ᒐ = default; try {
    ref var other = ref Ꮡother.DerefOrNull();

    if (r.Empty() && (Ꮡother == nil || Ꮡother.Empty())) {
        return true;
    }

    ref var lhs = ref heap<reflect.Value>(r.Value, out var Ꮡlhs);
    var lhsEntry = TypeReflectEntryOf(lhs.Type().Elem());

    var visited = new map<@string, EmptyStruct>{};

    var (vlhs, vrhs) = (a.allocValueReflect(), a.allocValueReflect());
    defer(a.Free, vlhs.OrTypedNil(), ref ᒐ);
    defer(a.Free, vrhs.OrTypedNil(), ref ᒐ);

    if (Ꮡother != nil) {
        ref var rhs = ref heap<reflect.Value>(other.Value, out var Ꮡrhs);
        var rhsEntry = TypeReflectEntryOf(rhs.Type().Elem());
        var iterΔ1 = rhs.MapRange();

        while (iterΔ1.Next()) {
            ref var key = ref heap<reflect.Value>(iterΔ1.Key(), out var Ꮡkey);
            @string keyString = key.String();
            var next = iterΔ1.Value();
            if (!next.IsValid()) {
                continue;
            }
            var rhsVal = vrhs.mustReuse(next, rhsEntry, Ꮡrhs, Ꮡkey);
            visited[keyString] = new EmptyStruct();
            Value lhsVal = default;
            var (_, v, ok) = r.get(keyString); if (ok) {
                lhsVal = vlhs.mustReuse(v, lhsEntry, Ꮡlhs, Ꮡkey);
            }
            if (!fn(keyString, lhsVal, rhsVal)) {
                return false;
            }
        }
    }

    var iter = lhs.MapRange();
    while (iter.Next()) {
        ref var key = ref heap<reflect.Value>(iter.Key(), out var Ꮡkey);
        var (_, ok) = visited[key.String(), ꟷ]; if (ok) {
            continue;
        }
        var next = iter.Value();
        if (!next.IsValid()) {
            continue;
        }
        if (!fn(key.String(), vlhs.mustReuse(next, lhsEntry, Ꮡlhs, Ꮡkey), default)) {
            return false;
        }
    }
    return true;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end value_package
