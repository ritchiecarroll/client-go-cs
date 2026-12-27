// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using math = math_package;
using bits = global::go.math.bits_package;
using reflect = reflect_package;
using utf8 = unicode.utf8_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using messageset = global::go.google.golang.org.protobuf.@internal.encoding.messageset_package;
using flags = global::go.google.golang.org.protobuf.@internal.flags_package;
using genid = global::go.google.golang.org.protobuf.@internal.genid_package;
using strs = global::go.google.golang.org.protobuf.@internal.strs_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoregistry = global::go.google.golang.org.protobuf.reflect.protoregistry_package;
using protoiface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.@internal.encoding;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;
using global::go.google.golang.org.protobuf.runtime;
using global::go.math;
using unicode;

partial class impl_package {

partial struct ValidationStatus /*num:nint*/;

public static ValidationStatus ValidationUnknown => /* iota + 1 */ 1;
public static ValidationStatus ValidationInvalid => 2;
public static ValidationStatus ValidationValid => 3;
public static ValidationStatus ValidationWrongWireType => 4;

internal static @string String⁔(/*this*/ ValidationStatus v) {
    switch (v) {
    case var ᴛ when ᴛ == ValidationUnknown: {
        return "ValidationUnknown";
    }
    case var ᴛ when ᴛ == ValidationInvalid: {
        return "ValidationInvalid";
    }
    case var ᴛ when ᴛ == ValidationValid: {
        return "ValidationValid";
    }
    default: {
        return fmt.Sprintf("ValidationStatus(%d)"u8, (nint)v);
    }}

}

public static (protoifaceꓸUnmarshalOutput @out, ValidationStatus) Validate(protoreflect.MessageType mt, protoifaceꓸUnmarshalInput @in) {
    protoifaceꓸUnmarshalOutput @out = new(nil);

    var (mi, ok) = mt._<ж<MessageInfo>>(ᐧ);
    if (!ok) {
        return (@out, ValidationUnknown);
    }
    if (@in.Resolver == nil) {
        @in.Resolver = new protoregistry_TypesжunmarshalInputᴛ1_Resolver(protoregistry.GlobalTypes);
    }
    if (@in.Depth == 0) {
        @in.Depth = protowire.DefaultRecursionLimit;
    }
    var (o, st) = mi.validate(@in.Buf, 0, new unmarshalOptions(
        flags: @in.Flags,
        resolver: @in.Resolver,
        depth: @in.Depth
    ));
    if (o.initialized) {
        @out.Flags |= (protoifaceꓸUnmarshalOutputFlags)(protoiface.UnmarshalInitialized);
    }
    return (@out, st);
}

partial struct validationInfo {
    internal ж<MessageInfo> mi;
    internal validationType typ;
    internal validationType keyType, valType;
    internal uint64 requiredBit;
}

partial struct validationType /*num:uint8*/;

internal static validationType validationTypeOther => /* iota */ 0;
internal static validationType validationTypeMessage => 1;
internal static validationType validationTypeGroup => 2;
internal static validationType validationTypeMap => 3;
internal static validationType validationTypeRepeatedVarint => 4;
internal static validationType validationTypeRepeatedFixed32 => 5;
internal static validationType validationTypeRepeatedFixed64 => 6;
internal static validationType validationTypeVarint => 7;
internal static validationType validationTypeFixed32 => 8;
internal static validationType validationTypeFixed64 => 9;
internal static validationType validationTypeBytes => 10;
internal static validationType validationTypeUTF8String => 11;
internal static validationType validationTypeMessageSetItem => 12;

internal static validationInfo newFieldValidationInfo(ref MessageInfo mi, structInfo si, protoreflect.FieldDescriptor fd, reflect.Type ft) {
    validationInfo vi = default;
    switch (ᐧ) {
    case {} when fd.ContainingOneof() != nil && !fd.ContainingOneof().IsSynthetic(): {
        switch (fd.Kind()) {
        case var ᴛ when ᴛ == protoreflect.MessageKind: {
            vi.typ = validationTypeMessage;
            {
                var (ot, ok) = si.oneofWrappersByNumber[fd.Number(), ꟷ]; if (ok) {
                    vi.mi = getMessageInfo(ot.Field(0).Type);
                }
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.GroupKind: {
            vi.typ = validationTypeGroup;
            {
                var (ot, ok) = si.oneofWrappersByNumber[fd.Number(), ꟷ]; if (ok) {
                    vi.mi = getMessageInfo(ot.Field(0).Type);
                }
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.StringKind: {
            if (strs.EnforceUTF8(fd)) {
                vi.typ = validationTypeUTF8String;
            }
            break;
        }}

        break;
    }
    default: {
        vi = newValidationInfo(fd, ft);
        break;
    }}

    if (fd.Cardinality() == protoreflect.Required) {
        if (mi.numRequiredFields < math.MaxUint8) {
            mi.numRequiredFields++;
            vi.requiredBit = ((uint64)1).Lsh((uint64)((uint8)(mi.numRequiredFields - 1)));
        }
    }
    return vi;
}

internal static validationInfo newValidationInfo(protoreflect.FieldDescriptor fd, reflect.Type ft) {
    validationInfo vi = default;
    switch (ᐧ) {
    case {} when fd.IsList(): {
        switch (fd.Kind()) {
        case var ᴛ when ᴛ == protoreflect.MessageKind: {
            vi.typ = validationTypeMessage;

            if (ft.Kind() == reflect.Ptr) {
                ft = ft.Elem();
            }

            if (ft.Kind() == reflect.Slice) {
                vi.mi = getMessageInfo(ft.Elem());
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.GroupKind: {
            vi.typ = validationTypeGroup;

            if (ft.Kind() == reflect.Ptr) {
                ft = ft.Elem();
            }

            if (ft.Kind() == reflect.Slice) {
                vi.mi = getMessageInfo(ft.Elem());
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.StringKind: {
            vi.typ = validationTypeBytes;
            if (strs.EnforceUTF8(fd)) {
                vi.typ = validationTypeUTF8String;
            }
            break;
        }
        default: {
            var evalᴛ1 = fd.Kind();
            switch (wireTypes[evalᴛ1]) {
            case var ᴛ2 when ᴛ2 == protowire.VarintType: {
                vi.typ = validationTypeRepeatedVarint;
                break;
            }
            case var ᴛ2 when ᴛ2 == protowire.Fixed32Type: {
                vi.typ = validationTypeRepeatedFixed32;
                break;
            }
            case var ᴛ2 when ᴛ2 == protowire.Fixed64Type: {
                vi.typ = validationTypeRepeatedFixed64;
                break;
            }}

            break;
        }}

        break;
    }
    case {} when fd.IsMap(): {
        vi.typ = validationTypeMap;
        switch (fd.MapKey().Kind()) {
        case var ᴛ when ᴛ == protoreflect.StringKind: {
            if (strs.EnforceUTF8(fd)) {
                vi.keyType = validationTypeUTF8String;
            }
            break;
        }}

        switch (fd.MapValue().Kind()) {
        case var ᴛ when ᴛ == protoreflect.MessageKind: {
            vi.valType = validationTypeMessage;
            if (ft.Kind() == reflect.Map) {
                vi.mi = getMessageInfo(ft.Elem());
            }
            break;
        }
        case var ᴛ when ᴛ == protoreflect.StringKind: {
            if (strs.EnforceUTF8(fd)) {
                vi.valType = validationTypeUTF8String;
            }
            break;
        }}

        break;
    }
    default: {
        switch (fd.Kind()) {
        case var ᴛ when ᴛ == protoreflect.MessageKind: {
            vi.typ = validationTypeMessage;
            vi.mi = getMessageInfo(ft);
            break;
        }
        case var ᴛ when ᴛ == protoreflect.GroupKind: {
            vi.typ = validationTypeGroup;
            vi.mi = getMessageInfo(ft);
            break;
        }
        case var ᴛ when ᴛ == protoreflect.StringKind: {
            vi.typ = validationTypeBytes;
            if (strs.EnforceUTF8(fd)) {
                vi.typ = validationTypeUTF8String;
            }
            break;
        }
        default: {
            var evalᴛ2 = fd.Kind();
            switch (wireTypes[evalᴛ2]) {
            case var ᴛ2 when ᴛ2 == protowire.VarintType: {
                vi.typ = validationTypeVarint;
                break;
            }
            case var ᴛ2 when ᴛ2 == protowire.Fixed32Type: {
                vi.typ = validationTypeFixed32;
                break;
            }
            case var ᴛ2 when ᴛ2 == protowire.Fixed64Type: {
                vi.typ = validationTypeFixed64;
                break;
            }
            case var ᴛ2 when ᴛ2 == protowire.BytesType: {
                vi.typ = validationTypeBytes;
                break;
            }}

            break;
        }}

        break;
    }}

    return vi;
}

internal partial struct validate_validationState /*dyn*/ {
    internal validationType typ;
    internal validationType keyType, valType;
    internal protowire.Number endGroup;
    internal ж<MessageInfo> mi;
    internal slice<byte> tail;
    internal uint64 requiredMask;
}

internal static (unmarshalOutput @out, ValidationStatus result) validate⁔(/*this*/ ж<MessageInfo> Ꮡmi, slice<byte> b, protowire.Number groupTag, unmarshalOptions opts) {
    unmarshalOutput @out = default;
    ref var mi = ref Ꮡmi.DerefOrNull();

    Ꮡmi.init();

    var states = new slice<validate_validationState>(0, 16);
    states = append(states, new validate_validationState(
        typ: validationTypeMessage,
        mi: Ꮡmi
    ));
    if (groupTag > 0) {
        states[0].typ = validationTypeGroup;
        states[0].endGroup = groupTag;
    }
    opts.depth--; if (opts.depth < 0) {
        return (@out, ValidationInvalid);
    }
    var initialized = true;
    nint start = len(b);
State:
    while (len(states) > 0) {
        var st = Ꮡ(states, len(states) - 1);
        while (len(b) > 0) {
            uint64 tag = default;
            if (b[0] < 0x80) {
                tag = (uint64)b[0];
                b = b[1..];
            } else if (len(b) >= 2 && b[1] < 128) {
                tag = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
                b = b[2..];
            } else {
                nint n = default;
                (tag, n) = protowire.ConsumeVarint(b);
                if (n < 0) {
                    return (@out, ValidationInvalid);
                }
                b = b.slice(n);
            }
            protowire.Number num = default;
            {
                var n = tag >> 3; if (n < (uint64)protowire.MinValidNumber || n > (uint64)protowire.MaxValidNumber) {
                    return (@out, ValidationInvalid);
                } else {
                    num = (protowire.Number)(int32)n;
                }
            }
            var wtyp = (protowire.Type)(int8)((tag & 7));

            if (wtyp == protowire.EndGroupType) {
                if (st.endGroup == num) {
                    goto PopState;
                }
                return (@out, ValidationInvalid);
            }
            validationInfo vi = default;
            switch (ᐧ) {
            case {} when st.typ == validationTypeMap: {
                switch (num) {
                case var ᴛ when ᴛ == genid.MapEntry_Key_field_number: {
                    vi.typ = st.keyType;
                    break;
                }
                case var ᴛ when ᴛ == genid.MapEntry_Value_field_number: {
                    vi.typ = st.valType;
                    vi.mi = st.mi;
                    vi.requiredBit = 1;
                    break;
                }}

                break;
            }
            case {} when flags.ProtoLegacy && st.mi.isMessageSet: {
                switch (num) {
                case var ᴛ when ᴛ == messageset.FieldItem: {
                    vi.typ = validationTypeMessageSetItem;
                    break;
                }}

                break;
            }
            default: {
                ж<coderFieldInfo> f = default;
                if ((nint)num < len(st.mi.denseCoderFields)) {
                    f = st.mi.denseCoderFields[num];
                } else {
                    f = st.mi.coderFields[num];
                }
                if (f != nil) {
                    vi = f.validation;
                    break;
                }
                var (xt, err) = opts.resolver.FindExtensionByNumber(st.mi.Desc.FullName(), num);
                if (err != nil && !AreEqual(err, protoregistry.NotFound)) {
                    return (@out, ValidationUnknown);
                }
                if (err == nil) {
                    vi = getExtensionFieldInfo(xt).validation;
                }
                break;
            }}

            if (vi.requiredBit != 0) {
                var ok = false;
                switch (vi.typ) {
                case var ᴛ when ᴛ == validationTypeVarint: {
                    ok = wtyp == protowire.VarintType;
                    break;
                }
                case var ᴛ when ᴛ == validationTypeFixed32: {
                    ok = wtyp == protowire.Fixed32Type;
                    break;
                }
                case var ᴛ when ᴛ == validationTypeFixed64: {
                    ok = wtyp == protowire.Fixed64Type;
                    break;
                }
                case var ᴛ when ᴛ == validationTypeBytes || ᴛ == validationTypeUTF8String || ᴛ == validationTypeMessage: {
                    ok = wtyp == protowire.BytesType;
                    break;
                }
                case var ᴛ when ᴛ == validationTypeGroup: {
                    ok = wtyp == protowire.StartGroupType;
                    break;
                }}

                if (ok) {
                    st.requiredMask |= (uint64)(vi.requiredBit);
                }
            }

            switch (wtyp) {
            case var ᴛ when ᴛ == protowire.VarintType: {
                if (len(b) >= 10) {
                    switch (ᐧ) {
                    case {} when b[0] is < 0x80: {
                        b = b[1..];
                        break;
                    }
                    case {} when b[1] is < 0x80: {
                        b = b[2..];
                        break;
                    }
                    case {} when b[2] is < 0x80: {
                        b = b[3..];
                        break;
                    }
                    case {} when b[3] is < 0x80: {
                        b = b[4..];
                        break;
                    }
                    case {} when b[4] is < 0x80: {
                        b = b[5..];
                        break;
                    }
                    case {} when b[5] is < 0x80: {
                        b = b[6..];
                        break;
                    }
                    case {} when b[6] is < 0x80: {
                        b = b[7..];
                        break;
                    }
                    case {} when b[7] is < 0x80: {
                        b = b[8..];
                        break;
                    }
                    case {} when b[8] is < 0x80: {
                        b = b[9..];
                        break;
                    }
                    case {} when b[9] < 0x80 && b[9] < 2: {
                        b = b[10..];
                        break;
                    }
                    default: {
                        return (@out, ValidationInvalid);
                    }}

                } else {
                    switch (ᐧ) {
                    case {} when len(b) > 0 && b[0] < 0x80: {
                        b = b[1..];
                        break;
                    }
                    case {} when len(b) > 1 && b[1] < 0x80: {
                        b = b[2..];
                        break;
                    }
                    case {} when len(b) > 2 && b[2] < 0x80: {
                        b = b[3..];
                        break;
                    }
                    case {} when len(b) > 3 && b[3] < 0x80: {
                        b = b[4..];
                        break;
                    }
                    case {} when len(b) > 4 && b[4] < 0x80: {
                        b = b[5..];
                        break;
                    }
                    case {} when len(b) > 5 && b[5] < 0x80: {
                        b = b[6..];
                        break;
                    }
                    case {} when len(b) > 6 && b[6] < 0x80: {
                        b = b[7..];
                        break;
                    }
                    case {} when len(b) > 7 && b[7] < 0x80: {
                        b = b[8..];
                        break;
                    }
                    case {} when len(b) > 8 && b[8] < 0x80: {
                        b = b[9..];
                        break;
                    }
                    case {} when len(b) > 9 && b[9] < 2: {
                        b = b[10..];
                        break;
                    }
                    default: {
                        return (@out, ValidationInvalid);
                    }}

                }
                goto continue_State;
                break;
            }
            case var ᴛ when ᴛ == protowire.BytesType: {
                uint64 size = default;
                if (len(b) >= 1 && b[0] < 0x80) {
                    size = (uint64)b[0];
                    b = b[1..];
                } else if (len(b) >= 2 && b[1] < 128) {
                    size = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
                    b = b[2..];
                } else {
                    nint n = default;
                    (size, n) = protowire.ConsumeVarint(b);
                    if (n < 0) {
                        return (@out, ValidationInvalid);
                    }
                    b = b.slice(n);
                }
                if (size > (uint64)len(b)) {
                    return (@out, ValidationInvalid);
                }
                var v = b.slice(0, (nint)(size));
                b = b.slice((nint)(size));
                var exprᴛ5 = vi.typ;
                var matchᴛ1 = false;
                if (exprᴛ5 == validationTypeMessage) { matchᴛ1 = true;
                    if (vi.mi == nil) {
                        return (@out, ValidationUnknown);
                    }
                    vi.mi.init();
                    fallthrough = true;
                }
                if (fallthrough || !matchᴛ1 && exprᴛ5 == validationTypeMap) { matchᴛ1 = true;
                    if (vi.mi != nil) {
                        vi.mi.init();
                    }
                    states = append(states, new validate_validationState(
                        typ: vi.typ,
                        keyType: vi.keyType,
                        valType: vi.valType,
                        mi: vi.mi,
                        tail: b
                    ));
                    if (vi.typ == validationTypeMessage || vi.typ == validationTypeGroup || vi.typ == validationTypeMap) {
                        opts.depth--; if (opts.depth < 0) {
                            return (@out, ValidationInvalid);
                        }
                    }
                    b = v;
                    goto continue_State;
                }
                else if (exprᴛ5 == validationTypeRepeatedVarint) { matchᴛ1 = true;
                    while (len(v) > 0) {
                        var (_, n) = protowire.ConsumeVarint(v);
                        if (n < 0) {
                            return (@out, ValidationInvalid);
                        }
                        v = v.slice(n);
                    }
                }
                else if (exprᴛ5 == validationTypeRepeatedFixed32) { matchᴛ1 = true;
                    if (len(v) % 4 != 0) {
                        return (@out, ValidationInvalid);
                    }
                }
                else if (exprᴛ5 == validationTypeRepeatedFixed64) {
                    if (len(v) % 8 != 0) {
                        return (@out, ValidationInvalid);
                    }
                }
                else if (exprᴛ5 == validationTypeUTF8String) { matchᴛ1 = true;
                    if (!utf8.Valid(v)) {
                        return (@out, ValidationInvalid);
                    }
                }

                break;
            }
            case var ᴛ when ᴛ == protowire.Fixed32Type: {
                if (len(b) < 4) {
                    return (@out, ValidationInvalid);
                }
                b = b[4..];
                break;
            }
            case var ᴛ when ᴛ == protowire.Fixed64Type: {
                if (len(b) < 8) {
                    return (@out, ValidationInvalid);
                }
                b = b[8..];
                break;
            }
            case var ᴛ when ᴛ == protowire.StartGroupType: {
                switch (ᐧ) {
                case {} when vi.typ == validationTypeGroup: {
                    if (vi.mi == nil) {
                        return (@out, ValidationUnknown);
                    }
                    vi.mi.init();
                    states = append(states, new validate_validationState(
                        typ: validationTypeGroup,
                        mi: vi.mi,
                        endGroup: num
                    ));
                    opts.depth--; if (opts.depth < 0) {
                        return (@out, ValidationInvalid);
                    }
                    goto continue_State;
                    break;
                }
                case {} when flags.ProtoLegacy && vi.typ == validationTypeMessageSetItem: {
                    var (typeid, v, n, err) = messageset.ConsumeFieldValue(b, false);
                    if (err != nil) {
                        return (@out, ValidationInvalid);
                    }
                    (var xt, err) = opts.resolver.FindExtensionByNumber(st.mi.Desc.FullName(), typeid);
                    switch (ᐧ) {
                    case {} when AreEqual(err, protoregistry.NotFound): {
                        b = b.slice(n);
                        break;
                    }
                    case {} when err != nil: {
                        return (@out, ValidationUnknown);
                    }
                    default: {
                        var xvi = getExtensionFieldInfo(xt).validation;
                        if (xvi.mi != nil) {
                            xvi.mi.init();
                        }
                        states = append(states, new validate_validationState(
                            typ: xvi.typ,
                            mi: xvi.mi,
                            tail: b.slice(n)
                        ));
                        if (xvi.typ == validationTypeMessage || xvi.typ == validationTypeGroup || xvi.typ == validationTypeMap) {
                            opts.depth--; if (opts.depth < 0) {
                                return (@out, ValidationInvalid);
                            }
                        }
                        b = v;
                        goto continue_State;
                        break;
                    }}

                    break;
                }
                default: {
                    nint n = protowire.ConsumeFieldValue(num, wtyp, b);
                    if (n < 0) {
                        return (@out, ValidationInvalid);
                    }
                    b = b.slice(n);
                    break;
                }}

                break;
            }
            default: {
                return (@out, ValidationInvalid);
            }}

        }
        if (st.endGroup != 0) {
            return (@out, ValidationInvalid);
        }
        if (len(b) != 0) {
            return (@out, ValidationInvalid);
        }
        b = st.tail;
PopState:
        nint numRequiredFields = 0;
        switch (st.typ) {
        case var ᴛ when ᴛ == validationTypeMessage || ᴛ == validationTypeGroup: {
            numRequiredFields = (nint)st.mi.numRequiredFields;
            opts.depth++;
            break;
        }
        case var ᴛ when ᴛ == validationTypeMap: {
            if (st.mi != nil && st.mi.numRequiredFields > 0) {
                numRequiredFields = 1;
            }
            opts.depth++;
            break;
        }}

        if (numRequiredFields > 0 && bits.OnesCount64(st.requiredMask) != numRequiredFields) {
            initialized = false;
        }
        states = states.slice(0, len(states) - 1);
continue_State:;
    }
break_State:;
    @out.n = start - len(b);
    if (initialized) {
        @out.initialized = true;
    }
    return (@out, ValidationValid);
}

} // end impl_package
