// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

partial class impl_package {

internal static void mergeBool(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    dst.Bool().Value = src.Bool().Value;
}

internal static void mergeBoolNoZero(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var v = src.Bool().Value;
    if (v != false) {
        dst.Bool().Value = v;
    }
}

internal static void mergeBoolPtr(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var p = src.BoolPtr().ValueSlot;
    if (p != nil) {
        ref var v = ref heap<bool>(p.Value, out var Ꮡv);
        global::go.golib.HeaderStore.StoreSlot(dst.BoolPtr(), Ꮡv);
    }
}

internal static void mergeBoolSlice(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var ds = dst.BoolSlice();
    var ss = src.BoolSlice();
    ds.ValueSlot = appendꓸꓸꓸ(ds.ValueSlot, ss.ValueSlot);
}

internal static void mergeInt32(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    dst.Int32().Value = src.Int32().Value;
}

internal static void mergeInt32NoZero(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var v = src.Int32().Value;
    if (v != 0) {
        dst.Int32().Value = v;
    }
}

internal static void mergeInt32Ptr(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var p = src.Int32Ptr().ValueSlot;
    if (p != nil) {
        ref var v = ref heap<int32>(p.Value, out var Ꮡv);
        global::go.golib.HeaderStore.StoreSlot(dst.Int32Ptr(), Ꮡv);
    }
}

internal static void mergeInt32Slice(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var ds = dst.Int32Slice();
    var ss = src.Int32Slice();
    ds.ValueSlot = appendꓸꓸꓸ(ds.ValueSlot, ss.ValueSlot);
}

internal static void mergeUint32(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    dst.Uint32().Value = src.Uint32().Value;
}

internal static void mergeUint32NoZero(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var v = src.Uint32().Value;
    if (v != 0) {
        dst.Uint32().Value = v;
    }
}

internal static void mergeUint32Ptr(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var p = src.Uint32Ptr().ValueSlot;
    if (p != nil) {
        ref var v = ref heap<uint32>(p.Value, out var Ꮡv);
        global::go.golib.HeaderStore.StoreSlot(dst.Uint32Ptr(), Ꮡv);
    }
}

internal static void mergeUint32Slice(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var ds = dst.Uint32Slice();
    var ss = src.Uint32Slice();
    ds.ValueSlot = appendꓸꓸꓸ(ds.ValueSlot, ss.ValueSlot);
}

internal static void mergeInt64(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    dst.Int64().Value = src.Int64().Value;
}

internal static void mergeInt64NoZero(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var v = src.Int64().Value;
    if (v != 0) {
        dst.Int64().Value = v;
    }
}

internal static void mergeInt64Ptr(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var p = src.Int64Ptr().ValueSlot;
    if (p != nil) {
        ref var v = ref heap<int64>(p.Value, out var Ꮡv);
        global::go.golib.HeaderStore.StoreSlot(dst.Int64Ptr(), Ꮡv);
    }
}

internal static void mergeInt64Slice(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var ds = dst.Int64Slice();
    var ss = src.Int64Slice();
    ds.ValueSlot = appendꓸꓸꓸ(ds.ValueSlot, ss.ValueSlot);
}

internal static void mergeUint64(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    dst.Uint64().Value = src.Uint64().Value;
}

internal static void mergeUint64NoZero(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var v = src.Uint64().Value;
    if (v != 0) {
        dst.Uint64().Value = v;
    }
}

internal static void mergeUint64Ptr(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var p = src.Uint64Ptr().ValueSlot;
    if (p != nil) {
        ref var v = ref heap<uint64>(p.Value, out var Ꮡv);
        global::go.golib.HeaderStore.StoreSlot(dst.Uint64Ptr(), Ꮡv);
    }
}

internal static void mergeUint64Slice(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var ds = dst.Uint64Slice();
    var ss = src.Uint64Slice();
    ds.ValueSlot = appendꓸꓸꓸ(ds.ValueSlot, ss.ValueSlot);
}

internal static void mergeFloat32(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    dst.Float32().Value = src.Float32().Value;
}

internal static void mergeFloat32NoZero(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var v = src.Float32().Value;
    if (v != 0F) {
        dst.Float32().Value = v;
    }
}

internal static void mergeFloat32Ptr(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var p = src.Float32Ptr().ValueSlot;
    if (p != nil) {
        ref var v = ref heap<float32>(p.Value, out var Ꮡv);
        global::go.golib.HeaderStore.StoreSlot(dst.Float32Ptr(), Ꮡv);
    }
}

internal static void mergeFloat32Slice(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var ds = dst.Float32Slice();
    var ss = src.Float32Slice();
    ds.ValueSlot = appendꓸꓸꓸ(ds.ValueSlot, ss.ValueSlot);
}

internal static void mergeFloat64(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    dst.Float64().Value = src.Float64().Value;
}

internal static void mergeFloat64NoZero(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var v = src.Float64().Value;
    if (v != 0D) {
        dst.Float64().Value = v;
    }
}

internal static void mergeFloat64Ptr(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var p = src.Float64Ptr().ValueSlot;
    if (p != nil) {
        ref var v = ref heap<float64>(p.Value, out var Ꮡv);
        global::go.golib.HeaderStore.StoreSlot(dst.Float64Ptr(), Ꮡv);
    }
}

internal static void mergeFloat64Slice(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var ds = dst.Float64Slice();
    var ss = src.Float64Slice();
    ds.ValueSlot = appendꓸꓸꓸ(ds.ValueSlot, ss.ValueSlot);
}

internal static void mergeString(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    dst.String().Value = src.String().Value;
}

internal static void mergeStringNoZero(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    @string v = src.String().Value;
    if (v != ""u8) {
        dst.String().Value = v;
    }
}

internal static void mergeStringPtr(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var p = src.StringPtr().ValueSlot;
    if (p != nil) {
        ref var v = ref heap<@string>(p.Value, out var Ꮡv);
        global::go.golib.HeaderStore.StoreSlot(dst.StringPtr(), Ꮡv);
    }
}

internal static void mergeStringSlice(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var ds = dst.StringSlice();
    var ss = src.StringSlice();
    ds.ValueSlot = appendꓸꓸꓸ(ds.ValueSlot, ss.ValueSlot);
}

} // end impl_package
