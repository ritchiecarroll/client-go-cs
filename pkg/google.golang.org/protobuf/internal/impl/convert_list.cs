// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using reflect = reflect_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.reflect;

partial class impl_package {

internal static Converter newListConverter(reflect.Type t, protoreflect.FieldDescriptor fd) {
    switch (ᐧ) {
    case {} when t.Kind() == reflect.Ptr && t.Elem().Kind() == reflect.Slice: {
        return new listPtrConverterжConverter(Ꮡ(new listPtrConverter(t, newSingularConverter(t.Elem().Elem(), fd))));
    }
    case {} when t.Kind() == reflect.Slice: {
        return new listConverterжConverter(Ꮡ(new listConverter(t, newSingularConverter(t.Elem(), fd))));
    }}

    throw panic(fmt.Sprintf("invalid Go type %v for field %v"u8, t, fd.FullName()));
}

partial struct listConverter {
    internal reflect.Type goType;
    internal Converter c;
}

internal static protoreflect.Value PBValueOf⁔(/*this*/ ref listConverter c, reflect.Value v) {
    if (!AreEqual(v.Type(), c.goType)) {
        throw panic(fmt.Sprintf("invalid type: got %v, want %v"u8, v.Type(), c.goType));
    }
    ref var pv = ref heap<reflect.Value>(reflect.New(c.goType), out var Ꮡpv);
    pv.Elem().Set(v);
    return protoreflect.ValueOfList(new listReflectжList(Ꮡ(new listReflect(pv, c.c))));
}

internal static reflect.Value GoValueOf⁔(/*this*/ ref listConverter c, protoreflect.Value v) {
    var rv = v.List()._<ж<listReflect>>().v;
    if (rv.IsNil()) {
        return reflect.Zero(c.goType);
    }
    return rv.Elem();
}

internal static partial bool IsValidPB⁔(/*this*/ ref listConverter c, protoreflect.Value v) {
    var (list, ok) = v.Interface()._<ж<listReflect>>(ᐧ);
    if (!ok) {
        return false;
    }
    return AreEqual(list.v.Type().Elem(), c.goType);
}

internal static bool IsValidGo⁔(/*this*/ ref listConverter c, reflect.Value v) {
    return v.IsValid() && AreEqual(v.Type(), c.goType);
}

internal static protoreflect.Value New⁔(/*this*/ ref listConverter c) {
    return protoreflect.ValueOfList(new listReflectжList(Ꮡ(new listReflect(reflect.New(c.goType), c.c))));
}

internal static protoreflect.Value Zero⁔(/*this*/ ref listConverter c) {
    return protoreflect.ValueOfList(new listReflectжList(Ꮡ(new listReflect(reflect.Zero(reflect.PtrTo(c.goType)), c.c))));
}

partial struct listPtrConverter {
    internal reflect.Type goType;
    internal Converter c;
}

internal static protoreflect.Value PBValueOf⁔(/*this*/ ref listPtrConverter c, reflect.Value v) {
    if (!AreEqual(v.Type(), c.goType)) {
        throw panic(fmt.Sprintf("invalid type: got %v, want %v"u8, v.Type(), c.goType));
    }
    return protoreflect.ValueOfList(new listReflectжList(Ꮡ(new listReflect(v, c.c))));
}

internal static reflect.Value GoValueOf⁔(/*this*/ ref listPtrConverter c, protoreflect.Value v) {
    return v.List()._<ж<listReflect>>().v;
}

internal static bool IsValidPB⁔(/*this*/ ref listPtrConverter c, protoreflect.Value v) {
    var (list, ok) = v.Interface()._<ж<listReflect>>(ᐧ);
    if (!ok) {
        return false;
    }
    return AreEqual(list.v.Type(), c.goType);
}

internal static bool IsValidGo⁔(/*this*/ ref listPtrConverter c, reflect.Value v) {
    return v.IsValid() && AreEqual(v.Type(), c.goType);
}

internal static partial protoreflect.Value New⁔(/*this*/ ref listPtrConverter c) {
    return c.PBValueOf(reflect.New(c.goType.Elem()));
}

internal static protoreflect.Value Zero⁔(/*this*/ ref listPtrConverter c) {
    return c.PBValueOf(reflect.Zero(c.goType));
}

partial struct listReflect {
    internal reflect.Value v;
    internal Converter conv;
}

internal static nint Len⁔(/*this*/ ref listReflect ls) {
    if (ls.v.IsNil()) {
        return 0;
    }
    return ls.v.Elem().Len();
}
internal static partial protoreflect.Value Get⁔(/*this*/ ref listReflect ls, nint i) {
    var evalᴛ1 = ls.v.Elem();
    var evalᴛ2 = evalᴛ1.Index(i);
    return ls.conv.PBValueOf(evalᴛ2);
}
internal static partial void Set⁔(/*this*/ ref listReflect ls, nint i, protoreflect.Value v) {
    ls.v.Elem().Index(i).Set(ls.conv.GoValueOf(v));
}
internal static partial void Append⁔(/*this*/ ref listReflect ls, protoreflect.Value v) {
    ls.v.Elem().Set(reflect.Append(ls.v.Elem(), ls.conv.GoValueOf(v)));
}
internal static protoreflect.Value AppendMutable⁔(/*this*/ ref listReflect ls) {
    var (_, ok) = ls.conv._<ж<messageConverter>>(ᐧ); if (!ok) {
        throw panic("invalid AppendMutable on list with non-message type");
    }
    var v = ls.NewElement();
    ls.Append(v);
    return v;
}
internal static void Truncate⁔(/*this*/ ref listReflect ls, nint i) {
    ls.v.Elem().Set(ls.v.Elem().Slice(0, i));
}
internal static partial protoreflect.Value NewElement⁔(/*this*/ ref listReflect ls) {
    return ls.conv.New();
}
internal static bool IsValid⁔(/*this*/ ref listReflect ls) {
    return !ls.v.IsNil();
}
internal static any protoUnwrap⁔(/*this*/ ref listReflect ls) {
    return ls.v.Interface();
}

} // end impl_package
