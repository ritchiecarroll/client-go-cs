/*
Copyright The Kubernetes Authors.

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

using json = encoding.json_package;
using fmt = fmt_package;
using io = io_package;
using maps = maps_package;
using rand = math.rand_package;
using reflect = reflect_package;
using slices = slices_package;
using sort = sort_package;
using conversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using modes = global::go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.@internal.modes_package;
using Δcbor = github.com.fxamacker.cbor.v2.cbor_package;
using encoding;
using github.com.fxamacker.cbor.v2;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using global::go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.@internal;
using iter = iter_package;
using math;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class cbor_package {

internal static (bool, error) streamEncodeCollections(runtime.Object obj, io.Writer w, modes.EncMode mode) {
    var (list, ok) = obj._<ж<unstructured.UnstructuredList>>(ᐧ);
    if (ok) {
        return (true, streamingEncodeUnstructuredList(w, ref (list).DerefOrNull(), mode));
    }
    var (_, okΔ1) = obj._<Δcbor.Marshaler>(ᐧ); if (okΔ1) {
        return (false, default);
    }
    var (_, okΔ2) = obj._<json.Marshaler>(ᐧ); if (okΔ2) {
        return (false, default);
    }
    var (typeMeta, listMeta, items, err) = getListMeta(obj);
    if (err == nil) {
        return (true, streamingEncodeList(w, typeMeta, listMeta, items, mode));
    }
    return (false, default);
}

internal static (metav1.TypeMeta, metav1.ListMeta, slice<any>, error) getListMeta(runtime.Object list) {
    var (listValue, err) = conversion.EnforcePtr(list);
    if (err != nil) {
        return (new metav1.TypeMeta(), new metav1.ListMeta(), default, err);
    }
    var listType = listValue.Type();
    if (listType.NumField() != 3) {
        return (new metav1.TypeMeta(), new metav1.ListMeta(), default, fmt.Errorf("expected ListType to have 3 fields"u8));
    }
    for (nint i = 0; i < listType.NumField(); i++) {
        var (_, okΔ1) = listType.Field(i).Tag.Lookup("cbor"); if (okΔ1) {
            return (new metav1.TypeMeta(), new metav1.ListMeta(), default, fmt.Errorf("expected list field %d to have no cbor tag"u8, i));
        }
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
    if (listType.Field(2).Tag.Get("json") != "items"u8) {
        return (new metav1.TypeMeta(), new metav1.ListMeta(), default, fmt.Errorf(@"expected Items json field tag to be ""items"""u8));
    }
    (var items, err) = getListItems(listValue.Field(2));
    if (err != nil) {
        return (new metav1.TypeMeta(), new metav1.ListMeta(), default, err);
    }
    return (typeMeta, listMeta, items, default);
}

internal static (slice<any>, error) getListItems(reflect.Value itemsValue) {
    if (itemsValue.Kind() != reflect.Slice) {
        return (default, fmt.Errorf("expected Items field to be a slice, got %s"u8, itemsValue.Kind()));
    }
    if (itemsValue.IsNil()) {
        return (default, default);
    }
    var items = new slice<any>(itemsValue.Len());
    foreach (var i in range(len(items))) {
        items[i] = itemsValue.Index(i).Addr().Interface();
    }
    return (items, default);
}

partial struct cborMapEntry {
    internal @string key;
    internal Func<error> write;
}

internal static error streamingEncodeList(io.Writer w, metav1.TypeMeta typeMeta, metav1.ListMeta listMeta, slice<any> items, modes.EncMode mode) {
    slice<cborMapEntry> entries = default;

    if (typeMeta.Kind != ""u8) {
            var modeʗ1 = mode;
            var typeMetaʗ1 = typeMeta;
        entries = append(entries, new cborMapEntry(
            key: "kind",
            write: [GoFunc("streamingEncodeList.func1")] () => encodeKeyValuePair(w, "kind", typeMetaʗ1.Kind, modeʗ1)
        ));
    }
        var itemsʗ1 = items;
        var modeʗ2 = mode;
    entries = append(entries, new cborMapEntry(
        key: "items",
        write: [GoFunc("streamingEncodeList.func2")] error () => {
            {
                var err = modeʗ2.MarshalTo("items", w); if (err != nil) {
                    return err;
                }
            }
            if (itemsʗ1 == nil) {
                var (_, err) = w.Write([0xf6]);
                return err;
            }
            {
                var err = writeArrayHead(w, len(itemsʗ1)); if (err != nil) {
                    return err;
                }
            }
            foreach (var (_, item) in range(itemsʗ1)) {
                var err = modeʗ2.MarshalTo(item, w); if (err != nil) {
                    return err;
                }
            }
            return default;
        }
    ));
        var listMetaʗ1 = listMeta;
        var modeʗ3 = mode;
    entries = append(entries, new cborMapEntry(
        key: "metadata",
        write: [GoFunc("streamingEncodeList.func3")] () => encodeKeyValuePair(w, "metadata", listMetaʗ1, modeʗ3)
    ));
    if (typeMeta.APIVersion != ""u8) {
            var modeʗ4 = mode;
            var typeMetaʗ2 = typeMeta;
        entries = append(entries, new cborMapEntry(
            key: "apiVersion",
            write: [GoFunc("streamingEncodeList.func4")] () => encodeKeyValuePair(w, "apiVersion", typeMetaʗ2.APIVersion, modeʗ4)
        ));
    }

    nint start = 0;
    if (!mode.IsDeterministic() && len(entries) > 0) {
        start = rand.Intn(len(entries));
    }

    {
        var err = writeMapHead(w, len(entries)); if (err != nil) {
            return err;
        }
    }

    for (nint i = 0; i < len(entries); i++) {
        var entry = entries[(start + i) % len(entries)];
        var err = entry.write(); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static error streamingEncodeUnstructuredList(io.Writer w, ref unstructured.UnstructuredList list, modes.EncMode mode) {
    var keys = slices.Collect(maps.Keys<map<@string, any>, @string, any>(list.Object));
    var (_, exists) = list.Object["items", ꟷ]; if (!exists) {
        keys = append(keys, (@string)"items");
    }
    if (mode.IsDeterministic()) {
        var keysʗ1 = keys;
        sort.Slice(keys, [GoFunc("streamingEncodeUnstructuredList.func1")] (nint i, nint j) => {
            if (len(keysʗ1[i]) != len(keysʗ1[j])) {
                return len(keysʗ1[i]) < len(keysʗ1[j]);
            }
            return keysʗ1[i] < keysʗ1[j];
        });
    }

    {
        var err = writeMapHead(w, len(keys)); if (err != nil) {
            return err;
        }
    }

    foreach (var (_, key) in range(keys)) {
        {
            var err = mode.MarshalTo(key, w); if (err != nil) {
                return err;
            }
        }
        if (key == "items"u8) {
            {
                var err = writeArrayHead(w, len(list.Items)); if (err != nil) {
                    return err;
                }
            }
            foreach (var (_, item) in range(list.Items)) {
                var err = mode.MarshalTo(item.Object, w); if (err != nil) {
                    return err;
                }
            }
        } else {
            var err = mode.MarshalTo(list.Object[key], w); if (err != nil) {
                return err;
            }
        }
    }
    return default;
}

internal static error encodeKeyValuePair(io.Writer w, @string key, any value, modes.EncMode mode) {
    {
        var err = mode.MarshalTo(key, w); if (err != nil) {
            return err;
        }
    }
    {
        var err = mode.MarshalTo(value, w); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal const byte cborTypeArray = 0x80;
internal const byte cborTypeMap = 0xa0;

internal static error writeMapHead(io.Writer w, nint n) {
    return writeCollectionHead(w, cborTypeMap, (int64)n);
}

internal static error writeArrayHead(io.Writer w, nint n) {
    return writeCollectionHead(w, cborTypeArray, (int64)n);
}

internal static error writeCollectionHead(io.Writer w, byte @base, int64 n) {
    switch (ᐧ) {
    case {} when n is <= 23: {
        var (_, err) = w.Write([(byte)(@base + (byte)n)]);
        return err;
    }
    case {} when n is <= 0xFF: {
        var (_, err) = w.Write([(byte)(@base | 24), (byte)n]);
        return err;
    }
    case {} when n is <= 0xFFFF: {
        var (_, err) = w.Write([(byte)(@base | 25), (byte)(n >> 8), (byte)n]);
        return err;
    }
    case {} when n is <= 0xFFFFFFFFL: {
        var (_, err) = w.Write([(byte)(@base | 26), (byte)(n >> 24), (byte)(n >> 16), (byte)(n >> 8), (byte)n]);
        return err;
    }
    default: {
        var (_, err) = w.Write([
            (byte)(@base | 27), (byte)(n >> 56), (byte)(n >> 48), (byte)(n >> 40), (byte)(n >> 32), (byte)(n >> 24), (byte)(n >> 16),
            (byte)(n >> 8), (byte)n
        ]);
        return err;
    }}

}

} // end cbor_package
