// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf;

using math = math_package;
using utf8 = unicode.utf8_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using strs = global::go.google.golang.org.protobuf.@internal.strs_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;
using unicode;

partial class proto_package {

internal static (protoreflect.Value val, nint n, error err) unmarshalScalar⁔(/*this*/ UnmarshalOptions o, slice<byte> b, protowire.Type wtyp, protoreflect.FieldDescriptor fd) {
    protoreflect.Value val = new(nil);

    switch (fd.Kind()) {
    case var ᴛ when ᴛ == protoreflect.BoolKind: {
        if (wtyp != protowire.VarintType) {
            return (val, 0, errUnknown);
        }
        var (v, nΔ2) = protowire.ConsumeVarint(b);
        if (nΔ2 < 0) {
            return (val, 0, errDecode);
        }
        return (protoreflect.ValueOfBool(protowire.DecodeBool(v)), nΔ2, default);
    }
    case var ᴛ when ᴛ == protoreflect.EnumKind: {
        if (wtyp != protowire.VarintType) {
            return (val, 0, errUnknown);
        }
        var (v, nΔ3) = protowire.ConsumeVarint(b);
        if (nΔ3 < 0) {
            return (val, 0, errDecode);
        }
        return (protoreflect.ValueOfEnum((protoreflect.EnumNumber)(int32)v), nΔ3, default);
    }
    case var ᴛ when ᴛ == protoreflect.Int32Kind: {
        if (wtyp != protowire.VarintType) {
            return (val, 0, errUnknown);
        }
        var (v, nΔ4) = protowire.ConsumeVarint(b);
        if (nΔ4 < 0) {
            return (val, 0, errDecode);
        }
        return (protoreflect.ValueOfInt32((int32)v), nΔ4, default);
    }
    case var ᴛ when ᴛ == protoreflect.Sint32Kind: {
        if (wtyp != protowire.VarintType) {
            return (val, 0, errUnknown);
        }
        var (v, nΔ5) = protowire.ConsumeVarint(b);
        if (nΔ5 < 0) {
            return (val, 0, errDecode);
        }
        return (protoreflect.ValueOfInt32((int32)protowire.DecodeZigZag(v & (uint64)math.MaxUint32)), nΔ5, default);
    }
    case var ᴛ when ᴛ == protoreflect.Uint32Kind: {
        if (wtyp != protowire.VarintType) {
            return (val, 0, errUnknown);
        }
        var (v, nΔ6) = protowire.ConsumeVarint(b);
        if (nΔ6 < 0) {
            return (val, 0, errDecode);
        }
        return (protoreflect.ValueOfUint32((uint32)v), nΔ6, default);
    }
    case var ᴛ when ᴛ == protoreflect.Int64Kind: {
        if (wtyp != protowire.VarintType) {
            return (val, 0, errUnknown);
        }
        var (v, nΔ7) = protowire.ConsumeVarint(b);
        if (nΔ7 < 0) {
            return (val, 0, errDecode);
        }
        return (protoreflect.ValueOfInt64((int64)v), nΔ7, default);
    }
    case var ᴛ when ᴛ == protoreflect.Sint64Kind: {
        if (wtyp != protowire.VarintType) {
            return (val, 0, errUnknown);
        }
        var (v, nΔ8) = protowire.ConsumeVarint(b);
        if (nΔ8 < 0) {
            return (val, 0, errDecode);
        }
        return (protoreflect.ValueOfInt64(protowire.DecodeZigZag(v)), nΔ8, default);
    }
    case var ᴛ when ᴛ == protoreflect.Uint64Kind: {
        if (wtyp != protowire.VarintType) {
            return (val, 0, errUnknown);
        }
        var (v, nΔ9) = protowire.ConsumeVarint(b);
        if (nΔ9 < 0) {
            return (val, 0, errDecode);
        }
        return (protoreflect.ValueOfUint64(v), nΔ9, default);
    }
    case var ᴛ when ᴛ == protoreflect.Sfixed32Kind: {
        if (wtyp != protowire.Fixed32Type) {
            return (val, 0, errUnknown);
        }
        var (v, nΔ10) = protowire.ConsumeFixed32(b);
        if (nΔ10 < 0) {
            return (val, 0, errDecode);
        }
        return (protoreflect.ValueOfInt32((int32)v), nΔ10, default);
    }
    case var ᴛ when ᴛ == protoreflect.Fixed32Kind: {
        if (wtyp != protowire.Fixed32Type) {
            return (val, 0, errUnknown);
        }
        var (v, nΔ11) = protowire.ConsumeFixed32(b);
        if (nΔ11 < 0) {
            return (val, 0, errDecode);
        }
        return (protoreflect.ValueOfUint32((uint32)v), nΔ11, default);
    }
    case var ᴛ when ᴛ == protoreflect.FloatKind: {
        if (wtyp != protowire.Fixed32Type) {
            return (val, 0, errUnknown);
        }
        var (v, nΔ12) = protowire.ConsumeFixed32(b);
        if (nΔ12 < 0) {
            return (val, 0, errDecode);
        }
        return (protoreflect.ValueOfFloat32(math.Float32frombits((uint32)v)), nΔ12, default);
    }
    case var ᴛ when ᴛ == protoreflect.Sfixed64Kind: {
        if (wtyp != protowire.Fixed64Type) {
            return (val, 0, errUnknown);
        }
        var (v, nΔ13) = protowire.ConsumeFixed64(b);
        if (nΔ13 < 0) {
            return (val, 0, errDecode);
        }
        return (protoreflect.ValueOfInt64((int64)v), nΔ13, default);
    }
    case var ᴛ when ᴛ == protoreflect.Fixed64Kind: {
        if (wtyp != protowire.Fixed64Type) {
            return (val, 0, errUnknown);
        }
        var (v, nΔ14) = protowire.ConsumeFixed64(b);
        if (nΔ14 < 0) {
            return (val, 0, errDecode);
        }
        return (protoreflect.ValueOfUint64(v), nΔ14, default);
    }
    case var ᴛ when ᴛ == protoreflect.DoubleKind: {
        if (wtyp != protowire.Fixed64Type) {
            return (val, 0, errUnknown);
        }
        var (v, nΔ15) = protowire.ConsumeFixed64(b);
        if (nΔ15 < 0) {
            return (val, 0, errDecode);
        }
        return (protoreflect.ValueOfFloat64(math.Float64frombits(v)), nΔ15, default);
    }
    case var ᴛ when ᴛ == protoreflect.StringKind: {
        if (wtyp != protowire.BytesType) {
            return (val, 0, errUnknown);
        }
        var (v, nΔ16) = protowire.ConsumeBytes(b);
        if (nΔ16 < 0) {
            return (val, 0, errDecode);
        }
        if (strs.EnforceUTF8(fd) && !utf8.Valid(v)) {
            return (new protoreflect.Value(), 0, errors.InvalidUTF8((@string)fd.FullName()));
        }
        return (protoreflect.ValueOfString((@string)v), nΔ16, default);
    }
    case var ᴛ when ᴛ == protoreflect.BytesKind: {
        if (wtyp != protowire.BytesType) {
            return (val, 0, errUnknown);
        }
        var (v, nΔ17) = protowire.ConsumeBytes(b);
        if (nΔ17 < 0) {
            return (val, 0, errDecode);
        }
        return (protoreflect.ValueOfBytes(appendꓸꓸꓸ(emptyBuf[..], v)), nΔ17, default);
    }
    case var ᴛ when ᴛ == protoreflect.MessageKind: {
        if (wtyp != protowire.BytesType) {
            return (val, 0, errUnknown);
        }
        var (v, nΔ18) = protowire.ConsumeBytes(b);
        if (nΔ18 < 0) {
            return (val, 0, errDecode);
        }
        return (protoreflect.ValueOfBytes(v), nΔ18, default);
    }
    case var ᴛ when ᴛ == protoreflect.GroupKind: {
        if (wtyp != protowire.StartGroupType) {
            return (val, 0, errUnknown);
        }
        var (v, nΔ19) = protowire.ConsumeGroup(fd.Number(), b);
        if (nΔ19 < 0) {
            return (val, 0, errDecode);
        }
        return (protoreflect.ValueOfBytes(v), nΔ19, default);
    }
    default: {
        return (val, 0, errUnknown);
    }}

}

internal static (nint n, error err) unmarshalList⁔(/*this*/ UnmarshalOptions o, slice<byte> b, protowire.Type wtyp, protoreflect.List list, protoreflect.FieldDescriptor fd) {
    switch (fd.Kind()) {
    case var ᴛ when ᴛ == protoreflect.BoolKind: {
        if (wtyp == protowire.BytesType) {
            var (buf, nΔ30) = protowire.ConsumeBytes(b);
            if (nΔ30 < 0) {
                return (0, errDecode);
            }
            while (len(buf) > 0) {
                var (vΔ14, nΔ31) = protowire.ConsumeVarint(buf);
                if (nΔ31 < 0) {
                    return (0, errDecode);
                }
                buf = buf.slice(nΔ31);
                list.Append(protoreflect.ValueOfBool(protowire.DecodeBool(vΔ14)));
            }
            return (nΔ30, default);
        }
        if (wtyp != protowire.VarintType) {
            return (0, errUnknown);
        }
        var (v, nΔ32) = protowire.ConsumeVarint(b);
        if (nΔ32 < 0) {
            return (0, errDecode);
        }
        list.Append(protoreflect.ValueOfBool(protowire.DecodeBool(v)));
        return (nΔ32, default);
    }
    case var ᴛ when ᴛ == protoreflect.EnumKind: {
        if (wtyp == protowire.BytesType) {
            var (buf, nΔ33) = protowire.ConsumeBytes(b);
            if (nΔ33 < 0) {
                return (0, errDecode);
            }
            while (len(buf) > 0) {
                var (vΔ1, nΔ34) = protowire.ConsumeVarint(buf);
                if (nΔ34 < 0) {
                    return (0, errDecode);
                }
                buf = buf.slice(nΔ34);
                list.Append(protoreflect.ValueOfEnum((protoreflect.EnumNumber)(int32)vΔ1));
            }
            return (nΔ33, default);
        }
        if (wtyp != protowire.VarintType) {
            return (0, errUnknown);
        }
        var (v, nΔ35) = protowire.ConsumeVarint(b);
        if (nΔ35 < 0) {
            return (0, errDecode);
        }
        list.Append(protoreflect.ValueOfEnum((protoreflect.EnumNumber)(int32)v));
        return (nΔ35, default);
    }
    case var ᴛ when ᴛ == protoreflect.Int32Kind: {
        if (wtyp == protowire.BytesType) {
            var (buf, nΔ36) = protowire.ConsumeBytes(b);
            if (nΔ36 < 0) {
                return (0, errDecode);
            }
            while (len(buf) > 0) {
                var (vΔ1, nΔ37) = protowire.ConsumeVarint(buf);
                if (nΔ37 < 0) {
                    return (0, errDecode);
                }
                buf = buf.slice(nΔ37);
                list.Append(protoreflect.ValueOfInt32((int32)vΔ1));
            }
            return (nΔ36, default);
        }
        if (wtyp != protowire.VarintType) {
            return (0, errUnknown);
        }
        var (v, nΔ38) = protowire.ConsumeVarint(b);
        if (nΔ38 < 0) {
            return (0, errDecode);
        }
        list.Append(protoreflect.ValueOfInt32((int32)v));
        return (nΔ38, default);
    }
    case var ᴛ when ᴛ == protoreflect.Sint32Kind: {
        if (wtyp == protowire.BytesType) {
            var (buf, nΔ39) = protowire.ConsumeBytes(b);
            if (nΔ39 < 0) {
                return (0, errDecode);
            }
            while (len(buf) > 0) {
                var (vΔ1, nΔ40) = protowire.ConsumeVarint(buf);
                if (nΔ40 < 0) {
                    return (0, errDecode);
                }
                buf = buf.slice(nΔ40);
                list.Append(protoreflect.ValueOfInt32((int32)protowire.DecodeZigZag(vΔ1 & (uint64)math.MaxUint32)));
            }
            return (nΔ39, default);
        }
        if (wtyp != protowire.VarintType) {
            return (0, errUnknown);
        }
        var (v, nΔ41) = protowire.ConsumeVarint(b);
        if (nΔ41 < 0) {
            return (0, errDecode);
        }
        list.Append(protoreflect.ValueOfInt32((int32)protowire.DecodeZigZag(v & (uint64)math.MaxUint32)));
        return (nΔ41, default);
    }
    case var ᴛ when ᴛ == protoreflect.Uint32Kind: {
        if (wtyp == protowire.BytesType) {
            var (buf, nΔ42) = protowire.ConsumeBytes(b);
            if (nΔ42 < 0) {
                return (0, errDecode);
            }
            while (len(buf) > 0) {
                var (vΔ1, nΔ43) = protowire.ConsumeVarint(buf);
                if (nΔ43 < 0) {
                    return (0, errDecode);
                }
                buf = buf.slice(nΔ43);
                list.Append(protoreflect.ValueOfUint32((uint32)vΔ1));
            }
            return (nΔ42, default);
        }
        if (wtyp != protowire.VarintType) {
            return (0, errUnknown);
        }
        var (v, nΔ44) = protowire.ConsumeVarint(b);
        if (nΔ44 < 0) {
            return (0, errDecode);
        }
        list.Append(protoreflect.ValueOfUint32((uint32)v));
        return (nΔ44, default);
    }
    case var ᴛ when ᴛ == protoreflect.Int64Kind: {
        if (wtyp == protowire.BytesType) {
            var (buf, nΔ45) = protowire.ConsumeBytes(b);
            if (nΔ45 < 0) {
                return (0, errDecode);
            }
            while (len(buf) > 0) {
                var (vΔ1, nΔ46) = protowire.ConsumeVarint(buf);
                if (nΔ46 < 0) {
                    return (0, errDecode);
                }
                buf = buf.slice(nΔ46);
                list.Append(protoreflect.ValueOfInt64((int64)vΔ1));
            }
            return (nΔ45, default);
        }
        if (wtyp != protowire.VarintType) {
            return (0, errUnknown);
        }
        var (v, nΔ47) = protowire.ConsumeVarint(b);
        if (nΔ47 < 0) {
            return (0, errDecode);
        }
        list.Append(protoreflect.ValueOfInt64((int64)v));
        return (nΔ47, default);
    }
    case var ᴛ when ᴛ == protoreflect.Sint64Kind: {
        if (wtyp == protowire.BytesType) {
            var (buf, nΔ48) = protowire.ConsumeBytes(b);
            if (nΔ48 < 0) {
                return (0, errDecode);
            }
            while (len(buf) > 0) {
                var (vΔ1, nΔ49) = protowire.ConsumeVarint(buf);
                if (nΔ49 < 0) {
                    return (0, errDecode);
                }
                buf = buf.slice(nΔ49);
                list.Append(protoreflect.ValueOfInt64(protowire.DecodeZigZag(vΔ1)));
            }
            return (nΔ48, default);
        }
        if (wtyp != protowire.VarintType) {
            return (0, errUnknown);
        }
        var (v, nΔ50) = protowire.ConsumeVarint(b);
        if (nΔ50 < 0) {
            return (0, errDecode);
        }
        list.Append(protoreflect.ValueOfInt64(protowire.DecodeZigZag(v)));
        return (nΔ50, default);
    }
    case var ᴛ when ᴛ == protoreflect.Uint64Kind: {
        if (wtyp == protowire.BytesType) {
            var (buf, nΔ51) = protowire.ConsumeBytes(b);
            if (nΔ51 < 0) {
                return (0, errDecode);
            }
            while (len(buf) > 0) {
                var (vΔ1, nΔ52) = protowire.ConsumeVarint(buf);
                if (nΔ52 < 0) {
                    return (0, errDecode);
                }
                buf = buf.slice(nΔ52);
                list.Append(protoreflect.ValueOfUint64(vΔ1));
            }
            return (nΔ51, default);
        }
        if (wtyp != protowire.VarintType) {
            return (0, errUnknown);
        }
        var (v, nΔ53) = protowire.ConsumeVarint(b);
        if (nΔ53 < 0) {
            return (0, errDecode);
        }
        list.Append(protoreflect.ValueOfUint64(v));
        return (nΔ53, default);
    }
    case var ᴛ when ᴛ == protoreflect.Sfixed32Kind: {
        if (wtyp == protowire.BytesType) {
            var (buf, nΔ54) = protowire.ConsumeBytes(b);
            if (nΔ54 < 0) {
                return (0, errDecode);
            }
            while (len(buf) > 0) {
                var (vΔ1, nΔ55) = protowire.ConsumeFixed32(buf);
                if (nΔ55 < 0) {
                    return (0, errDecode);
                }
                buf = buf.slice(nΔ55);
                list.Append(protoreflect.ValueOfInt32((int32)vΔ1));
            }
            return (nΔ54, default);
        }
        if (wtyp != protowire.Fixed32Type) {
            return (0, errUnknown);
        }
        var (v, nΔ56) = protowire.ConsumeFixed32(b);
        if (nΔ56 < 0) {
            return (0, errDecode);
        }
        list.Append(protoreflect.ValueOfInt32((int32)v));
        return (nΔ56, default);
    }
    case var ᴛ when ᴛ == protoreflect.Fixed32Kind: {
        if (wtyp == protowire.BytesType) {
            var (buf, nΔ57) = protowire.ConsumeBytes(b);
            if (nΔ57 < 0) {
                return (0, errDecode);
            }
            while (len(buf) > 0) {
                var (vΔ1, nΔ58) = protowire.ConsumeFixed32(buf);
                if (nΔ58 < 0) {
                    return (0, errDecode);
                }
                buf = buf.slice(nΔ58);
                list.Append(protoreflect.ValueOfUint32((uint32)vΔ1));
            }
            return (nΔ57, default);
        }
        if (wtyp != protowire.Fixed32Type) {
            return (0, errUnknown);
        }
        var (v, nΔ59) = protowire.ConsumeFixed32(b);
        if (nΔ59 < 0) {
            return (0, errDecode);
        }
        list.Append(protoreflect.ValueOfUint32((uint32)v));
        return (nΔ59, default);
    }
    case var ᴛ when ᴛ == protoreflect.FloatKind: {
        if (wtyp == protowire.BytesType) {
            var (buf, nΔ60) = protowire.ConsumeBytes(b);
            if (nΔ60 < 0) {
                return (0, errDecode);
            }
            while (len(buf) > 0) {
                var (vΔ1, nΔ61) = protowire.ConsumeFixed32(buf);
                if (nΔ61 < 0) {
                    return (0, errDecode);
                }
                buf = buf.slice(nΔ61);
                list.Append(protoreflect.ValueOfFloat32(math.Float32frombits((uint32)vΔ1)));
            }
            return (nΔ60, default);
        }
        if (wtyp != protowire.Fixed32Type) {
            return (0, errUnknown);
        }
        var (v, nΔ62) = protowire.ConsumeFixed32(b);
        if (nΔ62 < 0) {
            return (0, errDecode);
        }
        list.Append(protoreflect.ValueOfFloat32(math.Float32frombits((uint32)v)));
        return (nΔ62, default);
    }
    case var ᴛ when ᴛ == protoreflect.Sfixed64Kind: {
        if (wtyp == protowire.BytesType) {
            var (buf, nΔ63) = protowire.ConsumeBytes(b);
            if (nΔ63 < 0) {
                return (0, errDecode);
            }
            while (len(buf) > 0) {
                var (vΔ1, nΔ64) = protowire.ConsumeFixed64(buf);
                if (nΔ64 < 0) {
                    return (0, errDecode);
                }
                buf = buf.slice(nΔ64);
                list.Append(protoreflect.ValueOfInt64((int64)vΔ1));
            }
            return (nΔ63, default);
        }
        if (wtyp != protowire.Fixed64Type) {
            return (0, errUnknown);
        }
        var (v, nΔ65) = protowire.ConsumeFixed64(b);
        if (nΔ65 < 0) {
            return (0, errDecode);
        }
        list.Append(protoreflect.ValueOfInt64((int64)v));
        return (nΔ65, default);
    }
    case var ᴛ when ᴛ == protoreflect.Fixed64Kind: {
        if (wtyp == protowire.BytesType) {
            var (buf, nΔ66) = protowire.ConsumeBytes(b);
            if (nΔ66 < 0) {
                return (0, errDecode);
            }
            while (len(buf) > 0) {
                var (vΔ1, nΔ67) = protowire.ConsumeFixed64(buf);
                if (nΔ67 < 0) {
                    return (0, errDecode);
                }
                buf = buf.slice(nΔ67);
                list.Append(protoreflect.ValueOfUint64(vΔ1));
            }
            return (nΔ66, default);
        }
        if (wtyp != protowire.Fixed64Type) {
            return (0, errUnknown);
        }
        var (v, nΔ68) = protowire.ConsumeFixed64(b);
        if (nΔ68 < 0) {
            return (0, errDecode);
        }
        list.Append(protoreflect.ValueOfUint64(v));
        return (nΔ68, default);
    }
    case var ᴛ when ᴛ == protoreflect.DoubleKind: {
        if (wtyp == protowire.BytesType) {
            var (buf, nΔ69) = protowire.ConsumeBytes(b);
            if (nΔ69 < 0) {
                return (0, errDecode);
            }
            while (len(buf) > 0) {
                var (vΔ1, nΔ70) = protowire.ConsumeFixed64(buf);
                if (nΔ70 < 0) {
                    return (0, errDecode);
                }
                buf = buf.slice(nΔ70);
                list.Append(protoreflect.ValueOfFloat64(math.Float64frombits(vΔ1)));
            }
            return (nΔ69, default);
        }
        if (wtyp != protowire.Fixed64Type) {
            return (0, errUnknown);
        }
        var (v, nΔ71) = protowire.ConsumeFixed64(b);
        if (nΔ71 < 0) {
            return (0, errDecode);
        }
        list.Append(protoreflect.ValueOfFloat64(math.Float64frombits(v)));
        return (nΔ71, default);
    }
    case var ᴛ when ᴛ == protoreflect.StringKind: {
        if (wtyp != protowire.BytesType) {
            return (0, errUnknown);
        }
        var (v, nΔ72) = protowire.ConsumeBytes(b);
        if (nΔ72 < 0) {
            return (0, errDecode);
        }
        if (strs.EnforceUTF8(fd) && !utf8.Valid(v)) {
            return (0, errors.InvalidUTF8((@string)fd.FullName()));
        }
        list.Append(protoreflect.ValueOfString((@string)v));
        return (nΔ72, default);
    }
    case var ᴛ when ᴛ == protoreflect.BytesKind: {
        if (wtyp != protowire.BytesType) {
            return (0, errUnknown);
        }
        var (v, nΔ73) = protowire.ConsumeBytes(b);
        if (nΔ73 < 0) {
            return (0, errDecode);
        }
        list.Append(protoreflect.ValueOfBytes(appendꓸꓸꓸ(emptyBuf[..], v)));
        return (nΔ73, default);
    }
    case var ᴛ when ᴛ == protoreflect.MessageKind: {
        if (wtyp != protowire.BytesType) {
            return (0, errUnknown);
        }
        var (v, nΔ74) = protowire.ConsumeBytes(b);
        if (nΔ74 < 0) {
            return (0, errDecode);
        }
        var m = list.NewElement();
        var errΔ3 = o.unmarshalMessage(v, m.Message()); if (errΔ3 != nil) {
            return (0, errΔ3);
        }
        list.Append(m);
        return (nΔ74, default);
    }
    case var ᴛ when ᴛ == protoreflect.GroupKind: {
        if (wtyp != protowire.StartGroupType) {
            return (0, errUnknown);
        }
        var (v, nΔ75) = protowire.ConsumeGroup(fd.Number(), b);
        if (nΔ75 < 0) {
            return (0, errDecode);
        }
        var m = list.NewElement();
        var errΔ4 = o.unmarshalMessage(v, m.Message()); if (errΔ4 != nil) {
            return (0, errΔ4);
        }
        list.Append(m);
        return (nΔ75, default);
    }
    default: {
        return (0, errUnknown);
    }}

}

internal static array<byte> emptyBuf = new(0);

} // end proto_package
