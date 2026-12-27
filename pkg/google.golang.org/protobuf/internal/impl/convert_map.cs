// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using reflect = reflect_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.reflect;

partial class impl_package {

partial struct mapConverter {
    internal reflect.Type goType;
    internal Converter keyConv, valConv;
}

internal static partial ж<mapConverter> newMapConverter(reflect.Type t, protoreflect.FieldDescriptor fd) {
    if (t.Kind() != reflect.Map) {
        throw panic(fmt.Sprintf("invalid Go type %v for field %v"u8, t, fd.FullName()));
    }
    return Ꮡ(new mapConverter(
        goType: t,
        keyConv: newSingularConverter(t.Key(), fd.MapKey()),
        valConv: newSingularConverter(t.Elem(), fd.MapValue())
    ));
}

internal static protoreflect.Value PBValueOf⁔(/*this*/ ref mapConverter c, reflect.Value v) {
    if (!AreEqual(v.Type(), c.goType)) {
        throw panic(fmt.Sprintf("invalid type: got %v, want %v"u8, v.Type(), c.goType));
    }
    return protoreflect.ValueOfMap(new mapReflectжMap(Ꮡ(new mapReflect(v, c.keyConv, c.valConv))));
}

internal static reflect.Value GoValueOf⁔(/*this*/ ref mapConverter c, protoreflect.Value v) {
    return v.Map()._<ж<mapReflect>>().v;
}

internal static bool IsValidPB⁔(/*this*/ ref mapConverter c, protoreflect.Value v) {
    var (mapv, ok) = v.Interface()._<ж<mapReflect>>(ᐧ);
    if (!ok) {
        return false;
    }
    return AreEqual(mapv.v.Type(), c.goType);
}

internal static bool IsValidGo⁔(/*this*/ ref mapConverter c, reflect.Value v) {
    return v.IsValid() && AreEqual(v.Type(), c.goType);
}

internal static protoreflect.Value New⁔(/*this*/ ref mapConverter c) {
    return c.PBValueOf(reflect.MakeMap(c.goType));
}

internal static protoreflect.Value Zero⁔(/*this*/ ref mapConverter c) {
    return c.PBValueOf(reflect.Zero(c.goType));
}

partial struct mapReflect {
    internal reflect.Value v;
    internal Converter keyConv;
    internal Converter valConv;
}

internal static nint Len⁔(/*this*/ ref mapReflect ms) {
    return ms.v.Len();
}
internal static partial bool Has⁔(/*this*/ ref mapReflect ms, protoreflect.MapKey k) {
    var evalᴛ1 = k.Value();
    var rk = ms.keyConv.GoValueOf(evalᴛ1);
    var rv = ms.v.MapIndex(rk);
    return rv.IsValid();
}
internal static partial protoreflect.Value Get⁔(/*this*/ ref mapReflect ms, protoreflect.MapKey k) {
    var evalᴛ1 = k.Value();
    var rk = ms.keyConv.GoValueOf(evalᴛ1);
    var rv = ms.v.MapIndex(rk);
    if (!rv.IsValid()) {
        return new protoreflect.Value();
    }
    return ms.valConv.PBValueOf(rv);
}
internal static partial void Set⁔(/*this*/ ref mapReflect ms, protoreflect.MapKey k, protoreflect.Value v) {
    var evalᴛ1 = k.Value();
    var rk = ms.keyConv.GoValueOf(evalᴛ1);
    var rv = ms.valConv.GoValueOf(v);
    ms.v.SetMapIndex(rk, rv);
}
internal static partial void Clear⁔(/*this*/ ref mapReflect ms, protoreflect.MapKey k) {
    var evalᴛ1 = k.Value();
    var rk = ms.keyConv.GoValueOf(evalᴛ1);
    ms.v.SetMapIndex(rk, new reflect.Value());
}
internal static protoreflect.Value Mutable⁔(/*this*/ ref mapReflect ms, protoreflect.MapKey k) {
    var (_, ok) = ms.valConv._<ж<messageConverter>>(ᐧ); if (!ok) {
        throw panic("invalid Mutable on map with non-message value type");
    }
    var v = ms.Get(k);
    if (!v.IsValid()) {
        v = ms.NewValue();
        ms.Set(k, v);
    }
    return v;
}
internal static void Range⁔(/*this*/ ref mapReflect ms, Func<protoreflect.MapKey, protoreflect.Value, bool> f) {
    var iter = ms.v.MapRange();
    while (iter.Next()) {
        var evalᴛ1 = iter.Key();
        var k = ms.keyConv.PBValueOf(evalᴛ1).MapKey();
        var evalᴛ2 = iter.Value();
        var v = ms.valConv.PBValueOf(evalᴛ2);
        if (!f(k, v)) {
            return;
        }
    }
}
internal static partial protoreflect.Value NewValue⁔(/*this*/ ref mapReflect ms) {
    return ms.valConv.New();
}
internal static bool IsValid⁔(/*this*/ ref mapReflect ms) {
    return !ms.v.IsNil();
}
internal static any protoUnwrap⁔(/*this*/ ref mapReflect ms) {
    return ms.v.Interface();
}

} // end impl_package
