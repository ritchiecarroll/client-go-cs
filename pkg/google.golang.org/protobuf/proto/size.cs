// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf;

using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using messageset = global::go.google.golang.org.protobuf.@internal.encoding.messageset_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoiface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using global::go.google.golang.org.protobuf.@internal.encoding;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;
using global::go.google.golang.org.protobuf.runtime;

partial class proto_package {

public static partial nint Size(Message m) {
    return new MarshalOptions().Size(m);
}

internal static partial nint Size⁔(/*this*/ MarshalOptions o, Message m) {
    if (m == nil) {
        return 0;
    }

    return o.size(m.ProtoReflect());
}

internal static partial nint /*size*/ size⁔(/*this*/ MarshalOptions o, protoreflect.Message m) {
    var methods = protoMethods(m);
    if (methods != nil && (~methods).Size != nil) {
        var @out = (~methods).Size(new protoifaceꓸSizeInput(
            Message: m,
            Flags: o.flags()
        ));
        return @out.Size;
    }
    if (methods != nil && (~methods).Marshal != nil) {
        var (@out, _) = (~methods).Marshal(new protoifaceꓸMarshalInput(
            Message: m,
            Flags: o.flags()
        ));
        return len(@out.Buf);
    }
    return o.sizeMessageSlow(m);
}

internal static nint /*size*/ sizeMessageSlow⁔(/*this*/ MarshalOptions o, protoreflect.Message m) {
    nint size = default;

    if (messageset.IsMessageSet(m.Descriptor())) {
        return size = o.sizeMessageSet(m);
    }
    var oʗ1 = o;
    m.Range([GoFunc("MarshalOptions.sizeMessageSlow.func1")] (protoreflect.FieldDescriptor fd, protoreflect.Value v) => {
        var evalᴛ1 = oʗ1.sizeField(fd, v);
        size += evalᴛ1;
        return true;
    });
    var evalᴛ2 = m.GetUnknown();
    size += len(evalᴛ2);
    return size;
}

internal static nint /*size*/ sizeField⁔(/*this*/ MarshalOptions o, protoreflect.FieldDescriptor fd, protoreflect.Value value) {
    var num = fd.Number();
    switch (ᐧ) {
    case {} when fd.IsList(): {
        return o.sizeList(num, fd, value.List());
    }
    case {} when fd.IsMap(): {
        return o.sizeMap(num, fd, value.Map());
    }
    default: {
        return protowire.SizeTag(num) + o.sizeSingular(num, fd.Kind(), value);
    }}

}

internal static nint /*size*/ sizeList⁔(/*this*/ MarshalOptions o, protowire.Number num, protoreflect.FieldDescriptor fd, protoreflect.List list) {
    nint size = default;

    nint sizeTag = protowire.SizeTag(num);

    if (fd.IsPacked() && list.Len() > 0) {
        nint content = 0;
        for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
            content += o.sizeSingular(num, fd.Kind(), list.Get(i));
        }
        return sizeTag + protowire.SizeBytes(content);
    }

    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        size += sizeTag + o.sizeSingular(num, fd.Kind(), list.Get(i));
    }
    return size;
}

internal static nint /*size*/ sizeMap⁔(/*this*/ MarshalOptions o, protowire.Number num, protoreflect.FieldDescriptor fd, protoreflect.Map mapv) {
    nint size = default;

    nint sizeTag = protowire.SizeTag(num);

    var oʗ1 = o;
    mapv.Range([GoFunc("MarshalOptions.sizeMap.func1")] (protoreflect.MapKey key, protoreflect.Value value) => {
        size += sizeTag;
        var evalᴛ1 = fd.MapKey();
        var evalᴛ2 = key.Value();
        var evalᴛ3 = oʗ1.sizeField(evalᴛ1, evalᴛ2);
        var evalᴛ4 = fd.MapValue();
        var evalᴛ5 = oʗ1.sizeField(evalᴛ4, value);
        var evalᴛ6 = protowire.SizeBytes(evalᴛ3 + evalᴛ5);
        size += evalᴛ6;
        return true;
    });
    return size;
}

} // end proto_package
