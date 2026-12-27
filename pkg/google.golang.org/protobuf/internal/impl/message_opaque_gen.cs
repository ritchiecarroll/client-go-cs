// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using reflect = reflect_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.reflect;

partial class impl_package {

internal static Func<pointer, protoreflect.Value> getterForOpaqueNullableScalar(ж<MessageInfo> mi, uint32 index, protoreflect.FieldDescriptor fd, reflect.StructField fs, Converter conv, offset fieldOffset) {
    var ft = fs.Type;
    if (ft.Kind() == reflect.Ptr) {
        ft = ft.Elem();
    }
    if (fd.Kind() == protoreflect.EnumKind) {
        var fsʗ1 = fs;
        return [GoFunc("getterForOpaqueNullableScalar.func1")] (pointer p) => {
            if (p.IsNil() || !mi.Value.present(p, index)) {
                return conv.Zero();
            }
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ1.Type).Elem();
            return conv.PBValueOf(rv);
        };
    }
    switch (ft.Kind()) {
    case var ᴛ when ᴛ == reflect.Bool: {
        return [GoFunc("getterForOpaqueNullableScalar.func2")] (pointer p) => {
            if (p.IsNil() || !mi.Value.present(p, index)) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Bool();
            return protoreflect.ValueOfBool(x.Value);
        };
    }
    case var ᴛ when ᴛ == reflect.Int32: {
        return [GoFunc("getterForOpaqueNullableScalar.func3")] (pointer p) => {
            if (p.IsNil() || !mi.Value.present(p, index)) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Int32();
            return protoreflect.ValueOfInt32(x.Value);
        };
    }
    case var ᴛ when ᴛ == reflect.Uint32: {
        return [GoFunc("getterForOpaqueNullableScalar.func4")] (pointer p) => {
            if (p.IsNil() || !mi.Value.present(p, index)) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Uint32();
            return protoreflect.ValueOfUint32(x.Value);
        };
    }
    case var ᴛ when ᴛ == reflect.Int64: {
        return [GoFunc("getterForOpaqueNullableScalar.func5")] (pointer p) => {
            if (p.IsNil() || !mi.Value.present(p, index)) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Int64();
            return protoreflect.ValueOfInt64(x.Value);
        };
    }
    case var ᴛ when ᴛ == reflect.Uint64: {
        return [GoFunc("getterForOpaqueNullableScalar.func6")] (pointer p) => {
            if (p.IsNil() || !mi.Value.present(p, index)) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Uint64();
            return protoreflect.ValueOfUint64(x.Value);
        };
    }
    case var ᴛ when ᴛ == reflect.Float32: {
        return [GoFunc("getterForOpaqueNullableScalar.func7")] (pointer p) => {
            if (p.IsNil() || !mi.Value.present(p, index)) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Float32();
            return protoreflect.ValueOfFloat32(x.Value);
        };
    }
    case var ᴛ when ᴛ == reflect.Float64: {
        return [GoFunc("getterForOpaqueNullableScalar.func8")] (pointer p) => {
            if (p.IsNil() || !mi.Value.present(p, index)) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Float64();
            return protoreflect.ValueOfFloat64(x.Value);
        };
    }
    case var ᴛ when ᴛ == reflect.String: {
        if (fd.Kind() == protoreflect.BytesKind) {
            return [GoFunc("getterForOpaqueNullableScalar.func9")] (pointer p) => {
                if (p.IsNil() || !mi.Value.present(p, index)) {
                    return conv.Zero();
                }
                var x = p.Apply(fieldOffset).StringPtr();
                if (x.ValueSlot == nil) {
                    return conv.Zero();
                }
                if (len((x.ValueSlot).Value) == 0) {
                    return protoreflect.ValueOfBytes(default);
                }
                return protoreflect.ValueOfBytes(slice<byte>((x.ValueSlot).Value));
            };
        }
        return [GoFunc("getterForOpaqueNullableScalar.func10")] (pointer p) => {
            if (p.IsNil() || !mi.Value.present(p, index)) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).StringPtr();
            if (x.ValueSlot == nil) {
                return conv.Zero();
            }
            return protoreflect.ValueOfString((x.ValueSlot).Value);
        };
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        if (fd.Kind() == protoreflect.StringKind) {
            return [GoFunc("getterForOpaqueNullableScalar.func11")] (pointer p) => {
                if (p.IsNil() || !mi.Value.present(p, index)) {
                    return conv.Zero();
                }
                var x = p.Apply(fieldOffset).Bytes();
                return protoreflect.ValueOfString((@string)(x.ValueSlot));
            };
        }
        return [GoFunc("getterForOpaqueNullableScalar.func12")] (pointer p) => {
            if (p.IsNil() || !mi.Value.present(p, index)) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Bytes();
            return protoreflect.ValueOfBytes(x.ValueSlot);
        };
    }}

    throw panic("unexpected protobuf kind: " + ft.Kind().String());
}

} // end impl_package
