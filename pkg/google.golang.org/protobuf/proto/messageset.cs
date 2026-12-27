// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf;

using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using messageset = global::go.google.golang.org.protobuf.@internal.encoding.messageset_package;
using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using flags = global::go.google.golang.org.protobuf.@internal.flags_package;
using order = global::go.google.golang.org.protobuf.@internal.order_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoregistry = global::go.google.golang.org.protobuf.reflect.protoregistry_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.@internal.encoding;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;

partial class proto_package {

internal static nint /*size*/ sizeMessageSet⁔(/*this*/ MarshalOptions o, protoreflect.Message m) {
    nint size = default;

    var oʗ1 = o;
    m.Range([GoFunc("MarshalOptions.sizeMessageSet.func1")] (protoreflect.FieldDescriptor fd, protoreflect.Value v) => {
        var evalᴛ1 = fd.Number();
        var evalᴛ2 = messageset.SizeField(evalᴛ1);
        size += evalᴛ2;
        var evalᴛ3 = protowire.SizeTag(messageset.FieldMessage);
        size += evalᴛ3;
        var evalᴛ4 = v.Message();
        var evalᴛ5 = oʗ1.size(evalᴛ4);
        var evalᴛ6 = protowire.SizeBytes(evalᴛ5);
        size += evalᴛ6;
        return true;
    });
    var evalᴛ7 = m.GetUnknown();
    var evalᴛ8 = messageset.SizeUnknown(evalᴛ7);
    size += evalᴛ8;
    return size;
}

internal static (slice<byte>, error) marshalMessageSet⁔(/*this*/ MarshalOptions o, slice<byte> b, protoreflect.Message m) {
    if (!flags.ProtoLegacy) {
        var evalᴛ1 = errors.New("no support for message_set_wire_format");
        return (b, evalᴛ1);
    }
    var fieldOrder = order.AnyFieldOrder;
    if (o.Deterministic) {
        fieldOrder = order.NumberFieldOrder;
    }
    ref var err = ref heap<error>(out var Ꮡerr);
    var oʗ1 = o;
    order.RangeFields(protoreflect_MessageᴠFieldRanger.ᐧFrom(m), fieldOrder, [GoFunc("MarshalOptions.marshalMessageSet.func1")] (protoreflect.FieldDescriptor fd, protoreflect.Value v) => {
        (b, Ꮡerr.ValueSlot) = oʗ1.marshalMessageSetField(b, fd, v);
        return Ꮡerr.ValueSlot == nil;
    });
    if (err != nil) {
        return (b, err);
    }
    var evalᴛ2 = m.GetUnknown();
    return messageset.AppendUnknown(b, evalᴛ2);
}

internal static partial (slice<byte>, error) marshalMessageSetField⁔(/*this*/ MarshalOptions o, slice<byte> b, protoreflect.FieldDescriptor fd, protoreflect.Value value) {
    b = messageset.AppendFieldStart(b, fd.Number());
    b = protowire.AppendTag(b, messageset.FieldMessage, protowire.BytesType);
    nint calculatedSize = o.Size(value.Message().Interface());
    b = protowire.AppendVarint(b, (uint64)calculatedSize);
    nint before = len(b);
    (b, var err) = o.marshalMessage(b, value.Message());
    if (err != nil) {
        return (b, err);
    }
    nint measuredSize = len(b) - before; if (calculatedSize != measuredSize) {
        return (default, errors.MismatchedSizeCalculation(calculatedSize, measuredSize));
    }
    b = messageset.AppendFieldEnd(b);
    return (b, default);
}

internal static error unmarshalMessageSet⁔(/*this*/ UnmarshalOptions o, slice<byte> b, protoreflect.Message m) {
    if (!flags.ProtoLegacy) {
        return errors.New("no support for message_set_wire_format");
    }
    var oʗ1 = o;
    return messageset.Unmarshal(b, false, [GoFunc("UnmarshalOptions.unmarshalMessageSet.func1")] error (protowire.Number num, slice<byte> v) => {
        var err = oʗ1.unmarshalMessageSetField(m, num, v);
        if (AreEqual(err, errUnknown)) {
            var unknown = m.GetUnknown();
            unknown = protowire.AppendTag(unknown, num, protowire.BytesType);
            unknown = protowire.AppendBytes(unknown, v);
            m.SetUnknown(unknown);
            return default;
        }
        return err;
    });
}

internal static partial error unmarshalMessageSetField⁔(/*this*/ UnmarshalOptions o, protoreflect.Message m, protowire.Number num, slice<byte> v) {
    var md = m.Descriptor();
    if (!md.ExtensionRanges().Has(num)) {
        return errUnknown;
    }
    var (xt, err) = o.Resolver.FindExtensionByNumber(md.FullName(), num);
    if (AreEqual(err, protoregistry.NotFound)) {
        return errUnknown;
    }
    if (err != nil) {
        return errors.New("%v: unable to resolve extension %v: %v", md.FullName(), num, err);
    }
    var xd = xt.TypeDescriptor();
    var errΔ1 = o.unmarshalMessage(v, m.Mutable(xd).Message()); if (errΔ1 != nil) {
        return errΔ1;
    }
    return default;
}

} // end proto_package
