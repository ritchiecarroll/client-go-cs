// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using reflect = reflect_package;
using detrand = global::go.google.golang.org.protobuf.@internal.detrand_package;
using pragma = global::go.google.golang.org.protobuf.@internal.pragma_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.reflect;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;

partial class impl_package {

partial struct reflectMessageInfo {
    internal map<protowire.Number, ж<fieldInfo>> fields;
    internal map<protoreflect.Name, ж<oneofInfo>> oneofs;
    internal map<protowire.Number, any> fieldTypes;
    internal slice<ж<fieldInfo>> denseFields;
    internal slice<any> rangeInfos;
    internal Func<pointer, protoreflect.RawFields> getUnknown;
    internal Action<pointer, protoreflect.RawFields> setUnknown;
    internal Func<pointer, ж<extensionMap>> extensionMap;
    internal atomicNilMessage nilMessage;
}

internal static void makeReflectFuncs⁔(/*this*/ ж<MessageInfo> Ꮡmi, reflect.Type t, structInfo si) {
    ref var mi = ref Ꮡmi.DerefOrNull();

    mi.makeKnownFieldsFunc(si);
    Ꮡmi.makeUnknownFieldsFunc(t, si);
    mi.makeExtensionFieldsFunc(t, si);
    mi.makeFieldTypes(si);
}

internal static void makeKnownFieldsFunc⁔(/*this*/ ref MessageInfo mi, structInfo si) {
    mi.fields = new map<protowire.Number, ж<fieldInfo>>{};
    var md = mi.Desc;
    var fds = md.Fields();
    for (nint i = 0; i < fds.Len(); i++) {
        var fd = fds.Get(i);
        var fs = si.fieldsByNumber[fd.Number()];
        var isOneof = fd.ContainingOneof() != nil && !fd.ContainingOneof().IsSynthetic();
        if (isOneof) {
            fs = si.oneofsByName[fd.ContainingOneof().Name()];
        }
        ref var fi = ref heap(new fieldInfo(), out var Ꮡfi);
        switch (ᐧ) {
        case {} when fs.Type == nil: {
            fi = fieldInfoForMissing(fd);
            break;
        }
        case {} when isOneof: {
            var evalᴛ1 = fd.Number();
            fi = fieldInfoForOneof(fd, fs, mi.Exporter, si.oneofWrappersByNumber[evalᴛ1]);
            break;
        }
        case {} when fd.IsMap(): {
            fi = fieldInfoForMap(fd, fs, mi.Exporter);
            break;
        }
        case {} when fd.IsList(): {
            fi = fieldInfoForList(fd, fs, mi.Exporter);
            break;
        }
        case {} when fd.Message() != nil: {
            fi = fieldInfoForMessage(fd, fs, mi.Exporter);
            break;
        }
        default: {
            fi = fieldInfoForScalar(fd, fs, mi.Exporter);
            break;
        }}

        var evalᴛ2 = fd.Number();
        mi.fields[evalᴛ2] = Ꮡfi;
    }

    mi.oneofs = new map<protoreflect.Name, ж<oneofInfo>>{};
    for (nint i = 0; i < md.Oneofs().Len(); i++) {
        var od = md.Oneofs().Get(i);
        var evalᴛ3 = od.Name();
        var evalᴛ4 = makeOneofInfo(od, si, mi.Exporter);
        mi.oneofs[evalᴛ3] = evalᴛ4;
    }

    mi.denseFields = new slice<ж<fieldInfo>>(fds.Len() * 2);
    for (nint i = 0; i < fds.Len(); i++) {
        var fd = fds.Get(i); if ((nint)fd.Number() < len(mi.denseFields)) {
            var evalᴛ5 = fd.Number();
            var evalᴛ6 = fd.Number();
            mi.denseFields[evalᴛ5] = mi.fields[evalᴛ6];
        }
    }

    for (nint i = 0; i < fds.Len(); ) {
        var fd = fds.Get(i);
        var od = fd.ContainingOneof(); if (od != nil && !od.IsSynthetic()) {
            var evalᴛ7 = od.Name();
            mi.rangeInfos = append(mi.rangeInfos, (any)(mi.oneofs[evalᴛ7].OrTypedNil()));
            i += od.Fields().Len();
        } else {
            var evalᴛ8 = fd.Number();
            mi.rangeInfos = append(mi.rangeInfos, (any)(mi.fields[evalᴛ8].OrTypedNil()));
            i++;
        }
    }

    if (len(mi.rangeInfos) > 1 && detrand.Bool()) {
        nint i = detrand.Intn(len(mi.rangeInfos) - 1);
        (mi.rangeInfos[i], mi.rangeInfos[i + 1]) = (mi.rangeInfos[i + 1], mi.rangeInfos[i]);
    }
}

internal static void makeUnknownFieldsFunc⁔(/*this*/ ж<MessageInfo> Ꮡmi, reflect.Type t, structInfo si) {
    ref var mi = ref Ꮡmi.DerefOrNull();

    switch (ᐧ) {
    case {} when si.unknownOffset.IsValid() && AreEqual(si.unknownType, unknownFieldsAType): {
        mi.getUnknown = [GoFunc("(*MessageInfo).makeUnknownFieldsFunc.func1")] (pointer p) => {
            if (p.IsNil()) {
                return default;
            }
            return p.Apply(Ꮡmi.Value.unknownOffset).Bytes().ValueSlot;
        };
        mi.setUnknown = [GoFunc("(*MessageInfo).makeUnknownFieldsFunc.func2")] (pointer p, protoreflect.RawFields b) => {
            if (p.IsNil()) {
                throw panic("invalid SetUnknown on nil Message");
            }
            p.Apply(Ꮡmi.Value.unknownOffset).Bytes().ValueSlot = b;
        };
        break;
    }
    case {} when si.unknownOffset.IsValid() && AreEqual(si.unknownType, unknownFieldsBType): {
        mi.getUnknown = [GoFunc("(*MessageInfo).makeUnknownFieldsFunc.func3")] (pointer p) => {
            if (p.IsNil()) {
                return default;
            }
            var bp = p.Apply(Ꮡmi.Value.unknownOffset).BytesPtr();
            if (bp.ValueSlot == nil) {
                return default;
            }
            return (bp.ValueSlot).ValueSlot;
        };
        mi.setUnknown = [GoFunc("(*MessageInfo).makeUnknownFieldsFunc.func4")] (pointer p, protoreflect.RawFields b) => {
            if (p.IsNil()) {
                throw panic("invalid SetUnknown on nil Message");
            }
            var bp = p.Apply(Ꮡmi.Value.unknownOffset).BytesPtr();
            if (bp.ValueSlot == nil) {
                global::go.golib.HeaderStore.StoreSlot(bp, @new<slice<byte>>());
            }
            (bp.ValueSlot).ValueSlot = b;
        };
        break;
    }
    default: {
        mi.getUnknown = [GoFunc("(*MessageInfo).makeUnknownFieldsFunc.func5")] protoreflect.RawFields (pointer _) => default;
        mi.setUnknown = [GoFunc("(*MessageInfo).makeUnknownFieldsFunc.func6")] (pointer p, protoreflect.RawFields _) => {
            if (p.IsNil()) {
                throw panic("invalid SetUnknown on nil Message");
            }
        };
        break;
    }}

}

internal static void makeExtensionFieldsFunc⁔(/*this*/ ref MessageInfo mi, reflect.Type t, structInfo si) {
    if (si.extensionOffset.IsValid()) {
        var siʗ1 = si;
        mi.extensionMap = [GoFunc("(*MessageInfo).makeExtensionFieldsFunc.func1")] (pointer p) => {
            if (p.IsNil()) {
                return (ж<extensionMap>)nil;
            }
            var v = p.Apply(siʗ1.extensionOffset).AsValueOf(extensionFieldsType);
            return v.Interface()._<ж<map<int32, ExtensionField>>>().Reinterpret<map<int32, ExtensionField>, extensionMap>();
        };
    } else {
        mi.extensionMap = [GoFunc("(*MessageInfo).makeExtensionFieldsFunc.func2")] (pointer _) => (ж<extensionMap>)nil;
    }
}
internal static void makeFieldTypes⁔(/*this*/ ref MessageInfo mi, structInfo si) {
    var md = mi.Desc;
    var fds = md.Fields();
    for (nint i = 0; i < fds.Len(); i++) {
        reflect.Type ft = default;
        var fd = fds.Get(i);
        var fs = si.fieldsByNumber[fd.Number()];
        var isOneof = fd.ContainingOneof() != nil && !fd.ContainingOneof().IsSynthetic();
        if (isOneof) {
            fs = si.oneofsByName[fd.ContainingOneof().Name()];
        }
        bool isMessage = default;
        switch (ᐧ) {
        case {} when fs.Type == nil: {
            continue;
            break;
        }
        case {} when isOneof: {
            if (fd.Enum() != nil || fd.Message() != nil) {
                ft = si.oneofWrappersByNumber[fd.Number()].Field(0).Type;
            }
            break;
        }
        case {} when fd.IsMap(): {
            if (fd.MapValue().Enum() != nil || fd.MapValue().Message() != nil) {
                ft = fs.Type.Elem();
            }
            isMessage = fd.MapValue().Message() != nil;
            break;
        }
        case {} when fd.IsList(): {
            if (fd.Enum() != nil || fd.Message() != nil) {
                ft = fs.Type.Elem();

                if (ft.Kind() == reflect.Slice) {
                    ft = ft.Elem();
                }
            }
            isMessage = fd.Message() != nil;
            break;
        }
        case {} when fd.Enum() != nil: {
            ft = fs.Type;
            if (fd.HasPresence() && ft.Kind() == reflect.Ptr) {
                ft = ft.Elem();
            }
            break;
        }
        case {} when fd.Message() != nil: {
            ft = fs.Type;
            isMessage = true;
            break;
        }}

        if (isMessage && ft != nil && ft.Kind() != reflect.Ptr) {
            ft = reflect.PtrTo(ft);
        }
        if (ft != nil) {
            if (mi.fieldTypes == nil) {
                mi.fieldTypes = new map<protowire.Number, any>();
            }
            var evalᴛ1 = fd.Number();
            var evalᴛ2 = reflect.Zero(ft);
            var evalᴛ3 = evalᴛ2.Interface();
            mi.fieldTypes[evalᴛ1] = evalᴛ3;
        }
    }
}

partial struct extensionMap /*map[int32, ExtensionField]*/;

internal static void Range⁔(/*this*/ ж<extensionMap> Ꮡm, Func<protoreflect.FieldDescriptor, protoreflect.Value, bool> f) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm != nil) {
        foreach (var (_, vᴛ1) in m) {
            ref var x = ref heap(new ExtensionField(), out var Ꮡx);
            x = vᴛ1;

            var xd = x.Type().TypeDescriptor();
            var v = Ꮡx.Value();
            if (xd.IsList() && v.List().Len() == 0) {
                continue;
            }
            if (!f(xd, v)) {
                return;
            }
        }
    }
}
internal static bool /*ok*/ Has⁔(/*this*/ ж<extensionMap> Ꮡm, protoreflect.ExtensionTypeDescriptor xd) {
    bool ok = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return false;
    }
    var evalᴛ1 = xd.Number();
    ref var x = ref heap<ExtensionField>(out var Ꮡx);
    (x, ok) = (m)[(int32)evalᴛ1, ꟷ];
    if (!ok) {
        return false;
    }
    if (x.isUnexpandedLazy()) {
        return true;
    }
    switch (ᐧ) {
    case {} when xd.IsList(): {
        return Ꮡx.Value().List().Len() > 0;
    }
    case {} when xd.IsMap(): {
        return Ꮡx.Value().Map().Len() > 0;
    }}

    return true;
}
internal static partial void Clear⁔(/*this*/ ref extensionMap m, protoreflect.ExtensionTypeDescriptor xd) {
    var evalᴛ1 = xd.Number();
    delete(m, (int32)evalᴛ1);
}
internal static partial protoreflect.Value Get⁔(/*this*/ ж<extensionMap> Ꮡm, protoreflect.ExtensionTypeDescriptor xd) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm != nil) {
        var evalᴛ1 = xd.Number();
        ref var x = ref heap<ExtensionField>(out var Ꮡx);
        (x, var ok) = (m)[(int32)evalᴛ1, ꟷ]; if (ok) {
            return Ꮡx.Value();
        }
    }
    return xd.Type().Zero();
}
internal static void Set⁔(/*this*/ ref extensionMap m, protoreflect.ExtensionTypeDescriptor xd, protoreflect.Value v) {
    var xt = xd.Type();
    var isValid = true;
    switch (ᐧ) {
    case {} when !xt.IsValidValue(v): {
        isValid = false;
        break;
    }
    case {} when xd.IsList(): {
        isValid = v.List().IsValid();
        break;
    }
    case {} when xd.IsMap(): {
        isValid = v.Map().IsValid();
        break;
    }
    case {} when xd.Message() != nil: {
        isValid = v.Message().IsValid();
        break;
    }}

    if (!isValid) {
        throw panic(fmt.Sprintf("%v: assigning invalid value"u8, xd.FullName()));
    }

    if (m == nil) {
        m = new map<int32, ExtensionField>();
    }
    ExtensionField x = new();
    x.Set(xt, v);
    var evalᴛ1 = xd.Number();
    (m)[(int32)evalᴛ1] = x;
}
internal static partial protoreflect.Value Mutable⁔(/*this*/ ref extensionMap m, protoreflect.ExtensionTypeDescriptor xd) {
    if (xd.Kind() != protoreflect.MessageKind && xd.Kind() != protoreflect.GroupKind && !xd.IsList() && !xd.IsMap()) {
        throw panic("invalid Mutable on field with non-composite type");
    }
    var evalᴛ1 = xd.Number();
    ref var x = ref heap<ExtensionField>(out var Ꮡx);
    (x, var ok) = (m)[(int32)evalᴛ1, ꟷ]; if (ok) {
        return Ꮡx.Value();
    }
    var v = xd.Type().New();
    m.Set(xd, v);
    return v;
}

partial struct MessageState {
    /*embed*/ public global::go.google.golang.org.protobuf.@internal.pragma_package.NoUnkeyedLiterals NoUnkeyedLiterals;
    /*embed*/ public global::go.google.golang.org.protobuf.@internal.pragma_package.DoNotCompare DoNotCompare;
    /*embed*/ public global::go.google.golang.org.protobuf.@internal.pragma_package.DoNotCopy DoNotCopy;
    internal ж<MessageInfo> atomicMessageInfo;
}

public partial struct messageState /*MessageState*/;

internal static protoreflect.Message _ᴛ3ʗ = new messageStateжMessage(((ж<messageState>)nil));
internal static unwrapper _ᴛ4ʗ = new messageStateжunwrapper(((ж<messageState>)nil));

partial struct messageDataType {
    internal pointer p;
    internal ж<MessageInfo> mi;
}

partial struct messageReflectWrapper /*messageDataType*/;

partial struct messageIfaceWrapper /*messageDataType*/;

internal static protoreflect.Message _ᴛ5ʗ = new messageReflectWrapperжMessage(((ж<messageReflectWrapper>)nil));
internal static unwrapper _ᴛ6ʗ = new messageReflectWrapperжunwrapper(((ж<messageReflectWrapper>)nil));
internal static protoreflect.ProtoMessage _ᴛ7ʗ = new messageIfaceWrapperжProtoMessage(((ж<messageIfaceWrapper>)nil));
internal static unwrapper _ᴛ8ʗ = new messageIfaceWrapperжunwrapper(((ж<messageIfaceWrapper>)nil));

internal static protoreflect.Message MessageOf⁔(/*this*/ ж<MessageInfo> Ꮡmi, any m) {
    ref var mi = ref Ꮡmi.DerefOrNull();

    if (!AreEqual(reflect.TypeOf(m), mi.GoReflectType)) {
        throw panic(fmt.Sprintf("type mismatch: got %T, want %v"u8, m, mi.GoReflectType));
    }
    ref var p = ref heap<pointer>(pointerOfIface(m), out var Ꮡp);
    if (p.IsNil()) {
        return new messageReflectWrapperжMessage(Ꮡmi.of(MessageInfo.ᏑnilMessage).Init(Ꮡmi));
    }
    return new messageReflectWrapperжMessage(Ꮡ(new messageReflectWrapper(new messageDataType(p, Ꮡmi))));
}

internal static pointer pointer⁔(/*this*/ ref messageReflectWrapper m) { return m.p; }
internal static ж<MessageInfo> messageInfo⁔(/*this*/ ref messageReflectWrapper m) { return m.mi; }

internal static partial void Reset⁔(/*this*/ ref messageIfaceWrapper m) {
    var (mr, ok) = m.protoUnwrap()._<Reset_type>(ᐧ); if (ok) {
        mr.Reset();
        return;
    }
    var rv = reflect.ValueOf(m.protoUnwrap());
    if (rv.Kind() == reflect.Ptr && !rv.IsNil()) {
        rv.Elem().Set(reflect.Zero(rv.Type().Elem()));
    }
}
internal static protoreflect.Message ProtoReflect⁔(/*this*/ ж<messageIfaceWrapper> Ꮡm) {
    return new messageReflectWrapperжMessage(Ꮡm.Reinterpret<messageIfaceWrapper, messageReflectWrapper>());
}
internal static partial any protoUnwrap⁔(/*this*/ ref messageIfaceWrapper m) {
    var evalᴛ1 = m.mi.GoReflectType.Elem();
    return m.p.AsIfaceOf(evalᴛ1);
}

internal static partial (ж<fieldInfo>, protoreflect.ExtensionTypeDescriptor) checkField⁔(/*this*/ ref MessageInfo mi, protoreflect.FieldDescriptor fd) {
    ж<fieldInfo> fi = default;
    var n = fd.Number(); if (0 < n && (nint)n < len(mi.denseFields)) {
        fi = mi.denseFields[n];
    } else {
        fi = mi.fields[n];
    }
    if (fi != nil) {
        if (!AreEqual(fi.fieldDesc, fd)) {
            protoreflect.FullName got = fd.FullName();
            protoreflect.FullName want = fi.fieldDesc.FullName(); if (got != want) {
                throw panic(fmt.Sprintf("mismatching field: got %v, want %v"u8, got, want));
            }
            throw panic(fmt.Sprintf("mismatching field: %v"u8, fd.FullName()));
        }
        return (fi, default);
    }

    if (fd.IsExtension()) {
        protoreflect.FullName got = fd.ContainingMessage().FullName();
        protoreflect.FullName want = mi.Desc.FullName(); if (got != want) {
            throw panic(fmt.Sprintf("extension %v has mismatching containing message: got %v, want %v"u8, fd.FullName(), got, want));
        }
        if (!mi.Desc.ExtensionRanges().Has(fd.Number())) {
            throw panic(fmt.Sprintf("extension %v extends %v outside the extension range"u8, fd.FullName(), mi.Desc.FullName()));
        }
        var (xtd, ok) = fd._<protoreflect.ExtensionTypeDescriptor>(ᐧ);
        if (!ok) {
            throw panic(fmt.Sprintf("extension %v does not implement protoreflect.ExtensionTypeDescriptor"u8, fd.FullName()));
        }
        return (default, xtd);
    }
    throw panic(fmt.Sprintf("field %v is invalid"u8, fd.FullName()));
}

} // end impl_package
