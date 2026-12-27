// Copyright 2024 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using reflect = reflect_package;
using sort = sort_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using messageset = global::go.google.golang.org.protobuf.@internal.encoding.messageset_package;
using filedesc = global::go.google.golang.org.protobuf.@internal.filedesc_package;
using order = global::go.google.golang.org.protobuf.@internal.order_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using piface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.@internal.encoding;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;

partial class impl_package {

internal static void makeOpaqueCoderMethods⁔(/*this*/ ж<MessageInfo> Ꮡmi, reflect.Type t, opaqueStructInfo si) {
    ref var mi = ref Ꮡmi.DerefOrNull();

    mi.sizecacheOffset = si.sizecacheOffset;
    mi.unknownOffset = si.unknownOffset;
    mi.unknownPtrKind = si.unknownType.Kind() == reflect.Ptr;
    mi.extensionOffset = si.extensionOffset;
    mi.lazyOffset = si.lazyOffset;
    mi.presenceOffset = si.presenceOffset;

    mi.coderFields = new map<protowire.Number, ж<coderFieldInfo>>();
    var fields = mi.Desc.Fields();
    for (nint i = 0; i < fields.Len(); i++) {
        var fd = fields.Get(i);

        var fs = si.fieldsByNumber[fd.Number()];
        if (fd.ContainingOneof() != nil && !fd.ContainingOneof().IsSynthetic()) {
            fs = si.oneofsByName[fd.ContainingOneof().Name()];
        }
        var ft = fs.Type;
        ref var wiretag = ref heap(new uint64(), out var Ꮡwiretag);
        if (!fd.IsPacked()) {
            var evalᴛ1 = fd.Number();
            var evalᴛ2 = fd.Kind();
            wiretag = protowire.EncodeTag(evalᴛ1, wireTypes[evalᴛ2]);
        } else {
            wiretag = protowire.EncodeTag(fd.Number(), protowire.BytesType);
        }
        ref var fieldOffset = ref heap(new offset(), out var ᏑfieldOffset);
        ref var funcs = ref heap(new pointerCoderFuncs(), out var Ꮡfuncs);
        ж<MessageInfo> childMessage = default;
        switch (ᐧ) {
        case {} when fd.ContainingOneof() != nil && !fd.ContainingOneof().IsSynthetic(): {
            fieldOffset = offsetOf(fs);
            break;
        }
        case {} when fd.Message() != nil && !fd.IsMap(): {
            fieldOffset = offsetOf(fs);
            if (fd.IsList()) {
                (childMessage, funcs) = makeOpaqueRepeatedMessageFieldCoder(fd, ft);
            } else {
                (childMessage, funcs) = makeOpaqueMessageFieldCoder(fd, ft);
            }
            break;
        }
        default: {
            fieldOffset = offsetOf(fs);
            (childMessage, funcs) = fieldCoder(fd, ft);
            break;
        }}

        var cf = Ꮡ(new coderFieldInfo(
            num: fd.Number(),
            offset: fieldOffset,
            wiretag: wiretag,
            ft: ft,
            tagsize: protowire.SizeVarint(wiretag),
            funcs: funcs,
            mi: childMessage,
            validation: newFieldValidationInfo(ref (Ꮡmi).DerefOrNull(), si.structInfo, fd, ft),
            isPointer: (fd.Cardinality() == protoreflect.Repeated || fd.Kind() == protoreflect.MessageKind || fd.Kind() == protoreflect.GroupKind),
            isRequired: fd.Cardinality() == protoreflect.Required,
            presenceIndex: noPresence
        ));

        bool hasPresence = default;
        (hasPresence, cf.isLazy) = filedesc.UsePresenceForField(fd);

        if (hasPresence) {
            (cf.presenceIndex, mi.presenceSize) = presenceIndex(mi.Desc, fd);
        }

        mi.orderedCoderFields = append(mi.orderedCoderFields, cf);
        mi.coderFields[cf.num] = cf;
    }
    for ((nint i, var oneofs) = (0, mi.Desc.Oneofs()); i < oneofs.Len(); i++) {
        var od = oneofs.Get(i); if (!od.IsSynthetic()) {
            mi.initOneofFieldCoders(od, si.structInfo);
        }
    }
    if (messageset.IsMessageSet(mi.Desc)) {
        if (!mi.extensionOffset.IsValid()) {
            throw panic(fmt.Sprintf("%v: MessageSet with no extensions field"u8, mi.Desc.FullName()));
        }
        if (!mi.unknownOffset.IsValid()) {
            throw panic(fmt.Sprintf("%v: MessageSet with no unknown field"u8, mi.Desc.FullName()));
        }
        mi.isMessageSet = true;
    }
    sort.Slice(mi.orderedCoderFields, [GoFunc("(*MessageInfo).makeOpaqueCoderMethods.func1")] (nint i, nint j) => Ꮡmi.Value.orderedCoderFields[i].num < Ꮡmi.Value.orderedCoderFields[j].num);

    protowire.Number maxDense = default;
    foreach (var (_, cf) in range(mi.orderedCoderFields)) {
        if (cf.num >= 16 && cf.num >= 2 * maxDense) {
            break;
        }
        maxDense = cf.num;
    }
    mi.denseCoderFields = new slice<ж<coderFieldInfo>>(maxDense + 1);
    foreach (var (_, cf) in range(mi.orderedCoderFields)) {
        if ((nint)cf.num > len(mi.denseCoderFields)) {
            break;
        }
        mi.denseCoderFields[cf.num] = cf;
    }

    if (mi.Desc.Oneofs().Len() > 0) {
        var fieldsʗ1 = fields;
        sort.Slice(mi.orderedCoderFields, [GoFunc("(*MessageInfo).makeOpaqueCoderMethods.func2")] (nint i, nint j) => {
            var fi = fieldsʗ1.ByNumber(Ꮡmi.Value.orderedCoderFields[i].num);
            var fj = fieldsʗ1.ByNumber(Ꮡmi.Value.orderedCoderFields[j].num);
            return order.LegacyFieldOrder(fi, fj);
        });
    }

    mi.needsInitCheck = needsInitCheck(mi.Desc);
    if (mi.methods.Marshal == nil && mi.methods.Size == nil) {
        mi.methods.Flags |= (protoifaceꓸSupportFlags)(piface.SupportMarshalDeterministic);
                mi.methods.Marshal = (protoifaceꓸMarshalInput p1) => Ꮡmi.marshal(p1);
                mi.methods.Size = (protoifaceꓸSizeInput p1) => Ꮡmi.size(p1);
    }
    if (mi.methods.Unmarshal == nil) {
        mi.methods.Flags |= (protoifaceꓸSupportFlags)(piface.SupportUnmarshalDiscardUnknown);
                mi.methods.Unmarshal = (protoifaceꓸUnmarshalInput p1) => Ꮡmi.unmarshal(p1);
    }
    if (mi.methods.CheckInitialized == nil) {
                mi.methods.CheckInitialized = (protoifaceꓸCheckInitializedInput p1) => Ꮡmi.checkInitialized(p1);
    }
    if (mi.methods.Merge == nil) {
                mi.methods.Merge = (protoifaceꓸMergeInput p1) => Ꮡmi.merge(p1);
    }
    if (mi.methods.Equal == nil) {
        mi.methods.Equal = equal;
    }
}

} // end impl_package
