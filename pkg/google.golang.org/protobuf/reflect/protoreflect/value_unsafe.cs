// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.reflect;

using @unsafe = unsafe_package;
using pragma = go.google.golang.org.protobuf.@internal.pragma_package;
using go.google.golang.org.protobuf.@internal;

partial class protoreflect_package {

partial struct ifaceHeader {
    internal array<any> _ = new(0);
    public @unsafe.Pointer Type;
    public @unsafe.Pointer Data;
}

internal static @unsafe.Pointer nilType = typeOf(default);
internal static @unsafe.Pointer boolType = typeOf(@new<bool>().Value);
internal static @unsafe.Pointer int32Type = typeOf(@new<int32>().Value);
internal static @unsafe.Pointer int64Type = typeOf(@new<int64>().Value);
internal static @unsafe.Pointer uint32Type = typeOf(@new<uint32>().Value);
internal static @unsafe.Pointer uint64Type = typeOf(@new<uint64>().Value);
internal static @unsafe.Pointer float32Type = typeOf(@new<float32>().Value);
internal static @unsafe.Pointer float64Type = typeOf(@new<float64>().Value);
internal static @unsafe.Pointer stringType = typeOf(@new<@string>().Value);
internal static @unsafe.Pointer bytesType = typeOf(@new<slice<byte>>().ValueSlot);
internal static @unsafe.Pointer enumType = typeOf(@new<EnumNumber>().Value);

internal static @unsafe.Pointer typeOf(any tʗp) {
    ref var t = ref heap(tʗp, out var Ꮡt);

    return (Ꮡt.Reinterpret<any, ifaceHeader>()).Type;
}

public partial struct value {
    /*embed*/ public go.google.golang.org.protobuf.@internal.pragma_package.DoNotCompare DoNotCompare;
    internal @unsafe.Pointer typ;
    internal @unsafe.Pointer ptr;
    internal uint64 num;
}

internal static Value valueOfString(@string v) {
    return new Value(new value(typ: stringType, ptr: @unsafe.Pointer.FromPinnedBox(@unsafe.StringData(v)), num: (uint64)len(v)));
}
internal static Value valueOfBytes(slice<byte> v) {
    return new Value(new value(typ: bytesType, ptr: @unsafe.Pointer.FromPinnedBox(@unsafe.SliceData(v)), num: (uint64)len(v)));
}
internal static Value valueOfIface(any vʗp) {
    ref var v = ref heap(vʗp, out var Ꮡv);

    var p = Ꮡv.Reinterpret<any, ifaceHeader>();
    return new Value(new value(typ: p.Type, ptr: p.Data));
}

internal static @string getString⁔(/*this*/ Value v) {
    return @unsafe.String(@unsafe.Pointer.To<byte>(v.ptr), v.num);
}
internal static slice<byte> getBytes⁔(/*this*/ Value v) {
    return @unsafe.Slice(@unsafe.Pointer.To<byte>(v.ptr), v.num);
}
internal static any /*x*/ getIface⁔(/*this*/ Value v) {
    ref var x = ref heap<any>(out var Ꮡx);

    global::go.golib.HeaderStore.Store(Ꮡx.Reinterpret<any, ifaceHeader>(), new ifaceHeader(Type: v.typ, Data: v.ptr));
    return x;
}

} // end protoreflect_package
