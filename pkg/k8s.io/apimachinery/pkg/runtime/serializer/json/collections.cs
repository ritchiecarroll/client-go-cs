/*
Copyright 2025 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.runtime.serializer;

using bytes = bytes_package;
using json = encoding.json_package;
using fmt = fmt_package;
using io = io_package;
using sort = sort_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using conversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using reflect = reflect_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class json_package {

internal static (bool, error) streamEncodeCollections(runtime.Object obj, io.Writer w) {
    var (list, ok) = obj._<ж<unstructured.UnstructuredList>>(ᐧ);
    if (ok) {
        return (true, newStreamEncoder(w).encodeUnstructuredList(list));
    }
    var (_, okΔ1) = obj._<json.Marshaler>(ᐧ); if (okΔ1) {
        return (false, default);
    }
    var (typeMeta, listMeta, items, err) = getListMeta(obj);
    if (err == nil) {
        return (true, newStreamEncoder(w).encodeList(typeMeta, listMeta, items));
    }
    return (false, default);
}

internal static partial (metav1.TypeMeta, metav1.ListMeta, slice<runtime.Object>, error) getListMeta(runtime.Object list) {
    var (listValue, err) = conversion.EnforcePtr(list);
    if (err != nil) {
        return (new metav1.TypeMeta(), new metav1.ListMeta(), default, err);
    }
    var listType = listValue.Type();
    if (listType.NumField() != 3) {
        return (new metav1.TypeMeta(), new metav1.ListMeta(), default, fmt.Errorf("expected ListType to have 3 fields"u8));
    }
    var (typeMeta, ok) = listValue.Field(0).Interface()._<metav1.TypeMeta>(ᐧ);
    if (!ok) {
        return (new metav1.TypeMeta(), new metav1.ListMeta(), default, fmt.Errorf("expected TypeMeta field to have TypeMeta type"u8));
    }
    if (!listType.Field(0).Anonymous) {
        return (new metav1.TypeMeta(), new metav1.ListMeta(), default, fmt.Errorf(@"expected TypeMeta json field tag to be embedded"u8));
    }
    var (jsonTag, jsonTagExists) = listType.Field(0).Tag.Lookup("json"); if (!jsonTagExists) {
        return (new metav1.TypeMeta(), new metav1.ListMeta(), default, fmt.Errorf(@"expected TypeMeta json field tag"u8));
    } else if (jsonTag != ""u8 && jsonTag != ",inline"u8) {
        return (new metav1.TypeMeta(), new metav1.ListMeta(), default, fmt.Errorf(@"expected TypeMeta json field tag to be """" or "",inline"""u8));
    }
    (var listMeta, ok) = listValue.Field(1).Interface()._<metav1.ListMeta>(ᐧ);
    if (!ok) {
        return (new metav1.TypeMeta(), new metav1.ListMeta(), default, fmt.Errorf("expected ListMeta field to have ListMeta type"u8));
    }
    if (listType.Field(1).Tag.Get("json") != "metadata,omitempty"u8) {
        return (new metav1.TypeMeta(), new metav1.ListMeta(), default, fmt.Errorf(@"expected ListMeta json field tag to be ""metadata,omitempty"""u8));
    }
    (var items, err) = meta.ExtractList(list);
    if (err != nil) {
        return (new metav1.TypeMeta(), new metav1.ListMeta(), default, err);
    }
    if (listType.Field(2).Tag.Get("json") != "items"u8) {
        return (new metav1.TypeMeta(), new metav1.ListMeta(), default, fmt.Errorf(@"expected Items json field tag to be ""items"""u8));
    }
    return (typeMeta, listMeta, items, default);
}

partial struct streamEncoder {
    internal io.Writer w;
    internal bytes.Buffer buf;
    internal ж<json.Encoder> json;
}

internal static ж<streamEncoder> newStreamEncoder(io.Writer w) {
    var e = Ꮡ(new streamEncoder(w: w));
    e.json = json.NewEncoder(new bytes_BufferжWriter(e.Ꮡbuf));
    return e;
}

internal static partial error encodeList⁔(/*this*/ ref streamEncoder e, metav1.TypeMeta typeMeta, metav1.ListMeta listMeta, slice<runtime.Object> items) {
    var (_, errΔ1) = e.w.Write(slice<byte>(@"{"u8)); if (errΔ1 != nil) {
        return errΔ1;
    }

    if (typeMeta.Kind != ""u8) {
        var errΔ2 = e.encodeKeyValuePair("kind", typeMeta.Kind, slice<byte>(","u8)); if (errΔ2 != nil) {
            return errΔ2;
        }
    }
    if (typeMeta.APIVersion != ""u8) {
        var errΔ3 = e.encodeKeyValuePair("apiVersion", typeMeta.APIVersion, slice<byte>(","u8)); if (errΔ3 != nil) {
            return errΔ3;
        }
    }

    var errΔ4 = e.encodeKeyValuePair("metadata", listMeta, slice<byte>(","u8)); if (errΔ4 != nil) {
        return errΔ4;
    }

    var errΔ5 = e.encodeItemsObjectSlice(items); if (errΔ5 != nil) {
        return errΔ5;
    }

    var (_, err) = e.w.Write(slice<byte>("}\n"u8));
    return err;
}

internal static error /*err*/ encodeItemsObjectSlice⁔(/*this*/ ref streamEncoder e, slice<runtime.Object> items) {
    error err = default;

    if (items == nil) {
        var errΔ1 = e.encodeKeyValuePair("items", default, default);
        return errΔ1;
    }
    (_, err) = e.w.Write(slice<byte>(@"""items"":["u8));
    if (err != nil) {
        return err;
    }
    var suffix = slice<byte>(","u8);
    foreach (var (i, item) in range(items)) {
        if (i == len(items) - 1) {
            suffix = default;
        }
        var errΔ2 = e.encodeValue(item, suffix);
        if (errΔ2 != nil) {
            return errΔ2;
        }
    }
    (_, err) = e.w.Write(slice<byte>("]"u8));
    if (err != nil) {
        return err;
    }
    return err;
}

internal static error encodeUnstructuredList⁔(/*this*/ ref streamEncoder e, ж<unstructured.UnstructuredList> Ꮡlist) {
    ref var list = ref Ꮡlist.DerefOrNull();

    var (_, err) = e.w.Write(slice<byte>(@"{"u8));
    if (err != nil) {
        return err;
    }
    var keys = new slice<@string>(0, len(list.Object) + 1);
    foreach (var (key, _) in list.Object) {
        keys = append(keys, key);
    }
    var (_, exists) = list.Object["items", ꟷ]; if (!exists) {
        keys = append(keys, (@string)"items");
    }
    sort.Strings(keys);

    var suffix = slice<byte>(","u8);
    foreach (var (i, key) in range(keys)) {
        if (i == len(keys) - 1) {
            suffix = default;
        }
        if (key == "items"u8) {
            err = e.encodeItemsUnstructuredSlice(list.Items, suffix);
        } else {
            err = e.encodeKeyValuePair(key, list.Object[key], suffix);
        }
        if (err != nil) {
            return err;
        }
    }
    (_, err) = e.w.Write(slice<byte>("}\n"u8));
    return err;
}

internal static error /*err*/ encodeItemsUnstructuredSlice⁔(/*this*/ ref streamEncoder e, slice<unstructured.Unstructured> items, slice<byte> suffix) {
    error err = default;

    (_, err) = e.w.Write(slice<byte>(@"""items"":["u8));
    if (err != nil) {
        return err;
    }
    var comma = slice<byte>(","u8);
    foreach (var (i, item) in range(items)) {
        if (i == len(items) - 1) {
            comma = default;
        }
        var errΔ1 = e.encodeValue(item.Object, comma);
        if (errΔ1 != nil) {
            return errΔ1;
        }
    }
    (_, err) = e.w.Write(slice<byte>("]"u8));
    if (err != nil) {
        return err;
    }
    if (len(suffix) > 0) {
        (_, err) = e.w.Write(suffix);
    }
    return err;
}

internal static error /*err*/ encodeKeyValuePair⁔(/*this*/ ref streamEncoder e, @string key, any value, slice<byte> suffix) {
    error err = default;

    err = e.encodeValue(key, slice<byte>(":"u8));
    if (err != nil) {
        return err;
    }
    err = e.encodeValue(value, suffix);
    if (err != nil) {
        return err;
    }
    return err;
}

internal static partial error encodeValue⁔(/*this*/ ref streamEncoder e, any value, slice<byte> suffix) {
    e.buf.Reset();
    var errΔ1 = e.json.Encode(value); if (errΔ1 != nil) {
        return errΔ1;
    }
    e.buf.Truncate(e.buf.Len() - 1);
    e.buf.Write(suffix);
    var evalᴛ1 = e.buf.Bytes();
    var (_, err) = e.w.Write(evalᴛ1);
    return err;
}

} // end json_package
