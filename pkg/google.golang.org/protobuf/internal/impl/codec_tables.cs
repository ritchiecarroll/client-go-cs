// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using reflect = reflect_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using strs = global::go.google.golang.org.protobuf.@internal.strs_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;

partial class impl_package {

partial struct pointerCoderFuncs {
    internal ж<MessageInfo> mi;
    internal Func<pointer, ж<coderFieldInfo>, marshalOptions, nint> size;
    internal Func<slice<byte>, pointer, ж<coderFieldInfo>, marshalOptions, (slice<byte>, error)> marshal;
    internal Func<slice<byte>, pointer, protowire.Type, ж<coderFieldInfo>, unmarshalOptions, (unmarshalOutput, error)> unmarshal;
    internal Func<pointer, ж<coderFieldInfo>, error> isInit;
    internal Action<pointer, pointer, ж<coderFieldInfo>, mergeOptions> merge;
}

partial struct valueCoderFuncs {
    internal Func<protoreflect.Value, nint, marshalOptions, nint> size;
    internal Func<slice<byte>, protoreflect.Value, uint64, marshalOptions, (slice<byte>, error)> marshal;
    internal Func<slice<byte>, protoreflect.Value, protowire.Number, protowire.Type, unmarshalOptions, (protoreflect.Value, unmarshalOutput, error)> unmarshal;
    internal Func<protoreflect.Value, error> isInit;
    internal Func<protoreflect.Value, protoreflect.Value, mergeOptions, protoreflect.Value> merge;
}

internal static (ж<MessageInfo>, pointerCoderFuncs) fieldCoder(protoreflect.FieldDescriptor fd, reflect.Type ft) {
    switch (ᐧ) {
    case {} when fd.IsMap(): {
        return encoderFuncsForMap(fd, ft);
    }
    case {} when fd.Cardinality() == protoreflect.Repeated && !fd.IsPacked(): {
        if (ft.Kind() != reflect.Slice) {
            break;
        }
        var ftΔ2 = ft.Elem();
        switch (fd.Kind()) {
        case var ᴛ when ᴛ == protoreflect.BoolKind: {
            if (ftΔ2.Kind() == reflect.Bool) {
                return (default, coderBoolSlice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.EnumKind: {
            if (ftΔ2.Kind() == reflect.Int32) {
                return (default, coderEnumSlice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Int32Kind: {
            if (ftΔ2.Kind() == reflect.Int32) {
                return (default, coderInt32Slice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Sint32Kind: {
            if (ftΔ2.Kind() == reflect.Int32) {
                return (default, coderSint32Slice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Uint32Kind: {
            if (ftΔ2.Kind() == reflect.Uint32) {
                return (default, coderUint32Slice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Int64Kind: {
            if (ftΔ2.Kind() == reflect.Int64) {
                return (default, coderInt64Slice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Sint64Kind: {
            if (ftΔ2.Kind() == reflect.Int64) {
                return (default, coderSint64Slice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Uint64Kind: {
            if (ftΔ2.Kind() == reflect.Uint64) {
                return (default, coderUint64Slice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Sfixed32Kind: {
            if (ftΔ2.Kind() == reflect.Int32) {
                return (default, coderSfixed32Slice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Fixed32Kind: {
            if (ftΔ2.Kind() == reflect.Uint32) {
                return (default, coderFixed32Slice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.FloatKind: {
            if (ftΔ2.Kind() == reflect.Float32) {
                return (default, coderFloatSlice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Sfixed64Kind: {
            if (ftΔ2.Kind() == reflect.Int64) {
                return (default, coderSfixed64Slice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Fixed64Kind: {
            if (ftΔ2.Kind() == reflect.Uint64) {
                return (default, coderFixed64Slice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.DoubleKind: {
            if (ftΔ2.Kind() == reflect.Float64) {
                return (default, coderDoubleSlice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.StringKind: {
            if (ftΔ2.Kind() == reflect.String && strs.EnforceUTF8(fd)) {
                return (default, coderStringSliceValidateUTF8);
            }
            if (ftΔ2.Kind() == reflect.String) {
                return (default, coderStringSlice);
            }
            if (ftΔ2.Kind() == reflect.Slice && ftΔ2.Elem().Kind() == reflect.Uint8 && strs.EnforceUTF8(fd)) {
                return (default, coderBytesSliceValidateUTF8);
            }
            if (ftΔ2.Kind() == reflect.Slice && ftΔ2.Elem().Kind() == reflect.Uint8) {
                return (default, coderBytesSlice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.BytesKind: {
            if (ftΔ2.Kind() == reflect.String) {
                return (default, coderStringSlice);
            }
            if (ftΔ2.Kind() == reflect.Slice && ftΔ2.Elem().Kind() == reflect.Uint8) {
                return (default, coderBytesSlice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.MessageKind: {
            return (getMessageInfo(ftΔ2), makeMessageSliceFieldCoder(fd, ftΔ2));
        }
        case var ᴛ when ᴛ == protoreflect.GroupKind: {
            return (getMessageInfo(ftΔ2), makeGroupSliceFieldCoder(fd, ftΔ2));
        }}

        break;
    }
    case {} when fd.Cardinality() == protoreflect.Repeated && fd.IsPacked(): {
        if (ft.Kind() != reflect.Slice) {
            break;
        }
        var ftΔ3 = ft.Elem();
        switch (fd.Kind()) {
        case var ᴛ when ᴛ == protoreflect.BoolKind: {
            if (ftΔ3.Kind() == reflect.Bool) {
                return (default, coderBoolPackedSlice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.EnumKind: {
            if (ftΔ3.Kind() == reflect.Int32) {
                return (default, coderEnumPackedSlice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Int32Kind: {
            if (ftΔ3.Kind() == reflect.Int32) {
                return (default, coderInt32PackedSlice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Sint32Kind: {
            if (ftΔ3.Kind() == reflect.Int32) {
                return (default, coderSint32PackedSlice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Uint32Kind: {
            if (ftΔ3.Kind() == reflect.Uint32) {
                return (default, coderUint32PackedSlice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Int64Kind: {
            if (ftΔ3.Kind() == reflect.Int64) {
                return (default, coderInt64PackedSlice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Sint64Kind: {
            if (ftΔ3.Kind() == reflect.Int64) {
                return (default, coderSint64PackedSlice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Uint64Kind: {
            if (ftΔ3.Kind() == reflect.Uint64) {
                return (default, coderUint64PackedSlice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Sfixed32Kind: {
            if (ftΔ3.Kind() == reflect.Int32) {
                return (default, coderSfixed32PackedSlice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Fixed32Kind: {
            if (ftΔ3.Kind() == reflect.Uint32) {
                return (default, coderFixed32PackedSlice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.FloatKind: {
            if (ftΔ3.Kind() == reflect.Float32) {
                return (default, coderFloatPackedSlice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Sfixed64Kind: {
            if (ftΔ3.Kind() == reflect.Int64) {
                return (default, coderSfixed64PackedSlice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Fixed64Kind: {
            if (ftΔ3.Kind() == reflect.Uint64) {
                return (default, coderFixed64PackedSlice);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.DoubleKind: {
            if (ftΔ3.Kind() == reflect.Float64) {
                return (default, coderDoublePackedSlice);
            }
            break;
        }}

        break;
    }
    case {} when fd.Kind() == protoreflect.MessageKind: {
        return (getMessageInfo(ft), makeMessageFieldCoder(fd, ft));
    }
    case {} when fd.Kind() == protoreflect.GroupKind: {
        return (getMessageInfo(ft), makeGroupFieldCoder(fd, ft));
    }
    case {} when !fd.HasPresence() && fd.ContainingOneof() == nil: {
        switch (fd.Kind()) {
        case var ᴛ when ᴛ == protoreflect.BoolKind: {
            if (ft.Kind() == reflect.Bool) {
                return (default, coderBoolNoZero);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.EnumKind: {
            if (ft.Kind() == reflect.Int32) {
                return (default, coderEnumNoZero);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Int32Kind: {
            if (ft.Kind() == reflect.Int32) {
                return (default, coderInt32NoZero);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Sint32Kind: {
            if (ft.Kind() == reflect.Int32) {
                return (default, coderSint32NoZero);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Uint32Kind: {
            if (ft.Kind() == reflect.Uint32) {
                return (default, coderUint32NoZero);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Int64Kind: {
            if (ft.Kind() == reflect.Int64) {
                return (default, coderInt64NoZero);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Sint64Kind: {
            if (ft.Kind() == reflect.Int64) {
                return (default, coderSint64NoZero);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Uint64Kind: {
            if (ft.Kind() == reflect.Uint64) {
                return (default, coderUint64NoZero);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Sfixed32Kind: {
            if (ft.Kind() == reflect.Int32) {
                return (default, coderSfixed32NoZero);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Fixed32Kind: {
            if (ft.Kind() == reflect.Uint32) {
                return (default, coderFixed32NoZero);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.FloatKind: {
            if (ft.Kind() == reflect.Float32) {
                return (default, coderFloatNoZero);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Sfixed64Kind: {
            if (ft.Kind() == reflect.Int64) {
                return (default, coderSfixed64NoZero);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Fixed64Kind: {
            if (ft.Kind() == reflect.Uint64) {
                return (default, coderFixed64NoZero);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.DoubleKind: {
            if (ft.Kind() == reflect.Float64) {
                return (default, coderDoubleNoZero);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.StringKind: {
            if (ft.Kind() == reflect.String && strs.EnforceUTF8(fd)) {
                return (default, coderStringNoZeroValidateUTF8);
            }
            if (ft.Kind() == reflect.String) {
                return (default, coderStringNoZero);
            }
            if (ft.Kind() == reflect.Slice && ft.Elem().Kind() == reflect.Uint8 && strs.EnforceUTF8(fd)) {
                return (default, coderBytesNoZeroValidateUTF8);
            }
            if (ft.Kind() == reflect.Slice && ft.Elem().Kind() == reflect.Uint8) {
                return (default, coderBytesNoZero);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.BytesKind: {
            if (ft.Kind() == reflect.String) {
                return (default, coderStringNoZero);
            }
            if (ft.Kind() == reflect.Slice && ft.Elem().Kind() == reflect.Uint8) {
                return (default, coderBytesNoZero);
            }
            break;
        }}

        break;
    }
    case {} when ft.Kind() == reflect.Ptr: {
        var ftΔ4 = ft.Elem();
        switch (fd.Kind()) {
        case var ᴛ when ᴛ == protoreflect.BoolKind: {
            if (ftΔ4.Kind() == reflect.Bool) {
                return (default, coderBoolPtr);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.EnumKind: {
            if (ftΔ4.Kind() == reflect.Int32) {
                return (default, coderEnumPtr);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Int32Kind: {
            if (ftΔ4.Kind() == reflect.Int32) {
                return (default, coderInt32Ptr);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Sint32Kind: {
            if (ftΔ4.Kind() == reflect.Int32) {
                return (default, coderSint32Ptr);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Uint32Kind: {
            if (ftΔ4.Kind() == reflect.Uint32) {
                return (default, coderUint32Ptr);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Int64Kind: {
            if (ftΔ4.Kind() == reflect.Int64) {
                return (default, coderInt64Ptr);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Sint64Kind: {
            if (ftΔ4.Kind() == reflect.Int64) {
                return (default, coderSint64Ptr);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Uint64Kind: {
            if (ftΔ4.Kind() == reflect.Uint64) {
                return (default, coderUint64Ptr);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Sfixed32Kind: {
            if (ftΔ4.Kind() == reflect.Int32) {
                return (default, coderSfixed32Ptr);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Fixed32Kind: {
            if (ftΔ4.Kind() == reflect.Uint32) {
                return (default, coderFixed32Ptr);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.FloatKind: {
            if (ftΔ4.Kind() == reflect.Float32) {
                return (default, coderFloatPtr);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Sfixed64Kind: {
            if (ftΔ4.Kind() == reflect.Int64) {
                return (default, coderSfixed64Ptr);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Fixed64Kind: {
            if (ftΔ4.Kind() == reflect.Uint64) {
                return (default, coderFixed64Ptr);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.DoubleKind: {
            if (ftΔ4.Kind() == reflect.Float64) {
                return (default, coderDoublePtr);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.StringKind: {
            if (ftΔ4.Kind() == reflect.String && strs.EnforceUTF8(fd)) {
                return (default, coderStringPtrValidateUTF8);
            }
            if (ftΔ4.Kind() == reflect.String) {
                return (default, coderStringPtr);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.BytesKind: {
            if (ftΔ4.Kind() == reflect.String) {
                return (default, coderStringPtr);
            }
            break;
        }}

        break;
    }
    default: {
        switch (fd.Kind()) {
        case var ᴛ when ᴛ == protoreflect.BoolKind: {
            if (ft.Kind() == reflect.Bool) {
                return (default, coderBool);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.EnumKind: {
            if (ft.Kind() == reflect.Int32) {
                return (default, coderEnum);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Int32Kind: {
            if (ft.Kind() == reflect.Int32) {
                return (default, coderInt32);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Sint32Kind: {
            if (ft.Kind() == reflect.Int32) {
                return (default, coderSint32);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Uint32Kind: {
            if (ft.Kind() == reflect.Uint32) {
                return (default, coderUint32);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Int64Kind: {
            if (ft.Kind() == reflect.Int64) {
                return (default, coderInt64);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Sint64Kind: {
            if (ft.Kind() == reflect.Int64) {
                return (default, coderSint64);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Uint64Kind: {
            if (ft.Kind() == reflect.Uint64) {
                return (default, coderUint64);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Sfixed32Kind: {
            if (ft.Kind() == reflect.Int32) {
                return (default, coderSfixed32);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Fixed32Kind: {
            if (ft.Kind() == reflect.Uint32) {
                return (default, coderFixed32);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.FloatKind: {
            if (ft.Kind() == reflect.Float32) {
                return (default, coderFloat);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Sfixed64Kind: {
            if (ft.Kind() == reflect.Int64) {
                return (default, coderSfixed64);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.Fixed64Kind: {
            if (ft.Kind() == reflect.Uint64) {
                return (default, coderFixed64);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.DoubleKind: {
            if (ft.Kind() == reflect.Float64) {
                return (default, coderDouble);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.StringKind: {
            if (ft.Kind() == reflect.String && strs.EnforceUTF8(fd)) {
                return (default, coderStringValidateUTF8);
            }
            if (ft.Kind() == reflect.String) {
                return (default, coderString);
            }
            if (ft.Kind() == reflect.Slice && ft.Elem().Kind() == reflect.Uint8 && strs.EnforceUTF8(fd)) {
                return (default, coderBytesValidateUTF8);
            }
            if (ft.Kind() == reflect.Slice && ft.Elem().Kind() == reflect.Uint8) {
                return (default, coderBytes);
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.BytesKind: {
            if (ft.Kind() == reflect.String) {
                return (default, coderString);
            }
            if (ft.Kind() == reflect.Slice && ft.Elem().Kind() == reflect.Uint8) {
                return (default, coderBytes);
            }
            break;
        }}

        break;
    }}

    throw panic(fmt.Sprintf("invalid type: no encoder for %v %v %v/%v"u8, fd.FullName(), fd.Cardinality(), fd.Kind(), ft));
}

internal static valueCoderFuncs encoderFuncsForValue(protoreflect.FieldDescriptor fd) {
    switch (ᐧ) {
    case {} when fd.Cardinality() == protoreflect.Repeated && !fd.IsPacked(): {
        switch (fd.Kind()) {
        case var ᴛ when ᴛ == protoreflect.BoolKind: {
            return coderBoolSliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.EnumKind: {
            return coderEnumSliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.Int32Kind: {
            return coderInt32SliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.Sint32Kind: {
            return coderSint32SliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.Uint32Kind: {
            return coderUint32SliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.Int64Kind: {
            return coderInt64SliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.Sint64Kind: {
            return coderSint64SliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.Uint64Kind: {
            return coderUint64SliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.Sfixed32Kind: {
            return coderSfixed32SliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.Fixed32Kind: {
            return coderFixed32SliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.FloatKind: {
            return coderFloatSliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.Sfixed64Kind: {
            return coderSfixed64SliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.Fixed64Kind: {
            return coderFixed64SliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.DoubleKind: {
            return coderDoubleSliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.StringKind: {
            return coderStringSliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.BytesKind: {
            return coderBytesSliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.MessageKind: {
            return coderMessageSliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.GroupKind: {
            return coderGroupSliceValue;
        }}

        break;
    }
    case {} when fd.Cardinality() == protoreflect.Repeated && fd.IsPacked(): {
        switch (fd.Kind()) {
        case var ᴛ when ᴛ == protoreflect.BoolKind: {
            return coderBoolPackedSliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.EnumKind: {
            return coderEnumPackedSliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.Int32Kind: {
            return coderInt32PackedSliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.Sint32Kind: {
            return coderSint32PackedSliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.Uint32Kind: {
            return coderUint32PackedSliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.Int64Kind: {
            return coderInt64PackedSliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.Sint64Kind: {
            return coderSint64PackedSliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.Uint64Kind: {
            return coderUint64PackedSliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.Sfixed32Kind: {
            return coderSfixed32PackedSliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.Fixed32Kind: {
            return coderFixed32PackedSliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.FloatKind: {
            return coderFloatPackedSliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.Sfixed64Kind: {
            return coderSfixed64PackedSliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.Fixed64Kind: {
            return coderFixed64PackedSliceValue;
        }
        case var ᴛ when ᴛ == protoreflect.DoubleKind: {
            return coderDoublePackedSliceValue;
        }}

        break;
    }
    default: {
        switch (fd.Kind()) {
        default: {
            break;
        }
        case var ᴛ when ᴛ == protoreflect.BoolKind: {
            return coderBoolValue;
        }
        case var ᴛ when ᴛ == protoreflect.EnumKind: {
            return coderEnumValue;
        }
        case var ᴛ when ᴛ == protoreflect.Int32Kind: {
            return coderInt32Value;
        }
        case var ᴛ when ᴛ == protoreflect.Sint32Kind: {
            return coderSint32Value;
        }
        case var ᴛ when ᴛ == protoreflect.Uint32Kind: {
            return coderUint32Value;
        }
        case var ᴛ when ᴛ == protoreflect.Int64Kind: {
            return coderInt64Value;
        }
        case var ᴛ when ᴛ == protoreflect.Sint64Kind: {
            return coderSint64Value;
        }
        case var ᴛ when ᴛ == protoreflect.Uint64Kind: {
            return coderUint64Value;
        }
        case var ᴛ when ᴛ == protoreflect.Sfixed32Kind: {
            return coderSfixed32Value;
        }
        case var ᴛ when ᴛ == protoreflect.Fixed32Kind: {
            return coderFixed32Value;
        }
        case var ᴛ when ᴛ == protoreflect.FloatKind: {
            return coderFloatValue;
        }
        case var ᴛ when ᴛ == protoreflect.Sfixed64Kind: {
            return coderSfixed64Value;
        }
        case var ᴛ when ᴛ == protoreflect.Fixed64Kind: {
            return coderFixed64Value;
        }
        case var ᴛ when ᴛ == protoreflect.DoubleKind: {
            return coderDoubleValue;
        }
        case var ᴛ when ᴛ == protoreflect.StringKind: {
            if (strs.EnforceUTF8(fd)) {
                return coderStringValueValidateUTF8;
            }
            return coderStringValue;
        }
        case var ᴛ when ᴛ == protoreflect.BytesKind: {
            return coderBytesValue;
        }
        case var ᴛ when ᴛ == protoreflect.MessageKind: {
            return coderMessageValue;
        }
        case var ᴛ when ᴛ == protoreflect.GroupKind: {
            return coderGroupValue;
        }}

        break;
    }}

    throw panic(fmt.Sprintf("invalid field: no encoder for %v %v %v"u8, fd.FullName(), fd.Cardinality(), fd.Kind()));
}

} // end impl_package
