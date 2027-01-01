/*
Copyright 2015 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.apis.meta.v1;

using gojson = encoding.json_package;
using fmt = fmt_package;
using io = io_package;
using big = math.big_package;
using strings = strings_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using json = global::go.k8s.io.apimachinery.pkg.util.json_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.klog.v2;
using math;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class unstructured_package {

public static (any, bool, error) NestedFieldCopy(map<@string, any> obj, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp;

    var (val, found, err) = NestedFieldNoCopy(obj, fields.ꓸꓸꓸ);
    if (!found || err != nil) {
        return (default, found, err);
    }
    return (runtime.DeepCopyJSONValue(val), true, default);
}

public static (any, bool, error) NestedFieldNoCopy(map<@string, any> obj, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp.slice();

    any val = obj;

    foreach (var (i, field) in range(fields)) {
        if (val == nil) {
            return (default, false, default);
        }
        var (m, ok) = val._<map<@string, any>>(ᐧ); if (ok) {
            (val, ok) = m[field, ꟷ];
            if (!ok) {
                return (default, false, default);
            }
        } else {
            return (default, false, fmt.Errorf("%v accessor error: %v is of the type %T, expected map[string]interface{}"u8, jsonPath(fields.slice(0, i + 1)), val, val));
        }
    }
    return (val, true, default);
}

public static (@string, bool, error) NestedString(map<@string, any> obj, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp.slice();

    var (val, found, err) = NestedFieldNoCopy(obj, fields.ꓸꓸꓸ);
    if (!found || err != nil) {
        return ("", found, err);
    }
    var (s, ok) = val._<@string>(ᐧ);
    if (!ok) {
        return ("", false, fmt.Errorf("%v accessor error: %v is of the type %T, expected string"u8, jsonPath(fields), val, val));
    }
    return (s, true, default);
}

public static (bool, bool, error) NestedBool(map<@string, any> obj, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp.slice();

    var (val, found, err) = NestedFieldNoCopy(obj, fields.ꓸꓸꓸ);
    if (!found || err != nil) {
        return (false, found, err);
    }
    var (b, ok) = val._<bool>(ᐧ);
    if (!ok) {
        return (false, false, fmt.Errorf("%v accessor error: %v is of the type %T, expected bool"u8, jsonPath(fields), val, val));
    }
    return (b, true, default);
}

public static (float64, bool, error) NestedFloat64(map<@string, any> obj, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp.slice();

    var (val, found, err) = NestedFieldNoCopy(obj, fields.ꓸꓸꓸ);
    if (!found || err != nil) {
        return (0D, found, err);
    }
    var (f, ok) = val._<float64>(ᐧ);
    if (!ok) {
        return (0D, false, fmt.Errorf("%v accessor error: %v is of the type %T, expected float64"u8, jsonPath(fields), val, val));
    }
    return (f, true, default);
}

public static (int64, bool, error) NestedInt64(map<@string, any> obj, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp.slice();

    var (val, found, err) = NestedFieldNoCopy(obj, fields.ꓸꓸꓸ);
    if (!found || err != nil) {
        return (0, found, err);
    }
    var (i, ok) = val._<int64>(ᐧ);
    if (!ok) {
        return (0, false, fmt.Errorf("%v accessor error: %v is of the type %T, expected int64"u8, jsonPath(fields), val, val));
    }
    return (i, true, default);
}

public static (float64, bool, error) NestedNumberAsFloat64(map<@string, any> obj, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp.slice();

    var (val, found, err) = NestedFieldNoCopy(obj, fields.ꓸꓸꓸ);
    if (!found || err != nil) {
        return (0D, found, err);
    }
    switch (val.type()) {
    case int64 x: {
        var (f, accuracy) = big.NewInt(x).Float64();
        if (accuracy != big.Exact) {
            return (0D, false, fmt.Errorf("%v accessor error: int64 value %v cannot be losslessly converted to float64"u8, jsonPath(fields), x));
        }
        return (f, true, default);
    }
    case float64 x: {
        return (x, true, default);
    }
    default: {
        var x = val;
        return (0D, false, fmt.Errorf("%v accessor error: %v is of the type %T, expected float64 or int64"u8, jsonPath(fields), val, val));
    }}
}

public static (slice<@string>, bool, error) NestedStringSlice(map<@string, any> obj, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp.slice();

    var (val, found, err) = NestedFieldNoCopy(obj, fields.ꓸꓸꓸ);
    if (!found || err != nil) {
        return (default, found, err);
    }
    var (m, ok) = val._<slice<any>>(ᐧ);
    if (!ok) {
        return (default, false, fmt.Errorf("%v accessor error: %v is of the type %T, expected []interface{}"u8, jsonPath(fields), val, val));
    }
    var strSlice = new slice<@string>(0, len(m));
    foreach (var (_, v) in range(m)) {
        var (str, okΔ1) = v._<@string>(ᐧ); if (okΔ1) {
            strSlice = append(strSlice, str);
        } else {
            return (default, false, fmt.Errorf("%v accessor error: contains non-string key in the slice: %v is of the type %T, expected string"u8, jsonPath(fields), v, v));
        }
    }
    return (strSlice, true, default);
}

public static (slice<any>, bool, error) NestedSlice(map<@string, any> obj, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp.slice();

    var (val, found, err) = NestedFieldNoCopy(obj, fields.ꓸꓸꓸ);
    if (!found || err != nil) {
        return (default, found, err);
    }
    var (_, ok) = val._<slice<any>>(ᐧ);
    if (!ok) {
        return (default, false, fmt.Errorf("%v accessor error: %v is of the type %T, expected []interface{}"u8, jsonPath(fields), val, val));
    }
    return (runtime.DeepCopyJSONValue(val)._<slice<any>>(), true, default);
}

public static (map<@string, @string>, bool, error) NestedStringMap(map<@string, any> obj, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp.slice();

    var (m, found, err) = nestedMapNoCopy(obj, false, fields.ꓸꓸꓸ);
    if (!found || err != nil) {
        return (default, found, err);
    }
    var strMap = new map<@string, @string>(len(m));
    foreach (var (k, v) in m) {
        var (str, ok) = v._<@string>(ᐧ); if (ok) {
            strMap[k] = str;
        } else {
            return (default, false, fmt.Errorf("%v accessor error: contains non-string value in the map under key %q: %v is of the type %T, expected string"u8, jsonPath(fields), k, v, v));
        }
    }
    return (strMap, true, default);
}

public static (map<@string, @string>, bool, error) NestedNullCoercingStringMap(map<@string, any> obj, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp.slice();

    var (m, found, err) = nestedMapNoCopy(obj, true, fields.ꓸꓸꓸ);
    if (!found || err != nil || m == nil) {
        return (default, found, err);
    }
    var strMap = new map<@string, @string>(len(m));
    foreach (var (k, v) in m) {
        var (str, ok) = v._<@string>(ᐧ); if (ok) {
            strMap[k] = str;
        } else if (v == nil) {
            strMap[k] = "";
        } else {
            return (default, false, fmt.Errorf("%v accessor error: contains non-string value in the map under key %q: %v is of the type %T, expected string"u8, jsonPath(fields), k, v, v));
        }
    }
    return (strMap, true, default);
}

public static (map<@string, any>, bool, error) NestedMap(map<@string, any> obj, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp;

    var (m, found, err) = nestedMapNoCopy(obj, false, fields.ꓸꓸꓸ);
    if (!found || err != nil) {
        return (default, found, err);
    }
    return (runtime.DeepCopyJSON(m), true, default);
}

internal static (map<@string, any>, bool, error) nestedMapNoCopy(map<@string, any> obj, bool tolerateNil, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp.slice();

    var (val, found, err) = NestedFieldNoCopy(obj, fields.ꓸꓸꓸ);
    if (!found || err != nil) {
        return (default, found, err);
    }
    if (val == nil && tolerateNil) {
        return (default, true, default);
    }
    var (m, ok) = val._<map<@string, any>>(ᐧ);
    if (!ok) {
        return (default, false, fmt.Errorf("%v accessor error: %v is of the type %T, expected map[string]interface{}"u8, jsonPath(fields), val, val));
    }
    return (m, true, default);
}

public static error SetNestedField(map<@string, any> obj, any value, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp;

    return setNestedFieldNoCopy(obj, runtime.DeepCopyJSONValue(value), fields.ꓸꓸꓸ);
}

internal static error setNestedFieldNoCopy(map<@string, any> obj, any value, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp.slice();

    var m = obj;

    foreach (var (i, field) in range(fields.slice(0, len(fields) - 1))) {
        var (val, ok) = m[field, ꟷ]; if (ok) {
            var (valMap, okΔ1) = val._<map<@string, any>>(ᐧ); if (okΔ1) {
                m = valMap;
            } else {
                return fmt.Errorf("value cannot be set because %v is not a map[string]interface{}"u8, jsonPath(fields.slice(0, i + 1)));
            }
        } else {
            var newVal = new map<@string, any>();
            m[field] = newVal;
            m = newVal;
        }
    }
    m[fields[len(fields) - 1]] = value;
    return default;
}

public static error SetNestedStringSlice(map<@string, any> obj, slice<@string> value, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp;

    var m = new slice<any>(0, len(value));
    foreach (var (_, v) in range(value)) {
        m = append(m, (any)(v));
    }
    return setNestedFieldNoCopy(obj, m, fields.ꓸꓸꓸ);
}

public static error SetNestedSlice(map<@string, any> obj, slice<any> value, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp;

    return SetNestedField(obj, value, fields.ꓸꓸꓸ);
}

public static error SetNestedStringMap(map<@string, any> obj, map<@string, @string> value, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp;

    var m = new map<@string, any>(len(value));
    foreach (var (k, v) in value) {
        m[k] = v;
    }
    return setNestedFieldNoCopy(obj, m, fields.ꓸꓸꓸ);
}

public static error SetNestedMap(map<@string, any> obj, map<@string, any> value, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp;

    return SetNestedField(obj, value, fields.ꓸꓸꓸ);
}

public static void RemoveNestedField(map<@string, any> obj, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp.slice();

    var m = obj;
    foreach (var (_, field) in range(fields.slice(0, len(fields) - 1))) {
        var (x, ok) = m[field]._<map<@string, any>>(ᐧ); if (ok) {
            m = x;
        } else {
            return;
        }
    }
    delete(m, fields[len(fields) - 1]);
}

internal static @string getNestedString(map<@string, any> obj, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp;

    var (val, found, err) = NestedString(obj, fields.ꓸꓸꓸ);
    if (!found || err != nil) {
        return "";
    }
    return val;
}

internal static ж<int64> getNestedInt64Pointer(map<@string, any> obj, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp;

    ref var val = ref heap<int64>(out var Ꮡval);
    (val, var found, var err) = NestedInt64(obj, fields.ꓸꓸꓸ);
    if (!found || err != nil) {
        return default;
    }
    return Ꮡval;
}

internal static @string jsonPath(slice<@string> fields) {
    return "."u8 + strings.Join(fields, ".");
}

internal static metav1.OwnerReference extractOwnerReference(map<@string, any> v) {
    ж<bool> controllerPtr = default;
    {
        ref var controller = ref heap<bool>(out var Ꮡcontroller);
        (controller, var found, var err) = NestedBool(v, "controller"); if (err == nil && found) {
            controllerPtr = Ꮡcontroller;
        }
    }
    ж<bool> blockOwnerDeletionPtr = default;
    {
        ref var blockOwnerDeletion = ref heap<bool>(out var ᏑblockOwnerDeletion);
        (blockOwnerDeletion, var found, var err) = NestedBool(v, "blockOwnerDeletion"); if (err == nil && found) {
            blockOwnerDeletionPtr = ᏑblockOwnerDeletion;
        }
    }
    return new metav1.OwnerReference(
        Kind: getNestedString(v, "kind"),
        Name: getNestedString(v, "name"),
        APIVersion: getNestedString(v, "apiVersion"),
        UID: ((types.UID)getNestedString(v, "uid")),
        Controller: controllerPtr,
        BlockOwnerDeletion: blockOwnerDeletionPtr
    );
}

public static runtimeꓸCodec UnstructuredJSONScheme = new unstructuredJSONScheme();

partial struct unstructuredJSONScheme {
}

internal static readonly runtime.Identifier unstructuredJSONSchemeIdentifier = "unstructuredJSON"u8;

internal static partial (runtime.Object, ж<schema.GroupVersionKind>, error) Decode⁔(/*this*/ unstructuredJSONScheme s, slice<byte> data, ж<schema.GroupVersionKind> _, runtime.Object obj) {
    error err = default;
    if (obj != nil) {
        err = s.decodeInto(data, obj);
    } else {
        (obj, err) = s.decode(data);
    }

    if (err != nil) {
        return (default, default, err);
    }

    ref var gvk = ref heap<schema.GroupVersionKind>(obj.GetObjectKind().GroupVersionKind(), out var Ꮡgvk);
    if (len(gvk.Kind) == 0) {
        return (default, Ꮡgvk, runtime.NewMissingKindErr((@string)data));
    }

    return (obj, Ꮡgvk, default);
}

internal static partial error Encode⁔(/*this*/ unstructuredJSONScheme s, runtime.Object obj, io.Writer w) {
    {
        var (co, ok) = obj._<runtime.CacheableObject>(ᐧ); if (ok) {
            var evalᴛ1 = s.Identifier();
            var sʗ1 = s;
            return co.CacheEncode(evalᴛ1, [GoWrapper("unstructuredJSONScheme.doEncode-fm")] (runtime.Object p1, io.Writer p2) => sʗ1.doEncode(p1, p2), w);
        }
    }
    return s.doEncode(obj, w);
}

internal static error doEncode⁔(/*this*/ unstructuredJSONScheme _Δp0, runtime.Object obj, io.Writer w) {
    switch (obj.type()) {
    case ж<Unstructured> t: {
        return json.NewEncoder(w).Encode(t.Object);
    }
    case ж<UnstructuredList> t: {
        var items = new slice<any>(0, len(t.Items));
        foreach (var (_, i) in range(t.Items)) {
            items = append(items, (any)(i.Object));
        }
        var listObj = new map<@string, any>(len(t.Object) + 1);
        foreach (var (k, v) in t.Object) {
            listObj[k] = v;
        }
        listObj["items"] = items;
        return json.NewEncoder(w).Encode(listObj);
    }
    case ж<runtime.Unknown> t: {
        var (_, err) = w.Write(t.Raw);
        return err;
    }
    default: {
        var t = obj;
        return json.NewEncoder(w).Encode(t);
    }}
}

internal static runtime.Identifier Identifier⁔(/*this*/ unstructuredJSONScheme _) {
    return unstructuredJSONSchemeIdentifier;
}

internal partial struct decode_detector /*dyn*/ {
    public gojson.RawMessage Items; /*`json:"items"`*/
}

internal static (runtime.Object, error) decode⁔(/*this*/ unstructuredJSONScheme s, slice<byte> data) {
    ref var det = ref heap(new decode_detector(), out var Ꮡdet);
    var errΔ1 = json.Unmarshal(data, Ꮡdet); if (errΔ1 != nil) {
        return (default, errΔ1);
    }

    if (det.Items != nil) {
        var list = Ꮡ(new UnstructuredList());
        var errΔ2 = s.decodeToList(data, list);
        return (new UnstructuredListжObject(list), errΔ2);
    }

    var unstruct = Ꮡ(new Unstructured());
    var err = s.decodeToUnstructured(data, unstruct);
    return (new Unstructuredжruntime_Object(unstruct), err);
}

internal static error decodeInto⁔(/*this*/ unstructuredJSONScheme s, slice<byte> data, runtime.Object obj) {
    switch (obj.type()) {
    case ж<Unstructured> x: {
        return s.decodeToUnstructured(data, x);
    }
    case ж<UnstructuredList> x: {
        return s.decodeToList(data, x);
    }
    default: {
        var x = obj;
        return json.Unmarshal(data, x);
    }}
}

internal static error decodeToUnstructured⁔(/*this*/ unstructuredJSONScheme _, slice<byte> data, ж<Unstructured> Ꮡunstruct) {
    ref var unstruct = ref Ꮡunstruct.DerefOrNull();

    ref var m = ref heap<map<@string, any>>(new map<@string, any>(), out var Ꮡm);
    var err = json.Unmarshal(data, Ꮡm); if (err != nil) {
        return err;
    }

    unstruct.Object = m;

    return default;
}

internal partial struct decodeToList_decodeList /*dyn*/ {
    public slice<gojson.RawMessage> Items; /*`json:"items"`*/
}

internal static error decodeToList⁔(/*this*/ unstructuredJSONScheme s, slice<byte> data, ж<UnstructuredList> Ꮡlist) {
    ref var list = ref Ꮡlist.DerefOrNull();

    ref var dList = ref heap(new decodeToList_decodeList(), out var ᏑdList);
    {
        var err = json.Unmarshal(data, ᏑdList); if (err != nil) {
            return err;
        }
    }

    {
        var err = json.Unmarshal(data, Ꮡlist.ᏑObject); if (err != nil) {
            return err;
        }
    }

    @string listAPIVersion = list.GetAPIVersion();
    @string listKind = list.GetKind();
    @string itemKind = strings.TrimSuffix(listKind, "List");

    delete(list.Object, "items"u8);
    list.Items = new slice<Unstructured>(0, len(dList.Items));
    foreach (var (_, i) in range(dList.Items)) {
        var unstruct = Ꮡ(new Unstructured());
        var err = s.decodeToUnstructured((slice<byte>)i, unstruct); if (err != nil) {
            return err;
        }
        if (len(unstruct.GetKind()) == 0 && len(unstruct.GetAPIVersion()) == 0) {
            unstruct.SetKind(itemKind);
            unstruct.SetAPIVersion(listAPIVersion);
        }
        list.Items = append(list.Items, unstruct.Value);
    }
    return default;
}

partial struct jsonFallbackEncoder {
    internal runtime.Encoder encoder;
    internal runtime.Identifier identifier;
}

public static partial runtime.Encoder NewJSONFallbackEncoder(runtime.Encoder encoder) {
    var result = new map<@string, @string>{
        ["name"] = "fallback",
        ["base"] = ((@string)encoder.Identifier())
    };
    var (identifier, err) = gojson.Marshal(result);
    if (err != nil) {
        klog.Fatalf("Failed marshaling identifier for jsonFallbackEncoder: %v", err);
    }
    return new jsonFallbackEncoderжEncoder(Ꮡ(new jsonFallbackEncoder(
        encoder: encoder,
        identifier: ((runtime.Identifier)identifier)
    )));
}

internal static error Encode⁔(/*this*/ ref jsonFallbackEncoder c, runtime.Object obj, io.Writer w) {
    var err = c.encoder.Encode(obj, w);
    if (runtime.IsNotRegisteredError(err)) {
        switch (obj.type()) {
        case ж<Unstructured> _:
        case ж<UnstructuredList> _: {
            return UnstructuredJSONScheme.Encode(obj, w);
        }}

    }
    return err;
}

internal static runtime.Identifier Identifier⁔(/*this*/ ref jsonFallbackEncoder c) {
    return c.identifier;
}

} // end unstructured_package
