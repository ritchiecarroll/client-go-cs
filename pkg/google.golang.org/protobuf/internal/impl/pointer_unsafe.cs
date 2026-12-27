// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using reflect = reflect_package;
using atomic = global::go.sync.atomic_package;
using @unsafe = unsafe_package;
using protolazy = global::go.google.golang.org.protobuf.@internal.protolazy_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.sync;

partial class impl_package {

public const bool UnsafeEnabled = true;

partial struct Pointer /*global::go.unsafe_package.Pointer*/;

partial struct offset /*num:uintptr*/;

internal static offset offsetOf(reflect.StructField f) {
    return (offset)f.Offset;
}

internal static bool IsValid⁔(/*this*/ offset f) { return f != invalidOffset; }

internal static offset invalidOffset = ~((offset)((offset)0));

internal static offset zeroOffset = ((offset)0);

partial struct pointer {
    internal @unsafe.Pointer p;
}

internal static pointer pointerOf(Pointer p) {
    return new pointer(p: (@unsafe.Pointer)p);
}

internal static pointer pointerOfValue(reflect.Value v) {
    return new pointer(p: (@unsafe.Pointer)v.Pointer());
}

internal partial struct pointerOfIface_ifaceHeader /*dyn*/ {
    public @unsafe.Pointer Type;
    public @unsafe.Pointer Data;
}

internal static pointer pointerOfIface(any vʗp) {
    ref var v = ref heap(vʗp, out var Ꮡv);

    return new pointer(p: (Ꮡv.Reinterpret<any, pointerOfIface_ifaceHeader>()).Data);
}

internal static bool IsNil⁔(/*this*/ pointer p) {
    return p.p == nil;
}

internal static pointer Apply⁔(/*this*/ pointer p, offset f) {
    if (p.IsNil()) {
        throw panic("invalid nil pointer");
    }
    return new pointer(p: @unsafe.Add(p.p, (uintptr)f));
}

internal static reflect.Value AsValueOf⁔(/*this*/ pointer p, reflect.Type t) {
    return reflect.NewAt(t, p.p);
}

internal static any AsIfaceOf⁔(/*this*/ pointer p, reflect.Type t) {
    return p.AsValueOf(t).Interface();
}

internal static ж<bool> Bool⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<bool>(p.p); }
internal static ж<ж<bool>> BoolPtr⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<ж<bool>>(p.p); }
internal static ж<slice<bool>> BoolSlice⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<slice<bool>>(p.p); }
internal static ж<int32> Int32⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<int32>(p.p); }
internal static ж<ж<int32>> Int32Ptr⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<ж<int32>>(p.p); }
internal static ж<slice<int32>> Int32Slice⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<slice<int32>>(p.p); }
internal static ж<int64> Int64⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<int64>(p.p); }
internal static ж<ж<int64>> Int64Ptr⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<ж<int64>>(p.p); }
internal static ж<slice<int64>> Int64Slice⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<slice<int64>>(p.p); }
internal static ж<uint32> Uint32⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<uint32>(p.p); }
internal static ж<ж<uint32>> Uint32Ptr⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<ж<uint32>>(p.p); }
internal static ж<slice<uint32>> Uint32Slice⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<slice<uint32>>(p.p); }
internal static ж<uint64> Uint64⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<uint64>(p.p); }
internal static ж<ж<uint64>> Uint64Ptr⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<ж<uint64>>(p.p); }
internal static ж<slice<uint64>> Uint64Slice⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<slice<uint64>>(p.p); }
internal static ж<float32> Float32⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<float32>(p.p); }
internal static ж<ж<float32>> Float32Ptr⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<ж<float32>>(p.p); }
internal static ж<slice<float32>> Float32Slice⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<slice<float32>>(p.p); }
internal static ж<float64> Float64⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<float64>(p.p); }
internal static ж<ж<float64>> Float64Ptr⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<ж<float64>>(p.p); }
internal static ж<slice<float64>> Float64Slice⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<slice<float64>>(p.p); }
internal static ж<@string> String⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<@string>(p.p); }
internal static ж<ж<@string>> StringPtr⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<ж<@string>>(p.p); }
internal static ж<slice<@string>> StringSlice⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<slice<@string>>(p.p); }
internal static ж<slice<byte>> Bytes⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<slice<byte>>(p.p); }
internal static ж<ж<slice<byte>>> BytesPtr⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<ж<slice<byte>>>(p.p); }
internal static ж<slice<slice<byte>>> BytesSlice⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<slice<slice<byte>>>(p.p); }
internal static ж<map<int32, ExtensionField>> Extensions⁔(/*this*/ pointer p) { return @unsafe.Pointer.To<map<int32, ExtensionField>>(p.p); }
internal static ж<ж<protolazy.XXX_lazyUnmarshalInfo>> LazyInfoPtr⁔(/*this*/ pointer p) {
    return @unsafe.Pointer.To<ж<protolazy.XXX_lazyUnmarshalInfo>>(p.p);
}

internal static presence PresenceInfo⁔(/*this*/ pointer p) {
    return new presence(P: p.p);
}

internal static pointer Elem⁔(/*this*/ pointer p) {
    return new pointer(p: @unsafe.Pointer.LoadWord(@unsafe.Pointer.To<@unsafe.Pointer>(p.p)));
}

internal static slice<pointer> PointerSlice⁔(/*this*/ pointer p) {
    return ~@unsafe.Pointer.To<slice<pointer>>(p.p);
}

internal static void AppendPointerSlice⁔(/*this*/ pointer p, pointer v) {
    global::go.golib.HeaderStore.AppendSlot(@unsafe.Pointer.To<slice<pointer>>(p.p), v);
}

internal static void SetPointer⁔(/*this*/ pointer p, pointer v) {
    @unsafe.Pointer.StoreWord(@unsafe.Pointer.To<@unsafe.Pointer>(p.p), (@unsafe.Pointer)v.p);
}

internal static void growBoolSlice⁔(/*this*/ pointer p, nint addCap) {
    var sp = p.BoolSlice();
    var s = new slice<bool>(0, addCap + len(sp.ValueSlot));
    s = s.slice(0, len(sp.ValueSlot));
    copy(s, sp.ValueSlot);
    sp.ValueSlot = s;
}

internal static void growInt32Slice⁔(/*this*/ pointer p, nint addCap) {
    var sp = p.Int32Slice();
    var s = new slice<int32>(0, addCap + len(sp.ValueSlot));
    s = s.slice(0, len(sp.ValueSlot));
    copy(s, sp.ValueSlot);
    sp.ValueSlot = s;
}

internal static void growUint32Slice⁔(/*this*/ pointer p, nint addCap) {
    p.growInt32Slice(addCap);
}

internal static void growFloat32Slice⁔(/*this*/ pointer p, nint addCap) {
    p.growInt32Slice(addCap);
}

internal static void growInt64Slice⁔(/*this*/ pointer p, nint addCap) {
    var sp = p.Int64Slice();
    var s = new slice<int64>(0, addCap + len(sp.ValueSlot));
    s = s.slice(0, len(sp.ValueSlot));
    copy(s, sp.ValueSlot);
    sp.ValueSlot = s;
}

internal static void growUint64Slice⁔(/*this*/ pointer p, nint addCap) {
    p.growInt64Slice(addCap);
}

internal static void growFloat64Slice⁔(/*this*/ pointer p, nint addCap) {
    p.growInt64Slice(addCap);
}

internal const nuint _ᴛ9ʗ = /* uint(unsafe.Sizeof(unsafe.Pointer(nil)) - unsafe.Sizeof(MessageState{})) */ 0;

internal static ж<messageState> MessageStateOf⁔(/*this*/ Export _, Pointer p) {
    return @unsafe.Pointer.To<messageState>((@unsafe.Pointer)p);
}
internal static pointer pointer⁔(/*this*/ ж<messageState> Ꮡms) {
    return new pointer(p: @unsafe.Pointer.FromPinnedBox(Ꮡms));
}
internal static ж<MessageInfo> messageInfo⁔(/*this*/ ж<messageState> Ꮡms) {
    var mi = Ꮡms.LoadMessageInfo();
    if (mi == nil) {
        throw panic("invalid nil message info; this suggests memory corruption due to a race or shallow copy on the message struct");
    }
    return mi;
}
internal static ж<MessageInfo> LoadMessageInfo⁔(/*this*/ ж<messageState> Ꮡms) {
    return @unsafe.Pointer.To<MessageInfo>(atomic.LoadPointer(Ꮡms.of(messageState.ᏑatomicMessageInfo)));
}
internal static void StoreMessageInfo⁔(/*this*/ ж<messageState> Ꮡms, ж<MessageInfo> mi) {
    atomic.StorePointer(Ꮡms.of(messageState.ᏑatomicMessageInfo), mi);
}

partial struct atomicNilMessage {
    internal @unsafe.Pointer p;
}

internal static ж<messageReflectWrapper> Init⁔(/*this*/ ж<atomicNilMessage> Ꮡm, ж<MessageInfo> mi) {
    @unsafe.Pointer p = atomic.LoadPointer(Ꮡm.Ꮡp); if (p != nil) {
        return @unsafe.Pointer.To<messageReflectWrapper>(p);
    }
    var w = Ꮡ(new messageReflectWrapper(new messageDataType(mi: mi)));
    atomic.CompareAndSwapPointer(Ꮡm.Ꮡp, nil, @unsafe.Pointer.FromPinnedBox(w));
    return @unsafe.Pointer.To<messageReflectWrapper>(atomic.LoadPointer(Ꮡm.Ꮡp));
}

} // end impl_package
