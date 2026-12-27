/*
Copyright 2017 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg;

using encodingjson = encoding.json_package;
using fmt = fmt_package;
using math = math_package;
using os = os_package;
using reflect = reflect_package;
using sort = sort_package;
using strconv = strconv_package;
using strings = strings_package;
using sync = sync_package;
using atomic = global::go.sync.atomic_package;
using time = time_package;
using value = sigs.k8s.io.structured_merge_diff.v6.value_package;
using Δconversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using json = global::go.k8s.io.apimachinery.pkg.util.json_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.apimachinery.third_party.forked.golang;
using global::go.k8s.io.klog.v2;
using global::go.sync;
using sigs.k8s.io.structured_merge_diff.v6;

partial class runtime_package {

partial interface UnstructuredConverter {
    (map<@string, any>, error) ToUnstructured(any obj);
    error FromUnstructured(map<@string, any> u, any obj);
}

partial struct structField {
    internal reflect.Type structType;
    internal nint field;
}

partial struct fieldInfo {
    internal @string name;
    internal reflect.Value nameValue;
    internal bool omitempty;
    internal Func<reflect.Value, bool> omitzero;
}

partial struct fieldsCacheMap /*map[structField, ж<fieldInfo>]*/;

partial struct fieldsCache {
    /*embed*/ public sync_package.Mutex Mutex;
    internal atomic.Value value;
}

internal static ж<fieldsCache> newFieldsCache() {
    var cache = Ꮡ(new fieldsCache());
    cache.Ꮡvalue.Store(new fieldsCacheMap(0));
    return cache;
}

internal static reflect.Type mapStringInterfaceType = reflect.TypeOf(new map<@string, any>{});
internal static reflect.Type stringType = reflect.TypeOf((@string)""u8);
internal static ж<fieldsCache> fieldCache = newFieldsCache();
public static ж<unstructuredConverter> DefaultUnstructuredConverter;
internal static void initᴛDefaultUnstructuredConverter() { DefaultUnstructuredConverter = Ꮡ(new unstructuredConverter(
    mismatchDetection: parseBool(os.Getenv("KUBE_PATCH_CONVERSION_DETECTOR")),
    comparison: Δconversion.EqualitiesOrDie(
        [GoFunc("init.func2")] bool (time.Time a, time.Time b) => a.UTC() == b.UTC())
)); }

internal static bool parseBool(@string key) {
    if (len(key) == 0) {
        return false;
    }
    var (value, err) = strconv.ParseBool(key);
    if (err != nil) {
        utilruntime.HandleError(fmt.Errorf("couldn't parse '%s' as bool for unstructured mismatch detection"u8, key));
    }
    return value;
}

public partial struct unstructuredConverter {
    internal bool mismatchDetection;
    internal Δconversion.Equalities comparison;
}

public static UnstructuredConverter NewTestUnstructuredConverter(Δconversion.Equalities comparison) {
    return new unstructuredConverterжUnstructuredConverter(NewTestUnstructuredConverterWithValidation(comparison));
}

public static ж<unstructuredConverter> NewTestUnstructuredConverterWithValidation(Δconversion.Equalities comparison) {
    return Ꮡ(new unstructuredConverter(
        mismatchDetection: true,
        comparison: comparison
    ));
}

partial struct fromUnstructuredContext {
    internal bool isInlined;
    internal slice<map<@string, EmptyStruct>> matchedKeys;
    internal slice<@string> parentPath;
    internal bool returnUnknownFields;
    internal slice<error> unknownFieldErrors;
}

internal static void pushMatchedKeyTracker⁔(/*this*/ ref fromUnstructuredContext c) {
    if (!c.returnUnknownFields) {
        return;
    }

    c.matchedKeys = append(c.matchedKeys, (map<@string, EmptyStruct>)(default));
}

internal static void recordMatchedKey⁔(/*this*/ ref fromUnstructuredContext c, @string key) {
    if (!c.returnUnknownFields) {
        return;
    }

    nint last = len(c.matchedKeys) - 1;
    if (c.matchedKeys[last] == nil) {
        c.matchedKeys[last] = new map<@string, EmptyStruct>{};
    }
    c.matchedKeys[last].Set(key, new EmptyStruct());
}

internal static void popAndVerifyMatchedKeys⁔(/*this*/ ref fromUnstructuredContext c, reflect.Value mapValue) {
    if (!c.returnUnknownFields) {
        return;
    }

    nint last = len(c.matchedKeys) - 1;
    var curMatchedKeys = c.matchedKeys[last];
    c.matchedKeys[last] = default;
    c.matchedKeys = c.matchedKeys.slice(0, last);
    foreach (var (_, key) in range(mapValue.MapKeys())) {
        var (_, ok) = curMatchedKeys[key.String(), ꟷ]; if (!ok) {
            c.recordUnknownField(key.String());
        }
    }
}

internal static void recordUnknownField⁔(/*this*/ ref fromUnstructuredContext c, @string field) {
    if (!c.returnUnknownFields) {
        return;
    }

    nint pathLen = len(c.parentPath);
    c.pushKey(field);
    @string errPath = strings.Join(c.parentPath, "");
    c.parentPath = c.parentPath.slice(0, pathLen);
    var evalᴛ1 = fmt.Errorf(@"unknown field ""%s"""u8, errPath);
    c.unknownFieldErrors = append(c.unknownFieldErrors, evalᴛ1);
}

internal static void pushIndex⁔(/*this*/ ref fromUnstructuredContext c, nint index) {
    if (!c.returnUnknownFields) {
        return;
    }

    var evalᴛ1 = strconv.Itoa(index);
    c.parentPath = append(c.parentPath, (@string)"[", evalᴛ1, (@string)"]");
}

internal static void pushKey⁔(/*this*/ ref fromUnstructuredContext c, @string key) {
    if (!c.returnUnknownFields) {
        return;
    }

    if (len(c.parentPath) > 0) {
        c.parentPath = append(c.parentPath, (@string)".");
    }
    c.parentPath = append(c.parentPath, key);
}

internal static error FromUnstructuredWithValidation⁔(/*this*/ ref unstructuredConverter c, map<@string, any> u, any obj, bool returnUnknownFields) {
    var t = reflect.TypeOf(obj);
    var value = reflect.ValueOf(obj);
    if (t.Kind() != reflect.Pointer || value.IsNil()) {
        return fmt.Errorf("FromUnstructured requires a non-nil pointer to an object, got %v"u8, t);
    }

    var fromUnstructuredContext = Ꮡ(new fromUnstructuredContext(
        returnUnknownFields: returnUnknownFields
    ));
    var err = fromUnstructured(reflect.ValueOf(u), value.Elem(), fromUnstructuredContext);
    if (c.mismatchDetection) {
        var newObj = reflect.New(t.Elem()).Interface();
        var newErr = fromUnstructuredViaJSON(u, newObj);
        if ((err != nil) != (newErr != nil)) {
            klog.Fatalf("FromUnstructured unexpected error for %v: error: %v", u, err);
        }
        if (err == nil && !c.comparison.ΔEqualities.DeepEqual(obj, newObj)) {
            klog.Fatalf("FromUnstructured mismatch\nobj1: %#v\nobj2: %#v", obj, newObj);
        }
    }
    if (err != nil) {
        return err;
    }
    if (returnUnknownFields && len(fromUnstructuredContext.unknownFieldErrors) > 0) {
        var fromUnstructuredContextʗ1 = fromUnstructuredContext;
        sort.Slice(fromUnstructuredContext.unknownFieldErrors, [GoFunc("(*unstructuredConverter).FromUnstructuredWithValidation.func1")] (nint i, nint j) => fromUnstructuredContextʗ1.unknownFieldErrors[i].Error() < fromUnstructuredContextʗ1.unknownFieldErrors[j].Error());
        return NewStrictDecodingError(fromUnstructuredContext.unknownFieldErrors);
    }
    return default;
}

internal static error FromUnstructured⁔(/*this*/ ref unstructuredConverter c, map<@string, any> u, any obj) {
    return c.FromUnstructuredWithValidation(u, obj, false);
}

internal static error fromUnstructuredViaJSON(map<@string, any> u, any obj) {
    var (data, err) = json.Marshal(u);
    if (err != nil) {
        return err;
    }
    return json.Unmarshal(data, obj);
}

internal static error fromUnstructured(reflect.Value sv, reflect.Value dv, ж<fromUnstructuredContext> ctx) {
    sv = unwrapInterface(sv);
    if (!sv.IsValid()) {
        dv.Set(reflect.Zero(dv.Type()));
        return default;
    }
    var (st, dt) = (sv.Type(), dv.Type());

    switch (dt.Kind()) {
    case var ᴛ when ᴛ == reflect.Map || ᴛ == reflect.Slice || ᴛ == reflect.Pointer || ᴛ == reflect.Struct || ᴛ == reflect.Interface: {
        break;
    }
    default: {
        if (st.AssignableTo(dt)) {
            dv.Set(sv);
            return default;
        }
        if (st.ConvertibleTo(dt)) {
            switch (st.Kind()) {
            case var ᴛ2 when ᴛ2 == reflect.String: {
                switch (dt.Kind()) {
                case var ᴛ3 when ᴛ3 == reflect.String: {
                    dv.Set(sv.Convert(dt));
                    return default;
                }}

                break;
            }
            case var ᴛ2 when ᴛ2 == reflect.Bool: {
                switch (dt.Kind()) {
                case var ᴛ3 when ᴛ3 == reflect.Bool: {
                    dv.Set(sv.Convert(dt));
                    return default;
                }}

                break;
            }
            case var ᴛ2 when ᴛ2 == reflect.Int || ᴛ2 == reflect.Int8 || ᴛ2 == reflect.Int16 || ᴛ2 == reflect.Int32 || ᴛ2 == reflect.Int64 || ᴛ2 == reflect.Uint || ᴛ2 == reflect.Uint8 || ᴛ2 == reflect.Uint16 || ᴛ2 == reflect.Uint32 || ᴛ2 == reflect.Uint64: {
                switch (dt.Kind()) {
                case var ᴛ3 when ᴛ3 == reflect.Int || ᴛ3 == reflect.Int8 || ᴛ3 == reflect.Int16 || ᴛ3 == reflect.Int32 || ᴛ3 == reflect.Int64 || ᴛ3 == reflect.Uint || ᴛ3 == reflect.Uint8 || ᴛ3 == reflect.Uint16 || ᴛ3 == reflect.Uint32 || ᴛ3 == reflect.Uint64: {
                    dv.Set(sv.Convert(dt));
                    return default;
                }
                case var ᴛ3 when ᴛ3 == reflect.Float32 || ᴛ3 == reflect.Float64: {
                    dv.Set(sv.Convert(dt));
                    return default;
                }}

                break;
            }
            case var ᴛ2 when ᴛ2 == reflect.Float32 || ᴛ2 == reflect.Float64: {
                switch (dt.Kind()) {
                case var ᴛ3 when ᴛ3 == reflect.Float32 || ᴛ3 == reflect.Float64: {
                    dv.Set(sv.Convert(dt));
                    return default;
                }}

                if (sv.Float() == math.Trunc(sv.Float())) {
                    dv.Set(sv.Convert(dt));
                    return default;
                }
                break;
            }}

            return fmt.Errorf("cannot convert %s to %s"u8, st.String(), dt.String());
        }
        break;
    }}

    var entry = value.TypeReflectEntryOf(dv.Type());
    if (entry.CanConvertFromUnstructured()) {
        return entry.FromUnstructured(sv, dv);
    }

    switch (dt.Kind()) {
    case var ᴛ when ᴛ == reflect.Map: {
        return mapFromUnstructured(sv, dv, ctx);
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        return sliceFromUnstructured(sv, dv, ctx);
    }
    case var ᴛ when ᴛ == reflect.Pointer: {
        return pointerFromUnstructured(sv, dv, ctx);
    }
    case var ᴛ when ᴛ == reflect.Struct: {
        return structFromUnstructured(sv, dv, ctx);
    }
    case var ᴛ when ᴛ == reflect.Interface: {
        return interfaceFromUnstructured(sv, dv);
    }
    default: {
        return fmt.Errorf("unrecognized type: %v"u8, dt.Kind());
    }}

}

internal static ж<fieldInfo> fieldInfoFromField(reflect.Type structType, nint field) { GoFrame ᒐ = default; try {
    var fieldCacheMap = fieldCache.Ꮡvalue.Load()._<fieldsCacheMap>();
    var (infoΔ1, ok) = fieldCacheMap[new structField(structType, field), ꟷ]; if (ok) {
        return infoΔ1;
    }

    var info = Ꮡ(new fieldInfo());
    var typeField = structType.Field(field);
    var (jsonTag, exists) = typeField.Tag.Lookup("json");
    if (!exists || len(jsonTag) == 0) {
        if (!typeField.Anonymous) {
            info.name = typeField.Name;
        }
    } else {
        var items = strings.Split(jsonTag, ",");
        info.name = items[0];
        if (isInlinedFromTag(typeField, items[0], items[1..])) {
            info.name = "";
        } else if (len(info.name) == 0 && !typeField.Anonymous) {
            info.name = typeField.Name;
        }

        foreach (var i in range(len(items))) {
            if (i > 0 && items[i] == "omitempty") {
                info.omitempty = true;
            }
            if (i > 0 && items[i] == "omitzero") {
                info.omitzero = value.OmitZeroFunc(typeField.Type);
            }
        }
    }
    info.nameValue = reflect.ValueOf(info.name);

    fieldCache.of(fieldsCache.ᏑMutex).Lock();
    defer(fieldCache.of(fieldsCache.ᏑMutex).Unlock, ref ᒐ);
    fieldCacheMap = fieldCache.Ꮡvalue.Load()._<fieldsCacheMap>();
    var newFieldCacheMap = new fieldsCacheMap(0);
    foreach (var (k, v) in fieldCacheMap) {
        newFieldCacheMap[k] = v;
    }
    newFieldCacheMap[new structField(structType, field)] = info;
    fieldCache.Ꮡvalue.Store(newFieldCacheMap);
    return info;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static reflect.Value unwrapInterface(reflect.Value v) {
    while (v.Kind() == reflect.Interface) {
        v = v.Elem();
    }
    return v;
}

internal static error mapFromUnstructured(reflect.Value sv, reflect.Value dv, ж<fromUnstructuredContext> ctx) {
    var (st, dt) = (sv.Type(), dv.Type());
    if (st.Kind() != reflect.Map) {
        return fmt.Errorf("cannot restore map from %v"u8, st.Kind());
    }

    if (!st.Key().AssignableTo(dt.Key()) && !st.Key().ConvertibleTo(dt.Key())) {
        return fmt.Errorf("cannot copy map with non-assignable keys: %v %v"u8, st.Key(), dt.Key());
    }

    if (sv.IsNil()) {
        dv.Set(reflect.Zero(dt));
        return default;
    }
    dv.Set(reflect.MakeMap(dt));
    foreach (var (_, key) in range(sv.MapKeys())) {
        var value = reflect.New(dt.Elem()).Elem();
        var val = unwrapInterface(sv.MapIndex(key)); if (val.IsValid()) {
            var err = fromUnstructured(val, value, ctx); if (err != nil) {
                return err;
            }
        } else {
            value.Set(reflect.Zero(dt.Elem()));
        }
        if (st.Key().AssignableTo(dt.Key())) {
            dv.SetMapIndex(key, value);
        } else {
            dv.SetMapIndex(key.Convert(dt.Key()), value);
        }
    }
    return default;
}

internal static error sliceFromUnstructured(reflect.Value sv, reflect.Value dv, ж<fromUnstructuredContext> Ꮡctx) { GoFrame ᒐ = default; try {
    ref var ctx = ref Ꮡctx.DerefOrNull();

    var (st, dt) = (sv.Type(), dv.Type());
    if (st.Kind() == reflect.String && dt.Elem().Kind() == reflect.Uint8) {
        if (len(sv.Interface()._<@string>()) > 0) {
            var (marshalled, err) = json.Marshal(sv.Interface());
            if (err != nil) {
                return fmt.Errorf("error encoding %s to json: %v"u8, st, err);
            }
            ref var data = ref heap<slice<byte>>(out var Ꮡdata);
            err = json.Unmarshal(marshalled, Ꮡdata);
            if (err != nil) {
                return fmt.Errorf("error decoding from json: %v"u8, err);
            }
            dv.SetBytes(data);
        } else {
            dv.Set(reflect.MakeSlice(dt, 0, 0));
        }
        return default;
    }
    if (st.Kind() != reflect.Slice) {
        return fmt.Errorf("cannot restore slice from %v"u8, st.Kind());
    }

    if (sv.IsNil()) {
        dv.Set(reflect.Zero(dt));
        return default;
    }
    dv.Set(reflect.MakeSlice(dt, sv.Len(), sv.Cap()));

    nint pathLen = len(ctx.parentPath);
    defer([GoFunc("sliceFromUnstructured.func1")] () => {
        Ꮡctx.Value.parentPath = Ꮡctx.Value.parentPath.slice(0, pathLen);
    }, ref ᒐ);
    for (nint i = 0; i < sv.Len(); i++) {
        ctx.pushIndex(i);
        var err = fromUnstructured(sv.Index(i), dv.Index(i), Ꮡctx); if (err != nil) {
            return err;
        }
        ctx.parentPath = ctx.parentPath.slice(0, pathLen);
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error pointerFromUnstructured(reflect.Value sv, reflect.Value dv, ж<fromUnstructuredContext> ctx) {
    var (st, dt) = (sv.Type(), dv.Type());

    if (st.Kind() == reflect.Pointer && sv.IsNil()) {
        dv.Set(reflect.Zero(dt));
        return default;
    }
    dv.Set(reflect.New(dt.Elem()));
    switch (st.Kind()) {
    case var ᴛ when ᴛ == reflect.Pointer || ᴛ == reflect.Interface: {
        return fromUnstructured(sv.Elem(), dv.Elem(), ctx);
    }
    default: {
        return fromUnstructured(sv, dv.Elem(), ctx);
    }}

}

internal static error structFromUnstructured(reflect.Value sv, reflect.Value dv, ж<fromUnstructuredContext> Ꮡctx) { GoFrame ᒐ = default; try {
    ref var ctx = ref Ꮡctx.DerefOrNull();

    var (st, dt) = (sv.Type(), dv.Type());
    if (st.Kind() != reflect.Map) {
        return fmt.Errorf("cannot restore struct from: %v"u8, st.Kind());
    }

    nint pathLen = len(ctx.parentPath);
    var svInlined = ctx.isInlined;
    defer([GoFunc("structFromUnstructured.func1")] () => {
        Ꮡctx.Value.parentPath = Ꮡctx.Value.parentPath.slice(0, pathLen);
        Ꮡctx.Value.isInlined = svInlined;
    }, ref ᒐ);
    if (!svInlined) {
        ctx.pushMatchedKeyTracker();
    }
    for (nint i = 0; i < dt.NumField(); i++) {
        var fieldInfo = fieldInfoFromField(dt, i);
        var fv = dv.Field(i);

        if (len(fieldInfo.name) == 0) {
            ctx.isInlined = true;
            var err = fromUnstructured(sv, fv, Ꮡctx); if (err != nil) {
                return err;
            }
            ctx.isInlined = svInlined;
        } else {
            ctx.recordMatchedKey(fieldInfo.name);
            var value = unwrapInterface(sv.MapIndex(fieldInfo.nameValue));
            if (value.IsValid()) {
                ctx.isInlined = false;
                ctx.pushKey(fieldInfo.name);
                var err = fromUnstructured(value, fv, Ꮡctx); if (err != nil) {
                    return err;
                }
                ctx.parentPath = ctx.parentPath.slice(0, pathLen);
                ctx.isInlined = svInlined;
            } else {
                fv.Set(reflect.Zero(fv.Type()));
            }
        }
    }
    if (!svInlined) {
        ctx.popAndVerifyMatchedKeys(sv);
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error interfaceFromUnstructured(reflect.Value sv, reflect.Value dv) {
    dv.Set(sv);
    return default;
}

internal static partial (map<@string, any>, error) ToUnstructured⁔(/*this*/ ref unstructuredConverter c, any obj) {
    ref var u = ref heap<map<@string, any>>(out var Ꮡu);
    error err = default;
    var (unstr, ok) = obj._<Unstructured>(ᐧ); if (ok) {
        u = unstr.UnstructuredContent();
    } else {
        var t = reflect.TypeOf(obj);
        var value = reflect.ValueOf(obj);
        if (t.Kind() != reflect.Pointer || value.IsNil()) {
            return (default, fmt.Errorf("ToUnstructured requires a non-nil pointer to an object, got %v"u8, t));
        }
        u = new map<@string, any>{};
        err = toUnstructured(value.Elem(), reflect.ValueOf(Ꮡu).Elem());
    }
    if (c.mismatchDetection) {
        ref var newUnstr = ref heap<map<@string, any>>(new map<@string, any>{}, out var ᏑnewUnstr);
        var newErr = toUnstructuredViaJSON(obj, ᏑnewUnstr);
        if ((err != nil) != (newErr != nil)) {
            klog.Fatalf("ToUnstructured unexpected error for %v: error: %v; newErr: %v", obj, err, newErr);
        }
        if (err == nil && !c.comparison.ΔEqualities.DeepEqual(u, newUnstr)) {
            klog.Fatalf("ToUnstructured mismatch\nobj1: %#v\nobj2: %#v", u, newUnstr);
        }
    }
    if (err != nil) {
        return (default, err);
    }
    return (u, default);
}

public static map<@string, any> DeepCopyJSON(map<@string, any> x) {
    return DeepCopyJSONValue(x)._<map<@string, any>>();
}

public static any DeepCopyJSONValue(any x) {
    switch (x.type()) {
    case map<@string, any> xΔ1: {
        if (xΔ1 == nil) {
            return xΔ1;
        }
        var clone = new map<@string, any>(len(xΔ1));
        foreach (var (k, v) in xΔ1) {
            clone[k] = DeepCopyJSONValue(v);
        }
        return clone;
    }
    case slice<any> xΔ1: {
        if (xΔ1 == nil) {
            return xΔ1;
        }
        var clone = new slice<any>(len(xΔ1));
        foreach (var (i, v) in range(xΔ1)) {
            clone[i] = DeepCopyJSONValue(v);
        }
        return clone;
    }
    case @string _:
    case int64 _:
    case bool _:
    case float64 _:
    case null:
    case encodingjson.Number _: {
        var xΔ1 = x;
        return xΔ1;
    }
    default: {
        var xΔ1 = x;
        throw panic(fmt.Errorf("cannot deep copy %T"u8, xΔ1));
        break;
    }}
}

internal static error toUnstructuredViaJSON(any obj, ж<map<@string, any>> u) {
    var (data, err) = json.Marshal(obj);
    if (err != nil) {
        return err;
    }
    return json.Unmarshal(data, u.OrTypedNil());
}

internal static error toUnstructured(reflect.Value sv, reflect.Value dv) {
    var entry = value.TypeReflectEntryOf(sv.Type());
    if (entry.CanConvertToUnstructured()) {
        var (v, err) = entry.ToUnstructured(sv);
        if (err != nil) {
            return err;
        }
        if (v != nil) {
            dv.Set(reflect.ValueOf(v));
        }
        return default;
    }
    var st = sv.Type();
    switch (st.Kind()) {
    case var ᴛ when ᴛ == reflect.String: {
        dv.Set(reflect.ValueOf(sv.String()));
        return default;
    }
    case var ᴛ when ᴛ == reflect.Bool: {
        dv.Set(reflect.ValueOf(sv.Bool()));
        return default;
    }
    case var ᴛ when ᴛ == reflect.Int || ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64: {
        dv.Set(reflect.ValueOf(sv.Int()));
        return default;
    }
    case var ᴛ when ᴛ == reflect.Uint || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64: {
        var (val, err) = uintToUnstructuredHelper(sv.Uint());
        if (err != nil) {
            return err;
        }
        dv.Set(reflect.ValueOf(val));
        return default;
    }
    case var ᴛ when ᴛ == reflect.Float32 || ᴛ == reflect.Float64: {
        dv.Set(reflect.ValueOf(sv.Float()));
        return default;
    }
    case var ᴛ when ᴛ == reflect.Map: {
        return mapToUnstructured(sv, dv);
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        return sliceToUnstructured(sv, dv);
    }
    case var ᴛ when ᴛ == reflect.Pointer: {
        return pointerToUnstructured(sv, dv);
    }
    case var ᴛ when ᴛ == reflect.Struct: {
        return structToUnstructured(sv, dv);
    }
    case var ᴛ when ᴛ == reflect.Interface: {
        return interfaceToUnstructured(sv, dv);
    }
    default: {
        return fmt.Errorf("unrecognized type: %v"u8, st.Kind());
    }}

}

internal static error mapToUnstructured(reflect.Value sv, reflect.Value dv) {
    var (st, dt) = (sv.Type(), dv.Type());
    if (sv.IsNil()) {
        dv.Set(reflect.Zero(dt));
        return default;
    }
    if (dt.Kind() == reflect.Interface && dv.NumMethod() == 0) {
        if (st.Key().Kind() == reflect.String) {
            dv.Set(reflect.MakeMap(mapStringInterfaceType));
            dv = dv.Elem();
            dt = dv.Type();
        }
    }
    if (dt.Kind() != reflect.Map) {
        return fmt.Errorf("cannot convert map to: %v"u8, dt.Kind());
    }

    if (!st.Key().AssignableTo(dt.Key()) && !st.Key().ConvertibleTo(dt.Key())) {
        return fmt.Errorf("cannot copy map with non-assignable keys: %v %v"u8, st.Key(), dt.Key());
    }

    foreach (var (_, key) in range(sv.MapKeys())) {
        var value = reflect.New(dt.Elem()).Elem();
        var err = toUnstructured(sv.MapIndex(key), value); if (err != nil) {
            return err;
        }
        if (st.Key().AssignableTo(dt.Key())) {
            dv.SetMapIndex(key, value);
        } else {
            dv.SetMapIndex(key.Convert(dt.Key()), value);
        }
    }
    return default;
}

internal static error sliceToUnstructured(reflect.Value sv, reflect.Value dv) {
    var (st, dt) = (sv.Type(), dv.Type());
    if (sv.IsNil()) {
        dv.Set(reflect.Zero(dt));
        return default;
    }
    if (st.Elem().Kind() == reflect.Uint8) {
        dv.Set(reflect.New(stringType));
        var (data, err) = json.Marshal(sv.Bytes());
        if (err != nil) {
            return err;
        }
        ref var result = ref heap(new @string(), out var Ꮡresult);
        err = json.Unmarshal(data, Ꮡresult); if (err != nil) {
            return err;
        }
        dv.Set(reflect.ValueOf(result));
        return default;
    }
    if (dt.Kind() == reflect.Interface && dv.NumMethod() == 0) {
        dv.Set(reflect.MakeSlice(reflect.SliceOf(dt), sv.Len(), sv.Cap()));
        dv = dv.Elem();
        dt = dv.Type();
    }
    if (dt.Kind() != reflect.Slice) {
        return fmt.Errorf("cannot convert slice to: %v"u8, dt.Kind());
    }
    for (nint i = 0; i < sv.Len(); i++) {
        var err = toUnstructured(sv.Index(i), dv.Index(i)); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static error pointerToUnstructured(reflect.Value sv, reflect.Value dv) {
    if (sv.IsNil()) {
        return default;
    }
    return toUnstructured(sv.Elem(), dv);
}

internal static bool isEmpty(reflect.Value v) {
    switch (v.Kind()) {
    case var ᴛ when ᴛ == reflect.Array || ᴛ == reflect.String: {
        return v.Len() == 0;
    }
    case var ᴛ when ᴛ == reflect.Bool: {
        return !v.Bool();
    }
    case var ᴛ when ᴛ == reflect.Int || ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64: {
        return v.Int() == 0;
    }
    case var ᴛ when ᴛ == reflect.Uint || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64: {
        return v.Uint() == 0;
    }
    case var ᴛ when ᴛ == reflect.Float32 || ᴛ == reflect.Float64: {
        return v.Float() == 0D;
    }
    case var ᴛ when ᴛ == reflect.Map || ᴛ == reflect.Slice: {
        return v.IsNil() || v.Len() == 0;
    }
    case var ᴛ when ᴛ == reflect.Pointer || ᴛ == reflect.Interface: {
        return v.IsNil();
    }}

    return false;
}

internal static error structToUnstructured(reflect.Value sv, reflect.Value dv) {
    var (st, dt) = (sv.Type(), dv.Type());
    if (dt.Kind() == reflect.Interface && dv.NumMethod() == 0) {
        var evalᴛ1 = st.NumField();
        dv.Set(reflect.MakeMapWithSize(mapStringInterfaceType, evalᴛ1));
        dv = dv.Elem();
        dt = dv.Type();
    }
    if (dt.Kind() != reflect.Map) {
        return fmt.Errorf("cannot convert struct to: %v"u8, dt.Kind());
    }
    var realMap = dv.Interface()._<map<@string, any>>();

    for (nint i = 0; i < st.NumField(); i++) {
        var fieldInfo = fieldInfoFromField(st, i);
        var fv = sv.Field(i);

        if (fieldInfo.name == "-"u8) {
            continue;
        }
        if (fieldInfo.omitempty && isEmpty(fv)) {
            continue;
        }
        if (fieldInfo.omitzero != nil && fieldInfo.omitzero(fv)) {
            continue;
        }
        if (len(fieldInfo.name) == 0) {
            var err = toUnstructured(fv, dv); if (err != nil) {
                return err;
            }
            continue;
        }
        switch (fv.Type().Kind()) {
        case var ᴛ when ᴛ == reflect.String: {
            var evalᴛ2 = fv.String();
            realMap[fieldInfo.name] = evalᴛ2;
            break;
        }
        case var ᴛ when ᴛ == reflect.Bool: {
            var evalᴛ3 = fv.Bool();
            realMap[fieldInfo.name] = evalᴛ3;
            break;
        }
        case var ᴛ when ᴛ == reflect.Int || ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64: {
            var evalᴛ4 = fv.Int();
            realMap[fieldInfo.name] = evalᴛ4;
            break;
        }
        case var ᴛ when ᴛ == reflect.Uint || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64: {
            var (val, err) = uintToUnstructuredHelper(fv.Uint());
            if (err != nil) {
                return err;
            }
            realMap[fieldInfo.name] = val;
            break;
        }
        case var ᴛ when ᴛ == reflect.Float32 || ᴛ == reflect.Float64: {
            var evalᴛ5 = fv.Float();
            realMap[fieldInfo.name] = evalᴛ5;
            break;
        }
        default: {
            var subv = reflect.New(dt.Elem()).Elem();
            {
                var err = toUnstructured(fv, subv); if (err != nil) {
                    return err;
                }
            }
            dv.SetMapIndex(fieldInfo.nameValue, subv);
            break;
        }}

    }
    return default;
}

internal static error interfaceToUnstructured(reflect.Value sv, reflect.Value dv) {
    if (!sv.IsValid() || sv.IsNil()) {
        dv.Set(reflect.Zero(dv.Type()));
        return default;
    }
    return toUnstructured(sv.Elem(), dv);
}

internal static (int64, error) uintToUnstructuredHelper(uint64 uVal) {
    if (uVal > math.MaxInt64) {
        return (0, fmt.Errorf("unsigned value %d does not fit into int64 (overflow)"u8, uVal));
    }
    return ((int64)uVal, default);
}

} // end runtime_package
