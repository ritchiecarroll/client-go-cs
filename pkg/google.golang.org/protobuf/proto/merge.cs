// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf;

using fmt = fmt_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoiface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using global::go.google.golang.org.protobuf.reflect;
using global::go.google.golang.org.protobuf.runtime;

partial class proto_package {

public static partial void Merge(Message dst, Message src) {
    var (dstMsg, srcMsg) = (dst.ProtoReflect(), src.ProtoReflect());
    if (!AreEqual(dstMsg.Descriptor(), srcMsg.Descriptor())) {
        protoreflect.FullName got = dstMsg.Descriptor().FullName();
        protoreflect.FullName want = srcMsg.Descriptor().FullName(); if (got != want) {
            throw panic(fmt.Sprintf("descriptor mismatch: %v != %v"u8, got, want));
        }
        throw panic("descriptor mismatch");
    }
    new mergeOptions().mergeMessage(dstMsg, srcMsg);
}

public static partial Message Clone(Message m) {
    if (m == nil) {
        return default;
    }
    var src = m.ProtoReflect();
    if (!src.IsValid()) {
        return src.Type().Zero().Interface();
    }
    var dst = src.New();
    new mergeOptions().mergeMessage(dst, src);
    return dst.Interface();
}

public static M CloneOf<M, MΔProtoMessage>(M m)
    where MΔProtoMessage : struct, protoreflectꓸProtoMessageΔshape<M>
{
    m = m.ΔCopy();

    return Clone(((any)(m).OrTypedNilOf())?._<protoreflect.ProtoMessage>())._<M>();
}

partial struct mergeOptions {
}

internal static void mergeMessage⁔(/*this*/ mergeOptions o, protoreflect.Message dst, protoreflect.Message src) {
    var methods = protoMethods(dst);
    if (methods != nil && (~methods).Merge != nil) {
        var @in = new protoifaceꓸMergeInput(
            Destination: dst,
            Source: src
        );
        var @out = (~methods).Merge(@in);
        if ((protoifaceꓸMergeOutputFlags)(@out.Flags & protoiface.MergeComplete) != 0) {
            return;
        }
    }

    if (!dst.IsValid()) {
        throw panic(fmt.Sprintf("cannot merge into invalid %v message"u8, dst.Descriptor().FullName()));
    }

    var oʗ1 = o;
    src.Range([GoFunc("mergeOptions.mergeMessage.func1")] (protoreflect.FieldDescriptor fd, protoreflect.Value v) => {
        switch (ᐧ) {
        case {} when fd.IsList(): {
            oʗ1.mergeList(dst.Mutable(fd).List(), v.List(), fd);
            break;
        }
        case {} when fd.IsMap(): {
            oʗ1.mergeMap(dst.Mutable(fd).Map(), v.Map(), fd.MapValue());
            break;
        }
        case {} when fd.Message() != nil: {
            oʗ1.mergeMessage(dst.Mutable(fd).Message(), v.Message());
            break;
        }
        case {} when fd.Kind() == protoreflect.BytesKind: {
            dst.Set(fd, oʗ1.cloneBytes(v));
            break;
        }
        default: {
            dst.Set(fd, v);
            break;
        }}

        return true;
    });

    if (len(src.GetUnknown()) > 0) {
        dst.SetUnknown(appendꓸꓸꓸ(dst.GetUnknown(), src.GetUnknown()));
    }
}

internal static void mergeList⁔(/*this*/ mergeOptions o, protoreflect.List dst, protoreflect.List src, protoreflect.FieldDescriptor fd) {
    for ((nint i, nint n) = (0, src.Len()); i < n; i++) {
        var v = src.Get(i);
        switch (ᐧ) {
        case {} when fd.Message() != nil: {
            var dstv = dst.NewElement();
            o.mergeMessage(dstv.Message(), v.Message());
            dst.Append(dstv);
            break;
        }
        case {} when fd.Kind() == protoreflect.BytesKind: {
            dst.Append(o.cloneBytes(v));
            break;
        }
        default: {
            dst.Append(v);
            break;
        }}

    }
}

internal static void mergeMap⁔(/*this*/ mergeOptions o, protoreflect.Map dst, protoreflect.Map src, protoreflect.FieldDescriptor fd) {
    var oʗ1 = o;
    src.Range([GoFunc("mergeOptions.mergeMap.func1")] (protoreflect.MapKey k, protoreflect.Value v) => {
        switch (ᐧ) {
        case {} when fd.Message() != nil: {
            var dstv = dst.NewValue();
            oʗ1.mergeMessage(dstv.Message(), v.Message());
            dst.Set(k, dstv);
            break;
        }
        case {} when fd.Kind() == protoreflect.BytesKind: {
            dst.Set(k, oʗ1.cloneBytes(v));
            break;
        }
        default: {
            dst.Set(k, v);
            break;
        }}

        return true;
    });
}

internal static protoreflect.Value cloneBytes⁔(/*this*/ mergeOptions o, protoreflect.Value v) {
    return protoreflect.ValueOfBytes(appendꓸꓸꓸ(slice<byte>([]), v.Bytes()));
}

} // end proto_package
