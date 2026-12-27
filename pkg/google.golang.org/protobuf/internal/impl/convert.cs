// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using reflect = reflect_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.reflect;

partial class impl_package {

partial interface unwrapper {
    any protoUnwrap();
}

partial interface Converter {
    protoreflect.Value PBValueOf(reflect.Value _);
    reflect.Value GoValueOf(protoreflect.Value _);
    bool IsValidPB(protoreflect.Value _);
    bool IsValidGo(reflect.Value _);
    protoreflect.Value New();
    protoreflect.Value Zero();
}

public static Converter NewConverter(reflect.Type t, protoreflect.FieldDescriptor fd) {
    switch (ᐧ) {
    case {} when fd.IsList(): {
        return newListConverter(t, fd);
    }
    case {} when fd.IsMap(): {
        return new mapConverterжConverter(newMapConverter(t, fd));
    }
    default: {
        return newSingularConverter(t, fd);
    }}

}

internal static reflect.Type boolType = reflect.TypeOf((bool)false);
internal static reflect.Type int32Type = reflect.TypeOf((int32)0);
internal static reflect.Type int64Type = reflect.TypeOf((int64)0);
internal static reflect.Type uint32Type = reflect.TypeOf((uint32)0);
internal static reflect.Type uint64Type = reflect.TypeOf((uint64)0);
internal static reflect.Type float32Type = reflect.TypeOf((float32)0F);
internal static reflect.Type float64Type = reflect.TypeOf((float64)0D);
internal static reflect.Type stringType = reflect.TypeOf((@string)""u8);
internal static reflect.Type bytesType = reflect.TypeOf(slice<byte>(default));
internal static reflect.Type byteType = reflect.TypeOf((byte)0);

internal static protoreflect.Value boolZero = protoreflect.ValueOfBool(false);
internal static protoreflect.Value int32Zero = protoreflect.ValueOfInt32(0);
internal static protoreflect.Value int64Zero = protoreflect.ValueOfInt64(0);
internal static protoreflect.Value uint32Zero = protoreflect.ValueOfUint32(0);
internal static protoreflect.Value uint64Zero = protoreflect.ValueOfUint64(0);
internal static protoreflect.Value float32Zero = protoreflect.ValueOfFloat32(0F);
internal static protoreflect.Value float64Zero = protoreflect.ValueOfFloat64(0D);
internal static protoreflect.Value stringZero = protoreflect.ValueOfString("");
internal static protoreflect.Value bytesZero = protoreflect.ValueOfBytes(default);

internal static Converter newSingularConverter(reflect.Type t, protoreflect.FieldDescriptor fd) {
    [GoFunc("newSingularConverter.func1")] protoreflect.Value defVal(protoreflect.FieldDescriptor fdΔ1, protoreflect.Value zero) {
        if (fdΔ1.Cardinality() == protoreflect.Repeated) {
            return zero;
        }
        return fdΔ1.Default();
    }
    switch (fd.Kind()) {
    case var ᴛ when ᴛ == protoreflect.BoolKind: {
        if (t.Kind() == reflect.Bool) {
            return new boolConverterжConverter(Ꮡ(new boolConverter(t, defVal(fd, boolZero))));
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Int32Kind || ᴛ == protoreflect.Sint32Kind || ᴛ == protoreflect.Sfixed32Kind: {
        if (t.Kind() == reflect.Int32) {
            return new int32ConverterжConverter(Ꮡ(new int32Converter(t, defVal(fd, int32Zero))));
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Int64Kind || ᴛ == protoreflect.Sint64Kind || ᴛ == protoreflect.Sfixed64Kind: {
        if (t.Kind() == reflect.Int64) {
            return new int64ConverterжConverter(Ꮡ(new int64Converter(t, defVal(fd, int64Zero))));
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Uint32Kind || ᴛ == protoreflect.Fixed32Kind: {
        if (t.Kind() == reflect.Uint32) {
            return new uint32ConverterжConverter(Ꮡ(new uint32Converter(t, defVal(fd, uint32Zero))));
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Uint64Kind || ᴛ == protoreflect.Fixed64Kind: {
        if (t.Kind() == reflect.Uint64) {
            return new uint64ConverterжConverter(Ꮡ(new uint64Converter(t, defVal(fd, uint64Zero))));
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.FloatKind: {
        if (t.Kind() == reflect.Float32) {
            return new float32ConverterжConverter(Ꮡ(new float32Converter(t, defVal(fd, float32Zero))));
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.DoubleKind: {
        if (t.Kind() == reflect.Float64) {
            return new float64ConverterжConverter(Ꮡ(new float64Converter(t, defVal(fd, float64Zero))));
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.StringKind: {
        if (t.Kind() == reflect.String || (t.Kind() == reflect.Slice && AreEqual(t.Elem(), byteType))) {
            return new stringConverterжConverter(Ꮡ(new stringConverter(t, defVal(fd, stringZero))));
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.BytesKind: {
        if (t.Kind() == reflect.String || (t.Kind() == reflect.Slice && AreEqual(t.Elem(), byteType))) {
            return new bytesConverterжConverter(Ꮡ(new bytesConverter(t, defVal(fd, bytesZero))));
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.EnumKind: {
        if (t.Kind() == reflect.Int32) {
            return newEnumConverter(t, fd);
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.MessageKind || ᴛ == protoreflect.GroupKind: {
        return newMessageConverter(t);
    }}

    throw panic(fmt.Sprintf("invalid Go type %v for field %v"u8, t, fd.FullName()));
}

partial struct boolConverter {
    internal reflect.Type goType;
    internal protoreflect.Value def;
}

internal static protoreflect.Value PBValueOf⁔(/*this*/ ref boolConverter c, reflect.Value v) {
    if (!AreEqual(v.Type(), c.goType)) {
        throw panic(fmt.Sprintf("invalid type: got %v, want %v"u8, v.Type(), c.goType));
    }
    return protoreflect.ValueOfBool(v.Bool());
}
internal static reflect.Value GoValueOf⁔(/*this*/ ref boolConverter c, protoreflect.Value v) {
    return reflect.ValueOf(v.Bool()).Convert(c.goType);
}
internal static bool IsValidPB⁔(/*this*/ ref boolConverter c, protoreflect.Value v) {
    var (_, ok) = v.Interface()._<bool>(ᐧ);
    return ok;
}
internal static bool IsValidGo⁔(/*this*/ ref boolConverter c, reflect.Value v) {
    return v.IsValid() && AreEqual(v.Type(), c.goType);
}
internal static protoreflect.Value New⁔(/*this*/ ref boolConverter c) { return c.def; }
internal static protoreflect.Value Zero⁔(/*this*/ ref boolConverter c) { return c.def; }

partial struct int32Converter {
    internal reflect.Type goType;
    internal protoreflect.Value def;
}

internal static protoreflect.Value PBValueOf⁔(/*this*/ ref int32Converter c, reflect.Value v) {
    if (!AreEqual(v.Type(), c.goType)) {
        throw panic(fmt.Sprintf("invalid type: got %v, want %v"u8, v.Type(), c.goType));
    }
    return protoreflect.ValueOfInt32((int32)v.Int());
}
internal static reflect.Value GoValueOf⁔(/*this*/ ref int32Converter c, protoreflect.Value v) {
    return reflect.ValueOf((int32)v.Int()).Convert(c.goType);
}
internal static bool IsValidPB⁔(/*this*/ ref int32Converter c, protoreflect.Value v) {
    var (_, ok) = v.Interface()._<int32>(ᐧ);
    return ok;
}
internal static bool IsValidGo⁔(/*this*/ ref int32Converter c, reflect.Value v) {
    return v.IsValid() && AreEqual(v.Type(), c.goType);
}
internal static protoreflect.Value New⁔(/*this*/ ref int32Converter c) { return c.def; }
internal static protoreflect.Value Zero⁔(/*this*/ ref int32Converter c) { return c.def; }

partial struct int64Converter {
    internal reflect.Type goType;
    internal protoreflect.Value def;
}

internal static protoreflect.Value PBValueOf⁔(/*this*/ ref int64Converter c, reflect.Value v) {
    if (!AreEqual(v.Type(), c.goType)) {
        throw panic(fmt.Sprintf("invalid type: got %v, want %v"u8, v.Type(), c.goType));
    }
    return protoreflect.ValueOfInt64((int64)v.Int());
}
internal static reflect.Value GoValueOf⁔(/*this*/ ref int64Converter c, protoreflect.Value v) {
    return reflect.ValueOf((int64)v.Int()).Convert(c.goType);
}
internal static bool IsValidPB⁔(/*this*/ ref int64Converter c, protoreflect.Value v) {
    var (_, ok) = v.Interface()._<int64>(ᐧ);
    return ok;
}
internal static bool IsValidGo⁔(/*this*/ ref int64Converter c, reflect.Value v) {
    return v.IsValid() && AreEqual(v.Type(), c.goType);
}
internal static protoreflect.Value New⁔(/*this*/ ref int64Converter c) { return c.def; }
internal static protoreflect.Value Zero⁔(/*this*/ ref int64Converter c) { return c.def; }

partial struct uint32Converter {
    internal reflect.Type goType;
    internal protoreflect.Value def;
}

internal static protoreflect.Value PBValueOf⁔(/*this*/ ref uint32Converter c, reflect.Value v) {
    if (!AreEqual(v.Type(), c.goType)) {
        throw panic(fmt.Sprintf("invalid type: got %v, want %v"u8, v.Type(), c.goType));
    }
    return protoreflect.ValueOfUint32((uint32)v.Uint());
}
internal static reflect.Value GoValueOf⁔(/*this*/ ref uint32Converter c, protoreflect.Value v) {
    return reflect.ValueOf((uint32)v.Uint()).Convert(c.goType);
}
internal static bool IsValidPB⁔(/*this*/ ref uint32Converter c, protoreflect.Value v) {
    var (_, ok) = v.Interface()._<uint32>(ᐧ);
    return ok;
}
internal static bool IsValidGo⁔(/*this*/ ref uint32Converter c, reflect.Value v) {
    return v.IsValid() && AreEqual(v.Type(), c.goType);
}
internal static protoreflect.Value New⁔(/*this*/ ref uint32Converter c) { return c.def; }
internal static protoreflect.Value Zero⁔(/*this*/ ref uint32Converter c) { return c.def; }

partial struct uint64Converter {
    internal reflect.Type goType;
    internal protoreflect.Value def;
}

internal static protoreflect.Value PBValueOf⁔(/*this*/ ref uint64Converter c, reflect.Value v) {
    if (!AreEqual(v.Type(), c.goType)) {
        throw panic(fmt.Sprintf("invalid type: got %v, want %v"u8, v.Type(), c.goType));
    }
    return protoreflect.ValueOfUint64((uint64)v.Uint());
}
internal static reflect.Value GoValueOf⁔(/*this*/ ref uint64Converter c, protoreflect.Value v) {
    return reflect.ValueOf((uint64)v.Uint()).Convert(c.goType);
}
internal static bool IsValidPB⁔(/*this*/ ref uint64Converter c, protoreflect.Value v) {
    var (_, ok) = v.Interface()._<uint64>(ᐧ);
    return ok;
}
internal static bool IsValidGo⁔(/*this*/ ref uint64Converter c, reflect.Value v) {
    return v.IsValid() && AreEqual(v.Type(), c.goType);
}
internal static protoreflect.Value New⁔(/*this*/ ref uint64Converter c) { return c.def; }
internal static protoreflect.Value Zero⁔(/*this*/ ref uint64Converter c) { return c.def; }

partial struct float32Converter {
    internal reflect.Type goType;
    internal protoreflect.Value def;
}

internal static protoreflect.Value PBValueOf⁔(/*this*/ ref float32Converter c, reflect.Value v) {
    if (!AreEqual(v.Type(), c.goType)) {
        throw panic(fmt.Sprintf("invalid type: got %v, want %v"u8, v.Type(), c.goType));
    }
    return protoreflect.ValueOfFloat32((float32)v.Float());
}
internal static reflect.Value GoValueOf⁔(/*this*/ ref float32Converter c, protoreflect.Value v) {
    return reflect.ValueOf((float32)v.Float()).Convert(c.goType);
}
internal static bool IsValidPB⁔(/*this*/ ref float32Converter c, protoreflect.Value v) {
    var (_, ok) = v.Interface()._<float32>(ᐧ);
    return ok;
}
internal static bool IsValidGo⁔(/*this*/ ref float32Converter c, reflect.Value v) {
    return v.IsValid() && AreEqual(v.Type(), c.goType);
}
internal static protoreflect.Value New⁔(/*this*/ ref float32Converter c) { return c.def; }
internal static protoreflect.Value Zero⁔(/*this*/ ref float32Converter c) { return c.def; }

partial struct float64Converter {
    internal reflect.Type goType;
    internal protoreflect.Value def;
}

internal static protoreflect.Value PBValueOf⁔(/*this*/ ref float64Converter c, reflect.Value v) {
    if (!AreEqual(v.Type(), c.goType)) {
        throw panic(fmt.Sprintf("invalid type: got %v, want %v"u8, v.Type(), c.goType));
    }
    return protoreflect.ValueOfFloat64((float64)v.Float());
}
internal static reflect.Value GoValueOf⁔(/*this*/ ref float64Converter c, protoreflect.Value v) {
    return reflect.ValueOf((float64)v.Float()).Convert(c.goType);
}
internal static bool IsValidPB⁔(/*this*/ ref float64Converter c, protoreflect.Value v) {
    var (_, ok) = v.Interface()._<float64>(ᐧ);
    return ok;
}
internal static bool IsValidGo⁔(/*this*/ ref float64Converter c, reflect.Value v) {
    return v.IsValid() && AreEqual(v.Type(), c.goType);
}
internal static protoreflect.Value New⁔(/*this*/ ref float64Converter c) { return c.def; }
internal static protoreflect.Value Zero⁔(/*this*/ ref float64Converter c) { return c.def; }

partial struct stringConverter {
    internal reflect.Type goType;
    internal protoreflect.Value def;
}

internal static protoreflect.Value PBValueOf⁔(/*this*/ ref stringConverter c, reflect.Value v) {
    if (!AreEqual(v.Type(), c.goType)) {
        throw panic(fmt.Sprintf("invalid type: got %v, want %v"u8, v.Type(), c.goType));
    }
    return protoreflect.ValueOfString(v.Convert(stringType).String());
}
internal static partial reflect.Value GoValueOf⁔(/*this*/ ref stringConverter c, protoreflect.Value v) {
    @string s = v.Interface()._<@string>();
    if (c.goType.Kind() == reflect.Slice && s == ""u8) {
        return reflect.Zero(c.goType);
    }
    return reflect.ValueOf(s).Convert(c.goType);
}
internal static bool IsValidPB⁔(/*this*/ ref stringConverter c, protoreflect.Value v) {
    var (_, ok) = v.Interface()._<@string>(ᐧ);
    return ok;
}
internal static bool IsValidGo⁔(/*this*/ ref stringConverter c, reflect.Value v) {
    return v.IsValid() && AreEqual(v.Type(), c.goType);
}
internal static protoreflect.Value New⁔(/*this*/ ref stringConverter c) { return c.def; }
internal static protoreflect.Value Zero⁔(/*this*/ ref stringConverter c) { return c.def; }

partial struct bytesConverter {
    internal reflect.Type goType;
    internal protoreflect.Value def;
}

internal static partial protoreflect.Value PBValueOf⁔(/*this*/ ref bytesConverter c, reflect.Value v) {
    if (!AreEqual(v.Type(), c.goType)) {
        throw panic(fmt.Sprintf("invalid type: got %v, want %v"u8, v.Type(), c.goType));
    }
    if (c.goType.Kind() == reflect.String && v.Len() == 0) {
        return protoreflect.ValueOfBytes(default);
    }
    return protoreflect.ValueOfBytes(v.Convert(bytesType).Bytes());
}
internal static reflect.Value GoValueOf⁔(/*this*/ ref bytesConverter c, protoreflect.Value v) {
    return reflect.ValueOf(v.Bytes()).Convert(c.goType);
}
internal static bool IsValidPB⁔(/*this*/ ref bytesConverter c, protoreflect.Value v) {
    var (_, ok) = v.Interface()._<slice<byte>>(ᐧ);
    return ok;
}
internal static bool IsValidGo⁔(/*this*/ ref bytesConverter c, reflect.Value v) {
    return v.IsValid() && AreEqual(v.Type(), c.goType);
}
internal static protoreflect.Value New⁔(/*this*/ ref bytesConverter c) { return c.def; }
internal static protoreflect.Value Zero⁔(/*this*/ ref bytesConverter c) { return c.def; }

partial struct enumConverter {
    internal reflect.Type goType;
    internal protoreflect.Value def;
}

internal static partial Converter newEnumConverter(reflect.Type goType, protoreflect.FieldDescriptor fd) {
    ref var def = ref heap(new protoreflect.Value(), out var Ꮡdef);
    if (fd.Cardinality() == protoreflect.Repeated) {
        def = protoreflect.ValueOfEnum(fd.Enum().Values().Get(0).Number());
    } else {
        def = fd.Default();
    }
    return new enumConverterжConverter(Ꮡ(new enumConverter(goType, def)));
}

internal static protoreflect.Value PBValueOf⁔(/*this*/ ref enumConverter c, reflect.Value v) {
    if (!AreEqual(v.Type(), c.goType)) {
        throw panic(fmt.Sprintf("invalid type: got %v, want %v"u8, v.Type(), c.goType));
    }
    return protoreflect.ValueOfEnum((protoreflect.EnumNumber)(int32)v.Int());
}

internal static reflect.Value GoValueOf⁔(/*this*/ ref enumConverter c, protoreflect.Value v) {
    return reflect.ValueOf(v.Enum()).Convert(c.goType);
}

internal static bool IsValidPB⁔(/*this*/ ref enumConverter c, protoreflect.Value v) {
    var (_, ok) = v.Interface()._<protoreflect.EnumNumber>(ᐧ);
    return ok;
}

internal static bool IsValidGo⁔(/*this*/ ref enumConverter c, reflect.Value v) {
    return v.IsValid() && AreEqual(v.Type(), c.goType);
}

internal static protoreflect.Value New⁔(/*this*/ ref enumConverter c) {
    return c.def;
}

internal static protoreflect.Value Zero⁔(/*this*/ ref enumConverter c) {
    return c.def;
}

partial struct messageConverter {
    internal reflect.Type goType;
}

internal static Converter newMessageConverter(reflect.Type goType) {
    return new messageConverterжConverter(Ꮡ(new messageConverter(goType)));
}

internal static partial protoreflect.Value PBValueOf⁔(/*this*/ ref messageConverter c, reflect.Value v) {
    if (!AreEqual(v.Type(), c.goType)) {
        throw panic(fmt.Sprintf("invalid type: got %v, want %v"u8, v.Type(), c.goType));
    }
    if (c.isNonPointer()) {
        if (v.CanAddr()) {
            v = v.Addr();
        } else {
            v = reflect.Zero(reflect.PtrTo(v.Type()));
        }
    }
    var (m, ok) = v.Interface()._<protoreflect.ProtoMessage>(ᐧ); if (ok) {
        return protoreflect.ValueOfMessage(m.ProtoReflect());
    }
    return protoreflect.ValueOfMessage(legacyWrapMessage(v));
}

internal static partial reflect.Value GoValueOf⁔(/*this*/ ref messageConverter c, protoreflect.Value v) {
    var m = v.Message();
    reflect.Value rv = new(nil);
    var (u, ok) = m._<unwrapper>(ᐧ); if (ok) {
        rv = reflect.ValueOf(u.protoUnwrap());
    } else {
        rv = reflect.ValueOf(m.Interface());
    }
    if (c.isNonPointer()) {
        if (!AreEqual(rv.Type(), reflect.PtrTo(c.goType))) {
            throw panic(fmt.Sprintf("invalid type: got %v, want %v"u8, rv.Type(), reflect.PtrTo(c.goType)));
        }
        if (!rv.IsNil()) {
            rv = rv.Elem();
        } else {
            rv = reflect.Zero(rv.Type().Elem());
        }
    }
    if (!AreEqual(rv.Type(), c.goType)) {
        throw panic(fmt.Sprintf("invalid type: got %v, want %v"u8, rv.Type(), c.goType));
    }
    return rv;
}

internal static partial bool IsValidPB⁔(/*this*/ ref messageConverter c, protoreflect.Value v) {
    var m = v.Message();
    reflect.Value rv = new(nil);
    var (u, ok) = m._<unwrapper>(ᐧ); if (ok) {
        rv = reflect.ValueOf(u.protoUnwrap());
    } else {
        rv = reflect.ValueOf(m.Interface());
    }
    if (c.isNonPointer()) {
        return AreEqual(rv.Type(), reflect.PtrTo(c.goType));
    }
    return AreEqual(rv.Type(), c.goType);
}

internal static bool IsValidGo⁔(/*this*/ ref messageConverter c, reflect.Value v) {
    return v.IsValid() && AreEqual(v.Type(), c.goType);
}

internal static partial protoreflect.Value New⁔(/*this*/ ref messageConverter c) {
    if (c.isNonPointer()) {
        return c.PBValueOf(reflect.New(c.goType).Elem());
    }
    return c.PBValueOf(reflect.New(c.goType.Elem()));
}

internal static partial protoreflect.Value Zero⁔(/*this*/ ref messageConverter c) {
    return c.PBValueOf(reflect.Zero(c.goType));
}

internal static partial bool isNonPointer⁔(/*this*/ ref messageConverter c) {
    return c.goType.Kind() != reflect.Ptr;
}

} // end impl_package
