// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using reflect = reflect_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.reflect;

partial class impl_package {

internal static Func<pointer, protoreflect.Value> getterForNullableScalar(protoreflect.FieldDescriptor fd, reflect.StructField fs, Converter conv, offset fieldOffset) {
    var ft = fs.Type;
    if (ft.Kind() == reflect.Ptr) {
        ft = ft.Elem();
    }
    if (fd.Kind() == protoreflect.EnumKind) {
        var elemType = fs.Type.Elem();
        var elemTypeʗ1 = elemType;
        return [GoFunc("getterForNullableScalar.func1")] (pointer p) => {
            if (p.IsNil()) {
                return conv.Zero();
            }
            var rv = p.Apply(fieldOffset).Elem().AsValueOf(elemTypeʗ1);
            if (rv.IsNil()) {
                return conv.Zero();
            }
            return conv.PBValueOf(rv.Elem());
        };
    }
    switch (ft.Kind()) {
    case var ᴛ when ᴛ == reflect.Bool: {
        return [GoFunc("getterForNullableScalar.func2")] (pointer p) => {
            if (p.IsNil()) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).BoolPtr();
            if (x.ValueSlot == nil) {
                return conv.Zero();
            }
            return protoreflect.ValueOfBool((x.ValueSlot).Value);
        };
    }
    case var ᴛ when ᴛ == reflect.Int32: {
        return [GoFunc("getterForNullableScalar.func3")] (pointer p) => {
            if (p.IsNil()) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Int32Ptr();
            if (x.ValueSlot == nil) {
                return conv.Zero();
            }
            return protoreflect.ValueOfInt32((x.ValueSlot).Value);
        };
    }
    case var ᴛ when ᴛ == reflect.Uint32: {
        return [GoFunc("getterForNullableScalar.func4")] (pointer p) => {
            if (p.IsNil()) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Uint32Ptr();
            if (x.ValueSlot == nil) {
                return conv.Zero();
            }
            return protoreflect.ValueOfUint32((x.ValueSlot).Value);
        };
    }
    case var ᴛ when ᴛ == reflect.Int64: {
        return [GoFunc("getterForNullableScalar.func5")] (pointer p) => {
            if (p.IsNil()) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Int64Ptr();
            if (x.ValueSlot == nil) {
                return conv.Zero();
            }
            return protoreflect.ValueOfInt64((x.ValueSlot).Value);
        };
    }
    case var ᴛ when ᴛ == reflect.Uint64: {
        return [GoFunc("getterForNullableScalar.func6")] (pointer p) => {
            if (p.IsNil()) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Uint64Ptr();
            if (x.ValueSlot == nil) {
                return conv.Zero();
            }
            return protoreflect.ValueOfUint64((x.ValueSlot).Value);
        };
    }
    case var ᴛ when ᴛ == reflect.Float32: {
        return [GoFunc("getterForNullableScalar.func7")] (pointer p) => {
            if (p.IsNil()) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Float32Ptr();
            if (x.ValueSlot == nil) {
                return conv.Zero();
            }
            return protoreflect.ValueOfFloat32((x.ValueSlot).Value);
        };
    }
    case var ᴛ when ᴛ == reflect.Float64: {
        return [GoFunc("getterForNullableScalar.func8")] (pointer p) => {
            if (p.IsNil()) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Float64Ptr();
            if (x.ValueSlot == nil) {
                return conv.Zero();
            }
            return protoreflect.ValueOfFloat64((x.ValueSlot).Value);
        };
    }
    case var ᴛ when ᴛ == reflect.String: {
        if (fd.Kind() == protoreflect.BytesKind) {
            return [GoFunc("getterForNullableScalar.func9")] (pointer p) => {
                if (p.IsNil()) {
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
        return [GoFunc("getterForNullableScalar.func10")] (pointer p) => {
            if (p.IsNil()) {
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
            return [GoFunc("getterForNullableScalar.func11")] (pointer p) => {
                if (p.IsNil()) {
                    return conv.Zero();
                }
                var x = p.Apply(fieldOffset).Bytes();
                if (len(x.ValueSlot) == 0) {
                    return conv.Zero();
                }
                return protoreflect.ValueOfString((@string)(x.ValueSlot));
            };
        }
        return [GoFunc("getterForNullableScalar.func12")] (pointer p) => {
            if (p.IsNil()) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Bytes();
            if (x.ValueSlot == nil) {
                return conv.Zero();
            }
            return protoreflect.ValueOfBytes(x.ValueSlot);
        };
    }}

    throw panic("unexpected protobuf kind: " + ft.Kind().String());
}

internal static Func<pointer, protoreflect.Value> getterForDirectScalar(protoreflect.FieldDescriptor fd, reflect.StructField fs, Converter conv, offset fieldOffset) {
    var ft = fs.Type;
    if (fd.Kind() == protoreflect.EnumKind) {
        var fsʗ1 = fs;
        return [GoFunc("getterForDirectScalar.func1")] (pointer p) => {
            if (p.IsNil()) {
                return conv.Zero();
            }
            var rv = p.Apply(fieldOffset).AsValueOf(fsʗ1.Type).Elem();
            return conv.PBValueOf(rv);
        };
    }
    switch (ft.Kind()) {
    case var ᴛ when ᴛ == reflect.Bool: {
        return [GoFunc("getterForDirectScalar.func2")] (pointer p) => {
            if (p.IsNil()) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Bool();
            return protoreflect.ValueOfBool(x.Value);
        };
    }
    case var ᴛ when ᴛ == reflect.Int32: {
        return [GoFunc("getterForDirectScalar.func3")] (pointer p) => {
            if (p.IsNil()) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Int32();
            return protoreflect.ValueOfInt32(x.Value);
        };
    }
    case var ᴛ when ᴛ == reflect.Uint32: {
        return [GoFunc("getterForDirectScalar.func4")] (pointer p) => {
            if (p.IsNil()) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Uint32();
            return protoreflect.ValueOfUint32(x.Value);
        };
    }
    case var ᴛ when ᴛ == reflect.Int64: {
        return [GoFunc("getterForDirectScalar.func5")] (pointer p) => {
            if (p.IsNil()) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Int64();
            return protoreflect.ValueOfInt64(x.Value);
        };
    }
    case var ᴛ when ᴛ == reflect.Uint64: {
        return [GoFunc("getterForDirectScalar.func6")] (pointer p) => {
            if (p.IsNil()) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Uint64();
            return protoreflect.ValueOfUint64(x.Value);
        };
    }
    case var ᴛ when ᴛ == reflect.Float32: {
        return [GoFunc("getterForDirectScalar.func7")] (pointer p) => {
            if (p.IsNil()) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Float32();
            return protoreflect.ValueOfFloat32(x.Value);
        };
    }
    case var ᴛ when ᴛ == reflect.Float64: {
        return [GoFunc("getterForDirectScalar.func8")] (pointer p) => {
            if (p.IsNil()) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Float64();
            return protoreflect.ValueOfFloat64(x.Value);
        };
    }
    case var ᴛ when ᴛ == reflect.String: {
        if (fd.Kind() == protoreflect.BytesKind) {
            return [GoFunc("getterForDirectScalar.func9")] (pointer p) => {
                if (p.IsNil()) {
                    return conv.Zero();
                }
                var x = p.Apply(fieldOffset).String();
                if (len(x.Value) == 0) {
                    return protoreflect.ValueOfBytes(default);
                }
                return protoreflect.ValueOfBytes(slice<byte>(x.Value));
            };
        }
        return [GoFunc("getterForDirectScalar.func10")] (pointer p) => {
            if (p.IsNil()) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).String();
            return protoreflect.ValueOfString(x.Value);
        };
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        if (fd.Kind() == protoreflect.StringKind) {
            return [GoFunc("getterForDirectScalar.func11")] (pointer p) => {
                if (p.IsNil()) {
                    return conv.Zero();
                }
                var x = p.Apply(fieldOffset).Bytes();
                return protoreflect.ValueOfString((@string)(x.ValueSlot));
            };
        }
        return [GoFunc("getterForDirectScalar.func12")] (pointer p) => {
            if (p.IsNil()) {
                return conv.Zero();
            }
            var x = p.Apply(fieldOffset).Bytes();
            return protoreflect.ValueOfBytes(x.ValueSlot);
        };
    }}

    throw panic("unexpected protobuf kind: " + ft.Kind().String());
}

} // end impl_package
