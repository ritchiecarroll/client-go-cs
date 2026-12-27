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

using binary = encoding.binary_package;
using errors = errors_package;
using io = io_package;
using bits = math.bits_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using conversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using math;
using reflect = reflect_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class protobuf_package {

internal static error errFieldCount = errors.New("expected ListType to have 3 fields");
internal static error errTypeMetaField = errors.New("expected TypeMeta field to have TypeMeta type");
internal static error errTypeMetaProtobufTag = errors.New(@"expected TypeMeta protobuf field tag to be """"");
internal static error errListMetaField = errors.New("expected ListMeta field to have ListMeta type");
internal static error errListMetaProtobufTag = errors.New(@"expected ListMeta protobuf field tag to be ""bytes,1,opt,name=metadata""");
internal static error errItemsProtobufTag = errors.New(@"expected Items protobuf field tag to be ""bytes,2,rep,name=items""");
internal static error errItemsSizer = errors.New(@"expected Items elements to implement proto.Sizer");

internal static partial (streamingListData data, error err) getStreamingListData(runtime.Object list) {
    streamingListData data = default;
    error err = default;

    (var listValue, err) = conversion.EnforcePtr(list);
    if (err != nil) {
        return (data, err);
    }
    var listType = listValue.Type();
    if (listType.NumField() != 3) {
        return (data, errFieldCount);
    }
    var (_, ok) = listValue.Field(0).Interface()._<metav1.TypeMeta>(ᐧ);
    if (!ok) {
        return (data, errTypeMetaField);
    }
    if (listType.Field(0).Tag.Get("protobuf") != ""u8) {
        return (data, errTypeMetaProtobufTag);
    }
    (var listMeta, ok) = listValue.Field(1).Interface()._<metav1.ListMeta>(ᐧ);
    if (!ok) {
        return (data, errListMetaField);
    }
    if (listType.Field(1).Tag.Get("protobuf") != "bytes,1,opt,name=metadata"u8) {
        return (data, errListMetaProtobufTag);
    }
    data.listMeta = listMeta;
    if (listType.Field(2).Tag.Get("protobuf") != "bytes,2,rep,name=items"u8) {
        return (data, errItemsProtobufTag);
    }
    (var items, err) = meta.ExtractList(list);
    if (err != nil) {
        return (data, err);
    }
    data.items = items;
    (data.totalSize, data.listMetaSize, data.itemsSizes, err) = listSize(listMeta, items);
    return (data, err);
}

partial struct streamingListData {
    internal nint totalSize;
    internal nint listMetaSize;
    internal metav1.ListMeta listMeta;
    internal slice<nint> itemsSizes;
    internal slice<runtime.Object> items;
}

partial interface sizer {
    nint Size();
}

internal static (nint totalSize, nint listMetaSize, slice<nint> itemSizes, error err) listSize(metav1.ListMeta listMetaʗp, slice<runtime.Object> items) {
    nint totalSize = default;
    nint listMetaSize = default;
    slice<nint> itemSizes = default;
    ref var listMeta = ref heap(listMetaʗp, out var ᏑlistMeta);

    listMetaSize = ᏑlistMeta.Size();
    totalSize += 1 + sovGenerated((uint64)listMetaSize) + listMetaSize;
    itemSizes = new slice<nint>(len(items));
    foreach (var (i, item) in range(items)) {
        var (sizer, ok) = item._<sizer>(ᐧ);
        if (!ok) {
            return (totalSize, listMetaSize, default, errItemsSizer);
        }
        nint n = sizer.Size();
        itemSizes[i] = n;
        totalSize += 1 + sovGenerated((uint64)n) + n;
    }
    return (totalSize, listMetaSize, itemSizes, default);
}

internal static error streamingEncodeUnknownList(io.Writer w, runtime.Unknown unkʗp, streamingListData listData, runtime.MemoryAllocator memAlloc) {
    ref var unk = ref heap(unkʗp, out var Ꮡunk);

    var (_, err) = w.Write(protoEncodingPrefix);
    if (err != nil) {
        return err;
    }
    var listDataʗ1 = listData;
    var encodeList = [GoFunc("streamingEncodeUnknownList.func1")] (io.Writer writer) => streamingEncodeList(writer, listDataʗ1, memAlloc);
    (_, err) = Ꮡunk.MarshalToWriter(w, listData.totalSize, encodeList);
    return err;
}

internal static (nint size, error err) streamingEncodeList(io.Writer w, streamingListData listDataʗp, runtime.MemoryAllocator memAlloc) {
    nint size = default;
    error err = default;
    ref var listData = ref heap(listDataʗp, out var ᏑlistData);

    var headerScratch = new slice<byte>(1 + binary.MaxVarintLen64);
    (var n, err) = doEncodeWithHeader(ᏑlistData.ᏑlistMeta, w, 0xa, listData.listMetaSize, headerScratch, memAlloc);
    size += n;
    if (err != nil) {
        return (size, err);
    }
    foreach (var (i, item) in range(listData.items)) {
        var (nΔ1, errΔ1) = doEncodeWithHeader(item, w, 0x12, listData.itemsSizes[i], headerScratch, memAlloc);
        size += nΔ1;
        if (errΔ1 != nil) {
            return (size, errΔ1);
        }
    }
    return (size, default);
}

internal static nint sovGenerated(uint64 v) {
    return (bits.Len64(v | 1) + 6) / 7;
}

internal static nint encodeVarintGenerated(slice<byte> dAtA, nint offset, uint64 v) {
    offset -= sovGenerated(v);
    nint @base = offset;
    while (v >= (uint64)1 << 7) {
        dAtA[offset] = (uint8)(v & 0x7f | 0x80);
        v >>= 7;
        offset++;
    }
    dAtA[offset] = (uint8)v;
    return @base;
}

} // end protobuf_package
