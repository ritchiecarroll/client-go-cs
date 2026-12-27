// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using reflect = reflect_package;
using sort = sort_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using messageset = global::go.google.golang.org.protobuf.@internal.encoding.messageset_package;
using order = global::go.google.golang.org.protobuf.@internal.order_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoiface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.@internal.encoding;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;
using global::go.google.golang.org.protobuf.runtime;

partial class impl_package {

partial struct coderMessageInfo {
    internal protoifaceꓸMethods methods;
    internal slice<ж<coderFieldInfo>> orderedCoderFields;
    internal slice<ж<coderFieldInfo>> denseCoderFields;
    internal map<protowire.Number, ж<coderFieldInfo>> coderFields;
    internal offset sizecacheOffset;
    internal offset unknownOffset;
    internal bool unknownPtrKind;
    internal offset extensionOffset;
    internal bool needsInitCheck;
    internal bool isMessageSet;
    internal uint8 numRequiredFields;
    internal offset lazyOffset;
    internal offset presenceOffset;
    internal presenceSize presenceSize;
}

partial struct coderFieldInfo {
    internal pointerCoderFuncs funcs;
    internal ж<MessageInfo> mi;
    internal reflect.Type ft;
    internal validationInfo validation;
    internal protowire.Number num;
    internal offset offset;
    internal uint64 wiretag;
    internal nint tagsize;
    internal bool isPointer;
    internal bool isRequired;
    internal bool isLazy;
    internal uint32 presenceIndex;
}

internal static UntypedInt noPresence => 0xffffffff;

internal static void makeCoderMethods⁔(/*this*/ ж<MessageInfo> Ꮡmi, reflect.Type t, structInfo si) {
    ref var mi = ref Ꮡmi.DerefOrNull();

    mi.sizecacheOffset = invalidOffset;
    mi.unknownOffset = invalidOffset;
    mi.extensionOffset = invalidOffset;
    mi.lazyOffset = invalidOffset;
    mi.presenceOffset = si.presenceOffset;

    if (si.sizecacheOffset.IsValid() && AreEqual(si.sizecacheType, sizecacheType)) {
        mi.sizecacheOffset = si.sizecacheOffset;
    }
    if (si.unknownOffset.IsValid() && (AreEqual(si.unknownType, unknownFieldsAType) || AreEqual(si.unknownType, unknownFieldsBType))) {
        mi.unknownOffset = si.unknownOffset;
        mi.unknownPtrKind = si.unknownType.Kind() == reflect.Ptr;
    }
    if (si.extensionOffset.IsValid() && AreEqual(si.extensionType, extensionFieldsType)) {
        mi.extensionOffset = si.extensionOffset;
    }

    mi.coderFields = new map<protowire.Number, ж<coderFieldInfo>>();
    var fields = mi.Desc.Fields();
    var preallocFields = new slice<coderFieldInfo>(fields.Len());
    for (nint i = 0; i < fields.Len(); i++) {
        var fd = fields.Get(i);

        var fs = si.fieldsByNumber[fd.Number()];
        var isOneof = fd.ContainingOneof() != nil && !fd.ContainingOneof().IsSynthetic();
        if (isOneof) {
            fs = si.oneofsByName[fd.ContainingOneof().Name()];
        }
        var ft = fs.Type;
        uint64 wiretag = default;
        if (!fd.IsPacked()) {
            var evalᴛ1 = fd.Number();
            var evalᴛ2 = fd.Kind();
            wiretag = protowire.EncodeTag(evalᴛ1, wireTypes[evalᴛ2]);
        } else {
            wiretag = protowire.EncodeTag(fd.Number(), protowire.BytesType);
        }
        offset fieldOffset = default;
        pointerCoderFuncs funcs = default;
        ж<MessageInfo> childMessage = default;
        switch (ᐧ) {
        case {} when ft == nil: {
                var fdʗ1 = fd;

                var fdʗ2 = fd;

                var fdʗ3 = fd;
            funcs = new pointerCoderFuncs(
                size: [GoFunc("(*MessageInfo).makeCoderMethods.func1")] (pointer p, ж<coderFieldInfo> f, marshalOptions opts) => 0,
                marshal: [GoFunc("(*MessageInfo).makeCoderMethods.func2")] (slice<byte> b, pointer p, ж<coderFieldInfo> f, marshalOptions opts) => (default, default),
                unmarshal: [GoFunc("(*MessageInfo).makeCoderMethods.func3")] (slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) => {
                    throw panic("missing Go struct field for " + ((@string)fdʗ1.FullName()));
                },
                isInit: [GoFunc("(*MessageInfo).makeCoderMethods.func4")] (pointer p, ж<coderFieldInfo> f) => {
                    throw panic("missing Go struct field for " + ((@string)fdʗ2.FullName()));
                },
                merge: [GoFunc("(*MessageInfo).makeCoderMethods.func5")] (pointer dst, pointer src, ж<coderFieldInfo> f, mergeOptions opts) => {
                    throw panic("missing Go struct field for " + ((@string)fdʗ3.FullName()));
                }
            );
            break;
        }
        case {} when isOneof: {
            fieldOffset = offsetOf(fs);
            break;
        }
        default: {
            fieldOffset = offsetOf(fs);
            (childMessage, funcs) = fieldCoder(fd, ft);
            break;
        }}

        var cf = Ꮡ(preallocFields, i);
        cf.Value = new coderFieldInfo(
            num: fd.Number(),
            offset: fieldOffset,
            wiretag: wiretag,
            ft: ft,
            tagsize: protowire.SizeVarint(wiretag),
            funcs: funcs,
            mi: childMessage,
            validation: newFieldValidationInfo(ref (Ꮡmi).DerefOrNull(), si, fd, ft),
            isPointer: fd.Cardinality() == protoreflect.Repeated || fd.HasPresence(),
            isRequired: fd.Cardinality() == protoreflect.Required,

            presenceIndex: noPresence
        );
        mi.orderedCoderFields = append(mi.orderedCoderFields, cf);
        mi.coderFields[cf.num] = cf;
    }
    for ((nint i, var oneofs) = (0, mi.Desc.Oneofs()); i < oneofs.Len(); i++) {
        var od = oneofs.Get(i); if (!od.IsSynthetic()) {
            mi.initOneofFieldCoders(od, si);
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
    sort.Slice(mi.orderedCoderFields, [GoFunc("(*MessageInfo).makeCoderMethods.func6")] (nint i, nint j) => Ꮡmi.Value.orderedCoderFields[i].num < Ꮡmi.Value.orderedCoderFields[j].num);

    protowire.Number maxDense = default;
    foreach (var (_, cf) in range(mi.orderedCoderFields)) {
        if (cf.num >= 16 && cf.num >= 2 * maxDense) {
            break;
        }
        maxDense = cf.num;
    }
    mi.denseCoderFields = new slice<ж<coderFieldInfo>>(maxDense + 1);
    foreach (var (_, cf) in range(mi.orderedCoderFields)) {
        if ((nint)cf.num >= len(mi.denseCoderFields)) {
            break;
        }
        mi.denseCoderFields[cf.num] = cf;
    }

    if (mi.Desc.Oneofs().Len() > 0) {
        var fieldsʗ1 = fields;
        sort.Slice(mi.orderedCoderFields, [GoFunc("(*MessageInfo).makeCoderMethods.func7")] (nint i, nint j) => {
            var fi = fieldsʗ1.ByNumber(Ꮡmi.Value.orderedCoderFields[i].num);
            var fj = fieldsʗ1.ByNumber(Ꮡmi.Value.orderedCoderFields[j].num);
            return order.LegacyFieldOrder(fi, fj);
        });
    }

    mi.needsInitCheck = needsInitCheck(mi.Desc);
    if (mi.methods.Marshal == nil && mi.methods.Size == nil) {
        mi.methods.Flags |= (protoifaceꓸSupportFlags)(protoiface.SupportMarshalDeterministic);
                mi.methods.Marshal = (protoifaceꓸMarshalInput p1) => Ꮡmi.marshal(p1);
                mi.methods.Size = (protoifaceꓸSizeInput p1) => Ꮡmi.size(p1);
    }
    if (mi.methods.Unmarshal == nil) {
        mi.methods.Flags |= (protoifaceꓸSupportFlags)(protoiface.SupportUnmarshalDiscardUnknown);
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

internal static ж<slice<byte>> getUnknownBytes⁔(/*this*/ ref MessageInfo mi, pointer p) {
    if (mi.unknownPtrKind) {
        return p.Apply(mi.unknownOffset).BytesPtr().ValueSlot;
    } else {
        return p.Apply(mi.unknownOffset).Bytes();
    }
}

internal static ж<slice<byte>> mutableUnknownBytes⁔(/*this*/ ref MessageInfo mi, pointer p) {
    if (mi.unknownPtrKind) {
        var bp = p.Apply(mi.unknownOffset).BytesPtr();
        if (bp.ValueSlot == nil) {
            global::go.golib.HeaderStore.StoreSlot(bp, @new<slice<byte>>());
        }
        return bp.ValueSlot;
    } else {
        return p.Apply(mi.unknownOffset).Bytes();
    }
}

} // end impl_package
