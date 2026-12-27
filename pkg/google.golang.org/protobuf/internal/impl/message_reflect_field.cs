// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using math = math_package;
using reflect = reflect_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.reflect;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;

partial class impl_package {

partial struct fieldInfo {
    internal protoreflect.FieldDescriptor fieldDesc;
    internal Func<pointer, bool> has;
    internal Action<pointer> clear;
    internal Func<pointer, protoreflect.Value> get;
    internal Action<pointer, protoreflect.Value> set;
    internal Func<pointer, protoreflect.Value> mutable;
    internal Func<protoreflect.Message> newMessage;
    internal Func<protoreflect.Value> newField;
}

internal static fieldInfo fieldInfoForMissing(protoreflect.FieldDescriptor fd) {
    return new fieldInfo(
        fieldDesc: fd,
        has: [GoFunc("fieldInfoForMissing.func1")] (pointer p) => false,
        clear: [GoFunc("fieldInfoForMissing.func2")] (pointer p) => {
            throw panic("missing Go struct field for " + ((@string)fd.FullName()));
        },
        get: [GoFunc("fieldInfoForMissing.func3")] (pointer p) => fd.Default(),
        set: [GoFunc("fieldInfoForMissing.func4")] (pointer p, protoreflect.Value v) => {
            throw panic("missing Go struct field for " + ((@string)fd.FullName()));
        },
        mutable: [GoFunc("fieldInfoForMissing.func5")] (pointer p) => {
            throw panic("missing Go struct field for " + ((@string)fd.FullName()));
        },
        newMessage: [GoFunc("fieldInfoForMissing.func6")] () => {
            throw panic("missing Go struct field for " + ((@string)fd.FullName()));
        },
        newField: [GoFunc("fieldInfoForMissing.func7")] () => {
            var v = fd.Default(); if (v.IsValid()) {
                return v;
            }
            throw panic("missing Go struct field for " + ((@string)fd.FullName()));
        }
    );
}

internal static fieldInfo fieldInfoForOneof(protoreflect.FieldDescriptor fd, reflect.StructField fs, exporter x, reflect.Type ot) {
    var ft = fs.Type;
    if (ft.Kind() != reflect.Interface) {
        throw panic(fmt.Sprintf("field %v has invalid type: got %v, want interface kind"u8, fd.FullName(), ft));
    }
    if (ot.Kind() != reflect.Struct) {
        throw panic(fmt.Sprintf("field %v has invalid type: got %v, want struct kind"u8, fd.FullName(), ot));
    }
    if (!reflect.PtrTo(ot).Implements(ft)) {
        throw panic(fmt.Sprintf("field %v has invalid type: %v does not implement %v"u8, fd.FullName(), ot, ft));
    }
    var conv = NewConverter(ot.Field(0).Type, fd);
    var isMessage = fd.Message() != nil;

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

        var convʗ5 = conv;
    return new fieldInfo(
        fieldDesc: fd,
        has: [GoFunc("fieldInfoForOneof.func1")] (pointer p) => {
            if (p.IsNil()) {
                return false;
            }
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ1.Type).Elem();
            if (rv.IsNil() || !AreEqual(rv.Elem().Type().Elem(), ot) || rv.Elem().IsNil()) {
                return false;
            }
            return true;
        },
        clear: [GoFunc("fieldInfoForOneof.func2")] (pointer p) => {
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ2.Type).Elem();
            if (rv.IsNil() || !AreEqual(rv.Elem().Type().Elem(), ot)) {
                return;
            }
            rv.Set(reflect.Zero(rv.Type()));
        },
        get: [GoFunc("fieldInfoForOneof.func3")] (pointer p) => {
            if (p.IsNil()) {
                return convʗ1.Zero();
            }
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ3.Type).Elem();
            if (rv.IsNil() || !AreEqual(rv.Elem().Type().Elem(), ot) || rv.Elem().IsNil()) {
                return convʗ1.Zero();
            }
            rv = rv.Elem().Elem().Field(0);
            return convʗ1.PBValueOf(rv);
        },
        set: [GoFunc("fieldInfoForOneof.func4")] (pointer p, protoreflect.Value v) => {
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ4.Type).Elem();
            if (rv.IsNil() || !AreEqual(rv.Elem().Type().Elem(), ot) || rv.Elem().IsNil()) {
                rv.Set(reflect.New(ot));
            }
            rv = rv.Elem().Elem().Field(0);
            rv.Set(convʗ2.GoValueOf(v));
        },
        mutable: [GoFunc("fieldInfoForOneof.func5")] (pointer p) => {
            if (!isMessage) {
                throw panic(fmt.Sprintf("field %v with invalid Mutable call on field with non-composite type"u8, fd.FullName()));
            }
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ5.Type).Elem();
            if (rv.IsNil() || !AreEqual(rv.Elem().Type().Elem(), ot) || rv.Elem().IsNil()) {
                rv.Set(reflect.New(ot));
            }
            rv = rv.Elem().Elem().Field(0);
            if (rv.Kind() == reflect.Ptr && rv.IsNil()) {
                rv.Set(convʗ3.GoValueOf(protoreflect.ValueOfMessage(convʗ3.New().Message())));
            }
            return convʗ3.PBValueOf(rv);
        },
        newMessage: [GoFunc("fieldInfoForOneof.func6")] () => convʗ4.New().Message(),
        newField: [GoFunc("fieldInfoForOneof.func7")] () => convʗ5.New()
    );
}

internal static fieldInfo fieldInfoForMap(protoreflect.FieldDescriptor fd, reflect.StructField fs, exporter x) {
    var ft = fs.Type;
    if (ft.Kind() != reflect.Map) {
        throw panic(fmt.Sprintf("field %v has invalid type: got %v, want map kind"u8, fd.FullName(), ft));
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
        has: [GoFunc("fieldInfoForMap.func1")] (pointer p) => {
            if (p.IsNil()) {
                return false;
            }
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ1.Type).Elem();
            return rv.Len() > 0;
        },
        clear: [GoFunc("fieldInfoForMap.func2")] (pointer p) => {
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ2.Type).Elem();
            rv.Set(reflect.Zero(rv.Type()));
        },
        get: [GoFunc("fieldInfoForMap.func3")] (pointer p) => {
            if (p.IsNil()) {
                return convʗ1.Zero();
            }
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ3.Type).Elem();
            if (rv.Len() == 0) {
                return convʗ1.Zero();
            }
            return convʗ1.PBValueOf(rv);
        },
        set: [GoFunc("fieldInfoForMap.func4")] (pointer p, protoreflect.Value v) => {
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ4.Type).Elem();
            var pv = convʗ2.GoValueOf(v);
            if (pv.IsNil()) {
                throw panic(fmt.Sprintf("map field %v cannot be set with read-only value"u8, fd.FullName()));
            }
            rv.Set(pv);
        },
        mutable: [GoFunc("fieldInfoForMap.func5")] (pointer p) => {
            var v = p.Apply(fieldOffset).AsValueOf(fsʗ5.Type).Elem();
            if (v.IsNil()) {
                v.Set(reflect.MakeMap(fsʗ5.Type));
            }
            return convʗ3.PBValueOf(v);
        },
        newField: [GoFunc("fieldInfoForMap.func6")] () => convʗ4.New()
    );
}

internal static fieldInfo fieldInfoForList(protoreflect.FieldDescriptor fd, reflect.StructField fs, exporter x) {
    var ft = fs.Type;
    if (ft.Kind() != reflect.Slice) {
        throw panic(fmt.Sprintf("field %v has invalid type: got %v, want slice kind"u8, fd.FullName(), ft));
    }
    var conv = NewConverter(reflect.PtrTo(ft), fd);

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
        has: [GoFunc("fieldInfoForList.func1")] (pointer p) => {
            if (p.IsNil()) {
                return false;
            }
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ1.Type).Elem();
            return rv.Len() > 0;
        },
        clear: [GoFunc("fieldInfoForList.func2")] (pointer p) => {
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ2.Type).Elem();
            rv.Set(reflect.Zero(rv.Type()));
        },
        get: [GoFunc("fieldInfoForList.func3")] (pointer p) => {
            if (p.IsNil()) {
                return convʗ1.Zero();
            }
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ3.Type);
            if (rv.Elem().Len() == 0) {
                return convʗ1.Zero();
            }
            return convʗ1.PBValueOf(rv);
        },
        set: [GoFunc("fieldInfoForList.func4")] (pointer p, protoreflect.Value v) => {
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ4.Type).Elem();
            var pv = convʗ2.GoValueOf(v);
            if (pv.IsNil()) {
                throw panic(fmt.Sprintf("list field %v cannot be set with read-only value"u8, fd.FullName()));
            }
            rv.Set(pv.Elem());
        },
        mutable: [GoFunc("fieldInfoForList.func5")] (pointer p) => {
            var v = p.Apply(fieldOffset).AsValueOf(fsʗ5.Type);
            return convʗ3.PBValueOf(v);
        },
        newField: [GoFunc("fieldInfoForList.func6")] () => convʗ4.New()
    );
}

internal static reflect.Value nilBytes;
internal static void initᴛnilBytes() { nilBytes = reflect.ValueOf(slice<byte>(default)); }
internal static reflect.Value emptyBytes;
internal static void initᴛemptyBytes() { emptyBytes = reflect.ValueOf(slice<byte>([])); }

internal static fieldInfo fieldInfoForScalar(protoreflect.FieldDescriptor fd, reflect.StructField fs, exporter x) {
    var ft = fs.Type;
    var nullable = fd.HasPresence();
    var isBytes = ft.Kind() == reflect.Slice && ft.Elem().Kind() == reflect.Uint8;
    Func<pointer, protoreflect.Value> getter = default;
    if (nullable) {
        if (ft.Kind() != reflect.Ptr && ft.Kind() != reflect.Slice) {
            nullable = false;
        }
        if (ft.Kind() == reflect.Ptr) {
            ft = ft.Elem();
        }
    }
    var conv = NewConverter(ft, fd);
    var fieldOffset = offsetOf(fs);

    if (nullable) {
        getter = getterForNullableScalar(fd, fs, conv, fieldOffset);
    } else {
        getter = getterForDirectScalar(fd, fs, conv, fieldOffset);
    }

        var fsʗ1 = fs;

        var fsʗ2 = fs;

        var convʗ1 = conv;
        var fsʗ3 = fs;
        var ftʗ1 = ft;

        var convʗ2 = conv;
    return new fieldInfo(
        fieldDesc: fd,
        has: [GoFunc("fieldInfoForScalar.func1")] (pointer p) => {
            if (p.IsNil()) {
                return false;
            }
            if (nullable) {
                return !p.Apply(fieldOffset).Elem().IsNil();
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
                throw panic(fmt.Sprintf("field %v has invalid type: %v"u8, fd.FullName(), rv.Type()));
                break;
            }}

        },
        clear: [GoFunc("fieldInfoForScalar.func2")] (pointer p) => {
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ2.Type).Elem();
            rv.Set(reflect.Zero(rv.Type()));
        },
        get: getter,
        set: [GoFunc("fieldInfoForScalar.func3")] (pointer p, protoreflect.Value v) => {
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ3.Type).Elem();
            if (nullable && rv.Kind() == reflect.Ptr) {
                if (rv.IsNil()) {
                    rv.Set(reflect.New(ftʗ1));
                }
                rv = rv.Elem();
            }
            rv.Set(convʗ1.GoValueOf(v));
            if (isBytes && rv.Len() == 0) {
                if (nullable) {
                    rv.Set(emptyBytes);
                } else {
                    rv.Set(nilBytes);
                }
            }
        },
        newField: [GoFunc("fieldInfoForScalar.func4")] () => convʗ2.New()
    );
}

internal static fieldInfo fieldInfoForMessage(protoreflect.FieldDescriptor fd, reflect.StructField fs, exporter x) {
    var ft = fs.Type;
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

        var convʗ5 = conv;
    return new fieldInfo(
        fieldDesc: fd,
        has: [GoFunc("fieldInfoForMessage.func1")] (pointer p) => {
            if (p.IsNil()) {
                return false;
            }
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ1.Type).Elem();
            if (fsʗ1.Type.Kind() != reflect.Ptr) {
                return !rv.IsZero();
            }
            return !rv.IsNil();
        },
        clear: [GoFunc("fieldInfoForMessage.func2")] (pointer p) => {
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ2.Type).Elem();
            rv.Set(reflect.Zero(rv.Type()));
        },
        get: [GoFunc("fieldInfoForMessage.func3")] (pointer p) => {
            if (p.IsNil()) {
                return convʗ1.Zero();
            }
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ3.Type).Elem();
            return convʗ1.PBValueOf(rv);
        },
        set: [GoFunc("fieldInfoForMessage.func4")] (pointer p, protoreflect.Value v) => {
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ4.Type).Elem();
            rv.Set(convʗ2.GoValueOf(v));
            if (fsʗ4.Type.Kind() == reflect.Ptr && rv.IsNil()) {
                throw panic(fmt.Sprintf("field %v has invalid nil pointer"u8, fd.FullName()));
            }
        },
        mutable: [GoFunc("fieldInfoForMessage.func5")] (pointer p) => {
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ5.Type).Elem();
            if (fsʗ5.Type.Kind() == reflect.Ptr && rv.IsNil()) {
                rv.Set(convʗ3.GoValueOf(convʗ3.New()));
            }
            return convʗ3.PBValueOf(rv);
        },
        newMessage: [GoFunc("fieldInfoForMessage.func6")] () => convʗ4.New().Message(),
        newField: [GoFunc("fieldInfoForMessage.func7")] () => convʗ5.New()
    );
}

partial struct oneofInfo {
    internal protoreflect.OneofDescriptor oneofDesc;
    internal Func<pointer, protowire.Number> which;
}

internal static ж<oneofInfo> makeOneofInfo(protoreflect.OneofDescriptor od, structInfo si, exporter x) {
    var oi = Ꮡ(new oneofInfo(oneofDesc: od));
    if (od.IsSynthetic()) {
        ref var fs = ref heap<reflect.StructField>(si.fieldsByNumber[od.Fields().Get(0).Number()], out var Ꮡfs);
        var fieldOffset = offsetOf(fs);
        var fsʗ1 = fs;
        oi.which = [GoFunc("makeOneofInfo.func1")] protowire.Number (pointer p) => {
            if (p.IsNil()) {
                return 0;
            }
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ1.Type).Elem();
            if (rv.IsNil()) {
                return 0;
            }
            return od.Fields().Get(0).Number();
        };
    } else {
        ref var fs = ref heap<reflect.StructField>(si.oneofsByName[od.Name()], out var Ꮡfs);
        var fieldOffset = offsetOf(fs);
        var fsʗ2 = fs;
        var siʗ1 = si;
        oi.which = [GoFunc("makeOneofInfo.func2")] protowire.Number (pointer p) => {
            if (p.IsNil()) {
                return 0;
            }
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ2.Type).Elem();
            if (rv.IsNil()) {
                return 0;
            }
            rv = rv.Elem();
            if (rv.IsNil()) {
                return 0;
            }
            return siʗ1.oneofWrappersByType[rv.Type().Elem()];
        };
    }
    return oi;
}

} // end impl_package
