// Copyright 2024 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using math = math_package;
using reflect = reflect_package;
using strings = strings_package;
using atomic = global::go.sync.atomic_package;
using filedesc = global::go.google.golang.org.protobuf.@internal.filedesc_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.reflect;
using global::go.sync;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;

partial class impl_package {

partial struct opaqueStructInfo {
    /*embed*/ internal structInfo structInfo;
}

internal static partial bool isOpaque(reflect.Type t) {
    if (t.Kind() == reflect.Struct && t.NumField() > 0) {
        @string pgt = t.Field(0).Tag.Get("protogen");
        return strings.HasPrefix(pgt, "opaque.");
    }
    return false;
}

internal static bool opaqueInitHook(ж<MessageInfo> Ꮡmi) { GoFrame ᒐ = default; try {
    ref var mi = ref Ꮡmi.DerefOrNull();

    var mt = mi.GoReflectType.Elem();
    var si = new opaqueStructInfo(
        structInfo: mi.makeStructInfo(mt)
    );

    if (!isOpaque(mt)) {
        return false;
    }

    defer(ᴛ1 => atomic.StoreUint32(ᴛ1, 1), Ꮡmi.ᏑinitDone, ref ᒐ);

    mi.fields = new map<protowire.Number, ж<fieldInfo>>{};
    var fds = mi.Desc.Fields();
    for (nint i = 0; i < fds.Len(); i++) {
        var fd = fds.Get(i);
        var fs = si.fieldsByNumber[fd.Number()];
        ref var fi = ref heap(new fieldInfo(), out var Ꮡfi);
        var (usePresence, _) = filedesc.UsePresenceForField(fd);

        switch (ᐧ) {
        case {} when fd.ContainingOneof() != nil && !fd.ContainingOneof().IsSynthetic(): {
            var evalᴛ1 = fd.ContainingOneof();
            var evalᴛ2 = evalᴛ1.Name();
            var evalᴛ3 = fd.Number();
            fi = fieldInfoForOneof(fd, si.oneofsByName[evalᴛ2], mi.Exporter, si.oneofWrappersByNumber[evalᴛ3]);
            break;
        }
        case {} when fd.IsMap(): {
            fi = mi.fieldInfoForMapOpaque(si, fd, fs);
            break;
        }
        case {} when fd.IsList() && fd.Message() == nil && usePresence: {
            fi = Ꮡmi.fieldInfoForScalarListOpaque(si, fd, fs);
            break;
        }
        case {} when fd.IsList() && fd.Message() == nil: {
            fi = fieldInfoForList(fd, fs, mi.Exporter);
            break;
        }
        case {} when fd.IsList() && usePresence: {
            fi = Ꮡmi.fieldInfoForMessageListOpaque(si, fd, fs);
            break;
        }
        case {} when fd.IsList(): {
            fi = mi.fieldInfoForMessageListOpaqueNoPresence(si, fd, fs);
            break;
        }
        case {} when fd.Message() != nil && usePresence: {
            fi = Ꮡmi.fieldInfoForMessageOpaque(si, fd, fs);
            break;
        }
        case {} when fd.Message() != nil: {
            fi = fieldInfoForMessage(fd, fs, mi.Exporter);
            break;
        }
        default: {
            fi = Ꮡmi.fieldInfoForScalarOpaque(si, fd, fs);
            break;
        }}

        var evalᴛ4 = fd.Number();
        mi.fields[evalᴛ4] = Ꮡfi;
    }
    mi.oneofs = new map<protoreflect.Name, ж<oneofInfo>>{};
    for (nint i = 0; i < mi.Desc.Oneofs().Len(); i++) {
        var od = mi.Desc.Oneofs().Get(i);
        var evalᴛ5 = od.Name();
        var evalᴛ6 = makeOneofInfoOpaque(Ꮡmi, od, si.structInfo, mi.Exporter);
        mi.oneofs[evalᴛ5] = evalᴛ6;
    }

    mi.denseFields = new slice<ж<fieldInfo>>(fds.Len() * 2);
    for (nint i = 0; i < fds.Len(); i++) {
        var fd = fds.Get(i); if ((nint)fd.Number() < len(mi.denseFields)) {
            var evalᴛ7 = fd.Number();
            var evalᴛ8 = fd.Number();
            mi.denseFields[evalᴛ7] = mi.fields[evalᴛ8];
        }
    }

    for (nint i = 0; i < fds.Len(); ) {
        var fd = fds.Get(i);
        var od = fd.ContainingOneof(); if (od != nil && !fd.ContainingOneof().IsSynthetic()) {
            var evalᴛ9 = od.Name();
            mi.rangeInfos = append(mi.rangeInfos, (any)(mi.oneofs[evalᴛ9].OrTypedNil()));
            i += od.Fields().Len();
        } else {
            var evalᴛ10 = fd.Number();
            mi.rangeInfos = append(mi.rangeInfos, (any)(mi.fields[evalᴛ10].OrTypedNil()));
            i++;
        }
    }

    mi.makeExtensionFieldsFunc(mt, si.structInfo);
    Ꮡmi.makeUnknownFieldsFunc(mt, si.structInfo);
    Ꮡmi.makeOpaqueCoderMethods(mt, si);
    mi.makeFieldTypes(si.structInfo);

    return true;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<oneofInfo> makeOneofInfoOpaque(ж<MessageInfo> Ꮡmi, protoreflect.OneofDescriptor od, structInfo si, exporter x) {
    ref var mi = ref Ꮡmi.DerefOrNull();

    var oi = Ꮡ(new oneofInfo(oneofDesc: od));
    if (od.IsSynthetic()) {
        var fd = od.Fields().Get(0);
        var (index, _) = presenceIndex(mi.Desc, fd);
        oi.which = [GoFunc("makeOneofInfoOpaque.func1")] protowire.Number (pointer p) => {
            if (p.IsNil()) {
                return 0;
            }
            if (!Ꮡmi.Value.present(p, index)) {
                return 0;
            }
            return od.Fields().Get(0).Number();
        };
        return oi;
    }
    return makeOneofInfo(od, si, x);
}

internal static fieldInfo fieldInfoForMapOpaque⁔(/*this*/ ref MessageInfo mi, opaqueStructInfo si, protoreflect.FieldDescriptor fd, reflect.StructField fs) {
    var ft = fs.Type;
    if (ft.Kind() != reflect.Map) {
        throw panic(fmt.Sprintf("invalid type: got %v, want map kind"u8, ft));
    }
    var fieldOffset = offsetOf(fs);
    var conv = NewConverter(ft, fd);
        var fsʗ1 = fs;

        var fsʗ2 = fs;

        var convʗ1 = conv;
        var fsʗ3 = fs;

        var convʗ2 = conv;
        var fsʗ4 = fs;

        var convʗ3 = conv;
        var fsʗ5 = fs;

        var convʗ4 = conv;
    return new fieldInfo(
        fieldDesc: fd,
        has: [GoFunc("(*MessageInfo).fieldInfoForMapOpaque.func1")] (pointer p) => {
            if (p.IsNil()) {
                return false;
            }
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ1.Type).Elem();
            return rv.Len() > 0;
        },
        clear: [GoFunc("(*MessageInfo).fieldInfoForMapOpaque.func2")] (pointer p) => {
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ2.Type).Elem();
            rv.Set(reflect.Zero(rv.Type()));
        },
        get: [GoFunc("(*MessageInfo).fieldInfoForMapOpaque.func3")] (pointer p) => {
            if (p.IsNil()) {
                return convʗ1.Zero();
            }
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ3.Type).Elem();
            if (rv.Len() == 0) {
                return convʗ1.Zero();
            }
            return convʗ1.PBValueOf(rv);
        },
        set: [GoFunc("(*MessageInfo).fieldInfoForMapOpaque.func4")] (pointer p, protoreflect.Value v) => {
            var pv = convʗ2.GoValueOf(v);
            if (pv.IsNil()) {
                throw panic(fmt.Sprintf("invalid value: setting map field to read-only value"u8));
            }
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ4.Type).Elem();
            rv.Set(pv);
        },
        mutable: [GoFunc("(*MessageInfo).fieldInfoForMapOpaque.func5")] (pointer p) => {
            var v = p.Apply(fieldOffset).AsValueOf(fsʗ5.Type).Elem();
            if (v.IsNil()) {
                v.Set(reflect.MakeMap(fsʗ5.Type));
            }
            return convʗ3.PBValueOf(v);
        },
        newField: [GoFunc("(*MessageInfo).fieldInfoForMapOpaque.func6")] () => convʗ4.New()
    );
}

internal static fieldInfo fieldInfoForScalarListOpaque⁔(/*this*/ ж<MessageInfo> Ꮡmi, opaqueStructInfo si, protoreflect.FieldDescriptor fd, reflect.StructField fs) {
    ref var mi = ref Ꮡmi.DerefOrNull();

    var ft = fs.Type;
    if (ft.Kind() != reflect.Slice) {
        throw panic(fmt.Sprintf("invalid type: got %v, want slice kind"u8, ft));
    }
    var conv = NewConverter(reflect.PtrTo(ft), fd);
    var fieldOffset = offsetOf(fs);
    var (index, _) = presenceIndex(mi.Desc, fd);
        var fsʗ1 = fs;

        var fsʗ2 = fs;

        var convʗ1 = conv;
        var fsʗ3 = fs;

        var convʗ2 = conv;
        var fsʗ4 = fs;

        var convʗ3 = conv;
        var fsʗ5 = fs;

        var convʗ4 = conv;
    return new fieldInfo(
        fieldDesc: fd,
        has: [GoFunc("(*MessageInfo).fieldInfoForScalarListOpaque.func1")] (pointer p) => {
            if (p.IsNil()) {
                return false;
            }
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ1.Type).Elem();
            return rv.Len() > 0;
        },
        clear: [GoFunc("(*MessageInfo).fieldInfoForScalarListOpaque.func2")] (pointer p) => {
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ2.Type).Elem();
            rv.Set(reflect.Zero(rv.Type()));
        },
        get: [GoFunc("(*MessageInfo).fieldInfoForScalarListOpaque.func3")] (pointer p) => {
            if (p.IsNil()) {
                return convʗ1.Zero();
            }
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ3.Type);
            if (rv.Elem().Len() == 0) {
                return convʗ1.Zero();
            }
            return convʗ1.PBValueOf(rv);
        },
        set: [GoFunc("(*MessageInfo).fieldInfoForScalarListOpaque.func4")] (pointer p, protoreflect.Value v) => {
            var pv = convʗ2.GoValueOf(v);
            if (pv.IsNil()) {
                throw panic(fmt.Sprintf("invalid value: setting repeated field to read-only value"u8));
            }
            Ꮡmi.Value.setPresent(p, index);
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ4.Type).Elem();
            rv.Set(pv.Elem());
        },
        mutable: [GoFunc("(*MessageInfo).fieldInfoForScalarListOpaque.func5")] (pointer p) => {
            Ꮡmi.Value.setPresent(p, index);
            return convʗ3.PBValueOf(p.Apply(fieldOffset).AsValueOf(fsʗ5.Type));
        },
        newField: [GoFunc("(*MessageInfo).fieldInfoForScalarListOpaque.func6")] () => convʗ4.New()
    );
}

internal static fieldInfo fieldInfoForMessageListOpaque⁔(/*this*/ ж<MessageInfo> Ꮡmi, opaqueStructInfo si, protoreflect.FieldDescriptor fd, reflect.StructField fs) {
    ref var mi = ref Ꮡmi.DerefOrNull();

    var ft = fs.Type;
    if (ft.Kind() != reflect.Ptr || ft.Elem().Kind() != reflect.Slice) {
        throw panic(fmt.Sprintf("invalid type: got %v, want slice kind"u8, ft));
    }
    var conv = NewConverter(ft, fd);
    var fieldOffset = offsetOf(fs);
    var (index, _) = presenceIndex(mi.Desc, fd);
    var fieldNumber = fd.Number();
        var fsʗ1 = fs;

        var fsʗ2 = fs;

        var convʗ1 = conv;
        var fsʗ3 = fs;

        var convʗ2 = conv;
        var fsʗ4 = fs;

        var convʗ3 = conv;
        var fsʗ5 = fs;

        var convʗ4 = conv;
    return new fieldInfo(
        fieldDesc: fd,
        has: [GoFunc("(*MessageInfo).fieldInfoForMessageListOpaque.func1")] (pointer p) => {
            if (p.IsNil()) {
                return false;
            }
            if (!Ꮡmi.Value.present(p, index)) {
                return false;
            }
            var sp = p.Apply(fieldOffset).AtomicGetPointer();
            if (sp.IsNil()) {
                Ꮡmi.Value.lazyUnmarshal(p, fieldNumber);
                sp = p.Apply(fieldOffset).AtomicGetPointer();
            }
            var rv = sp.AsValueOf(fsʗ1.Type.Elem());
            return rv.Elem().Len() > 0;
        },
        clear: [GoFunc("(*MessageInfo).fieldInfoForMessageListOpaque.func2")] (pointer p) => {
            var fp = p.Apply(fieldOffset);
            var sp = fp.AtomicGetPointer();
            if (sp.IsNil()) {
                sp = fp.AtomicSetPointerIfNil(pointerOfValue(reflect.New(fsʗ2.Type.Elem())));
                Ꮡmi.Value.setPresent(p, index);
            }
            var rv = sp.AsValueOf(fsʗ2.Type.Elem());
            rv.Elem().Set(reflect.Zero(rv.Type().Elem()));
        },
        get: [GoFunc("(*MessageInfo).fieldInfoForMessageListOpaque.func3")] (pointer p) => {
            if (p.IsNil()) {
                return convʗ1.Zero();
            }
            if (!Ꮡmi.Value.present(p, index)) {
                return convʗ1.Zero();
            }
            var sp = p.Apply(fieldOffset).AtomicGetPointer();
            if (sp.IsNil()) {
                Ꮡmi.Value.lazyUnmarshal(p, fieldNumber);
                sp = p.Apply(fieldOffset).AtomicGetPointer();
            }
            var rv = sp.AsValueOf(fsʗ3.Type.Elem());
            if (rv.Elem().Len() == 0) {
                return convʗ1.Zero();
            }
            return convʗ1.PBValueOf(rv);
        },
        set: [GoFunc("(*MessageInfo).fieldInfoForMessageListOpaque.func4")] (pointer p, protoreflect.Value v) => {
            var fp = p.Apply(fieldOffset);
            var sp = fp.AtomicGetPointer();
            if (sp.IsNil()) {
                sp = fp.AtomicSetPointerIfNil(pointerOfValue(reflect.New(fsʗ4.Type.Elem())));
                Ꮡmi.Value.setPresent(p, index);
            }
            var rv = sp.AsValueOf(fsʗ4.Type.Elem());
            var val = convʗ2.GoValueOf(v);
            if (val.IsNil()) {
                throw panic(fmt.Sprintf("invalid value: setting repeated field to read-only value"u8));
            } else {
                rv.Elem().Set(val.Elem());
            }
        },
        mutable: [GoFunc("(*MessageInfo).fieldInfoForMessageListOpaque.func5")] (pointer p) => {
            var fp = p.Apply(fieldOffset);
            var sp = fp.AtomicGetPointer();
            if (sp.IsNil()) {
                if (Ꮡmi.Value.present(p, index)) {
                    Ꮡmi.Value.lazyUnmarshal(p, fieldNumber);
                    sp = p.Apply(fieldOffset).AtomicGetPointer();
                } else {
                    sp = fp.AtomicSetPointerIfNil(pointerOfValue(reflect.New(fsʗ5.Type.Elem())));
                    Ꮡmi.Value.setPresent(p, index);
                }
            }
            var rv = sp.AsValueOf(fsʗ5.Type.Elem());
            return convʗ3.PBValueOf(rv);
        },
        newField: [GoFunc("(*MessageInfo).fieldInfoForMessageListOpaque.func6")] () => convʗ4.New()
    );
}

internal static fieldInfo fieldInfoForMessageListOpaqueNoPresence⁔(/*this*/ ref MessageInfo mi, opaqueStructInfo si, protoreflect.FieldDescriptor fd, reflect.StructField fs) {
    var ft = fs.Type;
    if (ft.Kind() != reflect.Ptr || ft.Elem().Kind() != reflect.Slice) {
        throw panic(fmt.Sprintf("invalid type: got %v, want slice kind"u8, ft));
    }
    var conv = NewConverter(ft, fd);
    var fieldOffset = offsetOf(fs);
        var fsʗ1 = fs;

        var fsʗ2 = fs;

        var convʗ1 = conv;
        var fsʗ3 = fs;

        var convʗ2 = conv;
        var fsʗ4 = fs;

        var convʗ3 = conv;
        var fsʗ5 = fs;

        var convʗ4 = conv;
    return new fieldInfo(
        fieldDesc: fd,
        has: [GoFunc("(*MessageInfo).fieldInfoForMessageListOpaqueNoPresence.func1")] (pointer p) => {
            if (p.IsNil()) {
                return false;
            }
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ1.Type).Elem();
            if (rv.IsNil()) {
                return false;
            }
            return rv.Elem().Len() > 0;
        },
        clear: [GoFunc("(*MessageInfo).fieldInfoForMessageListOpaqueNoPresence.func2")] (pointer p) => {
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ2.Type).Elem();
            if (!rv.IsNil()) {
                rv.Elem().Set(reflect.Zero(rv.Type().Elem()));
            }
        },
        get: [GoFunc("(*MessageInfo).fieldInfoForMessageListOpaqueNoPresence.func3")] (pointer p) => {
            if (p.IsNil()) {
                return convʗ1.Zero();
            }
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ3.Type).Elem();
            if (rv.IsNil()) {
                return convʗ1.Zero();
            }
            if (rv.Elem().Len() == 0) {
                return convʗ1.Zero();
            }
            return convʗ1.PBValueOf(rv);
        },
        set: [GoFunc("(*MessageInfo).fieldInfoForMessageListOpaqueNoPresence.func4")] (pointer p, protoreflect.Value v) => {
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ4.Type).Elem();
            if (rv.IsNil()) {
                rv.Set(reflect.New(fsʗ4.Type.Elem()));
            }
            var val = convʗ2.GoValueOf(v);
            if (val.IsNil()) {
                throw panic(fmt.Sprintf("invalid value: setting repeated field to read-only value"u8));
            } else {
                rv.Elem().Set(val.Elem());
            }
        },
        mutable: [GoFunc("(*MessageInfo).fieldInfoForMessageListOpaqueNoPresence.func5")] (pointer p) => {
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ5.Type).Elem();
            if (rv.IsNil()) {
                rv.Set(reflect.New(fsʗ5.Type.Elem()));
            }
            return convʗ3.PBValueOf(rv);
        },
        newField: [GoFunc("(*MessageInfo).fieldInfoForMessageListOpaqueNoPresence.func6")] () => convʗ4.New()
    );
}

internal static fieldInfo fieldInfoForScalarOpaque⁔(/*this*/ ж<MessageInfo> Ꮡmi, opaqueStructInfo si, protoreflect.FieldDescriptor fd, reflect.StructField fs) {
    ref var mi = ref Ꮡmi.DerefOrNull();

    var ft = fs.Type;
    var nullable = fd.HasPresence();
    var oneof = fd.ContainingOneof(); if (oneof != nil && oneof.IsSynthetic()) {
        nullable = true;
    }
    var deref = false;
    if (nullable && ft.Kind() == reflect.Ptr) {
        ft = ft.Elem();
        deref = true;
    }
    var conv = NewConverter(ft, fd);
    var fieldOffset = offsetOf(fs);
    var (index, _) = presenceIndex(mi.Desc, fd);
    Func<pointer, protoreflect.Value> getter = default;
    if (!nullable) {
        getter = getterForDirectScalar(fd, fs, conv, fieldOffset);
    } else {
        getter = getterForOpaqueNullableScalar(Ꮡmi, index, fd, fs, conv, fieldOffset);
    }
        var fsʗ1 = fs;

        var fsʗ2 = fs;

        var convʗ1 = conv;
        var fsʗ3 = fs;
        var ftʗ1 = ft;

        var convʗ2 = conv;
    return new fieldInfo(
        fieldDesc: fd,
        has: [GoFunc("(*MessageInfo).fieldInfoForScalarOpaque.func1")] (pointer p) => {
            if (p.IsNil()) {
                return false;
            }
            if (nullable) {
                return Ꮡmi.Value.present(p, index);
            }
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ1.Type).Elem();
            switch (rv.Kind()) {
            case var ᴛ when ᴛ == reflect.Bool: {
                return rv.Bool();
            }
            case var ᴛ when ᴛ == reflect.Int32 || ᴛ == reflect.Int64: {
                return rv.Int() != 0;
            }
            case var ᴛ when ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64: {
                return rv.Uint() != 0;
            }
            case var ᴛ when ᴛ == reflect.Float32 || ᴛ == reflect.Float64: {
                return rv.Float() != 0D || math.Signbit(rv.Float());
            }
            case var ᴛ when ᴛ == reflect.String || ᴛ == reflect.Slice: {
                return rv.Len() > 0;
            }
            default: {
                throw panic(fmt.Sprintf("invalid type: %v"u8, rv.Type()));
                break;
            }}

        },
        clear: [GoFunc("(*MessageInfo).fieldInfoForScalarOpaque.func2")] (pointer p) => {
            if (nullable) {
                Ꮡmi.Value.clearPresent(p, index);
            }
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ2.Type).Elem();
            rv.Set(reflect.Zero(rv.Type()));
        },
        get: getter,
        set: [GoFunc("(*MessageInfo).fieldInfoForScalarOpaque.func3")] (pointer p, protoreflect.Value v) => {
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ3.Type).Elem();
            if (deref) {
                if (rv.IsNil()) {
                    rv.Set(reflect.New(ftʗ1));
                }
                rv = rv.Elem();
            }

            rv.Set(convʗ1.GoValueOf(v));
            if (nullable && rv.Kind() == reflect.Slice && rv.IsNil()) {
                rv.Set(emptyBytes);
            }
            if (nullable) {
                Ꮡmi.Value.setPresent(p, index);
            }
        },
        newField: [GoFunc("(*MessageInfo).fieldInfoForScalarOpaque.func4")] () => convʗ2.New()
    );
}

internal static fieldInfo fieldInfoForMessageOpaque⁔(/*this*/ ж<MessageInfo> Ꮡmi, opaqueStructInfo si, protoreflect.FieldDescriptor fd, reflect.StructField fs) {
    ref var mi = ref Ꮡmi.DerefOrNull();

    var ft = fs.Type;
    var conv = NewConverter(ft, fd);
    var fieldOffset = offsetOf(fs);
    var (index, _) = presenceIndex(mi.Desc, fd);
    var fieldNumber = fd.Number();
    var elemType = fs.Type.Elem();
        var convʗ1 = conv;
        var elemTypeʗ1 = elemType;

        var convʗ2 = conv;

        var convʗ3 = conv;
        var fsʗ1 = fs;

        var convʗ4 = conv;

        var convʗ5 = conv;
    return new fieldInfo(
        fieldDesc: fd,
        has: [GoFunc("(*MessageInfo).fieldInfoForMessageOpaque.func1")] (pointer p) => {
            if (p.IsNil()) {
                return false;
            }
            return Ꮡmi.Value.present(p, index);
        },
        clear: [GoFunc("(*MessageInfo).fieldInfoForMessageOpaque.func2")] (pointer p) => {
            Ꮡmi.Value.clearPresent(p, index);
            p.Apply(fieldOffset).AtomicSetNilPointer();
        },
        get: [GoFunc("(*MessageInfo).fieldInfoForMessageOpaque.func3")] (pointer p) => {
            if (p.IsNil() || !Ꮡmi.Value.present(p, index)) {
                return convʗ1.Zero();
            }
            var fp = p.Apply(fieldOffset);
            var mp = fp.AtomicGetPointer();
            if (mp.IsNil()) {
                Ꮡmi.Value.lazyUnmarshal(p, fieldNumber);
                mp = fp.AtomicGetPointer();
            }
            var rv = mp.AsValueOf(elemTypeʗ1);
            return convʗ1.PBValueOf(rv);
        },
        set: [GoFunc("(*MessageInfo).fieldInfoForMessageOpaque.func4")] (pointer p, protoreflect.Value v) => {
            var val = pointerOfValue(convʗ2.GoValueOf(v));
            if (val.IsNil()) {
                throw panic("invalid nil pointer");
            }
            p.Apply(fieldOffset).AtomicSetPointer(val);
            Ꮡmi.Value.setPresent(p, index);
        },
        mutable: [GoFunc("(*MessageInfo).fieldInfoForMessageOpaque.func5")] (pointer p) => {
            var fp = p.Apply(fieldOffset);
            var mp = fp.AtomicGetPointer();
            if (mp.IsNil()) {
                if (Ꮡmi.Value.present(p, index)) {
                    Ꮡmi.Value.lazyUnmarshal(p, fieldNumber);
                    mp = fp.AtomicGetPointer();
                } else {
                    mp = pointerOfValue(convʗ3.GoValueOf(convʗ3.New()));
                    fp.AtomicSetPointer(mp);
                    Ꮡmi.Value.setPresent(p, index);
                }
            }
            return convʗ3.PBValueOf(mp.AsValueOf(fsʗ1.Type.Elem()));
        },
        newMessage: [GoFunc("(*MessageInfo).fieldInfoForMessageOpaque.func6")] () => convʗ4.New().Message(),
        newField: [GoFunc("(*MessageInfo).fieldInfoForMessageOpaque.func7")] () => convʗ5.New()
    );
}

partial struct presenceList {
    /*embed*/ internal pvalueList pvalueList;
    internal Action<bool> setPresence;
}
partial interface pvalueList :
    protoreflect.List
{
}

internal static partial void Append⁔(/*this*/ presenceList list, protoreflect.Value v) {
    list.pvalueList.Append(v);
    list.setPresence(true);
}
internal static partial void Truncate⁔(/*this*/ presenceList list, nint i) {
    list.pvalueList.Truncate(i);
    list.setPresence(i > 0);
}

internal static (uint32, presenceSize) presenceIndex(protoreflect.MessageDescriptor md, protoreflect.FieldDescriptor fd) {
    var found = false;
    uint32 index = default, numIndices = default;
    for (nint i = 0; i < md.Fields().Len(); i++) {
        var f = md.Fields().Get(i);
        if (AreEqual(f, fd)) {
            found = true;
            index = numIndices;
        }
        if (f.ContainingOneof() == nil || isLastOneofField(f)) {
            numIndices++;
        }
    }
    if (!found) {
        throw panic(fmt.Sprintf("BUG: %v not in %v"u8, fd.Name(), md.FullName()));
    }
    return (index, (presenceSize)numIndices);
}

internal static partial bool isLastOneofField(protoreflect.FieldDescriptor fd) {
    var fields = fd.ContainingOneof().Fields();
    return AreEqual(fields.Get(fields.Len() - 1), fd);
}

internal static void setPresent⁔(/*this*/ ref MessageInfo mi, pointer p, uint32 index) {
    p.Apply(mi.presenceOffset).PresenceInfo().SetPresent(index, mi.presenceSize);
}

internal static void clearPresent⁔(/*this*/ ref MessageInfo mi, pointer p, uint32 index) {
    p.Apply(mi.presenceOffset).PresenceInfo().ClearPresent(index);
}

internal static bool present⁔(/*this*/ ref MessageInfo mi, pointer p, uint32 index) {
    return p.Apply(mi.presenceOffset).PresenceInfo().Present(index);
}

} // end impl_package
