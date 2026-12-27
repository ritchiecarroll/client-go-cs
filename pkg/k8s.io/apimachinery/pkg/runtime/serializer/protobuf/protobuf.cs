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

namespace go.k8s.io.apimachinery.pkg.runtime.serializer;

using bytes = bytes_package;
using fmt = fmt_package;
using io = io_package;
using http = net.http_package;
using reflect = reflect_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using recognizer = global::go.k8s.io.apimachinery.pkg.runtime.serializer.recognizer_package;
using framer = global::go.k8s.io.apimachinery.pkg.util.framer_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.runtime.serializer;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.klog.v2;
using net;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class protobuf_package {

internal static slice<byte> protoEncodingPrefix = [0x6b, 0x38, 0x73, 0x00];

partial struct errNotMarshalable {
    internal reflect.Type t;
}

internal static @string Error⁔(/*this*/ errNotMarshalable e) {
    return fmt.Sprintf("object %v does not implement the protobuf marshalling interface and cannot be encoded to a protobuf message"u8, e.t);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly @string notAcceptableˢ = "NotAcceptable"u8;

internal static metav1.Status Status⁔(/*this*/ errNotMarshalable e) {
    return new metav1.Status(
        ΔStatus: metav1.StatusFailure,
        Code: http.StatusNotAcceptable,
        Reason: ((metav1.StatusReason)(@string)notAcceptableˢ),
        Message: e.Error()
    );
}

public static bool IsNotMarshalable(error err) {
    var (_, ok) = err._<errNotMarshalable>(ᐧ);
    return err != nil && ok;
}

public static ж<Serializer> NewSerializer(runtime.ObjectCreater creater, runtime.ObjectTyper typer) {
    return NewSerializerWithOptions(creater, typer, new SerializerOptions());
}

public static ж<Serializer> NewSerializerWithOptions(runtime.ObjectCreater creater, runtime.ObjectTyper typer, SerializerOptions opts) {
    return Ꮡ(new Serializer(
        prefix: protoEncodingPrefix,
        creater: creater,
        typer: typer,
        options: opts
    ));
}

partial struct Serializer {
    internal slice<byte> prefix;
    internal runtime.ObjectCreater creater;
    internal runtime.ObjectTyper typer;
    internal SerializerOptions options;
}

partial struct SerializerOptions {
    public bool StreamingCollectionsEncoding;
}

internal static runtime.Serializer _ᴛ1ʗ = new SerializerжSerializer(Ꮡ(new Serializer()));
internal static runtime.EncoderWithAllocator _ᴛ2ʗ = new SerializerжEncoderWithAllocator(Ꮡ(new Serializer()));
internal static recognizer.RecognizingDecoder _ᴛ3ʗ = new SerializerжRecognizingDecoder(Ꮡ(new Serializer()));

internal static readonly runtime.Identifier serializerIdentifier = "protobuf"u8;

internal static (runtime.Object, ж<schema.GroupVersionKind>, error) Decode⁔(/*this*/ ref Serializer s, slice<byte> originalData, ж<schema.GroupVersionKind> gvk, runtime.Object into) {
    nint prefixLen = len(s.prefix);
    switch (ᐧ) {
    case {} when len(originalData) is 0: {
        return (default, default, fmt.Errorf("empty data"u8));
    }
    case {} when len(originalData) < prefixLen || !bytes.Equal(s.prefix, originalData.slice(0, prefixLen)): {
        return (default, default, fmt.Errorf("provided data does not appear to be a protobuf message, expected prefix %v"u8, s.prefix));
    }
    case {} when len(originalData) == prefixLen: {
        return (default, default, fmt.Errorf("empty body"u8));
    }}

    var data = originalData.slice(prefixLen);
    var unk = new runtime.Unknown();
    {
        var err = unk.Unmarshal(data); if (err != nil) {
            return (default, default, err);
        }
    }

    ref var actual = ref heap<schema.GroupVersionKind>(unk.TypeMeta.GroupVersionKind(), out var Ꮡactual);
    copyKindDefaults(ref actual, gvk);

    {
        var (intoUnknown, ok) = into._<ж<runtime.Unknown>>(ᐧ); if (ok && intoUnknown != nil) {
            intoUnknown.Value = unk;
            var (okΔ1, _, _) = s.RecognizesData(unk.Raw); if (okΔ1) {
                intoUnknown.ContentType = runtime.ContentTypeProtobuf;
            }
            return (new runtime.UnknownжObject(intoUnknown), Ꮡactual, default);
        }
    }

    if (into != nil) {
        var (types, _, err) = s.typer.ObjectKinds(into);
        switch (ᐧ) {
        case {} when runtime.IsNotRegisteredError(err): {
            var (unmarshaler, ok) = into._<unmarshaler>(ᐧ);
            if (!ok) {
                return (default, Ꮡactual, new errNotMarshalable(reflect.TypeOf(into)));
            }
            unmarshaler.Reset();
            var errΔ2 = unmarshaler.Unmarshal(unk.Raw); if (errΔ2 != nil) {
                return (default, Ꮡactual, errΔ2);
            }
            return (into, Ꮡactual, default);
        }
        case {} when err != nil: {
            return (default, Ꮡactual, err);
        }
        default: {
            copyKindDefaults(ref actual, Ꮡ(types, 0));
            if (len(actual.Version) == 0 && len(actual.Group) == 0) {
                actual.Group = types[0].Group;
            }
            break;
        }}

    }

    if (len(actual.Kind) == 0) {
        return (default, Ꮡactual, runtime.NewMissingKindErr(fmt.Sprintf("%#v"u8, unk.TypeMeta)));
    }
    if (len(actual.Version) == 0) {
        return (default, Ꮡactual, runtime.NewMissingVersionErr(fmt.Sprintf("%#v"u8, unk.TypeMeta)));
    }

    return unmarshalToObject(s.typer, s.creater, Ꮡactual, into, unk.Raw);
}

internal static error EncodeWithAllocator⁔(/*this*/ ж<Serializer> Ꮡs, runtime.Object obj, io.Writer w, runtime.MemoryAllocator memAlloc) {
    return Ꮡs.encode(obj, w, memAlloc);
}

internal static error Encode⁔(/*this*/ ж<Serializer> Ꮡs, runtime.Object obj, io.Writer w) {
    return Ꮡs.encode(obj, w, new runtime.SimpleAllocatorжMemoryAllocator(Ꮡ(new runtime.SimpleAllocator())));
}

internal static error encode⁔(/*this*/ ж<Serializer> Ꮡs, runtime.Object obj, io.Writer w, runtime.MemoryAllocator memAlloc) {
    ref var s = ref Ꮡs.DerefOrNull();

    {
        var (co, ok) = obj._<runtime.CacheableObject>(ᐧ); if (ok) {
            return co.CacheEncode(s.Identifier(), [GoFunc("(*Serializer).encode.func1")] (runtime.Object objΔ1, io.Writer wΔ1) => Ꮡs.Value.doEncode(objΔ1, wΔ1, memAlloc), w);
        }
    }
    return s.doEncode(obj, w, memAlloc);
}

internal static error doEncode⁔(/*this*/ ref Serializer s, runtime.Object obj, io.Writer w, runtime.MemoryAllocator memAlloc) {
    if (memAlloc == nil) {
        klog.Error("a mandatory memory allocator wasn't provided, this might have a negative impact on performance, check invocations of EncodeWithAllocator method, falling back on runtime.SimpleAllocator");
        memAlloc = new runtime.SimpleAllocatorжMemoryAllocator(Ꮡ(new runtime.SimpleAllocator()));
    }
    var prefixSize = (uint64)len(s.prefix);

    ref var unk = ref heap(new runtime.Unknown(), out var Ꮡunk);
    switch (obj.type()) {
    case ж<runtime.Unknown> t: {
        var estimatedSize = prefixSize + (uint64)t.Size();
        var data = memAlloc.Allocate(estimatedSize);
        var (i, err) = t.MarshalTo(data.slice((nint)(prefixSize)));
        if (err != nil) {
            return err;
        }
        copy(data, s.prefix);
        (_, err) = w.Write(data.slice(0, (nint)(prefixSize + (uint64)i)));
        return err;
    }
    default: {
        var t = obj;
        var kind = obj.GetObjectKind().GroupVersionKind();
        unk = new runtime.Unknown(
            TypeMeta: new runtime.TypeMeta(
                Kind: kind.Kind,
                APIVersion: kind.GroupVersion().String()
            )
        );
        break;
    }}
    if (s.options.StreamingCollectionsEncoding) {
        var (listData, err) = getStreamingListData(obj);
        if (err == nil) {
            return streamingEncodeUnknownList(w, unk, listData, memAlloc);
        }
    }

    switch (obj.type()) {
    case {} Δt when Δt._<bufferedMarshaller>(out var t): {
        var encodedSize = (uint64)t.Size();
        var estimatedSize = prefixSize + estimateUnknownSize(Ꮡunk, encodedSize);
        var data = memAlloc.Allocate(estimatedSize);

        var (i, err) = Ꮡunk.NestedMarshalTo(data.slice((nint)(prefixSize)), t, encodedSize);
        if (err != nil) {
            return err;
        }

        copy(data, s.prefix);

        (_, err) = w.Write(data.slice(0, (nint)(prefixSize + (uint64)i)));
        return err;
    }
    case {} Δt when Δt._<unbufferedMarshaller>(out var t): {
        var (data, err) = t.Marshal();
        if (err != nil) {
            return err;
        }
        unk.Raw = data;

        var estimatedSize = prefixSize + (uint64)Ꮡunk.Size();
        data = memAlloc.Allocate(estimatedSize);

        (var i, err) = Ꮡunk.MarshalTo(data.slice((nint)(prefixSize)));
        if (err != nil) {
            return err;
        }

        copy(data, s.prefix);

        (_, err) = w.Write(data.slice(0, (nint)(prefixSize + (uint64)i)));
        return err;
    }
    default: {
        var t = obj;
        return new errNotMarshalable(reflect.TypeOf(obj));
    }}
}

internal static runtime.Identifier Identifier⁔(/*this*/ ref Serializer s) {
    return serializerIdentifier;
}

internal static (bool, bool, error) RecognizesData⁔(/*this*/ ref Serializer s, slice<byte> data) {
    return (bytes.HasPrefix(data, s.prefix), false, default);
}

internal static void copyKindDefaults(ref schema.GroupVersionKind dst, ж<schema.GroupVersionKind> Ꮡsrc) {
    ref var src = ref Ꮡsrc.DerefOrNull();

    if (Ꮡsrc == nil) {
        return;
    }
    if (len(dst.Kind) == 0) {
        dst.Kind = src.Kind;
    }
    if (len(dst.Version) == 0 && len(src.Version) > 0) {
        dst.Group = src.Group;
        dst.Version = src.Version;
    }
}

partial interface bufferedMarshaller :
    runtime.ProtobufMarshaller
{
}

partial interface bufferedReverseMarshaller :
    runtime.ProtobufReverseMarshaller
{
}

partial interface unbufferedMarshaller {
    (slice<byte>, error) Marshal();
}

partial interface unmarshaler {
    void Reset();
    error Unmarshal(slice<byte> _);
}

internal static uint64 estimateUnknownSize(ж<runtime.Unknown> unk, uint64 byteSize) {
    var size = (uint64)unk.Size();
    size += 1 + 8 + byteSize;
    return size;
}

public static ж<RawSerializer> NewRawSerializer(runtime.ObjectCreater creater, runtime.ObjectTyper typer) {
    return Ꮡ(new RawSerializer(
        creater: creater,
        typer: typer
    ));
}

partial struct RawSerializer {
    internal runtime.ObjectCreater creater;
    internal runtime.ObjectTyper typer;
}

internal static runtime.Serializer _ᴛ4ʗ = new RawSerializerжSerializer(Ꮡ(new RawSerializer()));

internal static readonly runtime.Identifier rawSerializerIdentifier = "raw-protobuf"u8;

internal static (runtime.Object, ж<schema.GroupVersionKind>, error) Decode⁔(/*this*/ ж<RawSerializer> Ꮡs, slice<byte> originalData, ж<schema.GroupVersionKind> gvk, runtime.Object into) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (into == nil) {
        return (default, default, fmt.Errorf("this serializer requires an object to decode into: %#v"u8, Ꮡs.OrTypedNil()));
    }

    if (len(originalData) == 0) {
        return (default, default, fmt.Errorf("empty data"u8));
    }
    var data = originalData;

    var actual = Ꮡ(new schema.GroupVersionKind());
    copyKindDefaults(ref (actual).DerefOrNull(), gvk);

    {
        var (intoUnknown, ok) = into._<ж<runtime.Unknown>>(ᐧ); if (ok && intoUnknown != nil) {
            intoUnknown.Raw = data;
            intoUnknown.ContentEncoding = "";
            intoUnknown.ContentType = runtime.ContentTypeProtobuf;
            intoUnknown.of(runtime.Unknown.ᏑTypeMeta).SetGroupVersionKind(actual.Value);
            return (new runtime.UnknownжObject(intoUnknown), actual, default);
        }
    }

    var (types, _, err) = s.typer.ObjectKinds(into);
    switch (ᐧ) {
    case {} when runtime.IsNotRegisteredError(err): {
        var (unmarshaler, ok) = into._<unmarshaler>(ᐧ);
        if (!ok) {
            return (default, actual, new errNotMarshalable(reflect.TypeOf(into)));
        }
        unmarshaler.Reset();
        var errΔ2 = unmarshaler.Unmarshal(data); if (errΔ2 != nil) {
            return (default, actual, errΔ2);
        }
        return (into, actual, default);
    }
    case {} when err != nil: {
        return (default, actual, err);
    }
    default: {
        copyKindDefaults(ref (actual).DerefOrNull(), Ꮡ(types, 0));
        if (len(actual.Version) == 0 && len(actual.Group) == 0) {
            actual.Group = types[0].Group;
        }
        break;
    }}

    if (len(actual.Kind) == 0) {
        return (default, actual, runtime.NewMissingKindErr("<protobuf encoded body - must provide default type>"));
    }
    if (len(actual.Version) == 0) {
        return (default, actual, runtime.NewMissingVersionErr("<protobuf encoded body - must provide default type>"));
    }

    return unmarshalToObject(s.typer, s.creater, actual, into, data);
}

internal static partial (runtime.Object, ж<schema.GroupVersionKind>, error) unmarshalToObject(runtime.ObjectTyper typer, runtime.ObjectCreater creater, ж<schema.GroupVersionKind> Ꮡactual, runtime.Object into, slice<byte> data) {
    ref var actual = ref Ꮡactual.DerefOrNull();

    var (obj, err) = runtime.UseOrCreateObject(typer, creater, actual, into);
    if (err != nil) {
        return (default, Ꮡactual, err);
    }

    var (unmarshaler, ok) = obj._<unmarshaler>(ᐧ);
    if (!ok) {
        return (default, Ꮡactual, new errNotMarshalable(reflect.TypeOf(obj)));
    }
    unmarshaler.Reset();
    var errΔ1 = unmarshaler.Unmarshal(data); if (errΔ1 != nil) {
        return (default, Ꮡactual, errΔ1);
    }
    if (Ꮡactual != nil) {
        obj.GetObjectKind().SetGroupVersionKind(actual);
    }
    return (obj, Ꮡactual, default);
}

internal static error Encode⁔(/*this*/ ж<RawSerializer> Ꮡs, runtime.Object obj, io.Writer w) {
    return Ꮡs.encode(obj, w, new runtime.SimpleAllocatorжMemoryAllocator(Ꮡ(new runtime.SimpleAllocator())));
}

internal static error EncodeWithAllocator⁔(/*this*/ ж<RawSerializer> Ꮡs, runtime.Object obj, io.Writer w, runtime.MemoryAllocator memAlloc) {
    return Ꮡs.encode(obj, w, memAlloc);
}

internal static error encode⁔(/*this*/ ж<RawSerializer> Ꮡs, runtime.Object obj, io.Writer w, runtime.MemoryAllocator memAlloc) {
    ref var s = ref Ꮡs.DerefOrNull();

    {
        var (co, ok) = obj._<runtime.CacheableObject>(ᐧ); if (ok) {
            return co.CacheEncode(s.Identifier(), [GoFunc("(*RawSerializer).encode.func1")] (runtime.Object objΔ1, io.Writer wΔ1) => Ꮡs.Value.doEncode(objΔ1, wΔ1, memAlloc), w);
        }
    }
    return s.doEncode(obj, w, memAlloc);
}

internal static error doEncode⁔(/*this*/ ref RawSerializer s, runtime.Object obj, io.Writer w, runtime.MemoryAllocator memAlloc) {
    var (_, err) = doEncode(obj, w, nil, memAlloc);
    return err;
}

internal static partial (nint size, error err) doEncodeWithHeader(any obj, io.Writer w, byte field, nint precomputedSizeʗp, slice<byte> headerScratch, runtime.MemoryAllocator memAlloc) {
    nint size = default;
    error err = default;
    ref var precomputedSize = ref heap(precomputedSizeʗp, out var ᏑprecomputedSize);

    var header = headerScratch.slice(0, 1 + sovGenerated((uint64)precomputedSize));
    header[0] = field;
    encodeVarintGenerated(header, len(header), (uint64)precomputedSize);
    (var n, err) = w.Write(header);
    size += n;
    if (err != nil) {
        return (size, err);
    }
    (n, err) = doEncode(obj, w, ᏑprecomputedSize, memAlloc);
    size += n;
    if (err != nil) {
        return (size, err);
    }
    if (n != precomputedSize) {
        return (size, fmt.Errorf("the size value was %d, but doEncode wrote %d bytes to data"u8, precomputedSize, n));
    }
    return (size, default);
}

internal static (nint, error) doEncode(any obj, io.Writer w, ж<nint> ᏑprecomputedObjSize, runtime.MemoryAllocator memAlloc) {
    ref var precomputedObjSize = ref ᏑprecomputedObjSize.DerefOrNull();

    if (memAlloc == nil) {
        klog.Error("a mandatory memory allocator wasn't provided, this might have a negative impact on performance, check invocations of EncodeWithAllocator method, falling back on runtime.SimpleAllocator");
        memAlloc = new runtime.SimpleAllocatorжMemoryAllocator(Ꮡ(new runtime.SimpleAllocator()));
    }
    switch (obj.type()) {
    case {} Δt when Δt._<bufferedReverseMarshaller>(out var t): {
        if (ᏑprecomputedObjSize == nil) {
            ref var s = ref heap<nint>(t.Size(), out var Ꮡs);
            ᏑprecomputedObjSize = Ꮡs; precomputedObjSize = ref ᏑprecomputedObjSize.DerefOrNull();
        }
        var data = memAlloc.Allocate((uint64)(precomputedObjSize));

        var (n, err) = t.MarshalToSizedBuffer(data);
        if (err != nil) {
            return (0, err);
        }
        return w.Write(data.slice(0, n));
    }
    case {} Δt when Δt._<bufferedMarshaller>(out var t): {
        if (ᏑprecomputedObjSize == nil) {
            ref var s = ref heap<nint>(t.Size(), out var Ꮡs);
            ᏑprecomputedObjSize = Ꮡs; precomputedObjSize = ref ᏑprecomputedObjSize.DerefOrNull();
        }
        var data = memAlloc.Allocate((uint64)(precomputedObjSize));

        var (n, err) = t.MarshalTo(data);
        if (err != nil) {
            return (0, err);
        }
        return w.Write(data.slice(0, n));
    }
    case {} Δt when Δt._<unbufferedMarshaller>(out var t): {
        var (data, err) = t.Marshal();
        if (err != nil) {
            return (0, err);
        }
        return w.Write(data);
    }
    default: {
        var t = obj;
        return (0, new errNotMarshalable(reflect.TypeOf(obj)));
    }}
}

internal static runtime.Identifier Identifier⁔(/*this*/ ref RawSerializer s) {
    return rawSerializerIdentifier;
}

public static readonly ж<lengthDelimitedFramer> ᏑLengthDelimitedFramer = new StaticBox<lengthDelimitedFramer>(new lengthDelimitedFramer());
public static ref lengthDelimitedFramer LengthDelimitedFramer => ref ((StaticBox<lengthDelimitedFramer>)ᏑLengthDelimitedFramer).ValueSlot;

public partial struct lengthDelimitedFramer {
}

internal static io.Writer NewFrameWriter⁔(/*this*/ lengthDelimitedFramer _, io.Writer w) {
    return framer.NewLengthDelimitedFrameWriter(w);
}

internal static io.ReadCloser NewFrameReader⁔(/*this*/ lengthDelimitedFramer _, io.ReadCloser r) {
    return framer.NewLengthDelimitedFrameReader(r);
}

} // end protobuf_package
