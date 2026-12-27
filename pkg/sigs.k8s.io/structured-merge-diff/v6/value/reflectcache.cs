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

using bytes = bytes_package;
using json = encoding.json_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using reflect = reflect_package;
using sort = sort_package;
using sync = sync_package;
using atomic = global::go.sync.atomic_package;
using encoding;
using global::go.sync;

partial class value_package {

partial interface UnstructuredConverter :
    json.Marshaler
{
    any ToUnstructured();
}

partial interface UnstructuredConverterWithError :
    json.Marshaler
{
    (any, error) ToUnstructuredWithError();
}

partial struct TypeReflectCacheEntry {
    internal bool isJsonMarshaler;
    internal bool ptrIsJsonMarshaler;
    internal bool isJsonUnmarshaler;
    internal bool ptrIsJsonUnmarshaler;
    internal bool isUnstructuredConverter;
    internal bool ptrIsUnstructuredConverter;
    internal bool isUnstructuredConverterWithError;
    internal bool ptrIsUnstructuredConverterWithError;
    internal map<@string, ж<FieldCacheEntry>> structFields;
    internal slice<ж<FieldCacheEntry>> orderedStructFields;
}

partial struct FieldCacheEntry {
    public @string JsonName;
    internal bool isOmitEmpty;
    internal Func<reflect.Value, bool> omitzero;
    internal slice<slice<nint>> fieldPath;
    internal reflect.Type fieldType;
    public ж<TypeReflectCacheEntry> TypeEntry;
}

internal static partial bool CanOmit⁔(/*this*/ ref FieldCacheEntry f, reflect.Value fieldVal) {
    if (f.isOmitEmpty && (safeIsNil(fieldVal) || isEmpty(fieldVal))) {
        return true;
    }
    if (f.omitzero != nil && f.omitzero(fieldVal)) {
        return true;
    }
    return false;
}

internal static reflect.Value GetFrom⁔(/*this*/ ref FieldCacheEntry f, reflect.Value structVal) {
    foreach (var (_, elem) in range(f.fieldPath)) {
        if (safeIsNil(structVal)) {
            return reflect.Zero(f.fieldType);
        }
        structVal = dereference(structVal).FieldByIndex(elem);
    }
    return structVal;
}

internal static reflect.Type marshalerType;
internal static void initᴛmarshalerType() { marshalerType = reflect.TypeFor<json.Marshaler>(); }
internal static reflect.Type unmarshalerType;
internal static void initᴛunmarshalerType() { unmarshalerType = reflect.TypeFor<json.Unmarshaler>(); }
internal static reflect.Type unstructuredConverterType;
internal static void initᴛunstructuredConverterType() { unstructuredConverterType = reflect.TypeFor<UnstructuredConverter>(); }
internal static reflect.Type unstructuredConverterWithErrorType;
internal static void initᴛunstructuredConverterWithErrorType() { unstructuredConverterWithErrorType = reflect.TypeFor<UnstructuredConverterWithError>(); }
internal static ж<typeReflectCache> defaultReflectCache;
internal static void initᴛdefaultReflectCache() { defaultReflectCache = newReflectCache(); }

public static ж<TypeReflectCacheEntry> TypeReflectEntryOf(reflect.Type t) {
    var cm = defaultReflectCache.get();
    var (record, ok) = cm[t, ꟷ]; if (ok) {
        return record;
    }
    var updates = new reflectCacheMap(new map<reflect.Type, ж<TypeReflectCacheEntry>>{});
    var result = typeReflectEntryOf(cm, t, updates);
    if (len(updates) > 0) {
        defaultReflectCache.update(updates);
    }
    return result;
}

internal static ж<TypeReflectCacheEntry> typeReflectEntryOf(reflectCacheMap cm, reflect.Type t, reflectCacheMap updates) {
    {
        var (record, ok) = cm[t, ꟷ]; if (ok) {
            return record;
        }
    }
    {
        var (record, ok) = updates[t, ꟷ]; if (ok) {
            return record;
        }
    }
    var typeEntry = Ꮡ(new TypeReflectCacheEntry(
        isJsonMarshaler: t.Implements(marshalerType),
        ptrIsJsonMarshaler: reflect.PointerTo(t).Implements(marshalerType),
        isJsonUnmarshaler: reflect.PointerTo(t).Implements(unmarshalerType),
        isUnstructuredConverter: t.Implements(unstructuredConverterType),
        ptrIsUnstructuredConverter: reflect.PointerTo(t).Implements(unstructuredConverterType),
        isUnstructuredConverterWithError: t.Implements(unstructuredConverterWithErrorType),
        ptrIsUnstructuredConverterWithError: reflect.PointerTo(t).Implements(unstructuredConverterWithErrorType)
    ));
    if (t.Kind() == reflect.Struct) {
        var fieldEntries = new map<@string, ж<FieldCacheEntry>>{};
        buildStructCacheEntry(t, fieldEntries, default);
        typeEntry.structFields = fieldEntries;
        var sortedByJsonName = new slice<ж<FieldCacheEntry>>(len(fieldEntries));
        nint i = 0;
        foreach (var (_, entry) in fieldEntries) {
            sortedByJsonName[i] = entry;
            i++;
        }
        var sortedByJsonNameʗ1 = sortedByJsonName;
        sort.Slice(sortedByJsonName, [GoFunc("typeReflectEntryOf.func1")] (nint iΔ1, nint j) => sortedByJsonNameʗ1[iΔ1].JsonName < sortedByJsonNameʗ1[j].JsonName);
        typeEntry.orderedStructFields = sortedByJsonName;
    }

    updates[t] = typeEntry;

    foreach (var (_, field) in typeEntry.structFields) {
        if (field.TypeEntry == nil) {
            field.TypeEntry = typeReflectEntryOf(cm, field.fieldType, updates);
        }
    }
    return typeEntry;
}

internal static void buildStructCacheEntry(reflect.Type t, map<@string, ж<FieldCacheEntry>> infos, slice<slice<nint>> fieldPath) {
    for (nint i = 0; i < t.NumField(); i++) {
        var field = t.Field(i);
        ref var jsonName = ref heap<@string>(out var ᏑjsonName);
        ref var isOmitempty = ref heap<bool>(out var ᏑisOmitempty);
        (jsonName, var omit, var isInline, isOmitempty, var omitzero) = lookupJsonTags(field);
        if (omit) {
            continue;
        }
        if (isInline) {
            var e = field.Type;
            if (field.Type.Kind() == reflect.Ptr) {
                e = field.Type.Elem();
            }
            if (e.Kind() == reflect.Struct) {
                buildStructCacheEntry(e, infos, append(fieldPath, field.Index));
            }
            continue;
        }
        var info = Ꮡ(new FieldCacheEntry(JsonName: jsonName, isOmitEmpty: isOmitempty, omitzero: omitzero, fieldPath: append(fieldPath, field.Index), fieldType: field.Type));
        infos[jsonName] = info;
    }
}

internal static map<@string, ж<FieldCacheEntry>> Fields⁔(/*this*/ TypeReflectCacheEntry e) {
    return e.structFields;
}

internal static slice<ж<FieldCacheEntry>> OrderedFields⁔(/*this*/ TypeReflectCacheEntry e) {
    return e.orderedStructFields;
}

internal static bool CanConvertToUnstructured⁔(/*this*/ TypeReflectCacheEntry e) {
    return e.isJsonMarshaler || e.ptrIsJsonMarshaler || e.isUnstructuredConverter || e.ptrIsUnstructuredConverter || e.isUnstructuredConverterWithError || e.ptrIsUnstructuredConverterWithError;
}

internal static (any, error) ToUnstructured⁔(/*this*/ TypeReflectCacheEntry e, reflect.Value sv) {
    if (sv.Kind() == reflect.Ptr && sv.IsNil()) {
        return (default, default);
    }
    {
        var (converter, ok) = e.getUnstructuredConverter(sv); if (ok) {
            return converter.ToUnstructuredWithError();
        }
    }
    {
        var (marshaler, ok) = e.getJsonMarshaler(sv); if (ok) {
            var (data, err) = marshaler.MarshalJSON();
            if (err != nil) {
                return (default, err);
            }
            switch (ᐧ) {
            case {} when len(data) is 0: {
                return (default, fmt.Errorf("error decoding from json: empty value"u8));
            }
            case {} when bytes.Equal(data, nullBytes): {
                return (default, default);
            }
            case {} when bytes.Equal(data, trueBytes): {
                return (true, default);
            }
            case {} when bytes.Equal(data, falseBytes): {
                return (false, default);
            }
            case {} when data[0] is (byte)'"': {
                ref var result = ref heap(new @string(), out var Ꮡresult);
                var errΔ3 = unmarshal(data, Ꮡresult);
                if (errΔ3 != nil) {
                    return (default, fmt.Errorf("error decoding string from json: %v"u8, errΔ3));
                }
                return (result, default);
            }
            case {} when data[0] is (byte)'{': {
                ref var result = ref heap<map<@string, any>>(new map<@string, any>(), out var Ꮡresult);
                var errΔ4 = unmarshal(data, Ꮡresult);
                if (errΔ4 != nil) {
                    return (default, fmt.Errorf("error decoding object from json: %v"u8, errΔ4));
                }
                return (result, default);
            }
            case {} when data[0] is (byte)'[': {
                ref var result = ref heap<slice<any>>(new slice<any>(0), out var Ꮡresult);
                var errΔ5 = unmarshal(data, Ꮡresult);
                if (errΔ5 != nil) {
                    return (default, fmt.Errorf("error decoding array from json: %v"u8, errΔ5));
                }
                return (result, default);
            }
            default: {
                ref var resultInt = ref heap(new int64(), out var ᏑresultInt);
                ref var resultFloat = ref heap(new float64(), out var ᏑresultFloat);
                error errΔ6 = default;
                errΔ6 = unmarshal(data, ᏑresultInt); if (errΔ6 == nil) {
                    return (resultInt, default);
                } else {
                    errΔ6 = unmarshal(data, ᏑresultFloat); if (errΔ6 == nil) {
                        return (resultFloat, default);
                    } else {
                        return (default, fmt.Errorf("error decoding number from json: %v"u8, errΔ6));
                    }
                }
                break;
            }}

        }
    }

    return (default, fmt.Errorf("provided type cannot be converted: %v"u8, sv.Type()));
}

internal static bool CanConvertFromUnstructured⁔(/*this*/ TypeReflectCacheEntry e) {
    return e.isJsonUnmarshaler;
}

internal static partial error FromUnstructured⁔(/*this*/ TypeReflectCacheEntry e, reflect.Value sv, reflect.Value dv) {
    var st = dv.Type();
    var (data, err) = json.Marshal(sv.Interface());
    if (err != nil) {
        return fmt.Errorf("error encoding %s to json: %v"u8, st.String(), err);
    }
    var (unmarshaler, ok) = e.getJsonUnmarshaler(dv); if (ok) {
        return unmarshaler.UnmarshalJSON(data);
    }
    return fmt.Errorf("unable to unmarshal %v into %v"u8, sv.Type(), dv.Type());
}

internal static slice<byte> nullBytes = slice<byte>("null"u8);
internal static slice<byte> trueBytes = slice<byte>("true"u8);
internal static slice<byte> falseBytes = slice<byte>("false"u8);

internal static (json.Marshaler, bool) getJsonMarshaler⁔(/*this*/ TypeReflectCacheEntry e, reflect.Value v) {
    if (e.isJsonMarshaler) {
        return (v.Interface()._<json.Marshaler>(), true);
    }
    if (e.ptrIsJsonMarshaler) {
        if (v.Kind() != reflect.Ptr && v.CanAddr()) {
            v = v.Addr();
            return (v.Interface()._<json.Marshaler>(), true);
        }
    }
    return (default, false);
}

internal static (json.Unmarshaler, bool) getJsonUnmarshaler⁔(/*this*/ TypeReflectCacheEntry e, reflect.Value v) {
    if (!e.isJsonUnmarshaler) {
        return (default, false);
    }
    return (v.Addr().Interface()._<json.Unmarshaler>(), true);
}

partial struct unstructuredConverterWithNilError {
    /*embed*/ public UnstructuredConverter UnstructuredConverter;
}

internal static partial (any, error) ToUnstructuredWithError⁔(/*this*/ unstructuredConverterWithNilError c) {
    return (c.UnstructuredConverter.ToUnstructured(), default);
}

internal static (UnstructuredConverterWithError, bool) getUnstructuredConverter⁔(/*this*/ TypeReflectCacheEntry e, reflect.Value v) {
    switch (ᐧ) {
    case {} when e.isUnstructuredConverterWithError: {
        return (v.Interface()._<UnstructuredConverterWithError>(), true);
    }
    case {} when e.ptrIsUnstructuredConverterWithError && v.CanAddr(): {
        return (v.Addr().Interface()._<UnstructuredConverterWithError>(), true);
    }
    case {} when e.isUnstructuredConverter: {
        return (new unstructuredConverterWithNilError(v.Interface()._<UnstructuredConverter>()), true);
    }
    case {} when e.ptrIsUnstructuredConverter && v.CanAddr(): {
        return (new unstructuredConverterWithNilError(v.Addr().Interface()._<UnstructuredConverter>()), true);
    }}

    return (default, false);
}

partial struct typeReflectCache {
    internal atomic.Value value;
    internal sync.Mutex mu;
}

internal static ж<typeReflectCache> newReflectCache() {
    var cache = Ꮡ(new typeReflectCache());
    cache.Ꮡvalue.Store(new reflectCacheMap(0));
    return cache;
}

partial struct reflectCacheMap /*map[reflect.Type, ж<TypeReflectCacheEntry>]*/;

internal static reflectCacheMap get⁔(/*this*/ ж<typeReflectCache> Ꮡc) {
    return Ꮡc.Ꮡvalue.Load()._<reflectCacheMap>();
}

internal static void update⁔(/*this*/ ж<typeReflectCache> Ꮡc, reflectCacheMap updates) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.mu.Lock();
    /* defer c.mu.Unlock() */ ᒐd1 = true;

    var currentCacheMap = Ꮡc.Ꮡvalue.Load()._<reflectCacheMap>();

    var hasNewEntries = false;
    foreach (var (t, _) in updates) {
        var (_, ok) = currentCacheMap[t, ꟷ]; if (!ok) {
            hasNewEntries = true;
            break;
        }
    }
    if (!hasNewEntries) {
        return;
    }

    var newCacheMap = new reflectCacheMap(len(currentCacheMap) + len(updates));
    foreach (var (k, v) in currentCacheMap) {
        newCacheMap[k] = v;
    }
    foreach (var (t, update) in updates) {
        newCacheMap[t] = update;
    }
    Ꮡc.Ꮡvalue.Store(newCacheMap);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static UntypedInt maxDepth => 10000;

internal static error unmarshal(slice<byte> data, any v) {
    var decoder = json.NewDecoder(new bytes_BufferжReader(bytes.NewBuffer(data)));
    decoder.UseNumber();
    {
        var err = decoder.Decode(v); if (err != nil) {
            return err;
        }
    }
    var next = decoder.InputOffset();
    {
        var (_, err) = decoder.Token(); if (!errors.Is(err, io.EOF)) {
            var tail = bytes.TrimLeft(data.slice((nint)(next)), " \t\r\n");
            return fmt.Errorf("unexpected trailing data at offset %d"u8, len(data) - len(tail));
        }
    }

    switch (v.type()) {
    case ж<map<@string, any>> vΔ1: {
        return convertMapNumbers(vΔ1.ValueSlot, 0);
    }
    case ж<slice<any>> vΔ1: {
        return convertSliceNumbers(vΔ1.ValueSlot, 0);
    }
    case {} ΔvΔ1 when ΔvΔ1._<ж<any>>(out var vΔ1): {
        return convertInterfaceNumbers(ref (vΔ1).DerefOrNull(), 0);
    }
    default: {
        var vΔ1 = v;
        return default;
    }}
}

internal static error convertInterfaceNumbers(ref any v, nint depth) {
    error err = default;
    switch ((v).type()) {
    case json.Number v2: {
        (v, err) = convertNumber(v2);
        break;
    }
    case map<@string, any> v2: {
        err = convertMapNumbers(v2, depth + 1);
        break;
    }
    case slice<any> v2: {
        err = convertSliceNumbers(v2, depth + 1);
        break;
    }}
    return err;
}

internal static error convertMapNumbers(map<@string, any> m, nint depth) {
    if (depth > maxDepth) {
        return fmt.Errorf("exceeded max depth of %d"u8, (nint)(maxDepth));
    }

    error err = default;
    foreach (var (k, v) in m) {
        switch (v.type()) {
        case json.Number vΔ1: {
            (m[k], err) = convertNumber(vΔ1);
            break;
        }
        case map<@string, any> vΔ1: {
            err = convertMapNumbers(vΔ1, depth + 1);
            break;
        }
        case slice<any> vΔ1: {
            err = convertSliceNumbers(vΔ1, depth + 1);
            break;
        }}
        if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static error convertSliceNumbers(slice<any> s, nint depth) {
    if (depth > maxDepth) {
        return fmt.Errorf("exceeded max depth of %d"u8, (nint)(maxDepth));
    }

    error err = default;
    foreach (var (i, v) in range(s)) {
        switch (v.type()) {
        case json.Number vΔ1: {
            (s[i], err) = convertNumber(vΔ1);
            break;
        }
        case map<@string, any> vΔ1: {
            err = convertMapNumbers(vΔ1, depth + 1);
            break;
        }
        case slice<any> vΔ1: {
            err = convertSliceNumbers(vΔ1, depth + 1);
            break;
        }}
        if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static (any, error) convertNumber(json.Number n) {
    var (i, err) = n.Int64(); if (err == nil) {
        return (i, default);
    }
    var (ᴛ1, ᴛ2) = n.Float64();
    return (ᴛ1, ᴛ2);
}

} // end value_package
